using KeeAnywhere.StorageProviders;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace KeeAnywhere.Tests
{
    // URLs built by the file dialog must lead back to the same account and path (#532, finding 14)
    [TestClass]
    public class StorageUriTests
    {
        [DataTestMethod]
        [DataRow("Database.kdbx")]
        [DataRow("Folder/Sub Folder/Database.kdbx")]
        [DataRow("Pass%20words.kdbx")]
        [DataRow("100%41.kdbx")]
        [DataRow("100%.kdbx")]
        public void BuildUriString_PathRoundTrips(string path)
        {
            var uri = new StorageUri(StorageUri.BuildUriString(StorageType.Dropbox, "My Account", path));

            Assert.AreEqual(path, uri.GetPath());
            Assert.AreEqual("My Account", uri.GetAccountName());
        }

        [TestMethod]
        public void BuildUriString_AccountNameWithPercent_RoundTrips()
        {
            var uri = new StorageUri(StorageUri.BuildUriString(StorageType.Dropbox, "Account%41", "Database.kdbx"));

            Assert.AreEqual("Account%41", uri.GetAccountName());
        }

        [TestMethod]
        public void BuildUriString_WithoutPercent_IsUnchanged()
        {
            // URLs of recent files, triggers and offline cache keys must not change
            Assert.AreEqual("dropbox:///Account/Folder/Database.kdbx",
                StorageUri.BuildUriString(StorageType.Dropbox, "Account", "Folder/Database.kdbx"));
        }
    }
}
