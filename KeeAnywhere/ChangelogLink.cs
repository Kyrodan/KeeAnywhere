using System;
using System.Text.RegularExpressions;

namespace KeeAnywhere
{
    // Which changelog "What's new" opens for a version of KeeAnywhere (AssemblyInformationalVersion):
    // - release (2.4.0), pre-release (2.4.0-beta.3) or own build (2.4.0-unstable): the page of this version on
    //   the website (before the release it is marked "Not released yet")
    // - own build: nothing after an update
    // - unknown version: the changelog overview, but nothing after an update
    // Note: KeePass compiles the PLGX with C# 5, so no newer language features here.
    public static class ChangelogLink
    {
        public const string Website = "https://keeanywhere.de/changelog/";

        private static readonly Regex VersionPattern = new Regex(@"^\d+\.\d+\.\d+(-[0-9A-Za-z.-]+)?$");

        // Returns null if no changelog should be shown
        public static string GetUrl(string informationalVersion, bool afterUpgrade)
        {
            var version = (informationalVersion ?? string.Empty).Trim();

            // build metadata (e.g. 2.4.0+abc123) isn't part of the version
            var plus = version.IndexOf('+');
            if (plus >= 0) version = version.Substring(0, plus);

            if (!VersionPattern.IsMatch(version))
                return afterUpgrade ? null : Website;

            if (afterUpgrade && version.EndsWith("-unstable", StringComparison.OrdinalIgnoreCase))
                return null;

            var minus = version.IndexOf('-');
            if (minus >= 0) version = version.Substring(0, minus);

            return Website + version + "/";
        }
    }
}
