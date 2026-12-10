---
title: KeeAnywhere
description: Open and save your KeePass databases directly in the cloud
hero_title: KeeAnywhere - your KeePass database, in your cloud.
hero_text: A KeePass plugin that opens and saves databases directly in Dropbox, Google Drive, OneDrive and more - by URL, without a sync client.
---

<p class="lead">KeeAnywhere is a free plugin for the desktop password manager <a href="https://keepass.info">KeePass Password Safe</a> on Windows and Linux. It lets you keep your KeePass database in your cloud storage - for example Google Drive, Dropbox or OneDrive - and open and save it directly from KeePass on your computer, without a sync client. The main goal is a simple user interface with deep KeePass integration - for beginners and power users alike.</p>

{% include latest-release.md %}

## What it does {#features}

<ul class="feature-list">
<li><span class="feature-icon">{% include icon.html name="cloud" %}</span><div><h3>Many clouds, many accounts</h3><p>Dropbox, Google Drive, OneDrive, Box, HiDrive, S3 and more - with as many accounts per provider as you like. No sync client needed.</p></div></li>
<li><span class="feature-icon">{% include icon.html name="link" %}</span><div><h3>Deep KeePass integration</h3><p>Open and save by URL, recent files, synchronization, triggers and scripting just work - no technical entries in your database.</p></div></li>
<li><span class="feature-icon">{% include icon.html name="archive" %}</span><div><h3>Offline cache and backups</h3><p>Keep working when the cloud is out of reach, and keep automatic backups locally or in the cloud. See <a href="use/advanced_topics#offline-caching">Advanced topics</a>.</p></div></li>
<li><span class="feature-icon">{% include icon.html name="monitor" %}</span><div><h3>Windows and Linux</h3><p>Runs on Windows and on Linux with Mono. See <a href="install#linux">Installation</a>.</p></div></li>
<li><span class="feature-icon">{% include icon.html name="shield" %}</span><div><h3>Verifiable releases</h3><p>Built by GitHub Actions directly from the source code, with build provenance attestations and immutable releases. See <a href="install#verify">Verify a download</a>.</p></div></li>
<li><span class="feature-icon">{% include icon.html name="code" %}</span><div><h3>Free and open source</h3><p>MIT licensed, no tracking, no KeeAnywhere account needed. Your data stays between you and your cloud. See <a href="privacy">Privacy</a>.</p></div></li>
</ul>

## Supported cloud storage {#providers}

<p class="provider-group">Maintained and tested by me</p>

<ul class="provider-chips provider-chips-maintained">
<li><span>Amazon AWS S3</span><code>s3:///</code></li>
<li><span>Box</span><code>box:///</code></li>
<li><span>Dropbox</span><code>dropbox:///</code></li>
<li><span>Google Drive</span><code>gdrive:///</code></li>
<li><span>HiDrive</span><code>hidrive:///</code></li>
<li><span>OneDrive</span><code>onedrive:///</code></li>
</ul>

<p class="provider-group">Contributed and tested by the community - see <a href="contribute#community-driven-providers">Contribute</a>. S3 compatible services are e.g. MinIO and other self-hosted S3 servers.</p>

<ul class="provider-chips provider-chips-community">
<li><span>S3 compatible services</span><code>s3:///</code></li>
<li><span>Azure Blob Storage</span><code>azureblob:///</code></li>
<li><span>Azure File Storage</span><code>azurefile:///</code></li>
<li><span>Google Cloud Storage</span><code>gs:///</code></li>
</ul>

<p class="provider-more">Every provider is reached by a URL like these - see the <a href="use/url_specification">URL specification</a>.</p>

## Why KeeAnywhere needs access to your cloud storage {#your-data}

To open and save your databases, KeeAnywhere asks for access to your cloud storage account - for example your Google Drive - when you add the account. It uses this access only to:

* browse your folders and files, so you can select a database - also files created by other apps, such as a KeePass app on your phone,
* open and save the databases you choose,
* create backup copies of your databases on your computer or in your cloud storage, if you turn this on.

Your account name is only used to name the account in the KeeAnywhere settings.

KeeAnywhere runs entirely on your computer: files are transferred directly between your computer and your cloud storage, and access tokens, offline cache and local backups are stored only on your computer. There is no KeeAnywhere server - I never see your data, and it is not shared with anyone or used for any other purpose, such as advertising or training AI models. You can revoke the access at any time, for example in your Google Account. Details are in the [privacy policy](privacy), including how KeeAnywhere handles [Google user data](privacy#google-user-data).

## About {#about}

<div class="about" markdown="1">
<img class="about-photo" src="assets/images/daniel-boelts.jpg" width="120" height="120" loading="lazy" decoding="async" alt="Daniel Bölts">
<div markdown="1">
**Made by Daniel Bölts (Kyrodan).** I started KeeAnywhere in 2015 because I wanted my KeePass database in the cloud without a sync client. I develop it in my spare time: it's actively maintained, but there are no guaranteed response times or release dates. If I can't maintain KeeAnywhere anymore, I'll say so here.

More about me and my projects: <a class="external" target="_blank" rel="me noopener noreferrer" href="https://daniel-boelts.de">daniel-boelts.de</a>{% if site.mastodon.url %}, [GitHub profile](https://github.com/Kyrodan) and <a class="external" target="_blank" rel="me noopener noreferrer" href="{{ site.mastodon.url }}">Mastodon</a>{% else %} and [GitHub profile](https://github.com/Kyrodan){% endif %}.
</div>
</div>
