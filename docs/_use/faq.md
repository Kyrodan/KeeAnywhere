---
title: Frequently asked questions
description: Answers to common questions, sorted by cloud storage provider
---
<nav class="page-toc" aria-label="On this page" markdown="1">
On this page

* TOC
{:toc}
</nav>

## KeeAnywhere general

### What is KeeAnywhere **not**? {#what-is-keeanywhere-not}
KeeAnywhere is **not** a synchronization plugin: it doesn't keep a local copy of your database in sync with the cloud. It opens and saves the database directly in your cloud storage - by URL, like any other file in KeePass. For offline access and backups see [Offline caching](advanced_topics#offline-caching) and [Automatic backup](advanced_topics#automatic-backup); how KeeAnywhere accesses your cloud storage is explained in [Advanced topics](advanced_topics#how-it-works).

### Why not use the native client's folders directly in KeePass without a plugin?
Modern cloud drives are more than simple file storage: many of them keep previous versions of your files. The way KeePass saves a local file works against this: it writes a temporary file, deletes the original and renames the temporary file ("transacted file writes", configurable in the KeePass options). This is a very good approach for file systems without versioning, but suboptimal for cloud drives.

Additionally most native clients of the cloud providers don't support multiple accounts.

Other password managers prefer the sync client way: KeePassXC, for example, has no built-in integration of cloud storage providers and recommends storing the database in the folder of your sync client ([KeePassXC FAQ](https://keepassxc.org/docs/#faq-cloudsync)). KeeAnywhere takes the opposite approach: KeePass reads and writes the database directly in the cloud, without a sync client.

### Does KeeAnywhere work with portable KeePass (without installation)?
Yes, starting with version 1.5.0. The settings are stored in KeePass' configuration file beside `KeePass.exe`. Your accounts are stored per user by default - to keep them with the portable KeePass, choose the account storage location `KeePass Configuration` (see [Advanced topics](advanced_topics#which-account-storage-location-should-i-choose)). On Linux the settings are always stored in `~/.config/KeePass`.

### What happens if the connection is interrupted while opening or saving? {#timeout}
KeePass waits while a database is opened or saved. If the connection to the cloud storage is interrupted, KeeAnywhere cancels the request after **5 minutes** and shows an error message (before version 2.3.0 KeePass could wait forever for some storage providers).

* With the Offline Cache enabled (`Tools - KeeAnywhere Settings - General`), the database is saved locally anyway and uploaded with the next successful save.
* Without Offline Cache the database stays open in KeePass - just save it again when the connection is back.

If you want KeePass to give up **opening** earlier, you can set a shorter timeout per database URL: open the database with `File - Open - Open URL...`, enter the KeeAnywhere URL (e.g. `dropbox:///Account/Database.kdbx`) and set the property `Timeout` (in milliseconds, e.g. `30000` for 30 seconds) in the advanced settings. KeePass remembers it for this URL in the list of recently used files. Values above 5 minutes have no effect.

Saving always waits until the upload is finished or cancelled after 5 minutes - the `Timeout` property doesn't apply there. Otherwise an upload could continue in the background after the error message, and if you save again, the older version could overwrite the newer one.

### The shortcut Ctrl+Alt+O opens KeeAnywhere instead of typing a character {#shortcut}
On some keyboard layouts `AltGr` is the same as `Ctrl+Alt` - e.g. `AltGr+O` for `ó` on Polish keyboards then opens `Open from Cloud Drive...`. Starting with version 2.4.0 you can change or remove the shortcut in `Tools - KeeAnywhere Settings - General - Keyboard Shortcut` (`Reset to default` restores `Ctrl+Alt+O`).

### Can you implement private cloud providers (Nextcloud, ownCloud, homelab, etc.)?
No, I won't: KeeAnywhere supports public cloud storage providers only (see [Contribute](/contribute#public-cloud-providers-only)). But you can use your self-hosted storage anyway:
* Most of these solutions support WebDAV, which is natively supported by KeePass. Okay, I know, the file picker is missing then ;-)
* With an S3 compatible server (e.g. MinIO) you can use KeeAnywhere's `S3 Object Storage` provider (up to version 2.3: `Amazon S3`) - including the file picker. See [How do I connect S3 compatible storage](#s3-compatible) below.

### How can I contribute?
Everyone is invited to [contribute](/contribute) - any help is welcome.

### Under which license is KeeAnywhere licensed?
The source code is licensed under the [MIT license](https://github.com/Kyrodan/KeeAnywhere/blob/master/LICENSE). The compiled binaries can be used free of charge without any warranty.

## S3 Object Storage {#amazon-aws-s3}

### How do I connect S3 compatible storage (MinIO, Garage, ...)? {#s3-compatible}
Use the provider `S3 Object Storage` (up to version 2.3: `Amazon S3`) - it works with public S3 compatible services as well as with self-hosted S3 servers (e.g. MinIO, Garage, SeaweedFS, Ceph):
1. Go to `Tools - KeeAnywhere Settings...`, click `Add...` and choose `S3 Object Storage` (up to version 2.3: `Amazon S3`).
2. Enter `Access key` and `Secret key` of your S3 user.
3. Under `Endpoint` select `Other URL` and enter the URL of your server, e.g. `https://minio.example.lan:9000`.
4. If your server expects a specific region for signing requests, enter it under `Override auth region` (e.g. `us-east-1`, which is the default of MinIO).
5. Click `Test`.

_Remarks:_
* KeeAnywhere uses path-style requests (`https://server/bucket/file`), so no DNS setup for buckets is required.
* With HTTPS the server certificate must be trusted by Windows. If your server uses a self-signed certificate or your own CA, import the (CA) certificate into the Windows certificate store - otherwise the connection fails. On Linux, Mono uses its own certificate store: add the (CA) certificate to your system and import it with `cert-sync` (on Debian/Ubuntu the package `ca-certificates-mono` does this automatically).

### How do I restrict access with an IAM policy (instead of AmazonS3FullAccess)?
Here is a working example - see details in [#187](https://github.com/Kyrodan/KeeAnywhere/issues/187):
```
{ 
    "Version": "2012-10-17", 
    "Statement": [ 
        { 
            "Effect": "Allow", 
            "Action": [ "s3:ListBucketVersions", "s3:ListBucket" ], 
            "Resource": "arn:aws:s3:::my-bucket-name" 
        }, 
        { 
            "Effect": "Allow", 
            "Action": [ "s3:PutObject", "s3:GetObject", "s3:GetObjectVersionTagging", "s3:DeleteObject", "s3:GetObjectVersion" ], 
            "Resource": "arn:aws:s3:::my-bucket-name/*" 
        }, 
        { 
            "Effect": "Allow", 
            "Action": "s3:ListAllMyBuckets", "Resource": "*" 
        } 
    ] 
}
```

Starting with version 2.4.0 you can omit `s3:ListAllMyBuckets`: enter the bucket (e.g. `my-bucket-name`) or a folder in it (e.g. `my-bucket-name/keepass`) in the field `Bucket (optional)` when adding the account. KeeAnywhere then only shows this bucket or folder and doesn't list the other buckets. `s3:ListBucket` (on the bucket) and `s3:GetObject`, `s3:PutObject` and `s3:DeleteObject` (on its objects, `s3:DeleteObject` for the backup rotation) are enough then.

## Azure

### How can I use a SAS token instead of the account key for Azure Blob storage? {#azure-sas}
The account key grants full access to the complete storage account. With a SAS token (Shared Access Signature) access can be restricted to a single container, with limited permissions and an expiry date:
1. Create a SAS token for your container (e.g. in the Azure Portal: `Storage account - Containers - <your container> - Shared access tokens`, preferably based on a stored access policy so it can be revoked). Required permissions: Read, Add, Create, Write, Delete and List.
2. In KeeAnywhere go to `Tools - KeeAnywhere Settings...`, click `Add...` and choose `Azure Blob Storage`.
3. Enter the name of your storage account, paste the SAS token (or the complete SAS URL) into `Access key or SAS` and enter the container name as `Blob path`.

_Remarks:_
* The container must already exist - KeeAnywhere cannot create it with a SAS token.
* When the SAS token has expired, create a new one and edit the account (`Edit...` in `Tools - KeeAnywhere Settings`, starting with version 2.4.0) or add it again with the same storage account and container - only the token is updated then.
* SAS tokens are supported for Azure Blob storage only (not for Azure File storage).

## Google Drive

### What is the difference between `Google Drive` and `Google Drive (restricted)`?
`Google Drive` would have full access to your complete Google Drive, but Google doesn't allow this for KeeAnywhere (see below).
`Google Drive (restricted)` can only access files that were created (or opened) with KeeAnywhere. Files you uploaded with the browser or another app are **not visible** in KeeAnywhere - this is by design of Google's restricted access mode (`drive.file` scope), not a bug.

To use an existing database with `Google Drive (restricted)`:
1. Open your database from a local copy (e.g. download it from Google Drive first).
2. Use `File - Save As - Save to Cloud Drive...` and select your `Google Drive (restricted)` account.
3. From now on open this new file with `File - Open - Open from Cloud Drive...`.

### Google shows "This app is blocked" when adding an account
Google blocks the full access mode (`Google Drive`) for KeeAnywhere. Google requires an app verification for full access and has declined it for KeeAnywhere - it only allows the restricted access mode. The account type `Google Drive` will therefore be removed - see [#438](https://github.com/Kyrodan/KeeAnywhere/issues/438) for details. Please use `Google Drive (restricted)` instead - see the question above for how to use an existing database with it. A simpler way to grant access to existing databases is planned in [#607](https://github.com/Kyrodan/KeeAnywhere/issues/607).

### Error 403: Request had insufficient authentication scopes
On Google's consent page each permission has its own checkbox. If the checkbox for the access to Google Drive (e.g. "See, edit, create, and delete only the specific Google Drive files you use with this app") is not enabled, the account can be added, but every access fails with this error.

Solution: remove the account in `Tools - KeeAnywhere Settings`, add it again and enable the checkbox for Google Drive access. Starting with version 2.3.0 KeeAnywhere detects this when adding the account.

## Dropbox

### What is the difference between `Dropbox` and `Dropbox (restricted)`?
`Dropbox` has access to your complete Dropbox (including the app folders of other apps).
`Dropbox (restricted)` can only read and write its own app folder `Apps/KeeAnywhere` - the rest of your Dropbox is not accessible for KeeAnywhere.

*Remarks:* If another app (e.g. Keepass2Android on your smartphone) also uses its own restricted app folder, the two apps can't access each other's files - use the unrestricted `Dropbox` in at least one of them.

## HiDrive

### How do I open a database in a "Common" folder? {#hidrive-common}
Starting with version 2.4.0 the file dialog starts at the root of your HiDrive: your personal folder is `users/<your user name>`, the common folders are in `public`. Folders you can only read are listed as well, so you can navigate to them.

Databases opened with an older version (paths relative to your personal folder) keep working.

## OneDrive

### What is the difference between `OneDrive` and `OneDrive (restricted)`? {#onedrive-restricted}
`OneDrive` has access to all files of your OneDrive (including shared folders added to *My files*).
`OneDrive (restricted)` (available starting with version 2.4.0) has access to its own app folder `Apps/KeeAnywhere` only - the rest of your OneDrive is not accessible for KeeAnywhere. The folder is created when you add the account; move your database into it to use it.

OneDrive doesn't allow granting access to a folder of your choice - the app folder is the only option. Shared folders can't be used with `OneDrive (restricted)`.

### How do I open a database someone shared with me? {#onedrive-shared}
KeeAnywhere shows the content of *My files* in your OneDrive. Items that only appear in the *Shared* view of OneDrive aren't visible - Microsoft has deprecated the interface behind this view, so KeeAnywhere doesn't offer it.

To use a shared database, add the shared **folder** to your own OneDrive:
1. The owner shares the **folder** that contains the database (`.kdbx`), not only the file itself - with edit permission, if you want to save changes.
2. Open OneDrive on the web, go to *Shared*, right-click the folder and choose `Add shortcut to My files`.
3. In KeePass choose `File - Open - Open from Cloud Drive...` and select your OneDrive account. The shared folder appears in the root of your OneDrive - open the database from there.

*Remarks:* OneDrive offers shortcuts for folders only, so a single shared file can't be opened this way - share the containing folder instead.

