# KeeAnywhere

[![GitHub release](https://img.shields.io/github/v/release/Kyrodan/KeeAnywhere)](https://github.com/Kyrodan/KeeAnywhere/releases/latest) [![Chocolatey](https://img.shields.io/chocolatey/v/keepass-plugin-keeanywhere)](https://community.chocolatey.org/packages/keepass-plugin-keeanywhere) [![Downloads](https://img.shields.io/github/downloads/Kyrodan/KeeAnywhere/total)](https://github.com/Kyrodan/KeeAnywhere/releases) [![License: MIT](https://img.shields.io/github/license/Kyrodan/KeeAnywhere)](LICENSE)

A [KeePass](https://keepass.info) plugin that opens and saves databases directly in Dropbox, Google Drive, OneDrive and more - by URL, without a sync client. The main goal is a simple user interface with deep KeePass integration - for beginners and power users alike.

KeeAnywhere runs on Windows and - starting with version 2.4.0 - on Linux with Mono. It is actively maintained; more on the website: **[keeanywhere.de](https://keeanywhere.de)**

<img src="docs/assets/images/KeeAnywhere_Teaser.png" width="600" alt="KeePass with the KeeAnywhere menu entry &quot;Open from Cloud Drive&quot; and the file dialog of KeeAnywhere">

## Supported cloud storage

* **Maintained and tested by me:** Amazon AWS S3, Box, Dropbox, Google Drive, HiDrive, OneDrive
* **Contributed and tested by the community** (see [community-driven providers](https://keeanywhere.de/contribute#community-driven-providers)): S3 compatible services (e.g. MinIO), Azure Blob Storage, Azure File Storage, Google Cloud Storage

Every database is reached by a URL like `onedrive:///Account/Passwords.kdbx` - see the [URL specification](https://keeanywhere.de/use/url_specification).

## Installation

Chocolatey (recommended on Windows):

```
choco install keepass-plugin-keeanywhere
```

All other ways (ZIP file, PLGX file, Scoop, Linux): [Installation](https://keeanywhere.de/install)

## Documentation

* [Getting started](https://keeanywhere.de/use/start)
* [FAQ](https://keeanywhere.de/use/faq)
* [Troubleshooting](https://keeanywhere.de/use/troubleshooting)
* [Known issues](https://keeanywhere.de/use/known_issues)
* [Changelog](https://keeanywhere.de/changelog/)
* [Privacy statement](https://keeanywhere.de/privacy)

## Contributing

Bug reports, tests of new versions, code and documentation are welcome - see [Contribute](https://keeanywhere.de/contribute). Please report security vulnerabilities privately, as described in the [security policy](.github/SECURITY.md).

If KeeAnywhere saves you time, you can [support my work](https://keeanywhere.de/donate).

## Building

Run `build.cmd` and see the output in the folder `build`. For details see [BUILD.md](BUILD.md).

## License

The source code is licensed under the [MIT license](LICENSE), the logo under [CC BY 4.0](branding/README.md#license).
