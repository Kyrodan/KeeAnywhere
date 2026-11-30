using System;
using System.IO;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using KeeAnywhere.Backup;
using KeeAnywhere.Configuration;
using KeeAnywhere.StorageProviders;
using KeeAnywhere.StorageProviders.AmazonS3;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace KeeAnywhere.Tests
{
    [TestClass]
    public class BackupProviderTests
    {
        private string _backupRoot;
        private BackupProvider _provider;

        [TestInitialize]
        public void Initialize()
        {
            _backupRoot = Path.Combine(Path.GetTempPath(), "KeeAnywhere.Tests." + Guid.NewGuid().ToString("N"));

            // ConfigurationService needs KeePass' plugin host - only its plugin configuration is used here
            var configService = (ConfigurationService)FormatterServices.GetUninitializedObject(typeof(ConfigurationService));
            typeof(ConfigurationService).GetProperty("PluginConfiguration").SetValue(configService,
                new PluginConfiguration { BackupToLocalFolder = _backupRoot });

            var uri = new StorageUri(StorageUri.BuildUriString(StorageType.Dropbox, "Account", "Database.kdbx"));
            _provider = new BackupProvider(new AmazonS3StorageProvider(new AccountConfiguration()), uri, configService);
        }

        [TestCleanup]
        public void Cleanup()
        {
            if (Directory.Exists(_backupRoot))
                Directory.Delete(_backupRoot, true);
        }

        [TestMethod]
        public void GetBackupFolder_RootFolder_IsAccountFolder()
        {
            Assert.AreEqual(Path.Combine(_backupRoot, "dropbox - Account"), _provider.GetBackupFolder("Database.kdbx"));
        }

        [TestMethod]
        public void GetBackupFolder_SameNameInDifferentFolders_DifferentFolders()
        {
            // #532, finding 9: databases with the same name in different cloud folders must not share their backups
            var work = _provider.GetBackupFolder("Work/Passwords.kdbx");
            var home = _provider.GetBackupFolder("Home/Passwords.kdbx");

            Assert.AreEqual(Path.Combine(_backupRoot, "dropbox - Account", "Work"), work);
            Assert.AreEqual(Path.Combine(_backupRoot, "dropbox - Account", "Home"), home);
            Assert.IsTrue(Directory.Exists(work));
        }

        [TestMethod]
        public void GetBackupFolder_DotFolders_StayInsideBackupFolder()
        {
            var folder = _provider.GetBackupFolder("../../Database.kdbx");

            StringAssert.StartsWith(Path.GetFullPath(folder), Path.Combine(_backupRoot, "dropbox - Account") + Path.DirectorySeparatorChar);
        }

        [TestMethod]
        public void GetBackupFolder_InvalidCharsInFolder_AreMasked()
        {
            Assert.AreEqual(Path.Combine(_backupRoot, "dropbox - Account", "a_b"), _provider.GetBackupFolder("a:b/Database.kdbx"));
        }

        [DataTestMethod]
        [DataRow("Database.kdbx", "Database_Backup_2026-11-30-10-11-12.kdbx")]
        [DataRow("Database.xml", "Database_Backup_2026-11-30-10-11-12.xml")] // #173: other files keep their extension
        [DataRow("Database", "Database_Backup_2026-11-30-10-11-12.kdbx")]
        public void GetBackupFilename_MatchesRotationPattern(string filename, string expected)
        {
            var backupFilename = _provider.GetBackupFilename(filename, new DateTime(2026, 11, 30, 10, 11, 12));
            Assert.AreEqual(expected, backupFilename);

            // TryRotateLocal finds the backups with this pattern - it must match the backup, but not the database itself
            var pattern = "^" + Regex.Escape(_provider.GetBackupFilenamePattern(filename)).Replace(@"\?", ".") + "$";
            Assert.IsTrue(Regex.IsMatch(backupFilename, pattern));
            Assert.IsFalse(Regex.IsMatch(filename, pattern));
        }
    }
}
