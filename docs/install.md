---
title: Installation
description: Get KeeAnywhere running in a few minutes
redirect_from: /use/installation.html
---
{% assign release = site.github.latest_release %}
{% assign plgx = release.assets | where_exp: "asset", "asset.name contains '.plgx'" | first %}
{% assign zip = release.assets | where_exp: "asset", "asset.name contains '.zip'" | first %}
{% comment %} Until 2.4.0 is released, Linux and the verification are announced only (hints disappear automatically) {% endcomment %}
{% assign version = release.tag_name | remove_first: "v" | split: "." %}
{% assign major = version[0] | plus: 0 %}
{% assign minor = version[1] | plus: 0 %}
{% if major < 2 or major == 2 and minor < 4 %}{% assign before_240 = true %}{% endif %}
The latest version is **{{ release.tag_name }}** ([release page]({{ release.html_url }}), the SHA256 checksum is shown next to each file).

# Choose your operating system {#choose}

<div class="tabs tabs-platform" data-tabs data-tabs-label="Platform" markdown="1">

<section class="tab-panel" id="windows" data-tab-title="Windows" data-platform="windows" markdown="1">

## Windows {#windows-heading}

**You need:** KeePass 2.62 or newer and .NET Framework 4.8 or newer. Then choose how to install KeeAnywhere:

<div class="tabs tabs-channel" data-tabs data-tabs-label="Installation on Windows" markdown="1">

<section class="tab-panel" id="chocolatey" data-tab-title="Chocolatey" data-tab-badge="Recommended" markdown="1">

### Chocolatey {#chocolatey-heading}

The package is provided by me together with every release, so it's updated first. [Chocolatey](https://chocolatey.org/) installs KeeAnywhere - and KeePass, if it isn't installed yet.

1. **Open a command shell as administrator** - needed if KeePass is installed in *Program Files*.
2. **Install** the package:

   ```
   choco install keepass-plugin-keeanywhere
   ```
