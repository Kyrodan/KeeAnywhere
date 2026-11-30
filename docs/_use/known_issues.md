---
title: Known noteworthy issues
---
There are some known issues:
* Wine is not supported. Linux with Mono is supported starting with version 2.4.0 - see [Installation](/install#linux).
* Linux: some of KeePass' own message boxes may show buttons without text under Mono (the text is there, e.g. it can be copied with Ctrl+C). This is a Mono issue, not caused by KeeAnywhere.
* `Google Drive (restricted)` only shows files created with KeeAnywhere, and Google may block the full access mode (`Google Drive`). See the [FAQ](faq) how to handle this.
* When opening a database automatically (KeeAutoExec, triggers, command line) KeePass may show the `Open URL` dialog or ask for server credentials. See [Advanced Topics](advanced_topics#open-automatically) how to avoid this.
* KpScript is not supported, because it does not support plugins. See details in [#66](https://github.com/Kyrodan/KeeAnywhere/issues/66).
* After upgrading from versions older than 2.0.0 some accounts have to be deleted and re-registered.