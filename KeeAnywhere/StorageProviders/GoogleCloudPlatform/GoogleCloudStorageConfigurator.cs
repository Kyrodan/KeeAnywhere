using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using Google.Apis.Auth.OAuth2;
using KeeAnywhere.Configuration;
using KeePass.UI;

namespace KeeAnywhere.StorageProviders.GoogleCloudPlatform
{
    public class GoogleCloudStorageConfigurator : IEditableStorageConfigurator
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
            var dlg = new GoogleCloudStorageAccountForm();
            if (existing != null) dlg.SetAccount(existing);
            var result = UIUtil.ShowDialogAndDestroy(dlg);

            if (result != DialogResult.OK)
                return null;

            var credentialsJson = string.IsNullOrEmpty(dlg.KeyFile) ? dlg.CurrentKeyJson : File.ReadAllText(dlg.KeyFile);
            var credentials = GoogleCredential.FromJson(credentialsJson);
            var serviceCredentials = credentials.UnderlyingCredential as ServiceAccountCredential;

            var account = new AccountConfiguration
            {
                Type = StorageType.GoogleCloudStorage,
                Name = "Google Cloud Storage (" + dlg.ProjectId + ")",
                Id = serviceCredentials.Id,
                Secret = credentialsJson,
            };

            account.AdditionalSettings = new Dictionary<string, string>();
            account.AdditionalSettings.Add("ProjectId", dlg.ProjectId);

            return account;
        }
    }
}