3. **Start KeePass** and [check the installation](#check). Updates later: `choco upgrade keepass-plugin-keeanywhere`.
{: .steps}

<div class="callout" markdown="1">
**Using UniGetUI or another graphical package manager?** They run Chocolatey without administrator rights by default - choose to install (or update) the package as administrator. Starting with version 2.4.0 the installation fails with an error message if the plugin can't be copied; older versions reported success although nothing was installed.
</div>

</section>

<section class="tab-panel" id="zip" data-tab-title="ZIP file" markdown="1">

### ZIP file (manual)

The DLL version, [recommended by KeePass](https://keepass.info/help/v2_dev/plg_index.html#plgx) for security reasons. KeePass plugins are installed in the `Plugins` folder next to `KeePass.exe`, e.g. `C:\Program Files\KeePass Password Safe 2\Plugins`.

1. **Close KeePass.**
2. **Download** the [ZIP file]({{ zip.browser_download_url }}) ({{ release.tag_name }}).
3. **Unpack** it into the subfolder `Plugins\KeeAnywhere` - create it, if it doesn't exist. Never unpack it directly into the `Plugins` folder or the KeePass program folder.
4. **Start KeePass** and [check the installation](#check).
{: .steps}

</section>

<section class="tab-panel" id="scoop" data-tab-title="Scoop" markdown="1">

### Scoop {#scoop-heading}

[Scoop](https://scoop.sh/) is an [alternative to Chocolatey](https://github.com/ScoopInstaller/Scoop/wiki/Chocolatey-Comparison). KeeAnywhere is available in Scoop's *extras* bucket.

1. **Add the extras bucket** in PowerShell:

   ```
   scoop bucket add extras
   ```
2. **Install** the package:

   ```
   scoop install keepass-plugin-keeanywhere
   ```
3. **Start KeePass** and [check the installation](#check).
{: .steps}

<div class="callout" markdown="1">
The Scoop package is maintained by the Scoop community and may be updated later than the other distributions.
</div>

</section>

<section class="tab-panel" id="plgx" data-tab-title="PLGX file" markdown="1">

### PLGX file (manual)

For custom KeePass builds. KeePass compiles the PLGX file itself at the next start. Use either the PLGX file or the ZIP file - never both at the same time.

1. **Close KeePass.**
2. **Download** the [PLGX file]({{ plgx.browser_download_url }}) ({{ release.tag_name }}).
3. **Copy** it into the `Plugins` folder next to `KeePass.exe`.
4. **Start KeePass** - it compiles KeeAnywhere now, which takes a moment - and [check the installation](#check).
{: .steps}

</section>

</div>

</section>

<section class="tab-panel" id="linux" data-tab-title="Linux" data-platform="linux" markdown="1">

## Linux {#linux-heading}
{% if before_240 %}
<div class="coming-soon" markdown="1">
<p class="coming-soon-label"><strong>Coming in 2.4.0</strong> <span>Linux is supported starting with the next version.</span> <a href="/changelog/2.4.0/">What's coming in 2.4.0</a></p>
<div class="coming-soon-content" inert markdown="1">
{% endif %}
KeeAnywhere runs on Linux with [Mono](https://www.mono-project.com/). **You need:** Mono (e.g. the package `mono-complete`), KeePass 2.62 or newer and - for adding accounts - a web browser that can be opened via `xdg-open` (package `xdg-utils`; otherwise KeeAnywhere copies the authorization URL to the clipboard). Then choose your KeePass - use only one variant:

<div class="tabs tabs-channel" data-tabs data-tabs-label="Installation on Linux" markdown="1">

<section class="tab-panel" id="linux-portable" data-tab-title="Portable KeePass" data-tab-badge="Recommended" markdown="1">

### Official portable KeePass

The ZIP file from [keepass.info](https://keepass.info/download.html), started with `mono KeePass.exe` - always the current KeePass, independent of your distribution.

1. **Close KeePass.**
2. **Download** the [ZIP file]({{ zip.browser_download_url }}) ({{ release.tag_name }}).
3. **Unpack** it into the subfolder `Plugins/KeeAnywhere` of your KeePass folder.
4. **Start KeePass** with `mono KeePass.exe` and [check the installation](#check).
{: .steps}

</section>

<section class="tab-panel" id="linux-package" data-tab-title="KeePass of your distribution" markdown="1">

### KeePass package of your distribution

E.g. `keepass2`. Some distributions ship an older KeePass (e.g. Ubuntu 24.04: 2.47) - then use the official portable KeePass.

1. **Close KeePass.**
2. **Download** the [PLGX file]({{ plgx.browser_download_url }}) ({{ release.tag_name }}).
3. **Copy** it into KeePass' `Plugins` folder, e.g. `/usr/lib/keepass2/Plugins` (root permissions needed):

   ```
   sudo cp KeeAnywhere-*.plgx /usr/lib/keepass2/Plugins/
   ```
4. **Start KeePass** - it compiles KeeAnywhere now, which takes a moment - and [check the installation](#check).
{: .steps}

</section>

</div>

KeePass' plugin cache on Linux is the folder `~/.local/share/KeePass/PluginCache`.
{% if before_240 %}
</div>
</div>
{% endif %}

</section>

</div>

# Check the installation {#check}
After starting KeePass, check that
* `Tools - Plugins...` lists KeeAnywhere,
* the menu entry `Tools - KeeAnywhere Settings...` exists,
* the menu entry `File - Open - Open from Cloud Drive...` exists.

If KeePass reports an error or KeeAnywhere is missing, see [Troubleshooting](/use/troubleshooting). Next step: [add your first account](/use/first_use).

# Updating from an older version {#updating}
* **ZIP file:** close KeePass, delete the content of the folder `Plugins\KeeAnywhere` and unpack the new ZIP file into it.
* **PLGX file:** replace the old PLGX file in the `Plugins` folder with the new one.
* **Switching from the PLGX file to the ZIP file:** delete the old PLGX file (e.g. `KeeAnywhere.plgx` or `keepass-plugin-keeanywhere.plgx`) from the `Plugins` folder - otherwise KeeAnywhere is loaded twice.
* **Chocolatey/Scoop:** close KeePass and update the package as usual. Starting with version 2.4.0 the Chocolatey package installs the ZIP file (DLL version) into `Plugins\KeeAnywhere` and removes the PLGX file of older versions automatically.

<div class="callout callout-warning" markdown="1">
**Used the ZIP file of an older version somewhere other than in `Plugins\KeeAnywhere`?** (e.g. as a workaround for KeeAnywhere 2.1.0 with KeePass 2.62) Remove **all** of its files before installing the new version - otherwise old libraries may be loaded and KeeAnywhere cannot be loaded anymore (see [Troubleshooting](/use/troubleshooting#plugin-cannot-be-loaded-after-an-update)):
1. Close KeePass.
2. Remove all files of the old version (`KeeAnywhere.dll` and about 60 other DLL files like `Microsoft.Graph.dll`, `Box.V2.dll`, `Dropbox.Api.dll`, `Google.Apis*.dll`, ...). Check the `Plugins` folder **including all subfolders** and the KeePass program folder itself (the folder containing `KeePass.exe`) - only KeePass' own files should be there.
3. Delete the KeePass plugin cache: the folder `%LOCALAPPDATA%\KeePass\PluginCache` (Linux: `~/.local/share/KeePass/PluginCache`).
4. Install the new version as described above.
</div>

# Verify a download {#verify}
{% if before_240 %}
<div class="coming-soon" markdown="1">
<p class="coming-soon-label"><strong>Coming in 2.4.0</strong> <span>Downloads can be verified starting with the next version.</span> <a href="/changelog/2.4.0/">What's coming in 2.4.0</a></p>
<div class="coming-soon-content" inert markdown="1">
{% endif %}
Starting with version 2.4.0, the release files (PLGX, ZIP and Chocolatey package) have a [build provenance attestation](https://docs.github.com/en/actions/security-for-github-actions/using-artifact-attestations): it proves that a file was built unmodified from this repository by its release workflow. To check a downloaded file, use the [GitHub CLI](https://cli.github.com/):

```
gh attestation verify KeeAnywhere-2.4.0.zip --repo Kyrodan/KeeAnywhere
```

In addition, releases are [immutable](https://docs.github.com/en/code-security/concepts/supply-chain-security/immutable-releases) starting with version 2.4.0: once published, their files and tag can't be changed anymore. GitHub creates a release attestation for this, so you can check that a downloaded file is exactly the one published with the release:

```
gh release verify-asset v2.4.0 KeeAnywhere-2.4.0.zip --repo Kyrodan/KeeAnywhere
```

_Remarks:_ The first check proves how the file was built (by the release workflow from the source code of this repository), the second that it wasn't replaced after it was published. Neither proves that the code is free of bugs.
{% if before_240 %}
</div>
</div>
{% endif %}
