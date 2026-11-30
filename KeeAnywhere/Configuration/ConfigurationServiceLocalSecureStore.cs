using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using KeeAnywhere.Json;
using KeePass.App.Configuration;
using KeePassLib.Utility;
using Newtonsoft.Json;

namespace KeeAnywhere.Configuration
{
    partial class ConfigurationService
    {
        private const string ConfigurationFile_Accounts = "KeeAnywhere.Accounts.json";

        private void LoadAccountsFromLocalSecureStore()
        {
            this.MigrateDataToRoamingAppData();

            var path = ConfigurationInfo.SettingsDirectory;
            var filename = Path.Combine(path, ConfigurationFile_Accounts);

            if (!File.Exists(filename))
                return;

            try
            {
                var configString = File.ReadAllText(filename);

                if (string.IsNullOrEmpty(configString)) return;

                var isEncryptionError = false;

                var settings = new JsonSerializerSettings
                {
                    Formatting = Formatting.Indented,
                    NullValueHandling = NullValueHandling.Ignore,
                    ContractResolver = new ProtectedDataStringPropertyResolver(),
                    Error = (s, args) =>
                    {
                        if (args.ErrorContext.Error is JsonDecryptException)
                        {
                            isEncryptionError = true;
                            args.ErrorContext.Handled = true;
                        }
                    }
                };

                this.Accounts = JsonConvert.DeserializeObject<IList<AccountConfiguration>>(configString, settings);

                if (isEncryptionError)
                {
                    _isAccountsLoadFailed = true;

                    var openTroubleshooting = MessageService.AskYesNo(
                        "Unable to parse the plugin's account configuration for the KeeAnywhere plugin from local secure store:\n" +
                        "Decryption of screts failed.\n\n" + GetAccountsNotSavedHint(filename) + "\n\nWould you like to check Troubleshooting Documentation for that?",
                        "KeeAnywhere Plugin:"
                    );
                    if (openTroubleshooting)
                    {
                        try
                        {
                            Process.Start("https://keeanywhere.de/use/troubleshooting#could-not-read-account-configuration");
                        }
                        catch (Exception)
                        {
                            // e.g. no application is registered for https links (#507)
                        }
                    }
                }
            }
            catch (Exception) // e.g. invalid or truncated JSON, unknown account type, file not readable
            {
                _isAccountsLoadFailed = true;

                MessageService.ShowWarning(
                    "KeeAnywhere Plugin:",
                    "Unable to parse the plugin's account configuration for the KeeAnywhere plugin from local secure store.",
                    GetAccountsNotSavedHint(filename));
            }
        }

        private static string GetAccountsNotSavedHint(string filename)
        {
            return AccountsNotSavedHint + "\n\nTo add the accounts again, rename or delete the file \"" + filename + "\" and restart KeePass.";
        }

        // After switching to "KeePass Configuration": the (encrypted) copy of the accounts isn't used anymore
        private void DeleteAccountsFromLocalSecureStore()
        {
            var filename = Path.Combine(ConfigurationInfo.SettingsDirectory, ConfigurationFile_Accounts);
            try
            {
                File.Delete(filename);
                File.Delete(filename + ".tmp");
            }
            catch (Exception)
            {
                // Only cleanup (e.g. file locked) - the accounts have been saved to KeePass' configuration
            }
        }

        private void SaveAccountsToLocalSecureStore()
        {
            var path = ConfigurationInfo.SettingsDirectory;
            var filename = Path.Combine(path, "KeeAnywhere.Accounts.json");

            var settings = new JsonSerializerSettings
            {
                Formatting = Formatting.Indented,
                NullValueHandling = NullValueHandling.Ignore,
                ContractResolver = new ProtectedDataStringPropertyResolver()
            };

            var configString = JsonConvert.SerializeObject(this.Accounts, settings);

            // Write to a temporary file first: an interrupted write (e.g. crash, disk full) must not leave a truncated account file
            var tempFilename = filename + ".tmp";
            File.WriteAllText(tempFilename, configString);

            if (!File.Exists(filename))
            {
                File.Move(tempFilename, filename);
                return;
            }

            try
            {
                File.Replace(tempFilename, filename, null);
            }
            catch (Exception)
            {
                // File.Replace is not supported everywhere (e.g. some network drives)
                File.Copy(tempFilename, filename, true);
                File.Delete(tempFilename);
            }
        }

        // v1.5.0: #113 Adjust account storage location
        public void MigrateDataToRoamingAppData()
        {
            if (ConfigurationInfo.IsPortable) { return; }

            var filenameOld = Path.Combine(AppConfigSerializer.LocalAppDataDirectory, ConfigurationFile_Accounts);
            var filenameNew = Path.Combine(ConfigurationInfo.SettingsDirectory, ConfigurationFile_Accounts);

            if (!File.Exists(filenameOld)) { return; }

            try
            {
                File.Move(filenameOld, filenameNew);
            }
            catch { }
        }

    }
}
