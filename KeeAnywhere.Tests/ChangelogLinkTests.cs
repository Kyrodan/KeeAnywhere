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
        [DataRow("2.4.0-beta.3", "2.4.0")]
        [DataRow("2.4.0-beta", "2.4.0")]
        [DataRow("2.5.0-rc.1", "2.5.0")]
        public void PreRelease_OpensPageOfItsVersionOnWebsite(string version, string page)
        {
            Assert.AreEqual("https://keeanywhere.de/changelog/" + page + "/", ChangelogLink.GetUrl(version, true));
            Assert.AreEqual("https://keeanywhere.de/changelog/" + page + "/", ChangelogLink.GetUrl(version, false));
        }

        [TestMethod]
        public void OwnBuild_NothingAfterUpgrade_PageOfItsVersionOnRequest()
        {
            Assert.IsNull(ChangelogLink.GetUrl("2.4.0-unstable", true));
            Assert.AreEqual("https://keeanywhere.de/changelog/2.4.0/", ChangelogLink.GetUrl("2.4.0-unstable", false));
        }

        [DataTestMethod]
        [DataRow("")]
        [DataRow(null)]
        [DataRow("not a version")]
        public void Unknown_NothingAfterUpgrade_OverviewOnRequest(string version)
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
