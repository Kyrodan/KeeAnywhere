---
title: Privacy policy for KeeAnywhere
description: What the KeeAnywhere plugin and this website do with your data
---
*Last updated: 2026-12-22*

## Controller and contact {#contact}

Responsible for the KeeAnywhere plugin and this website:

Daniel Bölts  
Cornelius Burg 8a  
56743 Mendig  
Germany  
E-mail: [hello@daniel-boelts.de](mailto:hello@daniel-boelts.de)

Please contact me for questions and requests about your data.

## What this privacy policy covers {#scope}

This privacy policy has two parts:

* [A. The KeeAnywhere plugin](#plugin) - the plugin in your KeePass, and how it handles your cloud storage data.
* [B. This website](#website) - the website keeanywhere.de you are reading.

# A. The KeeAnywhere plugin {#plugin}
{: .part}

## A.1 Overview {#data-usage-advertisements-costs}
KeeAnywhere is a plugin for the desktop password manager KeePass Password Safe on Windows and Linux, developed by Daniel Bölts (see [Controller and contact](#contact)).

KeeAnywhere runs entirely on your computer, as part of KeePass. To provide its features, it accesses data of the cloud storage accounts you add: your account ID and name, the names and properties of your files and folders (such as size and modification date), and the content of the files you open, save or back up. The following sections describe in detail which data is accessed and how it is used, stored, protected and shared.

I - the author - don't receive any of this data: KeeAnywhere has no server, and it doesn't send your data to me or to any third party. KeeAnywhere is free from advertisements, and you can use it free of any costs or license fees.

## A.2 Granting access {#granting-access}
To grant KeeAnywhere access to your cloud provider, KeeAnywhere opens the login page of your cloud provider in your default web browser, where you enter your username and password. KeeAnywhere never sees the entered username and password - they are neither used nor stored by KeeAnywhere in any way in any place. If you log in to your cloud provider and allow KeeAnywhere to access your data, a unique access token is created and transmitted to KeeAnywhere. This access token needs to be stored for loading and saving your files (especially your KeePass Password Safe databases). The storage location and encryption level for this access token depends on your selection of the account storage location. Use `Local User Secure Store` for maximum security. For most storage providers the access token has a limited validity and expires after a time period if not used. You can also revoke KeeAnywhere's access at any time at your cloud provider (see [Revoking access](#revoking-access)).

For storage providers using access keys instead of a login (e.g. S3 Object Storage, Azure, Google Cloud Storage), the entered keys are stored in the same way as the access tokens.

## A.3 Your data in cloud storage {#your-data-in-cloud-storage}

This section applies to all storage providers.

### A.3.1 Data usage {#data-usage}

Your data is used only to provide KeeAnywhere's features you use: selecting, opening and saving files in your cloud storage, and creating backup copies of your databases (in your cloud storage next to the database, or on your computer) if you enable this feature. KeeAnywhere only reads or writes a file when you open, save or select it - it does not scan, analyze or index your cloud storage. Your data is not used for advertising, profiling or any other purpose, and not to develop, improve or train artificial intelligence (AI) or machine learning (ML) models.

### A.3.2 Data storage {#data-storage}

KeeAnywhere runs entirely on your computer. Your files are transferred directly between your computer and your cloud provider - there is no server of KeeAnywhere or its author in between.

- The access token or access keys are stored on your computer as described in [Granting access](#granting-access).
- If you enable the offline cache or local backups, copies of your files are stored on your computer only.
- No data is stored anywhere else.

### A.3.3 Data protection and retention {#data-protection-and-retention}

Protection:

- KeeAnywhere connects to the API of your cloud provider over encrypted connections (HTTPS); for S3 compatible services and Azure, over the endpoint you configure.
- With the account storage location `Local User Secure Store` (default), access tokens and access keys are encrypted so that only your user account on your computer can read them - see [Granting access](#granting-access).
- Your KeePass databases are encrypted by KeePass itself - in your cloud storage, in the offline cache and in backups.

Retention and deletion:

- Access tokens and access keys are kept until you remove the account in the KeeAnywhere settings. Revoking the access at your provider makes them invalid.
- The offline cache is kept until you clear it in the KeeAnywhere settings (*Clear Offline Cache*, also offered when you turn the offline cache off).
- Backups are rotated: only the configured number of copies per database is kept. Delete backups you don't need anymore manually.
- Uninstalling KeeAnywhere doesn't delete these files: remove your accounts and clear the offline cache before.

### A.3.4 Data sharing {#data-sharing}

Your data is not shared with, transferred to or sold to the author of KeeAnywhere or any third party. The author has no access to your cloud accounts, your files, your access tokens or your access keys.

### A.3.5 Revoking access {#revoking-access}

Removing an account in the KeeAnywhere settings deletes the stored access token or access keys from your computer. Additionally, you can revoke KeeAnywhere's access at any time at your cloud provider:

| Provider | Where to revoke access |
|---|---|
| Box | Box web interface: *Account Settings - Apps* |
| Dropbox | [Connected apps](https://www.dropbox.com/account/connected_apps) |
| Google Drive | [Third-party apps & services](https://myaccount.google.com/connections) |
| HiDrive | HiDrive web interface: account settings |
| OneDrive | Personal account: [Apps and services](https://account.live.com/consent/Manage), work or school account: [My Apps](https://myapps.microsoft.com) |
| S3 Object Storage, Azure, Google Cloud Storage | Delete or rotate the access key or SAS token in the provider's console |

## A.4 Permissions per provider {#permissions-per-provider}

KeeAnywhere requests only the permissions needed to browse your storage and to open and save your files.

| Provider | Requested permissions | Purpose |
|---|---|---|
| Box | Read and write files and folders | Browse folders, open and save files |
| Dropbox | `account_info.read`, `files.metadata.read`, `files.metadata.write`, `files.content.read`, `files.content.write` | Identify and name the account; browse folders, open and save files, create and rotate backups |
| Dropbox (restricted) | as Dropbox, but limited to the app folder `Apps/KeeAnywhere` | as Dropbox |
| Google Drive | see [Google user data](#google-user-data) | |
| HiDrive | User role, read and write | Browse folders, open and save files |
| OneDrive | `openid`, `profile`, `offline_access`, `Files.ReadWrite` | Identify and name the account; stay signed in without logging in again; browse all folders of your OneDrive, open and save files |
| OneDrive (restricted) | `openid`, `profile`, `offline_access`, `Files.ReadWrite.AppFolder` (starting with version 2.4.0) | as OneDrive, but limited to the app folder `Apps/KeeAnywhere` |
| S3 Object Storage, Azure, Google Cloud Storage | the permissions of the access key or SAS token you enter | Browse buckets/containers, open and save files |

## A.5 Google user data {#google-user-data}

This section describes how KeeAnywhere accesses, uses, stores and shares Google user data when you add a Google Drive account.

### A.5.1 Data accessed {#data-accessed}

KeeAnywhere requests the following permissions (scopes):

- **Basic profile information** (`openid`, `profile`): your Google account ID and name. They are used to identify the account and to name it in the KeeAnywhere settings.
- **Google Drive files** (`https://www.googleapis.com/auth/drive.file`, account type *Google Drive (restricted)*): only the files and folders that were created with KeeAnywhere or that you explicitly granted KeeAnywhere access to. KeeAnywhere can't see any other files in your Google Drive.

  With this permission KeeAnywhere reads the names and properties of files and folders (such as ID, size and modification date) to show them in the file dialog, and reads or writes the content of the files you open, save or back up.

KeeAnywhere doesn't use full access to your Google Drive (`https://www.googleapis.com/auth/drive`). The account type *Google Drive*, which requested it up to version 2.4, is blocked by Google and will be removed.

### A.5.2 Data usage, storage and sharing {#data-usage-storage-and-sharing}

Google user data is handled as described in [Your data in cloud storage](#your-data-in-cloud-storage):

- It is used only to select, open and save the files in your Google Drive you choose, and to create backup copies of your databases if you enable this feature. It is not used for advertising, profiling or any other purpose.
- It is transferred directly between your computer and Google and stored only on your computer (access token, offline cache, local backups) - there is no server of KeeAnywhere or its author in between.
- It is not shared with, transferred to or sold to the author of KeeAnywhere or any third party.
- It is protected, kept and deleted as described in [Data protection and retention](#data-protection-and-retention): transferred over HTTPS, the access token encrypted on your computer (with `Local User Secure Store`) and deleted when you remove the account.
- It is not used to develop, improve or train artificial intelligence (AI) or machine learning (ML) models.
- You can revoke the access at any time under [Third-party apps & services](https://myaccount.google.com/connections).

### A.5.3 Limited Use {#limited-use}

KeeAnywhere's use and transfer of information received from Google APIs to any other app will adhere to the [Google API Services User Data Policy](https://developers.google.com/terms/api-services-user-data-policy), including the Limited Use requirements.

## A.6 Changes to this privacy policy {#changes}

If a new version of KeeAnywhere changes how it accesses, uses, stores or shares your data, I'll update this privacy policy and describe the change in the changelog, which KeeAnywhere shows after an update. If a new version needs further permissions, your cloud provider asks for your consent again.

# B. This website {#website}
{: .part}

This part covers the website keeanywhere.de. For the plugin see [A. The KeeAnywhere plugin](#plugin).

## B.1 Controller {#controller}

Daniel Bölts - see [Controller and contact](#contact).

## B.2 Hosting and server logs {#hosting-and-server-logs}

This website is hosted on [GitHub Pages](https://docs.github.com/en/pages/getting-started-with-github-pages/about-github-pages#data-collection), a service of GitHub, Inc., 88 Colin P. Kelly Jr. St., San Francisco, CA 94107, USA. When you open a page, your browser connects to GitHub's servers. According to GitHub, the IP address of every visitor is logged and stored for security purposes. I have no access to these logs and receive no statistics about visitors.

GitHub may process this data in the USA. GitHub is certified under the EU-U.S. Data Privacy Framework. Details: [GitHub General Privacy Statement](https://docs.github.com/en/site-policy/privacy-policies/github-general-privacy-statement).

The legal basis is Art. 6 (1) (f) GDPR: my legitimate interest in providing this website securely and reliably.

## B.3 No cookies, no tracking {#no-cookies-no-tracking}

This website uses no cookies, no analytics or tracking, no advertisements and no embedded content of third parties. All files, including the font, are delivered from keeanywhere.de itself.

## B.4 Stored in your browser {#stored-in-your-browser}

If you choose light or dark mode with the theme toggle, your choice is stored in your browser (`localStorage`, entry `theme`) so the next page uses it as well. It is never transmitted. To remove it, switch back to automatic or delete the site data of keeanywhere.de in your browser. This storage is strictly necessary for the function you requested (Section 25 (2) no. 2 TDDDG).

## B.5 Links to other websites {#links-to-other-websites}

Links to other websites (e.g. GitHub, keepass.info or your cloud provider) are marked with an arrow and open in a new tab. Once you follow such a link, the privacy policy of that website applies.

## B.6 Your rights {#your-rights}

Under the GDPR you have the right of access (Art. 15), rectification (Art. 16), erasure (Art. 17), restriction of processing (Art. 18) and data portability (Art. 20), and the right to object to processing based on legitimate interests (Art. 21). You also have the right to lodge a complaint with a supervisory authority (Art. 77), e.g. in the EU member state where you live.

I don't store any personal data of visitors of this website myself. The server logs are kept by GitHub - you can also contact GitHub directly as described in its privacy statement.
