---
title: KeeAnywhere
description: Open and save your KeePass databases directly in the cloud
---

<p class="lead">KeeAnywhere is a <a href="https://keepass.info">KeePass Password Safe</a> plugin that provides access to cloud storage providers. The main goal is to offer a simple UI while integrating deeply into KeePass - for novices, experienced and power users.</p>

![KeeAnywhere in Action](assets/images/KeeAnywhere_Teaser.png){: .hero-screenshot}

# Why KeeAnywhere {#features}

<div class="cards" markdown="1">

<div class="card" markdown="1">
<span class="card-icon" aria-hidden="true">☁️</span>
### Many clouds, many accounts
Dropbox, Google Drive, OneDrive, Box, HiDrive, S3 and more - with as many accounts per provider as you like. No native cloud client needed.
</div>

<div class="card" markdown="1">
<span class="card-icon" aria-hidden="true">🔑</span>
### Deep KeePass integration
Open and save via URL, recent files list, synchronization, triggers and scripting just work - no technical entries in your database.
</div>

<div class="card" markdown="1">
<span class="card-icon" aria-hidden="true">📴</span>
### Offline cache and backups
Keep working when the cloud is out of reach, and keep automatic backups locally or in the cloud. See [Advanced Topics](use/advanced_topics).
</div>

<div class="card" markdown="1">
<span class="card-icon" aria-hidden="true">🐧</span>
### Windows and Linux
Runs on Windows and - starting with version 2.4.0 - on Linux with Mono. See [Installation](install#linux).
</div>

<div class="card" markdown="1">
<span class="card-icon" aria-hidden="true">🔏</span>
### Verifiable releases
Built by GitHub Actions directly from the source code, with build provenance attestations and immutable releases. See [Verify a download](install#verify).
</div>

<div class="card" markdown="1">
<span class="card-icon" aria-hidden="true">💙</span>
### Free and open source
MIT licensed, no tracking, no account at the author needed. Your data stays between you and your cloud. See [Privacy](privacy).
</div>

</div>

# Supported providers {#providers}

<div class="cards cards-2" markdown="1">

<div class="card" markdown="1">
### Maintained
Maintained and tested by me:
* Amazon AWS S3
* Box
* Dropbox
* Google Drive
* HiDrive
* OneDrive
</div>

<div class="card" markdown="1">
### Community-driven
Contributed and tested by the community - see [Contribute](contribute#community-driven-providers):
* Amazon S3 compatible services (e.g. MinIO and other self-hosted S3 servers)
* Azure (Blob and File storage)
* Google Cloud Storage
</div>

</div>

# Project status {#status}
*Status as of November 2026 - latest release: [{{ site.github.latest_release.tag_name }}]({{ site.github.latest_release.html_url }}) ({{ site.github.latest_release.published_at | date: "%Y-%m-%d" }})*

KeeAnywhere is actively maintained. I intend to keep the libraries up to date (especially for security fixes), adapt to API changes of the storage providers, fix bugs, implement smaller improvements, review pull requests and publish releases regularly.

KeeAnywhere is developed in my spare time, so I can't make binding commitments - there are no guaranteed response times or release dates. If I can't maintain KeeAnywhere anymore, I'll say so here.

<div class="cta" markdown="1">
**Ready to start?** [Install KeeAnywhere](install){: .button} [Read the documentation](use/start){: .button .button-secondary}
</div>

# License {#license}
The source code is licensed under the [MIT license](https://github.com/Kyrodan/KeeAnywhere/blob/master/LICENSE), the logo under [CC BY 4.0](https://github.com/Kyrodan/KeeAnywhere/blob/master/branding/README.md#license).
