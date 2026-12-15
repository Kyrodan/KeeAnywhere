---
title: Troubleshooting
description: Error messages and what to do about them
---
<nav class="page-toc" aria-label="On this page" markdown="1">
On this page

* TOC
{:toc}
</nav>

## Plugin cannot be loaded after an update
After updating, KeePass reports that KeeAnywhere cannot be loaded, e.g. with a message like
> Method 'get_AuthenticationProvider' in type 'Microsoft.Graph.GraphServiceClient' ... does not have an implementation.

or another `TypeLoadException`, `MissingMethodException` or `FileLoadException` mentioning a library (e.g. `Microsoft.Graph`).

This happens if files of an older version (especially of the ZIP file) are still present in the `Plugins` folder or in the KeePass program folder: KeePass then loads old libraries. Remove all old files and clear the plugin cache as described in [Updating from an older version](/install#updating).

## Could not read account configuration
You use `Local User Secure Store` as account storage location and the following error appears:
> Unable to parse the plugin's account configuration for the KeeAnywhere plugin from local secure store:
> Decryption of secrets failed.

This is because the secrets could not be decrypted from the `%APPDATA%\KeePass\KeeAnywhere.Accounts.json` file (Linux: `~/.config/KeePass/KeeAnywhere.Accounts.json`).
This mostly happens if you move this file from another user or another machine: in both cases
the decryption is not possible anymore because it is tightly coupled to your user account.

KeeAnywhere then doesn't save any changes to the accounts, so the file isn't overwritten (e.g. it can still be used on the other machine). To add your accounts again on this machine, close KeePass, rename or delete `KeeAnywhere.Accounts.json` and add the accounts again after restarting KeePass.

More details: internally [System.Security.Cryptography.ProtectedData](https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.protecteddata?view=netframework-4.8) is used, which itself uses the Windows Data Protection API (DPAPI). On Linux, Mono stores the key for this in your user profile (`~/.config/.mono/keypairs`).


## Proxy settings not working
Typical symptom: adding an account in the browser works, but every access from KeePass fails with an error like `Unable to connect to the remote server`. Then your browser uses a proxy, but KeePass doesn't: set the proxy in KeePass (`Tools - Options - Advanced - Proxy...`, see [Advanced topics](advanced_topics)) - KeeAnywhere uses these settings.

For adding an account, KeeAnywhere uses the system's default browser for the authorization, so its proxy settings have to be correct, too.

After the account is added, the browser is no longer needed - KeeAnywhere then uses KeePass' proxy settings.

This is a drawback, I know, but currently there is no simple alternative.

## Offline cache: conflict opening database
This message appears if both the offline cached database and the database in your cloud storage have been changed since the last synchronization (e.g. you saved offline on this computer and online on another one). KeeAnywhere then opens the offline cached version - the changes in the cloud are **not** contained.

To merge both versions:
1. Download the database from your cloud storage (e.g. with the web browser).
2. In KeePass (with the database opened via KeeAnywhere) use `File - Synchronize - Synchronize with File...` and select the downloaded file.
3. Save the database - the merged database is uploaded to your cloud storage.

## Google Drive: app passwords do not work
That's right: KeeAnywhere doesn't support app passwords - and it's not planned :-)

KeeAnywhere uses `OAuth2`: you sign in to your Google account in your web browser, with all of Google's security measures, e.g. two-factor authentication or additional checks if Google suspects a security problem. KeeAnywhere never sees your user name or password and doesn't store them. Instead, Google issues a token (a kind of secret) for KeeAnywhere and your account only.

App passwords have a similar goal, but they are less secure: an app password isn't bound to an app and can be used by anyone who knows it. So there is no need to create an app password - KeeAnywhere already uses the more secure mechanism.

## Linux: "The SSL connection could not be established"
Mono doesn't use the system's certificates directly, but its own certificate store. If the root certificate of a provider is missing there, adding an account or opening a database fails with `The SSL connection could not be established` (seen with OneDrive and Google Drive).

Fix: import the system's certificates into Mono's store and restart KeePass:
* Distributions with Mono up to 6.12 (e.g. Ubuntu 24.04, Debian 13): `sudo apt install ca-certificates-mono` - or, if it is already installed, `sudo cert-sync /etc/ssl/certs/ca-certificates.crt`.
* Distributions with Mono 6.14, which has no `ca-certificates-mono` and no `cert-sync` (e.g. Ubuntu 26.04): link the system's certificates into Mono's store for your user:
  ```
  mkdir -p ~/.config/.mono/new-certs
  ln -s /etc/ssl/certs ~/.config/.mono/new-certs/Trust
  ```

See [#600](https://github.com/Kyrodan/KeeAnywhere/issues/600).
