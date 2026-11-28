using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using KeeAnywhere.Configuration;
using KeePass.UI;

namespace KeeAnywhere.StorageProviders.AmazonS3
{
    public class AmazonS3StorageConfigurator : IEditableStorageConfigurator
    {
        public Task<AccountConfiguration> CreateAccount()
        {
            return ShowAccountForm(null);
        }

        public Task<AccountConfiguration> EditAccount(AccountConfiguration account)
        {
            return ShowAccountForm(account);
        }

        private async Task<AccountConfiguration> ShowAccountForm(AccountConfiguration existing)
        {
            var dlg = new AmazonS3AccountForm();
            if (existing != null) dlg.SetAccount(existing);
            var result = UIUtil.ShowDialogAndDestroy(dlg);

            if (result != DialogResult.OK)
                return null;

            var account = new AccountConfiguration
            {
                Type = StorageType.AmazonS3,
                Id = dlg.AccessKey,
                Name = "S3 Account",
                Secret = dlg.SecretKey,
            };

            account.AdditionalSettings = new Dictionary<string, string>();
            if (dlg.IsAmazon)
            {
                account.AdditionalSettings.Add("AWSRegion", dlg.AWSRegion.SystemName);
            } else
            {
                account.AdditionalSettings.Add("EndpointURL", dlg.EndpointUrl);
                account.AdditionalSettings.Add("OverridedAuthRegion", dlg.OverridedAuthRegion);
            }

            account.AdditionalSettings.Add("UseSessionToken", Convert.ToString(dlg.UseSessionToken));
            account.AdditionalSettings.Add("SessionToken", dlg.SessionToken);
            if (!string.IsNullOrEmpty(dlg.Bucket))
                account.AdditionalSettings.Add("Bucket", dlg.Bucket);

            return account;
        }
    }
}
