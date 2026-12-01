---
title: KeeAnywhere
description: Open and save your KeePass databases directly in the cloud
hero_title: Your KeePass database, in your cloud.
hero_text: A KeePass plugin that opens and saves databases directly in Dropbox, Google Drive, OneDrive and more - by URL, without a sync client.
---

<p class="lead">KeeAnywhere is a <a href="https://keepass.info">KeePass Password Safe</a> plugin that provides access to cloud storage providers. The main goal is to offer a simple UI while integrating deeply into KeePass - for novices, experienced and power users.</p>

{% include latest-release.md %}

## What it does {#features}

<ul class="feature-list">
<li><span class="feature-icon">{% include icon.html name="cloud" %}</span><div><h3>Many clouds, many accounts</h3><p>Dropbox, Google Drive, OneDrive, Box, HiDrive, S3 and more - with as many accounts per provider as you like. No sync client needed.</p></div></li>
<li><span class="feature-icon">{% include icon.html name="link" %}</span><div><h3>Deep KeePass integration</h3><p>Open and save by URL, recent files, synchronization, triggers and scripting just work - no technical entries in your database.</p></div></li>
<li><span class="feature-icon">{% include icon.html name="archive" %}</span><div><h3>Offline cache and backups</h3><p>Keep working when the cloud is out of reach, and keep automatic backups locally or in the cloud. See <a href="use/advanced_topics#offline-caching">Advanced Topics</a>.</p></div></li>
<li><span class="feature-icon">{% include icon.html name="monitor" %}</span><div><h3>Windows and Linux</h3><p>Runs on Windows and on Linux with Mono. See <a href="install#linux">Installation</a>.</p></div></li>
<li><span class="feature-icon">{% include icon.html name="shield" %}</span><div><h3>Verifiable releases</h3><p>Built by GitHub Actions directly from the source code, with build provenance attestations and immutable releases. See <a href="install#verify">Verify a download</a>.</p></div></li>
<li><span class="feature-icon">{% include icon.html name="code" %}</span><div><h3>Free and open source</h3><p>MIT licensed, no tracking, no account at the author needed. Your data stays between you and your cloud. See <a href="privacy">Privacy</a>.</p></div></li>
</ul>

## Supported cloud storage {#providers}

<div class="provider-columns" markdown="1">

<div markdown="1">
### Maintained
Maintained and tested by me:
* Amazon AWS S3
* Box
* Dropbox
* Google Drive
* HiDrive
* OneDrive
</div>

<div markdown="1">
### Community-driven
Contributed and tested by the community - see [Contribute](contribute#community-driven-providers):
* Amazon S3 compatible services (e.g. MinIO and other self-hosted S3 servers)
* Azure (Blob and File storage)
* Google Cloud Storage
</div>

</div>

## About {#about}

<div class="about" markdown="1">
<img class="about-photo" src="assets/images/daniel-boelts.jpg" width="120" height="120" alt="Daniel Bölts">
<div markdown="1">
**Made by Daniel Bölts (Kyrodan).** I started KeeAnywhere in 2015 because I wanted my KeePass database in the cloud without a sync client. I develop it in my spare time: it's actively maintained, but there are no guaranteed response times or release dates. If I can't maintain KeeAnywhere anymore, I'll say so here.

More about me and my projects: <a class="external" target="_blank" rel="me noopener noreferrer" href="https://daniel-boelts.de">daniel-boelts.de</a> and [GitHub](https://github.com/Kyrodan).
</div>
</div>

## License {#license}
The source code is licensed under the [MIT license](https://github.com/Kyrodan/KeeAnywhere/blob/master/LICENSE), the logo under [CC BY 4.0](https://github.com/Kyrodan/KeeAnywhere/blob/master/branding/README.md#license).
