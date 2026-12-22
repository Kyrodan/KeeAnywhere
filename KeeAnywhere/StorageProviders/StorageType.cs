namespace KeeAnywhere.StorageProviders
{
    public enum StorageType
    {
        // Preserve sort order: ascending!
        AmazonS3,
        AzureBlob,
        AzureFile,
        Box,
        Dropbox,
        DropboxRestricted,
        GoogleCloudStorage,
        GoogleDrive, // no longer offered (full access blocked by Google, #438) - keep: stored in account files
        GoogleDriveRestricted,
        HiDrive,
        OneDrive,
        OneDriveRestricted,
    }
}