---
title: Installation
description: Download and install KeeAnywhere
redirect_from: /use/installation.html
---
# Prerequisites
Please install the following prerequisites first:
* KeePass 2.62 or newer
* Windows with .NET Framework 4.8 or newer, or Linux with Mono (see [Linux](#linux))

# Installation
Please choose between manual installation and an automatic installation.

## Manual Installation
{% assign plgx = site.github.latest_release.assets | where_exp: "asset", "asset.name contains '.plgx'" | first %}
{% assign zip = site.github.latest_release.assets | where_exp: "asset", "asset.name contains '.zip'" | first %}
KeePass plugins are installed in the `Plugins` folder next to `KeePass.exe` (e.g. `C:\Program Files\KeePass Password Safe 2\Plugins` or `C:\Program Files (x86)\KeePass Password Safe 2\Plugins`):
1. Close KeePass.
2. [Download the ZIP file]({{ zip.browser_download_url }}) (DLL version).
3. Unpack it into the subfolder `Plugins\KeeAnywhere` (create it, if it doesn't exist) - never directly into the `Plugins` folder or the KeePass program folder.

_Remarks:_ The ZIP file is the recommended distribution, as [recommended by KeePass](https://keepass.info/help/v2_dev/plg_index.html#plgx) for security reasons. The [PLGX file]({{ plgx.browser_download_url }}) is an alternative for custom KeePass builds (e.g. KeePass packages of Linux distributions): copy it into the `Plugins` folder - KeePass compiles it at the next start. Use only one of both, never both at the same time.

All files of the latest version can be found on the [release page]({{ site.github.latest_release.html_url }}) - the SHA256 checksum is shown next to each file.

### Verify a download {#verify}
Starting with version 2.4.0, the release files (PLGX, ZIP and Chocolatey package) have a [build provenance attestation](https://docs.github.com/en/actions/security-for-github-actions/using-artifact-attestations): it proves that a file was built unmodified from this repository by its release workflow. To check a downloaded file, use the [GitHub CLI](https://cli.github.com/):

```
gh attestation verify KeeAnywhere-2.4.0.zip --repo Kyrodan/KeeAnywhere
```

In addition, releases are [immutable](https://docs.github.com/en/code-security/concepts/supply-chain-security/immutable-releases) starting with version 2.4.0: once published, their files and tag can't be changed anymore. GitHub creates a release attestation for this, so you can check that a downloaded file is exactly the one published with the release:

```
gh release verify-asset v2.4.0 KeeAnywhere-2.4.0.zip --repo Kyrodan/KeeAnywhere
```

_Remarks:_ The first check proves how the file was built (by the release workflow from the source code of this repository), the second that it wasn't replaced after it was published. Neither proves that the code is free of bugs.

## Linux {#linux}
Starting with version 2.4.0, KeeAnywhere runs on Linux with [Mono](https://www.mono-project.com/). Linux support is tested by the community - and by me with Mono in WSL (Ubuntu 24.04), as I can't test on other Linux systems myself. Please report problems in [#18](https://github.com/Kyrodan/KeeAnywhere/issues/18) or in a new issue (with your distribution, KeePass version and the variant you use).

Requirements:
* Mono, e.g. the package `mono-complete`
* KeePass 2.62 or newer - some distributions ship an older KeePass (e.g. Ubuntu 24.04: 2.47). Then use the official portable KeePass (see below).
* For adding accounts: a web browser that can be opened via `xdg-open` (package `xdg-utils`). If it can't be opened, KeeAnywhere copies the authorization URL to the clipboard - paste it into your browser.

Depending on your KeePass, use one of these variants (never both at the same time):
* **KeePass package of your distribution** (e.g. `keepass2`): copy the [PLGX file]({{ plgx.browser_download_url }}) into KeePass' `Plugins` folder (e.g. `/usr/lib/keepass2/Plugins`, root permissions needed). KeePass compiles it at the next start, which takes a moment.
* **Official portable KeePass** (ZIP file from [keepass.info](https://keepass.info/download.html), started with `mono KeePass.exe`): unpack the [ZIP file]({{ zip.browser_download_url }}) (DLL version) into the subfolder `Plugins/KeeAnywhere` - as described above.

KeePass' plugin cache on Linux is the folder `~/.local/share/KeePass/PluginCache`.

## Automatic Installation using Chocolatey/Scoop
[Chocolatey](https://chocolatey.org/) is a package manager for Windows. To install KeeAnywhere (and KeePass, if not present) just type `choco install keepass-plugin-keeanywhere` in a command shell.

_Remarks:_ If KeePass is installed in *Program Files*, the Chocolatey package needs administrator rights (run the command shell as administrator). Graphical package managers like [UniGetUI](https://github.com/Devolutions/UniGetUI) run Chocolatey without administrator rights by default - choose to install (or update) the package as administrator there. Starting with version 2.4.0 the installation fails with an error message if the plugin can't be copied; older versions reported success although nothing was installed.

[Scoop](https://scoop.sh/) is an [alternative to Chocolatey](https://github.com/ScoopInstaller/Scoop/wiki/Chocolatey-Comparison) on Windows. KeeAnywhere is available in Scoop's *extras* bucket, so add this bucket first. Type in PowerShell:

```
scoop bucket add extras
scoop install keepass-plugin-keeanywhere
```

_Remarks:_ The Scoop package is maintained by the Scoop community and may be updated later than the other distributions.


# Updating from an older version {#updating}
* **ZIP file:** close KeePass, delete the content of the folder `Plugins\KeeAnywhere` and unpack the new ZIP file into it.
* **PLGX file:** replace the old PLGX file in the `Plugins` folder with the new one.
* **Switching from the PLGX file to the ZIP file:** delete the old PLGX file (e.g. `KeeAnywhere.plgx` or `keepass-plugin-keeanywhere.plgx`) from the `Plugins` folder - otherwise KeeAnywhere is loaded twice.
* **Chocolatey/Scoop:** close KeePass and update the package as usual. Starting with version 2.4.0 the Chocolatey package installs the ZIP file (DLL version) into `Plugins\KeeAnywhere` and removes the PLGX file of older versions automatically.

If you used the **ZIP file** of an older version before somewhere else than in `Plugins\KeeAnywhere` (e.g. as workaround for KeeAnywhere 2.1.0 with KeePass 2.62), remove **all** of its files before installing the new version - otherwise old libraries may be loaded and KeeAnywhere cannot be loaded anymore (see [Troubleshooting](/use/troubleshooting#plugin-cannot-be-loaded-after-an-update)):
1. Close KeePass.
2. Remove all files of the old version (`KeeAnywhere.dll` and about 60 other DLL files like `Microsoft.Graph.dll`, `Box.V2.dll`, `Dropbox.Api.dll`, `Google.Apis*.dll`, ...). Check the `Plugins` folder **including all subfolders** and the KeePass program folder itself (the folder containing `KeePass.exe`) - only KeePass' own files should be there.
3. Delete the KeePass plugin cache: the folder `%LOCALAPPDATA%\KeePass\PluginCache` (Linux: `~/.local/share/KeePass/PluginCache`).
4. Install the new version as described above.

# Verify correct installation
After installation please start KeePass (with the PLGX file, KeePass compiles KeeAnywhere now). If KeeAnywhere cannot be loaded, an error occurs. In this case please follow [Troubleshooting](/use/troubleshooting). 

Verify that all conditions are met:
* Under `Tools - Plugins...` an entry for KeeAnywhere exists
* The menu entry `Tools - KeeAnywhere Settings...` exists
* The menu entry `File - Open - Open from Cloud Drive...` exists