---
title: Advanced topics
description: Account storage, opening by URL, backups and offline caching
---
<nav class="page-toc" aria-label="On this page" markdown="1">
On this page

* TOC
{:toc}
</nav>

## Which account storage location should I choose?
KeeAnywhere offers several locations to store your account details. They **don't** contain your password, but a user-specific authorization token (secret) that is created when you allow KeeAnywhere to access your cloud storage.

Options:
* `Local User Secure Store` (_default_) stores account details in `%APPDATA%\KeePass\KeeAnywhere.Accounts.json` (Linux: `~/.config/KeePass/KeeAnywhere.Accounts.json`). All secrets are encrypted and can only be accessed by the currently logged in user (like the Windows Credential Manager, but without its length limit).
* `KeePass Configuration` stores account details in the file `KeePass.config.xml`. This option is meant for portable installations (KeePass and KeeAnywhere without installation, e.g. on a USB stick). The tokens are **not** your password, but: **all tokens are stored in clear text (unencrypted). Keep this in mind if you share your `KeePass.config.xml`.** This is a trade-off between simple usability and lower security.
* `Windows Credential Manager` (_deprecated_, Windows only) stores account details in the credential manager of your current computer. Secrets are encrypted and can only be accessed by the currently logged in user. This option is deprecated since version 1.3.0 and can't be selected anymore: some providers exceed its length limit for secrets.

With `Local User Secure Store` the accounts belong to the current **user**: if several users (or computers) use the same KeePass installation, each of them has to add the account in KeeAnywhere on their own. For a shared (portable) installation you can use `KeePass Configuration` instead - keep in mind that the tokens are stored unencrypted then.

## Open database by URL
Every database can be opened by its URL. You see the URL e.g. in the `Open from Cloud Drive...` dialog. It can be used everywhere in KeePass, e.g. for synchronization, triggers or `Open URL`. If KeePass asks for a user name and password, just leave these fields blank.

Details of this URL scheme can be found in the [URL specification](url_specification).

## Opening databases automatically (KeeAutoExec, triggers, command line) {#open-automatically}
When KeePass opens a URL automatically, it may show the `Open URL` dialog or ask for server credentials, although KeeAnywhere doesn't need any (this behavior is part of KeePass, not of KeeAnywhere). Depending on how the database is opened:

* **KeeAutoExec plugin:** add the string fields `IocUserName` and `IocPassword` with any non-empty value (e.g. `.`) to the AutoOpen entry - KeeAutoExec then skips the dialog.
* **Command line or shortcut:** add the parameter `-ioiscomplete`, e.g. `KeePass.exe "dropbox:///Account/Database.kdbx" -ioiscomplete`.
* **Trigger:** instead of the action `Open database file` use `Execute command line / URL` with `KeePass.exe` as file and `"<KeeAnywhere URL>" -ioiscomplete` as arguments.

On Linux use `keepass2` (KeePass package of your distribution) or `mono KeePass.exe` (portable KeePass) instead of `KeePass.exe`.

## Rename an account
1. Go to `Tools - KeeAnywhere Settings...`.
2. Select the account with a single click.
3. Click the selected account again (like in Windows Explorer) - not too fast, otherwise it's a double-click. The account name becomes editable.
4. Type the new name and press `Enter` to save (`Esc` cancels).

The account name is part of the [URL](url_specification) of your databases: after renaming, open them again via `Open from Cloud Drive...` - recent files, triggers or synchronization settings with the old name don't work anymore.

## Edit an account {#edit-account}
Starting with version 2.4.0 accounts of `S3 Object Storage`, `Azure Blob Storage`, `Azure File Storage` and `Google Cloud Storage` can be edited, e.g. to change keys, endpoint, region or bucket: go to `Tools - KeeAnywhere Settings...`, select the account and click `Edit...` (or double-click the account). Change the settings and click `OK` - the connection is tested before saving. If the test fails (e.g. because the service is temporarily unreachable), KeeAnywhere asks whether to save the account anyway.

