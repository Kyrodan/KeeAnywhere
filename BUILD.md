# Build
Just run *build.cmd*.
In folder *build* you now see two subfolders:

* bin: compiled output files
* dist: packages for distribution

Note: NuGet packages are restored via MSBuild (`msbuild -t:restore -p:RestorePackagesConfig=true`) - no separate *nuget.exe* needed.

# CI (GitHub Actions)
*.github\workflows\build.yml* builds PLGX, ZIP and Chocolatey package (uploaded as workflow artifact):

* Every push and pull request on master (except changes in *docs*): build check with **dummy API keys** - artifact name ends with *-dummy-keys*, not for production use.
* Tags *v\** (e.g. *v2.2.0*): release build with the **real API keys**. The tag must match AssemblyInformationalVersion in *AssemblyInfo.cs* (tag *v2.2.0* for version *2.2.0*), otherwise the build fails.
* The version is read from AssemblyInformationalVersion - no version to maintain in the workflow.

For tags the job *release* then creates a **draft** GitHub release (only visible to maintainers) with all build artifacts and the CHANGELOG.md section of this version as release notes. The job fails if the CHANGELOG.md section is missing or has no release date (e.g. still "unreleased"), or if a release for this tag already exists.

Versions with suffix (e.g. *2.2.0-beta*) are marked as pre-release. For them the CHANGELOG.md section of the base version is used if there is no own section (e.g. *## 2.2.0 (unreleased)* for *2.2.0-beta*, no release date required), with a "not for production use" note on top. Pre-releases are not pushed to Chocolatey, and version_manifest.txt stays unchanged, so KeePass doesn't offer them as update.

Publishing the release (manually, after review) triggers *.github\workflows\chocolatey.yml*: it pushes the .nupkg attached to the release to chocolatey.org. Pre-releases are skipped. It can also be started manually for a given tag.

*.github\workflows\codeql.yml* runs GitHub code scanning (CodeQL) for C# and the workflows themselves on every push/PR on master and weekly. It uses `build-mode: none`, because the .NET Framework 4.8 project cannot be built on Linux runners. GitHub's CodeQL "default setup" must stay **disabled** (Settings - Code security), otherwise it conflicts with this workflow.

Repository secrets (Settings - Secrets and variables - Actions):

* **KEEANYWHERE_API_KEYS**: complete content of your local *KeeAnywhere\ApiKeys.cs*. Update it whenever *ApiKeys.cs* changes. A release build fails if it is missing or still contains dummy keys.
* **CHOCOLATEY_API_KEY**: API key of the chocolatey.org account maintaining *keepass-plugin-keeanywhere*.

# API keys
The OAuth client ids/secrets of the storage providers live in *KeeAnywhere\ApiKeys.cs*, which is **not** under version control (.gitignore).
On the first build it is created automatically from *KeeAnywhere\ApiKeys.Template.cs* with dummy values - enough to compile, but connecting to Box, Dropbox, Google Drive, HiDrive and OneDrive won't work.

* For release builds (and testing these providers) put the real keys into *KeeAnywhere\ApiKeys.cs*.
* Never put real keys into *ApiKeys.Template.cs* or the *...Helper.cs* files.
* When adding a key, add it to both *ApiKeys.Template.cs* (dummy value) and your local *ApiKeys.cs*.

# Binding redirects
KeePass does not evaluate binding redirects of plugins. At runtime, version mismatches between the bundled dependencies are resolved by the AssemblyResolve handler in *KeeAnywhereExt.cs* (the DLL shipped with the plugin wins).
*KeeAnywhere\app.config* is excluded from the PLGX and only keeps the build free of MSB3247/MSB3277 warnings. After updating NuGet packages, check the build for these warnings and add the redirects MSBuild suggests (only for strong-named assemblies, always pointing to the shipped version).

# Analyzers
Some NuGet packages (e.g. AWSSDK.S3) add Roslyn analyzers (`<Analyzer Include="..\packages\...">`) to *KeeAnywhere.csproj* on install or update. They are build-time checks only and not needed. Remove them: the PLGX contains the csproj, and KeePass on Mono fails to load the plugin because of the referenced, missing analyzer files (#18). The target *EnsureNoAnalyzers* in *KeeAnywhere.csproj* fails the build (Visual Studio, *build.cmd* and CI) as long as analyzer items are present.

# Unit tests
*KeeAnywhere.Tests* (MSTest, .NET Framework 4.8) tests risky logic without KeePass, e.g. URLs of the file dialog and the names/folders of local backups. It is part of the solution, but not of the PLGX or ZIP file. *build.cmd* and the CI run the tests after the build and stop if a test fails.

Run them after a build: `dotnet test KeeAnywhere.Tests\KeeAnywhere.Tests.csproj -c Release --no-build` (or in Visual Studio: Test Explorer).

# Test
Run *test-plgx.ps1 [-Cleanup] [-Reset] [-KeePassDir <path to portable KeePass>]*.
It builds the PLGX, deploys it to KeePass, starts KeePass with *--debug* and reports whether KeePass could compile the plugin.
All KeePass instances must be closed before.

By default a test copy of the KeePass in *lib* (the version KeeAnywhere is built against) is used in *temp\test-plgx* (ignored by git, *lib* is never written):

* KeePass.exe, KeePass.XmlSerializers.dll and KeePass.exe.config are copied from *lib* if missing or changed.
* Everything else is kept between runs for repeatable tests: *KeePass.config.xml* (portable mode - your productive KeePass configuration is not touched), KeeAnywhere accounts and offline cache stored in the KeePass folder, and test databases (put them into *temp\test-plgx\Databases*).
* *-Reset* deletes *temp\test-plgx* first for a completely fresh test environment.
* *-Cleanup* wipes the KeePass PluginCache, so KeePass compiles the PLGX again.

Note: the KeePass PluginCache (*%LOCALAPPDATA%\KeePass\PluginCache*) is per Windows user, so test and productive use share it.

## Test on Linux (Mono in WSL)
Run *test-plgx-wsl.ps1 [-Dll] [-Cleanup] [-Reset] [-Distro <name>]* on Windows.
It builds KeeAnywhere, starts the KeePass from *lib* with Mono in WSL (windows shown via WSLg) and - after you close KeePass - reports whether KeePass could compile the PLGX.

* Requires Mono in the WSL distribution: `sudo apt install mono-complete`. KeePass must not be running in WSL.
* The test copy lives in *~/keeanywhere-test* in WSL (portable mode; accounts and test databases in *~/keeanywhere-test/Databases* are kept between runs).
* Default: the PLGX - compiled by KeePass with Mono's compiler, like with the KeePass packages of Linux distributions. *-Dll* deploys the DLL version (content of the ZIP file) to *Plugins/KeeAnywhere* instead.
* *-Cleanup* wipes the KeePass PluginCache in WSL (*~/.local/share/KeePass/PluginCache*), *-Reset* deletes *~/keeanywhere-test* first.
* If the web browser can't be opened in WSL (no *xdg-utils*), KeeAnywhere copies the authorization URL to the clipboard - paste it into a browser on Windows.

# Website
The website [keeanywhere.de](https://keeanywhere.de) is the Jekyll site in *docs/*. *.github\workflows\jekyll-gh-pages.yml* publishes it on every push to master that changes *docs/*, and *website-after-release.yml* rebuilds it when a release is published (the Install button and the install page show the latest release). Documentation for an unreleased version can be merged before its release if it says "starting with version x.y.z" or is shown only until the release (see *docs/install.md*: `before_240`).

* No third-party resources: no external scripts, fonts, images or tracking. *docs/assets/js/site.js* (theme toggle, tabs, copy buttons) is optional - every page works without JavaScript.
* Tabs (e.g. installation methods): `<div data-tabs>` with panels `<section class="tab-panel" id="..." data-tab-title="..." markdown="1">`. The id is the anchor (e.g. */install#linux*); without JavaScript the panels are shown one below the other.
* Numbered steps: an ordered list followed by `{: .steps}`. Notes: `<div class="callout" markdown="1">` (`callout-warning` for warnings). Cards: `<div class="cards" markdown="1">` with `<div class="card" markdown="1">`.
* Changelog: one page per version (e.g. */changelog/2.4.0/*) with "Other versions" and previous/next, created from *CHANGELOG.md* by *.github\scripts\changelog-for-website.py* when the website is built (issue numbers and user names linked). */changelog/* redirects to the newest released version. An unreleased version (*## x.y.z (unreleased)*) gets a page "Not released yet". The home page shows "New in x.y.z" (unreleased: "Coming in x.y.z") with the introduction of the newest version that has one (*docs/_includes/latest-release.md*, a placeholder in the repository); KeeAnywhere opens the page of the installed version after an update.
* Mastodon: set `mastodon.url` and `mastodon.creator` in *docs/_config.yml* (see the comment there).
* Link preview image and icons: created from *branding/* (see *branding/README.md*).

## Staging (staging.keeanywhere.de)
*.github\workflows\docs-staging.yml* builds the website of a branch with staging settings (note on every page, `noindex`, *robots.txt* disallows everything) and publishes it to [staging.keeanywhere.de](https://staging.keeanywhere.de). It runs on every push to a branch *docs-...* that changes *docs/*, or manually (Actions - Website staging - Run workflow - choose the branch). Without the secret it only builds the website, which checks that Jekyll can build it.

One-time setup:
1. Create the public repository *Kyrodan/keeanywhere-staging* (with a README, so it isn't empty).
2. DNS of keeanywhere.de: `staging` as CNAME to `kyrodan.github.io`.
3. Create an SSH key pair without passphrase (e.g. `ssh-keygen -t ed25519 -N "" -f staging_key`). Add the public key in *keeanywhere-staging* as deploy key with write access (Settings - Deploy keys), save the private key in this repository as secret **STAGING_DEPLOY_KEY** and delete the local files.
4. Run the workflow once, then in *keeanywhere-staging*: Settings - Pages - Deploy from a branch: *gh-pages* / root, custom domain *staging.keeanywhere.de*, Enforce HTTPS (as soon as the certificate is there).

# Prepare new release
Each released version is tagged with a version tag: this tag follows [Semantic Versioning](http://semver.org/).
When preparing for a new release the last steps is to change the version informations (e.g. 0.1.0-alpha):

* KeeAnywhere\Properties\AssemblyInfo.cs
  * AssemblyVersion and AssemblyFileVersion: numeric only (e.g. 0.1.0.0) - no suffix allowed
  * AssemblyInformationalVersion: full version including suffix (e.g. 0.1.0-alpha)
* build.cmd
* CHANGELOG.md
* chocolatey\keepass-plugin-keeanywhere.nuspec
  * version
  * releaseNotes (copy of the CHANGELOG.md section of this version - only for releases). For patch releases (hotfixes, e.g. *2.2.1*) include the sections of **all versions of this minor version** down to *x.y.0* (e.g. *2.2.1* and *2.2.0*), so Chocolatey users see all changes since the last minor release.
* version_manifest.txt (change only for production releases)

If the required KeePass version changes, update it consistently in:

* lib\KeePass.exe, lib\KeePass.XmlSerializers.dll and lib\KeePass.exe.config (all from the KeePass portable ZIP)
* KeeAnywhere\KeeAnywhere.csproj
  * Reference KeePass (Version)
  * PlgxConfiguration: KeePassVersion
* chocolatey\keepass-plugin-keeanywhere.nuspec: dependency keepass
* CHANGELOG.md

Release steps:

1. Change the version information above, set the release date in CHANGELOG.md (e.g. *## 2.2.0 (2026-12-01)*), commit and push - but **not** version_manifest.txt yet (KeePass reads it directly from master for its update check).
2. Create and push the tag: `git tag v2.2.0` and `git push origin v2.2.0`.
3. Wait for the workflow: it builds with the real API keys and creates a draft GitHub release.
4. Review (and test) the draft release, then publish it - this pushes the package to Chocolatey.
5. Commit and push version_manifest.txt (production releases only), so KeePass offers the update.
6. Submit the release ZIP file to Microsoft as false positive (production releases only): [Microsoft Security Intelligence](https://www.microsoft.com/wdsi/filesubmission), as software developer, *Incorrectly detected as malware/malicious*, detection name *Smart App Control block (0x800711C7)*. Windows 11 Smart App Control blocks the DLLs, as they aren't signed and a new release has no reputation yet (see #601) - needed until the release files are signed (#602).

After that, change version to **next** unstable version (e. g. 0.2.0-unstable) - just to make clear this is a development snapshot and generally not released to public.

# Prepare pre-release (alpha/beta)
A pre-release lets users test a version before the production release. It is published as GitHub pre-release only: not pushed to Chocolatey and not offered as update by KeePass (version_manifest.txt stays unchanged).

Prerequisite: repository secret **KEEANYWHERE_API_KEYS** (see CI).

1. Set the version with suffix, e.g. *2.2.0-beta* (second one: *2.2.0-beta.2*):
   * KeeAnywhere\Properties\AssemblyInfo.cs: AssemblyInformationalVersion *2.2.0-beta* (AssemblyVersion/AssemblyFileVersion stay numeric, e.g. *2.2.0.0*)
   * build.cmd: *set version=2.2.0-beta*
   * chocolatey\keepass-plugin-keeanywhere.nuspec: *version*
   * CHANGELOG.md: nothing to do - the section of the base version is used (*## 2.2.0 (unreleased)*)
2. Commit and push.
3. Create and push the tag (must match the version exactly): `git tag v2.2.0-beta` and `git push origin v2.2.0-beta`.
4. Wait for the workflow (Actions): it builds with the real API keys and creates a **draft** GitHub release marked as pre-release, with the release notes of *2.2.0* and a "not for production use" note.
5. Review (and test) the draft under *Releases*, then publish it.
6. Optional: set the version back to *2.2.0-unstable* until the next (pre-)release.

Notes:

* Each pre-release needs its own version and tag (*2.2.0-beta*, *2.2.0-beta.2*, ...). Never move a tag after the release has been published.
* To rebuild the same commit (e.g. after fixing the secret), use *Re-run jobs* of the workflow run - no new tag needed. Delete an existing draft release first.
* To replace an unpublished draft by a newer commit: delete the draft release, then move the tag: `git tag -f v2.2.0-beta` and `git push --force origin v2.2.0-beta`.

# Version examples
Versions are always counted upwards. Each version is unique. 
Additional informations like *alpha*, *beta* only describe the characteristics of the version. 
Until version 1.0.0 the minor version will be increased.
  
* 0.1.0-alpha: Alpha release for previewing or testing new features. Not for production use.
* 0.2.0-unstable: Current development snapshot. These versions will never be released to public.
* 0.2.0-beta: Beta releases are feature complete. Only bugfixing should take place before a new main release
* 1.0.0: production version

 