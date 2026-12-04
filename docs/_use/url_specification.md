---
title: URL specification
description: How KeeAnywhere URLs are built
---
Every database in your cloud storage has a URL. You see it in the file dialog of KeeAnywhere, and you can use it everywhere KeePass accepts a URL - e.g. `File - Open - Open URL...`, synchronization, triggers or the command line.

```
{provider}:///{account name}/{path to the database}
```

* `{account name}` is the name of the account in `Tools - KeeAnywhere Settings`.
* `{path to the database}` is the path of the database within the account, with `/` between folders.

| Cloud storage | Provider | Example |
|---|---|---|
| Azure Blob Storage | `azureblob` | `azureblob:///My Azure/container/Passwords.kdbx` |
| Azure File Storage | `azurefile` | `azurefile:///My Azure/share/Passwords.kdbx` |
| Box | `box` | `box:///Work/KeePass/Passwords.kdbx` |
| Dropbox | `dropbox` | `dropbox:///Private/KeePass/Passwords.kdbx` |
| Dropbox (restricted) | `dropbox-r` | `dropbox-r:///Private/Passwords.kdbx` |
| Google Cloud Storage | `gs` | `gs:///My Project/bucket/Passwords.kdbx` |
| Google Drive | `gdrive` | `gdrive:///Me/KeePass/Passwords.kdbx` |
| Google Drive (restricted) | `gdrive-r` | `gdrive-r:///Me/Passwords.kdbx` |
| HiDrive | `hidrive` | `hidrive:///Family/users/me/Passwords.kdbx` |
| OneDrive | `onedrive` | `onedrive:///Account/KeePass/Passwords.kdbx` |
| OneDrive (restricted) | `onedrive-r` | `onedrive-r:///Account/Passwords.kdbx` |
| S3 Object Storage | `s3` | `s3:///Work/my-bucket/Passwords.kdbx` |

_Remarks:_
* S3 Object Storage: the first part of the path is the bucket. You can see all buckets, but only access the buckets within the region you selected when adding the account.
* Dropbox (restricted) and OneDrive (restricted): the path is relative to the folder `Apps/KeeAnywhere`. A database in `Dropbox/Apps/KeeAnywhere/mydb.kdbx` has the URL `dropbox-r:///{account name}/mydb.kdbx`.