* The account name stays the same, so the URLs of your databases keep working.
* Azure: the storage account name can't be changed - add a new account for another storage account.
* Google Cloud Storage: leave the key file empty to keep the current key.
* Accounts that are authorized by signing in to the provider (Box, Dropbox, Google Drive, HiDrive, OneDrive) can't be edited - use `Check` to renew the authorization.

## Using a proxy
KeeAnywhere uses KeePass' proxy settings: go to `Tools - Options...`, select the tab `Advanced` and click `Proxy...` in the lower right corner.

## How KeeAnywhere accesses your cloud storage {#how-it-works}
* **When:** KeeAnywhere only accesses your cloud storage when KeePass asks for it - when you open, save or synchronize a database (also via URL, triggers or other plugins) and when you browse in the `Open from Cloud Drive...` dialog. Nothing happens in the background.
* **Connection:** There is no permanent connection. Each operation consists of single HTTPS requests to the provider's API. KeeAnywhere doesn't store your password - only an authorization token, which is used to request a short-lived access token when needed (for S3 and Azure: the access key).
* **Opening:** The complete database file is downloaded.
* **Saving:** Before saving, KeePass checks whether the database in the cloud has been changed in the meantime (e.g. on another computer) and offers to synchronize (merge) both versions. Then the complete database file is uploaded and replaces the file in the cloud - so a versioning of your provider keeps the previous versions. Afterwards KeePass reads the file again to verify it.
* **Merging** of two versions only happens via KeePass' synchronization (see [Synchronization](#synchronization)), never automatically by KeeAnywhere.
* **Offline Cache** and **Automatic Backup** (if enabled) add further steps when opening and saving - see [Offline caching](#offline-caching) and [Automatic backup](#automatic-backup).

## Synchronization
To synchronize two databases in different locations (e.g. a local one and one in your cloud storage), use KeePass' built-in synchronization - see [Synchronization in the KeePass help](https://keepass.info/help/v2/sync.html).

## Automatic backup
KeeAnywhere can back up your databases automatically - enable it in the KeeAnywhere settings. You decide whether backups are stored in your cloud storage (online), on your computer (local) or both.

Backups are created **each time you save** the database:

* **Online (remote) backup:** before the new version is uploaded, the previous file is copied *in your cloud storage* (via the provider's API, so the database is not downloaded and uploaded again).
* **Local backup:** the saved database is copied to the local backup folder - the previous copy is renamed to a backup file. The backup folder contains one subfolder per account, and below it the folders of your cloud storage (e.g. backups of `Work/Passwords.kdbx` are stored in `<account>/Work`). Databases in the root folder of the account are backed up directly in the account's subfolder.
  _Note:_ up to version 2.3.0, backups of all databases of an account were stored directly in the account's subfolder - databases with the same name in different cloud folders shared (and rotated) their backups. These older backups are not removed automatically; delete them manually if you don't need them anymore.

Backups are rotated automatically: only the configured number of copies is kept.

The names of the backup files are generated from the database file name and can't be changed: `{database name}_Backup_{timestamp}.kdbx` (other files saved beside the database keep their extension).

## Offline caching
If you often work offline, enable offline caching in the KeeAnywhere settings. When your cloud storage isn't reachable (e.g. without an internet connection), KeePass opens the cached copy of the database - you can even change and save it. Everything else happens automatically.

How it works:

* **Opening:** if your cloud storage is reachable, the database is downloaded and stored in the cache. Otherwise the cached database is opened and a message is shown.
* **Saving:** the database is saved to the cache first, then uploaded. If the upload fails, a message is shown - the changes are safe in the cache.
* **Back online:** on the next save, or when opening a database whose cloud version is unchanged, the cached changes are uploaded to your cloud storage.
* **Conflict:** if both the cached and the cloud version have been changed, KeeAnywhere opens the cached version and both versions have to be merged once - see [Troubleshooting](troubleshooting#offline-cache-conflict-opening-database).
