using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace KeeAnywhere.Tests
{
    // "What's new" and the changelog after an update open the matching changelog of the installed version
    [TestClass]
    public class ChangelogLinkTests
    {
        [DataTestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void Release_OpensVersionPageOnWebsite(bool afterUpgrade)
        {
            Assert.AreEqual("https://keeanywhere.de/changelog/2.4.0/", ChangelogLink.GetUrl("2.4.0", afterUpgrade));
        }

        [DataTestMethod]
        [DataRow("2.4.0-beta.3")]
        [DataRow("2.4.0-beta")]
        [DataRow("2.5.0-rc.1")]
        public void PreRelease_OpensGitHubRelease(string version)
        {
            Assert.AreEqual("https://github.com/Kyrodan/KeeAnywhere/releases/tag/v" + version, ChangelogLink.GetUrl(version, true));
            Assert.AreEqual("https://github.com/Kyrodan/KeeAnywhere/releases/tag/v" + version, ChangelogLink.GetUrl(version, false));
        }

        [DataTestMethod]
        [DataRow("2.4.0-unstable")]
        [DataRow("")]
        [DataRow(null)]
        [DataRow("not a version")]
        public void OwnBuildOrUnknown_NothingAfterUpgrade_OverviewOnRequest(string version)
        {
            Assert.IsNull(ChangelogLink.GetUrl(version, true));
            Assert.AreEqual("https://keeanywhere.de/changelog/", ChangelogLink.GetUrl(version, false));
        }

        [TestMethod]
        public void BuildMetadata_IsIgnored()
        {
            Assert.AreEqual("https://keeanywhere.de/changelog/2.4.0/", ChangelogLink.GetUrl("2.4.0+abc123", true));
        }
    }
}
