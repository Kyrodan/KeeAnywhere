using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Amazon;
using Amazon.Runtime;
using KeeAnywhere.Configuration;
using KeePass.UI;
using KeePassLib.Utility;

namespace KeeAnywhere.StorageProviders.AmazonS3
{
    public partial class AmazonS3AccountForm : Form
    {
        public AmazonS3AccountForm()
        {
            InitializeComponent();

            m_cmbRegion.DataSource = new List<RegionEndpoint>(RegionEndpoint.EnumerableAllRegions);
            m_cmbRegion.DisplayMember = "DisplayName";
            m_cmbRegion.SelectedItem = RegionEndpoint.USWest1;
        }

        private void OnFormLoad(object sender, EventArgs e)
        {
            GlobalWindowManager.AddWindow(this);

            this.Icon = PluginResources.Icon_KeeAnywhere_16x16;

            BannerFactory.CreateBannerEx(this, m_bannerImage,
                PluginResources.KeeAnywhere_48x48, "Authorize to S3 Object Storage",
                "Please enter your Amazon S3 or S3 compatible credentials here.");

            m_rbTypeAmazon.Checked = true;

            if (m_account != null)
                FillFromAccount(m_account);
        }

        private AccountConfiguration m_account;

        // Edit an existing account (#525): the form is filled on load
        public void SetAccount(AccountConfiguration account)
        {
            m_account = account;
        }

        private void FillFromAccount(AccountConfiguration account)
        {
            var settings = account.AdditionalSettings ?? new Dictionary<string, string>();
            string value;

            m_txtAccessKey.Text = account.Id;
            m_txtSecretKey.Text = account.Secret;

            if (settings.TryGetValue("EndpointURL", out value))
            {
                m_rbTypeOther.Checked = true;
                m_cmbEndpointUrl.Text = value;
                if (settings.TryGetValue("OverridedAuthRegion", out value))
                    m_authRegion.Text = value;
            }
            else if (settings.TryGetValue("AWSRegion", out value))
            {
                var region = ((List<RegionEndpoint>)m_cmbRegion.DataSource).FirstOrDefault(_ => _.SystemName == value);
                if (region != null) m_cmbRegion.SelectedItem = region;
            }

            if (settings.TryGetValue("UseSessionToken", out value))
                m_chkUseSessionToken.Checked = Convert.ToBoolean(value);
            if (settings.TryGetValue("SessionToken", out value))
                m_txtSessionToken.Text = value;
            if (settings.TryGetValue("Bucket", out value))
                m_txtBucket.Text = value;
        }

        private void OnFormClosed(object sender, FormClosedEventArgs e)
        {
            GlobalWindowManager.RemoveWindow(this);
        }

        private async void OnTest(object sender, EventArgs e)
        {
            await TestConnection();
        }

        private async Task TestConnection()
        {
            if (this.TestResult != null) return;

            m_lblTestResult.Visible = true;

            if (string.IsNullOrEmpty(this.AccessKey) ||string.IsNullOrEmpty(this.SecretKey))
            {
                m_lblTestResult.Text = "Please enter Access Key and Secret Key";
                return;
            }

            if (m_chkUseSessionToken.Checked == true && string.IsNullOrEmpty(this.SessionToken))
            {
                m_lblTestResult.Text = "Please enter Session Token";
                return;
            }

            if (!IsAmazon && string.IsNullOrEmpty(EndpointUrl))
            {
                m_lblTestResult.Text = "Please enter Endpoint URL";
                return;
            }

            this.Enabled = false;
            m_lblTestResult.Text = "Testing Connection...";

            this.TestResult = null;

            AWSCredentials credentials;

            if (m_chkUseSessionToken.Checked == false)
                credentials = new BasicAWSCredentials(this.AccessKey, this.SecretKey);
            else
                credentials = new SessionAWSCredentials(this.AccessKey, this.SecretKey, this.SessionToken);
            
            try
            {
                var config = this.IsAmazon ? AmazonS3Helper.GetConfig(this.AWSRegion) : AmazonS3Helper.GetConfig(this.EndpointUrl, authRegion: this.OverridedAuthRegion);

                using (var api = AmazonS3Helper.GetApi(credentials, config))
                {
                    if (string.IsNullOrEmpty(this.Bucket))
                    {
                        await api.ListBucketsAsync();
                    }
                    else
                    {
                        // #248: with a fixed bucket, s3:ListAllMyBuckets isn't needed - s3:ListBucket on this bucket is enough
                        var bucket = AmazonS3Helper.GetBucketSetting(this.Bucket);
                        await api.ListObjectsV2Async(new Amazon.S3.Model.ListObjectsV2Request { BucketName = bucket[0], Prefix = bucket[1], MaxKeys = 1 });
                    }

                    m_lblTestResult.Text = "Connection succeeded.";
                    this.TestResult = true;
                }
            }
            catch (Exception ex)
            {
                m_lblTestResult.Text = "Connection failed: " + ex.Message;
                this.TestResult = false;
            }
            finally
            {
                this.Enabled = true;
            }
        }

        public void ClearTestResult()
        {
            if (this.TestResult == null) return;

            this.TestResult = null;
            m_lblTestResult.Text = null;
            m_lblTestResult.Visible = false;
        }

        public string AccessKey { get { return m_txtAccessKey.Text.Trim(); } }
        public string SecretKey { get { return m_txtSecretKey.Text.Trim(); } }
        public string SessionToken { get { return m_txtSessionToken.Text.Trim(); } }
        public string OverridedAuthRegion { get { return m_authRegion.Text.Trim();  } }
        public bool UseSessionToken { get { return m_chkUseSessionToken.Checked; } }
        public RegionEndpoint AWSRegion { get { return (RegionEndpoint) m_cmbRegion.SelectedItem; } }
        public string EndpointUrl { get { return m_cmbEndpointUrl.Text.Trim(); } }
        public bool IsAmazon { get { return m_rbTypeAmazon.Checked; } }
        public string Bucket { get { return m_txtBucket.Text.Trim().Trim('/'); } }

        protected bool? TestResult { get; set; }

        private void OnTextChanged(object sender, EventArgs e)
        {
            ClearTestResult();
        }


        private bool m_isSaveConfirmed; // saved although the connection test failed

        private async void OnFormClosing(object sender, FormClosingEventArgs e)
        {
            if (this.DialogResult != DialogResult.OK)
                return;

            if ((this.TestResult == null || !this.TestResult.Value) && !m_isSaveConfirmed)
                e.Cancel = true;
        }

        private async void OnOk(object sender, EventArgs e)
        {
            await TestConnection();

            if (this.TestResult == null) return; // input missing

            // #525: e.g. to save an account whose service is temporarily unreachable
            if (!this.TestResult.Value)
            {
                if (!MessageService.AskYesNo("The connection test failed.\r\n\r\nSave the account anyway?", this.Text, false))
                    return;

                m_isSaveConfirmed = true;
            }

            this.DialogResult = DialogResult.OK;
        }
        
        private void OnUseSessionTokenChanged(object sender, EventArgs e)
        {
            m_txtSessionToken.Enabled = m_chkUseSessionToken.Checked;
            ClearTestResult();
        }

        private void OnTypeChanged(object sender, EventArgs e)
        {
            m_cmbRegion.Enabled = m_rbTypeAmazon.Checked;
            m_cmbEndpointUrl.Enabled = m_rbTypeOther.Checked;
            m_authRegion.Enabled = m_rbTypeOther.Checked;
            m_lblAuthRegion.Enabled = m_rbTypeOther.Checked;
            ClearTestResult();
        }
    }
}
