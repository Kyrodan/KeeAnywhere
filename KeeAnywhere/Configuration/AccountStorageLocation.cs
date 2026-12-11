namespace KeeAnywhere.Configuration
{
    /// <summary>
    /// Defines the possible storage locations for the account credentials
    /// </summary>
    public enum AccountStorageLocation : short
    {
        /// <summary>
        /// Saves the accounts plain text in KeePass.config.xml (located in %APPDATA%\KeePassDatabase)
        /// </summary>
        KeePassConfig = 0,

        /// <summary>
        /// DEPRECATED since 1.3.0, REMOVED in 2.4.0: Saved the accounts encrypted in the Windows Credential Manager.
        /// Kept so that configurations of 1.2 and older can still be read (the user is asked to add the accounts again).
        /// </summary>
        WindowsCredentialManager = 1,

        /// <summary>
        /// Saves the accounts encrypted for current user on local machine
        /// </summary>
        LocalUserSecureStore = 2
    }
}