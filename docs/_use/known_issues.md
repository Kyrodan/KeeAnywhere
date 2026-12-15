---
title: Known issues
description: Limitations you should know about
---
There are some known issues:
* Windows 11: Smart App Control may block KeeAnywhere ("An Application Control policy has blocked this file"), especially shortly after a new release: the release files are not digitally signed yet, and Microsoft doesn't know a new version at first. New releases are submitted to Microsoft for review. Until a release is cleared, you can turn off Smart App Control in Windows Security - App & browser control. The PLGX version is affected as well, and probably not much can be done about it: KeePass compiles it on your computer, so it can neither be signed nor submitted - use the ZIP file (DLL version) instead. See [#601](https://github.com/Kyrodan/KeeAnywhere/issues/601) and [#602](https://github.com/Kyrodan/KeeAnywhere/issues/602).
* Linux: some of KeePass' own message boxes may show buttons without text under Mono (the text is there, e.g. it can be copied with Ctrl+C). This is a Mono issue, not caused by KeeAnywhere.
* `Google Drive (restricted)` only shows files created with KeeAnywhere, and Google may block the full access mode (`Google Drive`). See the [FAQ](faq#google-drive) for how to handle this.
* When opening a database automatically (KeeAutoExec, triggers, command line) KeePass may show the `Open URL` dialog or ask for server credentials. See [Advanced topics](advanced_topics#open-automatically) for how to avoid this.
* KpScript is not supported, because it does not support plugins. See details in [#66](https://github.com/Kyrodan/KeeAnywhere/issues/66).
* After upgrading from versions older than 2.0.0 some accounts have to be removed and added again.