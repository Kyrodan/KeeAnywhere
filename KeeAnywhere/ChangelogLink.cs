using System;
using System.Text.RegularExpressions;

namespace KeeAnywhere
{
    // Which changelog "What's new" opens for a version of KeeAnywhere (AssemblyInformationalVersion):
    // - release (2.4.0): the page of this version on the website
    // - pre-release (2.4.0-beta.3): its GitHub release - the release notes were created for exactly this pre-release
    // - own build (2.4.0-unstable) or unknown version: the changelog overview, but nothing after an update
    // Note: KeePass compiles the PLGX with C# 5, so no newer language features here.
    public static class ChangelogLink
    {
        public const string Website = "https://keeanywhere.de/changelog/";
        public const string Releases = "https://github.com/Kyrodan/KeeAnywhere/releases/tag/v";

        private static readonly Regex VersionPattern = new Regex(@"^\d+\.\d+\.\d+(-[0-9A-Za-z.-]+)?$");

        // Returns null if no changelog should be shown
        public static string GetUrl(string informationalVersion, bool afterUpgrade)
        {
            var version = (informationalVersion ?? string.Empty).Trim();

            // build metadata (e.g. 2.4.0+abc123) isn't part of the version
            var plus = version.IndexOf('+');
            if (plus >= 0) version = version.Substring(0, plus);

            var unstable = !VersionPattern.IsMatch(version)
                || version.EndsWith("-unstable", StringComparison.OrdinalIgnoreCase);
            if (unstable)
                return afterUpgrade ? null : Website;

            if (version.IndexOf('-') >= 0)
                return Releases + version;

            return Website + version + "/";
        }
    }
}
