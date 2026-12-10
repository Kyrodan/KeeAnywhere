---
title: Privacy statement
description: What the KeeAnywhere plugin and this website do with your data
---
*Last updated: 2026-12-04*

This statement has two parts:

* [A. The KeeAnywhere Plugin](#plugin) - the plugin in your KeePass, and how it handles your cloud storage data.
* [B. This Website](#website) - the website keeanywhere.de you are reading.

# A. The KeeAnywhere Plugin {#plugin}
{: .part}

## A.1 Data Usage, Advertisements, Costs {#data-usage-advertisements-costs}
KeeAnywhere and me - the author - respects your privacy. I do not collect, store, transmit or use any of your data. KeeAnywhere is free from advertisements. You can use KeeAnywhere free of any costs or license fees.

## A.2 Granting Access {#granting-access}
To grant KeeAnywhere access to your cloud provider, KeeAnywhere opens the login page of your cloud provider in your default web browser, where you enter your username and password. KeeAnywhere never sees the entered username and password - they are neither used nor stored by KeeAnywhere in any way in any place. If you log in to your cloud provider and allow KeeAnywhere to access your data, a unique access token is created and transmitted to KeeAnywhere. This access token needs to be stored for loading and saving your files (especially your KeePass Password Safe databases). The storage location and encryption level for this access token depends on your selection of the account storage location. Use 'Local User Secure Store' for maximum possible security. For most storage providers the access token has a limited validity and expires after a time period if not used. It is also possible to revoke access for KeeAnywhere in all cloud providers (see [Revoking Access](#revoking-access)).

For storage providers using access keys instead of a login (e.g. S3 Object Storage, Azure, Google Cloud Storage), the entered keys are stored in the same way as the access tokens.

## A.3 Your Data in Cloud Storage {#your-data-in-cloud-storage}

This section applies to all storage providers.

### A.3.1 Data Usage {#data-usage}

Your data is used only to provide KeeAnywhere's features you use: selecting, opening and saving files in your cloud storage, and creating backup copies of your databases (in your cloud storage next to the database, or on your computer) if you enable this feature. KeeAnywhere only reads or writes a file when you open, save or select it - it does not scan, analyze or index your cloud storage. Your data is not used for advertising, profiling or any other purpose.

### A.3.2 Data Storage {#data-storage}

KeeAnywhere runs entirely on your computer. Your files are transferred directly between your computer and your cloud provider - there is no server of KeeAnywhere or its author in between.

- The access token or access keys are stored on your computer as described in [Granting Access](#granting-access).
- If you enable the offline cache or local backups, copies of your files are stored on your computer only.
- No data is stored anywhere else.

### A.3.3 Data Sharing {#data-sharing}

Your data is not shared with, transferred to or sold to the author of KeeAnywhere or any third party. The author has no access to your cloud accounts, your files, your access tokens or your access keys.

### A.3.4 Revoking Access {#revoking-access}

Removing an account in the KeeAnywhere settings deletes the stored access token or access keys from your computer. Additionally, you can revoke KeeAnywhere's access at any time at your cloud provider:

| Provider | Where to revoke access |
|---|---|
| Box | Box web interface: *Account Settings - Apps* |
| Dropbox | [Connected apps](https://www.dropbox.com/account/connected_apps) |
| Google Drive | [Third-party apps & services](https://myaccount.google.com/connections) |
| HiDrive | HiDrive web interface: account settings |
| OneDrive | Personal account: [Apps and services](https://account.live.com/consent/Manage), work or school account: [My Apps](https://myapps.microsoft.com) |
| S3 Object Storage, Azure, Google Cloud Storage | Delete or rotate the access key or SAS token in the provider's console |

## A.4 Permissions per Provider {#permissions-per-provider}

KeeAnywhere requests only the permissions needed to browse your storage and to open and save your files.

| Provider | Requested permissions | Purpose |
|---|---|---|
| Box | Read and write files and folders | Browse folders, open and save files |
| Dropbox | `account_info.read`, `files.metadata.read`, `files.metadata.write`, `files.content.read`, `files.content.write` | Identify and name the account; browse folders, open and save files, create and rotate backups |
| Dropbox (restricted) | as Dropbox, but limited to the app folder `Apps/KeeAnywhere` | as Dropbox |
| Google Drive | see [Google User Data](#google-user-data) | |
| HiDrive | User role, read and write | Browse folders, open and save files |
| OneDrive | `openid`, `profile`, `offline_access`, `Files.ReadWrite` | Identify and name the account; stay signed in without logging in again; browse all folders of your OneDrive, open and save files |
| OneDrive (restricted) | `openid`, `profile`, `offline_access`, `Files.ReadWrite.AppFolder` (starting with version 2.4.0) | as OneDrive, but limited to the app folder `Apps/KeeAnywhere` |
| S3 Object Storage, Azure, Google Cloud Storage | the permissions of the access key or SAS token you enter | Browse buckets/containers, open and save files |

## A.5 Google User Data {#google-user-data}

This section describes how KeeAnywhere accesses, uses, stores and shares Google user data when you add a Google Drive account.

### A.5.1 Data Accessed {#data-accessed}

KeeAnywhere requests the following permissions (scopes):

- **Basic profile information** (`openid`, `profile`): your Google account ID and name. They are used to identify the account and to name it in the KeeAnywhere settings.
- **Google Drive files**:
  - Account type *Google Drive*: `https://www.googleapis.com/auth/drive` - to browse your Google Drive (including folders and files created by other apps, e.g. KeePass2Android or the Google Drive web interface) and to open and save the files you select, especially your KeePass databases.
  - Account type *Google Drive (restricted)*: `https://www.googleapis.com/auth/drive.file` - only the files created or opened with KeeAnywhere.

### A.5.2 Data Usage, Storage and Sharing {#data-usage-storage-and-sharing}

Google user data is handled as described in [Your Data in Cloud Storage](#your-data-in-cloud-storage):

- It is used only to select, open and save the files in your Google Drive you choose, and to create backup copies of your databases if you enable this feature. It is not used for advertising, profiling or any other purpose.
- It is transferred directly between your computer and Google and stored only on your computer (access token, offline cache, local backups) - there is no server of KeeAnywhere or its author in between.
- It is not shared with, transferred to or sold to the author of KeeAnywhere or any third party.
- You can revoke the access at any time under [Third-party apps & services](https://myaccount.google.com/connections).

### A.5.3 Limited Use {#limited-use}

KeeAnywhere's use and transfer of information received from Google APIs to any other app will adhere to the [Google API Services User Data Policy](https://developers.google.com/terms/api-services-user-data-policy), including the Limited Use requirements.

# B. This Website {#website}
{: .part}

This part covers the website keeanywhere.de. For the plugin see [A. The KeeAnywhere Plugin](#plugin).

## B.1 Controller {#controller}

Daniel Bölts - the contact details are in the [imprint](https://daniel-boelts.de/imprint). Please use them for questions and requests about your data.

## B.2 Hosting and Server Logs {#hosting-and-server-logs}

This website is hosted on [GitHub Pages](https://docs.github.com/en/pages/getting-started-with-github-pages/about-github-pages#data-collection), a service of GitHub, Inc., 88 Colin P. Kelly Jr. St., San Francisco, CA 94107, USA. When you open a page, your browser connects to GitHub's servers. According to GitHub, the IP address of every visitor is logged and stored for security purposes. I have no access to these logs and receive no statistics about visitors.

GitHub may process this data in the USA. GitHub is certified under the EU-U.S. Data Privacy Framework. Details: [GitHub General Privacy Statement](https://docs.github.com/en/site-policy/privacy-policies/github-general-privacy-statement).

The legal basis is Art. 6 (1) (f) GDPR: my legitimate interest in providing this website securely and reliably.

## B.3 No Cookies, No Tracking {#no-cookies-no-tracking}

This website uses no cookies, no analytics or tracking, no advertisements and no embedded content of third parties. All files, including the font, are delivered from keeanywhere.de itself.

## B.4 Stored in Your Browser {#stored-in-your-browser}

If you choose light or dark mode with the theme toggle, your choice is stored in your browser (`localStorage`, entry `theme`) so the next page uses it as well. It is never transmitted. To remove it, switch back to automatic or delete the site data of keeanywhere.de in your browser. This storage is strictly necessary for the function you requested (Section 25 (2) no. 2 TDDDG).

## B.5 Links to Other Websites {#links-to-other-websites}

Links to other websites (e.g. GitHub, keepass.info or your cloud provider) are marked with an arrow and open in a new tab. Once you follow such a link, the privacy policy of that website applies.

## B.6 Your Rights {#your-rights}

Under the GDPR you have the right of access (Art. 15), rectification (Art. 16), erasure (Art. 17), restriction of processing (Art. 18) and data portability (Art. 20), and the right to object to processing based on legitimate interests (Art. 21). You also have the right to lodge a complaint with a supervisory authority (Art. 77), e.g. in the EU member state where you live.

I don't store any personal data of visitors of this website myself. The server logs are kept by GitHub - you can also contact GitHub directly as described in its privacy statement.
