## 2.4.1 (unreleased)

### Improved

- \#438 Google Drive: account type "Google Drive" (full access) removed - Google doesn't allow it for KeeAnywhere, use "Google Drive (restricted)" instead

## 2.4.0 (2026-12-11)

### Modernized. More compatible. Better maintained.

The biggest KeeAnywhere release ever - more than twice as many changes as any release before.

- 🐧 **Linux support**\
  The most requested feature since 2016 has finally arrived: KeeAnywhere now runs on Linux with Mono, with the official portable KeePass as well as with the KeePass packages of Linux distributions. Many thanks to everyone who reported, analyzed and tested over the years - especially @vossim, @tburba and @Idah00.

- 🛡️ **Reliability and security**\
  A thorough code review (\#532) fixed 31 of 32 findings, including several cases of data loss. Unit tests now check the logic with every build, the libraries were updated and 24 unused libraries are gone.

- 🔏 **Release integrity**\
  Every release file is built by GitHub Actions directly from the source code and comes with a build provenance attestation - and releases are immutable. [How to verify a download](https://keeanywhere.de/install#verify)

- 🎨 **Rebranding**\
  A fresh logo of its own: a padlock with a cloud - and a new website with installation guides for Windows and Linux.

- 📦 **New recommended installation**\
  The ZIP file (DLL version) is now the recommended way to install KeeAnywhere, as recommended by KeePass. The PLGX file keeps working - [Updating](https://keeanywhere.de/install#updating) shows how to switch. Chocolatey switches automatically (close KeePass before updating).

Many evenings and weekends went into this release - and I enjoyed every one of them. If KeeAnywhere makes your day a little easier, I'd be happy about your [support](https://keeanywhere.de/donate) - now also via GitHub Sponsors or Liberapay. Thank you!

### New

- \#174 File dialog: opens the last used folder of the account
- \#248 S3: optional fixed bucket (or bucket and folder) - the permission `s3:ListAllMyBuckets` isn't needed then
- \#324 HiDrive: the file dialog starts at the HiDrive root, so Common folders (`public`) can be opened; existing database paths keep working
- \#391 OneDrive (restricted): new account type with access to the app folder `Apps/KeeAnywhere` only
- \#426 Settings: the shortcut of "Open from Cloud Drive" (default `Ctrl+Alt+O`) can be changed, removed or reset to default - e.g. if it blocks typing characters with `AltGr+O` (Polish keyboard layout)
- \#511 Release: verifiable release files and immutable releases (see note above)
- \#512 Distribution: the ZIP file (DLL version) is the recommended way to install KeeAnywhere now, as recommended by KeePass (see note above); the Chocolatey package installs the DLL version and removes the PLGX file of older versions
- \#525 Settings: S3, Azure and Google Cloud Storage accounts can be edited (e.g. to change keys or settings); an account can be saved although the connection test failed (after a confirmation)

### Fixed

- \#18 Linux: the PLGX referenced build-time analyzer files of the AWS SDK that are not shipped - KeePass on Mono could fail to load the plugin ("Attempted to perform an unauthorized operation")
- \#18 Linux: the PLGX couldn't be compiled with Mono ("Operation is not valid due to the current state of the object"), e.g. with the KeePass packages of Linux distributions - one PLGX works on Windows and Linux now
- \#18 Linux: OneDrive didn't work with Mono (Windows-only HTTP stack) - OneDrive uses the same HTTP stack as the other providers now
- \#18 Linux: the buttons of the account list in the settings were cut off
- \#507 KeeAnywhere could not be loaded after an update if no application is registered for https links ("Application not found") - the changelog is only shown if possible now; when adding an account, the URL to open manually is shown if the browser cannot be opened
- \#510 The build tool PlgxTool.exe is no longer contained in the ZIP and PLGX files
- \#529 Chocolatey: installing without administrator rights (e.g. with UniGetUI) reported success although nothing was copied to KeePass in *Program Files* - the installation fails with an error message now
- \#532 Accounts: if the account configuration couldn't be read (e.g. an unknown account type, or secrets that can't be decrypted on another computer), it was overwritten on exit with an empty list or with accounts without secrets - all accounts were lost. It isn't saved in this case anymore; a broken or truncated account file no longer prevents KeeAnywhere from starting, and the file is written safely
- \#532 Offline cache: changes saved while the cloud was unreachable were never uploaded when the database was opened online again
- \#532 Saving: after a timeout set with the connection property `Timeout`, KeePass reported an error but the upload continued in the background - when saving again, the older version could overwrite the newer one. Saving waits for the upload now (still at most 5 minutes per request); `Timeout` applies to opening only
- \#532 Backup: local backups of databases with the same name in different cloud folders (e.g. `Work/Passwords.kdbx` and `Home/Passwords.kdbx`) overwrote each other - the local backup folder contains the cloud folders now. Older backups stay in the account's folder
- \#532 File dialog: double-clicking an existing file in "Save to Cloud Drive" overwrote it without confirmation
- \#532 File dialog: a `%` in a file name opened another file (e.g. `Pass%20words.kdbx` opened `Pass words.kdbx`)
- \#532 OneDrive: files in the root folder with a name like `a%20b.kdbx` could not be opened
- \#532 Box, HiDrive: the authorization response wasn't checked to belong to the request (missing `state`) - another local program could have made KeeAnywhere add a foreign account
- \#532 Accounts: after switching the account storage location, the accounts stayed in the previous location (unencrypted in `KeePass.config.xml` or encrypted in `KeeAnywhere.Accounts.json`) - they are removed now
- \#532 Proxy: Google Drive and Google Cloud Storage ignored the proxy settings of KeePass; changed proxy settings applied to OneDrive only after restarting KeePass
- \#532 Opening a database: the download of some providers (e.g. Dropbox, S3, Box) wasn't covered by the timeout and could block KeePass
- \#532 OneDrive, HiDrive: requests timed out after 100 seconds instead of 5 minutes - big databases on slow connections failed (see \#139)
- \#532 Offline cache: after "Clear Offline Cache", saving and opening databases failed until KeePass was restarted
- \#532 File dialog: changing the file filter while loading, clicking OK after a failed folder listing, two files with the same name (Google Drive) or selecting a provider heading in the account list caused an unhandled exception
- \#532 Settings: errors while adding, editing or checking an account (e.g. no network connection) caused an unhandled exception ("Quit" closed KeePass); after a failed "Check" the settings stayed disabled. Google Drive, OneDrive: such errors left the authorization wait dialog open
- \#532 Settings: the groups of the account list multiplied with every change
- \#532 Box: no remote backups and no saving of new files for databases in the root folder; opening a missing file showed "Object reference not set to an instance of an object" instead of "file not found"
- \#532 Google Drive: files or folders with an apostrophe in the name (e.g. `Bob's.kdbx`) couldn't be opened or saved; shortcuts could break the folder listing
- \#532 S3: accounts of S3 compatible services added with 2.0 or 2.1 failed with "The given key was not present in the dictionary"
- \#532 S3, Azure, Google Cloud Storage: adding an existing account again or re-authorizing it lost the new settings (e.g. S3 session token, region or endpoint)
- \#532 Azure: the account dialog was shown in a background thread (e.g. pasting the access key could fail, the dialog wasn't modal to the settings)
- \#592 If the accounts couldn't be saved (e.g. the folder of a portable KeePass isn't writable), the changelog opened on every start of KeePass and the changes to the accounts were lost without notice - a warning shows the folder now
- Chocolatey: KeePass not registered as installed program was not found via `PATH`
- S3: saving into a folder that exists only as key prefix (without folder object, e.g. files uploaded with the AWS CLI) failed with "404 Not Found"
- HiDrive: the account had to be authorized again about every 60 days - the refresh token HiDrive renews shortly before it expires is stored now
- Google Cloud Storage: the dialog to select the key file could appear behind the account dialog

### Improved

- \#18 Linux: if the web browser can't be opened when adding an account, the authorization URL is copied to the clipboard (Windows: "Copy URL" button as before)
- \#18 Linux: Box is available on Linux again (it was hidden since its authorization used the integrated browser)
- \#106 Error messages explain how to re-authorize an account if its authorization is no longer valid (e.g. expired or revoked token), and if an Azure access key or SAS token is wrong or expired
- \#508 OneDrive: opening and saving is faster - the path resolution is cached per account
- \#513 Chocolatey: the package icon is loaded from keeanywhere.de (the RawGit CDN was discontinued)
- \#514 Rebranding: new KeeAnywhere logo, a padlock with a cloud - an own design instead of the previous logo based on a third-party OneDrive icon; window icons are sharp with display scaling
- \#532 Box: opening and saving is faster - connections are reused instead of opening a new connection for every request
- \#532 S3: the session token is stored encrypted like the secret key (account storage location "Local User Secure Store"). _Note:_ after downgrading to an older version, the session token has to be entered again
- \#532 Smaller download: 24 unused libraries were removed from the ZIP and PLGX files
- \#532 Development: unit tests (e.g. URLs of the file dialog, local backup folders) run with every build (CI and `build.cmd`)
- Storage providers: current logos of Google Drive, OneDrive, Box and HiDrive; the icons are displayed sharp and with smooth edges in the account lists; the providers are sorted alphabetically and the account list shows the readable provider name
- Updated dependencies (Box, Google Drive, Google Cloud Storage, OneDrive)
- Google Cloud Storage: only service account keys are accepted as key file - other credential types (e.g. external account configurations that read local files or URLs) are rejected as invalid
- Settings: the Help menu is grouped more clearly; it opens the terms of use (including the license) instead of the license file, and "About the Author" instead of the GitHub profile; revised About text
- Accounts: the account storage location "Windows Credential Manager" (deprecated since 1.3.0) was removed, together with the migration of configurations older than 1.3.0 - such a configuration is switched to "Local User Secure Store" and the accounts have to be added again
- What's new: the changelog after an update and "What's new" in the settings open the changes of the installed version on keeanywhere.de instead of the whole CHANGELOG.md on GitHub
- S3: the provider is named "S3 Object Storage" and shown with a neutral icon, as it supports Amazon S3 and S3 compatible services
- Release: the file `SHA256SUMS.txt` is no longer attached - the release page shows the SHA256 checksum next to each file


## 2.3.0 (2026-11-26)

### New

- \#306 Azure Blob: a SAS token can be used instead of the account key (access restricted to a container, limited permissions and expiry date) - Thanks to @yenneferofvengerberg

### Fixed

- \#424, \#475 Amazon S3: saving to S3 compatible storage failed (e.g. Cloudflare R2, Synology C2)
- \#469 Amazon S3: Backup to Remote did not remove old backups if the database is stored in a folder
- \#351 Azure: adding a second Blob/File storage account replaced the first one ("This account already exists")
  _Note:_ Azure accounts added with an older version are not recognized when added again (e.g. to update the access key) - a second account is created instead. Please remove the old account in `Tools - KeeAnywhere Settings` in this case.
- \#432 Google Drive: adding an account without granting access to Google Drive (unchecked checkbox on Google's consent page) led to "Error 403: insufficient authentication scopes" later - this is now detected when adding the account
- \#290 Dropbox: clicking "Cancel" on the authorization page caused an unhandled exception (a possible exception when cancelling the authorization of Google Drive and OneDrive is fixed as well)
- Cancelling the authorization in KeeAnywhere's wait dialog did not stop waiting for the browser - a later login in the browser still added the account; closing the dialog with X did not cancel at all. Box, HiDrive: same unhandled exception as in \#290 when cancelling the authorization
- \#322, \#325, \#346 Google Drive: the file dialog crashed with "Invalid char in path" if a folder contained a file or folder whose name contains control characters (e.g. tab or newline) - such items are listed now, but can still not be opened
- \#173 Backup: other files saved beside the database (e.g. the .xml file of KeeChallenge) were backed up as .kdbx files and rotated together with the database backups - backups now keep the extension of the saved file
- Backup: saving failed if old backups could not be removed, or - with "Backup to Remote" - if the file name contained characters like `"` or `|`; old remote backups of such files were not removed
- \#420 OneDrive: adding an account without name failed - the user name or email address is used then
- \#437 Settings: the Add button could not be used with the keyboard or a screen reader
- \#490 File dialog: account dropdown was clipped with high DPI settings (e.g. 125%)
- \#330 KeePass waited forever when the connection was interrupted while saving or opening (Dropbox, Google Drive, Box, Amazon S3) - requests time out after 5 minutes now (a shorter timeout can be set per URL with KeePass' connection property `Timeout`, see [FAQ](https://keeanywhere.de/use/faq#timeout))

### Improved

- Error messages are readable now (e.g. missing permissions, wrong keys, network problems) instead of showing the complete technical exception; the details (incl. stack trace) can be expanded and copied to the clipboard for issue reports
- Authorization: the browser shows whether the authorization succeeded, was denied or failed; the wait dialog explains to click Cancel if the access was denied (e.g. Box doesn't return to KeeAnywhere in this case)
- Updated Dependencies (AWS, Dropbox)


## 2.2.1 (2026-11-24)

### Fixed

- \#429 OneDrive: Backup to Remote did not create backup files
- \#504 Google Drive: login failed with "Error 401: deleted_client" (outdated OAuth client in release 2.2.0)


## 2.2.0 (2026-11-24)

### New

- \#409 Remove old Auth2-Flow (integrated browser) - was only used for Box.com
- \#427 Fix to connect Amazon S3 compatible endpoints with custom auth region - Thanks to @ftorregrossa

### Fixed

- \#496 Plugin could not be loaded in KeePass 2.62 - Thanks to @GeheimagentNr1
- Chocolatey: detection of a portable KeePass installation (replaced deprecated Get-BinRoot)
- \#301, \#347, \#365 [Windows <10 only?] System.Exception: No unused port found! - Thanks to @Jackabomb
- \#451, \#464 NULL reference when connecting to OneDrive - Thanks to @D3-LucaPiombino
- \#459 "Index was outside the bounds of array" error in Dropbox - Thanks to @CarrieForle
- \#497 OneDrive: file path got lost when loading, saving, copying or listing files - Thanks to @Kelltomal
- \#491 Dropbox, Box: authorization URL was passed unescaped to the browser; browser sometimes showed a connection error after successful login - Thanks to @HarryHuy
- \#468, \#484 OneDrive: rotated refresh token was not stored, so the account had to be re-authorized after some time - Thanks to @Fulgan
- \#484 Box, OneDrive: after re-authorization the old credentials were still used until KeePass was restarted - Thanks to @Fulgan
- \#484 Google Drive: meaningful error message if a file is not found or the download fails - Thanks to @Fulgan
- Security: OneDrive libraries could leak Cookie/Proxy-Authorization headers on cross-host redirects ([GHSA-7j59-v9qr-6fq9](https://github.com/advisories/GHSA-7j59-v9qr-6fq9)) - updated Microsoft Graph to 5.105.0 and Kiota to 1.22.2 (replaces \#489)

### Improved

- Updated Dependencies (AWS, Box, Dropbox, Google Drive, Google Storage, OneDrive)
- Using .Net 4.8 now
- Using KeePass 2.62 now (minimum required version)
- Removed unused dependency log4net (was affected by [GHSA-4f7c-pmjv-c25w](https://github.com/advisories/GHSA-4f7c-pmjv-c25w), replaces \#482)
- \#486 Updated Google Cloud Storage dependencies to consistent versions (fixes assembly version mismatch) - Thanks to @Fulgan
- Build: OAuth API keys moved to *ApiKeys.cs*, which is not under version control (created from *ApiKeys.Template.cs* with dummy values on first build, see BUILD.md) - inspired by \#491, thanks to @HarryHuy
- Build: GitHub Actions workflow for building releases
- Build: test-plgx.ps1 for testing the PLGX with a test copy of KeePass (see BUILD.md) - based on \#486, thanks to @Fulgan
- Build: NuGet packages are restored via MSBuild, nuget.exe removed from repository


## 2.1.0 (2024-06-17)

### New

- \#269 New storage provider: Google Cloud Storage  
- \#377 Gdrive shortcuts 
- \#398 Limit access to KeeAnywhere files only and not the whole drive (like Dropbox-restricted)
- \#261 Added support for OneDrive shared folders
- \#369 Remove support for hubiC

### Fixed

- \#327 Remote backup doesn't work on google drive in the root path

### Improved

- Using KeePass 2.57.0 now


## 2.0.3 (2021-05-21)

### Fixed

- \#283 Port range for redirect URI calculated wrong


## 2.0.2 (2021-05-21)

### Fixed

- \#281 OneDrive cannot be accessed anymore
- \#280 Exception: Proxy Authentication required


## 2.0.0 (2021-05-18)

KeePass 2.48.1 or newer is required now (was 2.43).
Micrososft .Net 4.6.1 is required now (was 4.5.2).
Amazon Drive support has been dropped.
New Provider: Azure Blob and File storage - thanks to J. Peitsch (@spacedee)
Amazon S3: S3-Compatible providers can be used now (e. g. Wasabi, HiDrive S3, Ionos S3, Backblaze B2, MinIO)

### New

- \#244 Feature Request: nonAWS S3
- \#203 Adding Azure blob and file storage
- \#154 New Provider: BackBlaze B2
- \#130 Add Support to Provider Wasabi (would be included as S3 Compatible)

### Fixed

- \#246 Remove Amazon Drive support
- \#241 \[Google Drive\] Cannot Authorize (browser not supported) bug 
- \#227 "Couldn't sign you in" GDrive error bug 
- \#212 Can't connect to google drive account
- \#179 \[Dropbox\] \[Google Drive\] Open from Cloud Drive only list partial content
- \#196 HiDrive: Saving to root folder throws exception
- \#89 Reimplement Account Authentication not using internal Web Browser

### Improved

- Updated Dependencies (AWS, Box, Dropbox, Google Drive, OneDrive)
- Using KeePass 2.48.1 now
- Using .Net 4.6.1 now


## 1.6.0 (2020-01-08)

KeePass 2.43 or newer is required now (was 2.40).

### New

- \#116 KeeAnywhere not works with Temporary Access and Secret Keys (PR \#182)

### Fixed

- \#123 KeeAnywhere ignore KeePass Proxy configuration (PR \#163)
- \#169 KeeAnywhere.dll v1.5.1 plugin incompatible with Keepass 2.41
- \#184 KeeAnywhere 1.5.1 doesn't work with KeePass 2.43
- \#189 Adjust links to new Homepage

### Improved

- \#99 About the beer message
- \#190 Improve Menu Creation for KeePass >= 2.41
- Updated Dependencies (KeePass)


## 1.5.1 (2018-10-19)

This is a bug-fixing release only.

### Fixed
- \#139 Fails to save big DB to remote [tested on GDrive & OneDrive]
- \#147 KeeAnywhere-1.5.0 plugin incompatible with Keepass 2.40 (Improved Library Loading)
- \#148 KeeAnywhere Offline Cache path (Improved determination of portability)
- \#152 Box: Enable TLS 1.1+


## 1.5.0 (2018-09-20)

This is mainly a bug-fixing release.
KeePass 2.40 or newer is required now (was 2.35).

Noteworthy: 
Default Storage Location for settings is now in User's Roaming AppData instead of User's Local AppData.

### Fixed

- \#90 Update OnHelpMeChooseAccountStorage uri
- \#96 default folder did not create automatically
- \#103 Caching database makes KeePass non-portable
- \#113 Adjust account storage location
- \#122 Fixes syntax in donation text
- \#138 Simple Spelling Correction
- \#141 Incompatible with KeePass 2.40

### Improved

- Updated Dependencies (AWS, Box, Dropbox, Google Drive, OneDrive)


## 1.4.1 (2017-06-02)

This is a bug-fixing release only

### Fixed

- \#86 Error when opening KeeAnywhere Settings 1.4.0
- \#87 Authentication failed with Google Drive
- \#88 Google Drive: can't open/save database to/from root folder


## 1.4.0 (2017-05-31)

This release brings two new features: Offline-Caching and Simple Automatic Backup.

KeePass 2.35 or newer is required now (was 2.31).

Micrososft .Net 4.5.2 is required now (was 4.5.1).


### New

- \#5 Cache databases for disconnected (offline) usage
- \#61 Simple Automatic Backup (Remote and/or Local)
- Activated experimental Amazon Drive support

### Fixed

- \#58 Amazon S3: Cannot save/write database file to root of bucket
- \#63 KeePass tray menu disabled and window restoration fails when account creation is canceled
- \#68 Ctrl+Alt+A Gives Error cannot access disposed object "DonationForm"
- \#74 Google Drive Authentication failed
- \#77 OneDrive: Microsoft.Graph.ServiceException

### Improved

- \#62 Allow pasting in the embedded browser
- \#72 IconHelper leaves unsed API allocated memory - Completely removed IconHelper
- Updated Dependencies
- Replaced Micrososft OneDriveSDK with GraphSDK
- Using .Net 4.5.2 now


## 1.3.1 (2017-01-02)

### Fixed

- \#67 Dropbox: can't authenticate after introduction of new Login Page


## 1.3.0 (2016-09-01)

### New

- \#10 Access to Amazon Cloud Drive
- \#11 Access to Box
- \#16 Proxy support (with auth) feature request
- \#26 AWS S3 support
- \#52 HiDrive support
- Possibility to donate

### Fixed

- \#14 Google Drive: Registering new account takes place in default browser
- \#49 After Updating to 1.2.0 account type is wrong, if using KeePass Configuration as Storage Location
- \#50 Long Refresh Tokens cause exception when saving in Windows Credential Store

### Improved

- \#2 Replace currently used OneDrive client with the official one
- \#51 Improve Authorization Dialog
- Updated Provider Client Libraries to latest Versions and .Net 4.5.1


## 1.2.0 (2016-07-28)

### New

- \#41 Settings Dialog: New Button "Check Account" enhancement
- \#24 Dropbox - access to subfolder only enhancement provider
- \#36 File Chooser: save last used account enhancement

### Fixed

- \#32 hubiC: Save with a full path name in a non-existent folder works but could not be reopened bug
- \#44 Sometimes can't load kdbx file (Dropbox, hubiC)


## 1.1.0 (2016-06-15)

### New

- \#25 Add "Save Copy to Cloud Drive" support enhancement

### Fixed

- \#40 Dropbox: Registering a new account fails bug
- \#34 Open or Save in hubiC doesn't work bug
- \#31 Incompatibility with DataBaseBackup extension: Exception during save bug
- \#23 Error when special characters are in filenames bug
- \#22 Change account name leads to exception, when not changing the name bug
- \#19 "Help me choose" help link incorrect bug



## 1.0.0 (2016-01-28)

First production ready release


## 0.2.0-alpha (2015-12-19)

Second Alpha-Release


## 0.1.0-alpha (2015-12-06)

First Alpha-Release