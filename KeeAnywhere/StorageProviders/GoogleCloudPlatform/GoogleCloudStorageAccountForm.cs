using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using Google.Apis.Auth.OAuth2;
using Google.Cloud.Storage.V1;
using KeeAnywhere.Configuration;
using KeePass.UI;
using KeePassLib.Utility;


namespace KeeAnywhere.StorageProviders.GoogleCloudPlatform
{
    public partial class GoogleCloudStorageAccountForm : Form
    {
        public GoogleCloudStorageAccountForm()
        {
            InitializeComponent();
        }

        private void OnFormLoad(object sender, EventArgs e)
        {
            GlobalWindowManager.AddWindow(this);

            this.Icon = PluginResources.Icon_KeeAnywhere_16x16;

            BannerFactory.CreateBannerEx(this, m_bannerImage,
                PluginResources.KeeAnywhere_48x48, "Authorize to Google Cloud Storage",
                "Please enter your Google Cloud Storage credentials here.");
        }

        // Edit an existing account (#525): the key file is stored as JSON only (not its path),
        // so an empty key file keeps the current key
        public void SetAccount(AccountConfiguration account)
        {
            string projectId;

            CurrentKeyJson = account.Secret;
            if (account.AdditionalSettings != null && account.AdditionalSettings.TryGetValue("ProjectId", out projectId))
                m_txtProjectId.Text = projectId;

            m_lblTestResult.Text = "Leave the key file empty to keep the current key.";
            m_lblTestResult.Visible = true;
        }

        public string CurrentKeyJson { get; private set; }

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

            if (string.IsNullOrEmpty(this.KeyFile) && CurrentKeyJson == null)
            {
                m_lblTestResult.Text = "Please select a key file.";
                return;
            }

            if (string.IsNullOrEmpty(this.ProjectId))
            {
                m_lblTestResult.Text = "Please enter project ID.";
                return;
            }

            this.Enabled = false;
            m_lblTestResult.Text = "Testing Connection...";

            this.TestResult = null;
            m_isKeyValid = false;

            try
            {
                // Only service account keys: GoogleCredential.FromJson/FromFile accept any credential type,
                // e.g. external account configurations that read local files or URLs
                ServiceAccountCredential serviceCredential;
                try
                {
                    serviceCredential = string.IsNullOrEmpty(this.KeyFile)
                        ? CredentialFactory.FromJson<ServiceAccountCredential>(CurrentKeyJson)
                        : CredentialFactory.FromFile<ServiceAccountCredential>(this.KeyFile);
                }
                catch (Exception ex)
                {
                    m_lblTestResult.Text = "The provided key file is invalid: " + ex.Message;
                    return;
                }
                var credentials = serviceCredential.ToGoogleCredential();
                m_isKeyValid = true;

                using (var client = GoogleCloudStorageProvider.CreateClient(credentials))
                {
                    var buckets = client.ListBucketsAsync(this.ProjectId);
                    await buckets.ReadPageAsync(1);
                    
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

        public string KeyFile { get { return m_txtKeyFileLocation.Text; } }
        public string ProjectId { get { return m_txtProjectId.Text; } }

        protected bool? TestResult { get; set; }

        private void OnTextChanged(object sender, EventArgs e)
        {
            ClearTestResult();
        }

        private bool m_isSaveConfirmed; // saved although the connection test failed
        private bool m_isKeyValid; // key file readable as service account key

        private void OnFormClosing(object sender, FormClosingEventArgs e)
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
            // (not with an unreadable key file - it is needed to create the account)
            if (!this.TestResult.Value)
            {
                if (!m_isKeyValid || !MessageService.AskYesNo("The connection test failed.\r\n\r\nSave the account anyway?", this.Text, false))
                    return;

                m_isSaveConfirmed = true;
            }

            this.DialogResult = DialogResult.OK;
        }

        private void m_btnBrowse_Click(object sender, EventArgs e)
        {
            // With owner: otherwise the dialog may appear behind this form (e.g. Mono, "Always on Top")
            DialogResult result = this.m_dlgOpenKeyFile.ShowDialog(this);
            if (result == DialogResult.OK)
            {
                this.m_txtKeyFileLocation.Text = this.m_dlgOpenKeyFile.FileName;
            }
        }
    }
}
