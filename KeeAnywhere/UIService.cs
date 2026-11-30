using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;
using KeeAnywhere.Configuration;
using KeeAnywhere.Forms;
using KeeAnywhere.StorageProviders;
using KeePass.UI;
using KeePassLib.Utility;

namespace KeeAnywhere
{
    public class UIService
    {
        private readonly ConfigurationService _configService;
        private readonly StorageService _storageService;

        private bool _donationDialogAlreadyShownInThisUpgradedSession;

        public UIService(ConfigurationService configService, StorageService storageService)
        {
            _configService = configService;
            _storageService = storageService;
        }

        public async Task<AccountConfiguration> CreateOrUpdateAccount(StorageType type)
        {
            var newAccount = await _storageService.CreateAccount(type);
            if (newAccount == null) return null;

            var existingAccount = _configService.Accounts.FirstOrDefault(_ => _.Type == newAccount.Type && _.Id == newAccount.Id);
            if (existingAccount == null) // New Account
            {
                // ensure account's name is unique
                var i = 1;
                var name = newAccount.Name;
                while (
                    _configService.Accounts.Any(
                        _ => _.Type == newAccount.Type && _.Name.Equals(newAccount.Name, StringComparison.InvariantCultureIgnoreCase)))
                {
                    i++;
                    newAccount.Name = string.Format("{0} ({1})", name, i);
                }

                _configService.Accounts.Add(newAccount);
                return newAccount;
            }

            MessageService.ShowInfo("This account already exists.\r\nUpdating account data only.");

            //existingAccount.Name = newAccount.Name;
            existingAccount.Secret = newAccount.Secret;
            // e.g. S3: new session token, region or endpoint (OAuth providers have no additional settings)
            existingAccount.AdditionalSettings = newAccount.AdditionalSettings;
            InvalidateProviderCache(existingAccount);

            return existingAccount;
        }

        // #525: edit an account configured with a form; the account name (used in database URLs) stays the same
        public async Task<bool> EditAccount(AccountConfiguration account)
        {
            var descriptor = StorageRegistry.Descriptors.FirstOrDefault(_ => _.Type == account.Type);
            var configurator = descriptor != null ? descriptor.ConfiguratorFactory() as IEditableStorageConfigurator : null;
            if (configurator == null)
            {
                MessageService.ShowInfo("This account can't be edited: it is authorized by signing in to the provider.",
                    "To renew the authorization use 'Check'. To rename the account click its name.");
                return false;
            }

            var edited = await configurator.EditAccount(account);
            if (edited == null) return false;

            if (_configService.Accounts.Any(_ => _ != account && _.Type == edited.Type && _.Id == edited.Id))
            {
                MessageService.ShowWarning("Another account with these settings already exists.", "Discarding changes.");
                return false;
            }

            InvalidateProviderCache(account);
            account.Id = edited.Id;
            account.Secret = edited.Secret;
            account.AdditionalSettings = edited.AdditionalSettings;

            return true;
        }

        public async Task CheckOrUpdateAccount(AccountConfiguration account)
        {
            var provider = _storageService.GetProviderByAccount(account);
            if (provider == null) return;

            try
            {
                var root = await provider.GetRootItem();
                var result = await provider.GetChildrenByParentItem(root);
                if (result != null)
                {
                    MessageService.ShowInfo("Connecting to this account succeeded.");
                    return;
                }

                MessageService.ShowWarning("Connecting to this account failed!", "Root folder could not be read.", "Try to re-authorize in next step.");
            }
            catch (Exception ex)
            {
                ErrorMessageService.ShowError("Connecting to this account failed!", "Try to re-authorize in next step.", ex);
            }

            var newAccount = await _storageService.CreateAccount(account.Type);
            if (newAccount == null)
            {
                MessageService.ShowWarning("Re-Authorization failed or cancelled by user!");
            }
            else if (newAccount.Id != account.Id)
            {
                MessageService.ShowWarning("Re-Authorization failed!", "The entered credentials do not belong to this account.");
            }
            else
            {
                account.Secret = newAccount.Secret;
                account.AdditionalSettings = newAccount.AdditionalSettings;
                InvalidateProviderCache(account);
                MessageService.ShowInfo("Re-Authorization succeeded!");
            }
        }

        // Cached API clients still use the old credentials - drop them after re-authorization.
        private static void InvalidateProviderCache(AccountConfiguration account)
        {
            var descriptor = StorageRegistry.Descriptors.FirstOrDefault(_ => _.Type == account.Type);
            if (descriptor != null && descriptor.InvalidateCacheAction != null)
                descriptor.InvalidateCacheAction(account.Id);
        }

        public void ShowDonationDialog()
        {
            var lastShown = _configService.PluginConfiguration.DonationDialogLastShown;
            var isUpgraded = _configService.IsUpgraded && !_donationDialogAlreadyShownInThisUpgradedSession;

            if (isUpgraded)
            {
                _configService.PluginConfiguration.DonationDialogLastShown = DateTime.Today;
                return;
            }

            if (lastShown > DateTime.Today.AddMonths(-1))
                return;

            var dlg = new DonationForm();
            UIUtil.ShowDialogAndDestroy(dlg);

            _configService.PluginConfiguration.DonationDialogLastShown = dlg.IsDontShowMessageAgain
                ? DateTime.MaxValue
                : DateTime.Today;

            _donationDialogAlreadyShownInThisUpgradedSession = true;
        }

        // Called during plugin initialization: must never throw, otherwise the plugin isn't loaded (#507)
        public void ShowChangelog()
        {
            var version = this.GetVersionTag();
            var url = string.Format("https://github.com/Kyrodan/KeeAnywhere/blob/{0}/CHANGELOG.md", version);
            try
            {
                Process.Start(url);
            }
            catch (Exception)
            {
                // Showing the changelog is optional: e.g. no application is registered for https links (#507)
            }
        }

        private string GetVersionTag()
        {
            var tag = "master";
            try
            {
                var assembly = Assembly.GetExecutingAssembly();
                var versionAttribute = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>();

                if (versionAttribute != null)
                    tag = "v" + versionAttribute.InformationalVersion;

                if (tag.EndsWith("unstable"))
                    tag = "master";
            }
            catch
            {
                // ignored
            }

            return tag;
        }

        public void ShowSettingsDialog()
        {
            this.ShowDonationDialog();
            var form = new SettingsForm();
            form.InitEx(_configService, this);
            UIUtil.ShowDialogAndDestroy(form);
        }
    }
}