---
title: Known issues
description: Limitations you should know about
---
There are some known issues:
* Linux: some of KeePass' own message boxes may show buttons without text under Mono (the text is there, e.g. it can be copied with Ctrl+C). This is a Mono issue, not caused by KeeAnywhere.
* `Google Drive (restricted)` only shows files created with KeeAnywhere, and Google may block the full access mode (`Google Drive`). See the [FAQ](faq#google-drive) for how to handle this.
* When opening a database automatically (KeeAutoExec, triggers, command line) KeePass may show the `Open URL` dialog or ask for server credentials. See [Advanced topics](advanced_topics#open-automatically) for how to avoid this.
* KpScript is not supported, because it does not support plugins. See details in [#66](https://github.com/Kyrodan/KeeAnywhere/issues/66).
* After upgrading from versions older than 2.0.0 some accounts have to be removed and added again.