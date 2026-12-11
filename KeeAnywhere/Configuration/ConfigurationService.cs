using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using KeeAnywhere.StorageProviders;
using KeePass.Plugins;
using KeePassLib.Utility;
using Newtonsoft.Json;

namespace KeeAnywhere.Configuration
{
    public partial class ConfigurationService
    {
        private const string ConfigurationKey_LastUsedPluginVersion = "KeeAnywhere.LastUsedPluginVersion";
        private const string ConfigurationKey_Plugin = "KeeAnywhere.Plugin";

        private readonly IPluginHost _pluginHost;

        public PluginConfiguration PluginConfiguration { get; private set; }

        public IList<AccountConfiguration> Accounts { get; private set; }

        public Version LastUsedPluginVersion { get; private set; }

        public Version CurrentPluginVersion { get { return Assembly.GetExecutingAssembly().GetName().Version; } }

        public bool IsLoaded { get; private set; }

        public bool IsUpgraded { get; private set; }

        // The accounts could not be read completely: saving would overwrite the account configuration
        // with an empty list or with accounts without secrets
        private bool _isAccountsLoadFailed;

        private const string AccountsNotSavedHint =
            "Changes to the accounts are not saved in this session, so the account configuration isn't overwritten.";

        public ConfigurationService(IPluginHost pluginHost)
        {
            if (pluginHost == null) throw new ArgumentNullException("pluginHost");

            _pluginHost = pluginHost;
        }

        public void Load()
        {
            if (IsLoaded) return;

            this.LastUsedPluginVersion = LoadLastUsedPluginVersion();
            this.IsUpgraded = this.LastUsedPluginVersion < this.CurrentPluginVersion;

            LoadPluginConfiguration();

            switch (PluginConfiguration.AccountStorageLocation)
            {
                case AccountStorageLocation.KeePassConfig:
                    LoadAccountsFromKeePassConfig();
                    break;

                case AccountStorageLocation.WindowsCredentialManager:
                    LoadAccountsFromWindowsCredentialManager();
                    this.PluginConfiguration.AccountStorageLocation = AccountStorageLocation.LocalUserSecureStore;

                    MessageService.ShowWarning(
                        "KeeAnywhere Plugin:",
                        "Account Storage Location 'Windows Credential Manager' is deprecated since plugin version 1.3.0.",
                        "Changed configuration to use new default 'Local User Secure Store'."
                        );

                    break;

                case AccountStorageLocation.LocalUserSecureStore:
                    LoadAccountsFromLocalSecureStore();
                    break;

                default:
                    throw new NotImplementedException(string.Format("AccountStorageLocation {0} not implemented.", PluginConfiguration.AccountStorageLocation));
            }

            if (this.Accounts == null)
                this.Accounts = new List<AccountConfiguration>();

            IsLoaded = true;
        }

        public void Save()
        {
            if (!IsLoaded) return;

            // First: if saving the accounts fails, the changelog must not open on every start (#592)
            SaveLastUsedPluginVersion();
            SavePluginConfiguration();

            if (_isAccountsLoadFailed) return;

            try
            {
                SaveAccounts();
            }
            catch (Exception ex) // e.g. the folder of a portable KeePass isn't writable
            {
                MessageService.ShowWarning(
                    "KeeAnywhere Plugin:",
                    "Unable to save the KeeAnywhere accounts: " + ex.Message,
                    "Changes to the accounts are lost. Make sure the folder is writable: " + ConfigurationInfo.SettingsDirectory);
            }
        }

        private void SaveAccounts()
        {
            switch (PluginConfiguration.AccountStorageLocation)
            {
                case AccountStorageLocation.KeePassConfig:
                    SaveAccountsToKeePassConfig();
                    DeleteAccountsFromLocalSecureStore();
                    break;

                case AccountStorageLocation.WindowsCredentialManager:
                    SaveAccountsToWindowsCredentialManager();
                    break;

                case AccountStorageLocation.LocalUserSecureStore:
                    SaveAccountsToLocalSecureStore();
                    // After switching from "KeePass Configuration": remove the unencrypted accounts from KeePass.config.xml
                    _pluginHost.CustomConfig.SetString(ConfigurationKey_Accounts, null);
                    break;

                default:
                    throw new NotImplementedException(string.Format("AccountStorageLocation {0} not implemented.", PluginConfiguration.AccountStorageLocation));
            }
        }


        private Version LoadLastUsedPluginVersion()
        {
            var lastUsedPluginVersionString = _pluginHost.CustomConfig.GetString(ConfigurationKey_LastUsedPluginVersion);
            if (string.IsNullOrEmpty(lastUsedPluginVersionString)) return new Version(0, 0, 0, 0);

            try
            {
                return new Version(lastUsedPluginVersionString);
            }
            catch (Exception)
            {
                return new Version(0, 0, 0, 0);
            }
        }

        private void SaveLastUsedPluginVersion()
        {
            this.LastUsedPluginVersion = this.CurrentPluginVersion;
            _pluginHost.CustomConfig.SetString(ConfigurationKey_LastUsedPluginVersion, this.LastUsedPluginVersion.ToString());
        }

        private void LoadPluginConfiguration()
        {
            var configString = _pluginHost.CustomConfig.GetString(ConfigurationKey_Plugin);

            if (!string.IsNullOrEmpty(configString))
            {
                try
                {
                    if (this.LastUsedPluginVersion < new Version(1, 3))
                        configString = configString.MigratePluginConfigurationTo130();

                    this.PluginConfiguration = JsonConvert.DeserializeObject<PluginConfiguration>(configString);
                }
                catch (Exception) // e.g. invalid or truncated JSON
                {
                    // The account storage location is unknown then - don't overwrite any account configuration
                    _isAccountsLoadFailed = true;

                    MessageService.ShowWarning(
                        "KeeAnywhere Plugin:",
                        "Unable to parse the plugin configuration for the KeeAnywhere plugin.",
                        AccountsNotSavedHint);
                }
            }

            if (PluginConfiguration == null)
            {
                this.PluginConfiguration = new PluginConfiguration();
            }

            if (string.IsNullOrEmpty(this.PluginConfiguration.BackupToLocalFolder))
            {
                this.PluginConfiguration.BackupToLocalFolder = Path.Combine(ConfigurationInfo.SettingsDirectory,
                    "KeeAnywhereBackups");
            }

            if (this.PluginConfiguration.BackupCopies < 1)
                this.PluginConfiguration.BackupCopies = 10;
        }

        private void SavePluginConfiguration()
        {
            var configString = JsonConvert.SerializeObject(this.PluginConfiguration);
            _pluginHost.CustomConfig.SetString(ConfigurationKey_Plugin, configString);
        }

        public AccountConfiguration FindAccount(StorageType type, string name)
        {
            var account = this.Accounts.FirstOrDefault(_ => _.Type == type && _.Name == name);

            //if (account == null)
            //    throw new InvalidOperationException(string.Format("Account '{0}' for type '{1}' not found.", name, type));

            return account;
        }

    }
}