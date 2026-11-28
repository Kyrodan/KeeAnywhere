using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using KeeAnywhere.Configuration;
using KeeAnywhere.Forms.ImagedComboBox;
using KeeAnywhere.StorageProviders;
using KeePass.UI;
using KeePassLib.Utility;

namespace KeeAnywhere.Forms
{
    public partial class CloudDriveFilePicker : Form
    {
        private const string IconFolder = "folder";
        private const string IconDatabase = "database";
        private const string IconDocument = "document";

        public enum Mode
        {
            Unknown,
            Open,
            Save,
        }

        private IStorageProvider m_provider;
        private AccountConfiguration m_account; // account of m_provider and m_stack
        private readonly Dictionary<StorageProviderItem, ItemInfo> m_cache = new Dictionary<StorageProviderItem, ItemInfo>();
        private readonly Stack<StorageProviderItem> m_stack = new Stack<StorageProviderItem>();
        private ConfigurationService m_configService;
        private bool m_isInit;
        private StorageService m_storageService;
        private Cursor m_savedCursor;
        private StorageProviderItem m_selectedItem;
        private Mode m_mode;
        private KpResources m_kpResources;

        public CloudDriveFilePicker()
        {
            InitializeComponent();
        }

        public void InitEx(ConfigurationService configService, StorageService storageService, KpResources kpResources, Mode mode)
        {
            if (configService == null) throw new ArgumentNullException("configService");
            if (storageService == null) throw new ArgumentNullException("storageService");
            if (kpResources == null) throw new ArgumentNullException("kpResources");
            if (mode == Mode.Unknown) throw new ArgumentException("mode");

            m_configService = configService;
            m_storageService = storageService;
            m_kpResources = kpResources;
            m_mode = mode;
        }

        public string ResultUri
        {
            get {
                return GetResultUri();
            }
        }

        private string GetResultUri()
        {
            var path = GetPath();
            var item = m_cbAccounts.SelectedItem as ImageComboBoxItem;
            var account = item != null ? item.Item as AccountConfiguration : null;
            if (account == null) return null; // no account or a provider heading selected

            var s = StorageUri.BuildUriString(account.Type, account.Name, path);

            return s;
        }

        private string GetPath()
        {
            var a = m_stack.Select(_ => _.Name).Reverse().ToList();

            var filename = m_txtFilename.Text;
            if (!string.IsNullOrEmpty(filename))
                a.Add(filename);

            var path = string.Join("/", a);
            return path;
        }

        private void OnFormLoad(object sender, EventArgs e)
        {
            GlobalWindowManager.AddWindow(this);

            Icon = PluginResources.Icon_KeeAnywhere_16x16;

            UpdateBanner();

            m_isInit = true;


            //m_ilFiletypeIcons.Images.Add("folder", PluginResources.Folder_16x16);
            m_ilFiletypeIcons.Images.Add(IconFolder, m_kpResources.B16x16_Folder);
            m_ilFiletypeIcons.Images.Add(IconDatabase, m_kpResources.B16x16_KeePass);
            m_ilFiletypeIcons.Images.Add(IconDocument, m_kpResources.B16x16_Binary);

            foreach (var descriptor in StorageRegistry.Descriptors)
            {
                m_ilProviderIcons.Images.Add(descriptor.Type.ToString(), descriptor.SmallImage);
            }


            m_cbFilter.Items.Add("KeePass KDBX Files (*.kdbx)");
            m_cbFilter.Items.Add("All Files (*.*)");
            m_cbFilter.SelectedIndex = 0;

            m_lvDetails.Columns.Add("Name");
            m_lvDetails.Columns.Add("Id");
            m_lvDetails.Columns.Add("Type");
            m_lvDetails.Columns.Add("Changed Date");

            UIUtil.ResizeColumns(m_lvDetails, new int[] {
				4, 1, 1, 1 }, true);

            m_isInit = false;


            UpdateAccountsCombobox();

            SelectInitialAccount();
        }

        private void SelectInitialAccount()
        {
            if (m_cbAccounts.Items.Count <= 1) return;

            var selidx = 1;

            var accountInfo = m_configService.PluginConfiguration.FilePickerLastUsedAccount;
            if (accountInfo != null)
            {
                var account = m_configService.FindAccount(accountInfo.Type, accountInfo.Name);
                if (account != null)
                {
                    for (var i = 0; i < m_cbAccounts.Items.Count; i++)
                    {
                        var item = m_cbAccounts.Items[i];

                        if (item.Item == account)
                        {
                            selidx = i;
                            break;
                        }
                    }
                }
            }

            m_cbAccounts.SelectedIndex = -1;
            m_cbAccounts.SelectedIndex = selidx;
        }

        private void UpdateAccountsCombobox()
        {
            m_cbAccounts.BeginUpdate();

            ImageComboBoxItem item;
            StorageDescriptor descriptor = null;

            // Same order as the providers in StorageRegistry (alphabetically by the displayed name)
            var providerOrder = StorageRegistry.Descriptors.Select(_ => _.Type).ToList();

            foreach (var account in m_configService.Accounts.OrderBy(_ => providerOrder.IndexOf(_.Type)).ThenBy(_ => _.Name))
            {
                if (descriptor == null || (account.Type != descriptor.Type))
                {
                    descriptor = StorageRegistry.Descriptors.SingleOrDefault(_ => _.Type == account.Type);
                    if (descriptor == null)
                        continue;

                    item = new ImageComboBoxItem()
                    {
                        Text = descriptor.FriendlyName,
                        ImageIndex = m_ilProviderIcons.Images.IndexOfKey(descriptor.Type.ToString()),
                        IndentLevel = 0,
                        Font = new Font(FontFamily.GenericSansSerif, 9, FontStyle.Bold),
                    };

                    m_cbAccounts.Items.Add(item);
                }

                item = new ImageComboBoxItem()
                {
                    Text = account.Name,
                    ImageIndex = m_ilProviderIcons.Images.IndexOfKey(account.Type.ToString()),
                    Item = account,
                    IndentLevel = 1,
                };

                m_cbAccounts.Items.Add(item);
            };

            m_cbAccounts.EndUpdate();
        }

        private void UpdateBanner()
        {
            switch (m_mode)
            {
                case Mode.Open:
                    this.Text = "Open from Cloud Drive";
                    BannerFactory.CreateBannerEx(this, m_bannerImage,
                        PluginResources.KeeAnywhere_48x48, "Open from Cloud Drive",
                        "Here you can pick your database to open from a Cloud Drive.");
                    break;
                case Mode.Save:
                    this.Text = "Save to cloud drive";
                    BannerFactory.CreateBannerEx(this, m_bannerImage,
                        PluginResources.KeeAnywhere_48x48, "Save to Cloud Drive",
                        "Here you can pick a location to save to a Cloud Drive.");
                    break;
                //default:
                //    throw new NotImplementedException();
            }

        }

        private void OnFormClosed(object sender, FormClosedEventArgs e)
        {
            if (DialogResult == DialogResult.OK)
                SaveLastUsedFolder();

            GlobalWindowManager.RemoveWindow(this);
        }

        private async void OnAccountChanged(object sender, EventArgs e)
        {
            if (m_isInit) return;

            var item = m_cbAccounts.SelectedItem as ImageComboBoxItem;
            if (item == null) return;

            var account = item.Item as AccountConfiguration;
            if (account == null)
            {
                // A provider heading was selected: select its first account instead
                if (m_cbAccounts.SelectedIndex + 1 < m_cbAccounts.Items.Count)
                    m_cbAccounts.SelectedIndex++;
                return;
            }

            SetWaitState(true);
            SaveLastUsedFolder(); // folder of the previous account, restored when switching back
            m_account = account;
            m_configService.PluginConfiguration.FilePickerLastUsedAccount = account.GetAccountIdentifier();
            IStorageProvider provider = null;
            try
            {
                provider = m_storageService.GetProviderByAccount(account);
            }
            catch (Exception ex)
            {
                MessageService.ShowWarning(
                    string.Format("Error getting account {0}.\r\nException:", account.DisplayName),
                    ex);
                
            }

            await SetProvider(provider, GetLastUsedFolder(account));
            SetWaitState(false);
        }

        private static string GetFolderKey(AccountConfiguration account)
        {
            return account.Type + ":" + account.Name;
        }

        private string GetLastUsedFolder(AccountConfiguration account)
        {
            var folders = m_configService.PluginConfiguration.FilePickerLastUsedFolders;
            string folder;
            return folders != null && folders.TryGetValue(GetFolderKey(account), out folder) ? folder : null;
        }

        // #174: remember the current folder per account (on OK and when switching the account)
        private void SaveLastUsedFolder()
        {
            var account = m_account;
            if (account == null || m_provider == null) return;

            var config = m_configService.PluginConfiguration;
            if (config.FilePickerLastUsedFolders == null)
                config.FilePickerLastUsedFolders = new Dictionary<string, string>();

            config.FilePickerLastUsedFolders[GetFolderKey(account)] = string.Join("/", m_stack.Select(_ => _.Name).Reverse());
        }

        private void SetWaitState(bool isWait)
        {
            if (isWait && m_savedCursor != null) return;

            m_cbAccounts.Enabled = !isWait;
            m_lvDetails.Enabled = !isWait;
            m_btnOk.Enabled = !isWait;
            m_txtFilename.Enabled = !isWait;
            m_cbFilter.Enabled = !isWait; // changing the filter would load the folder a second time in parallel

            if (isWait)
            {
                m_savedCursor = Cursor;
                Cursor = Cursors.WaitCursor;
            }
            else
            {
                Cursor = m_savedCursor;
                m_savedCursor = null;
            }
        }

        private async Task SetSelectedItem(StorageProviderItem item)
        {
            if (m_selectedItem == item || (item != null) && item.Type != StorageProviderItemType.Folder) return;

            m_selectedItem = item;

            await UpdateListView();
            m_txtUrl.Text = GetResultUri();
        }

        private async Task UpdateListView()
        {
            m_lvDetails.BeginUpdate();
            m_lvDetails.Items.Clear();
            if (m_selectedItem == null)
            {
                m_lvDetails.EndUpdate();
                return;
            }

            var info = await GetItemInfo(m_selectedItem);

            if (info.Parent != null)
            {
                var lvi = m_lvDetails.Items.Add("..");
                lvi.Tag = info.Parent;
                lvi.ImageKey = IconFolder;
                lvi.SubItems.Add(info.Parent.Id);
                lvi.SubItems.Add("Folder");
                lvi.SubItems.Add(string.Empty);
            }

            if (info.Children != null)
            {
                foreach (var child in info.Children)
                {
                    var ext = CloudPath.GetExtension(child.Name);
                    if (m_cbFilter.SelectedIndex == 0 && child.Type == StorageProviderItemType.File &&
                        (string.IsNullOrEmpty(ext) || ext.ToLower() != ".kdbx"))
                        continue;

                    var lvi = m_lvDetails.Items.Add(child.Name);
                    lvi.Tag = child;

                    lvi.SubItems.Add(child.Id);

                    switch (child.Type)
                    {
                        case StorageProviderItemType.Folder:
                            lvi.ImageKey = IconFolder;
                            lvi.SubItems.Add("Folder");
                            break;
                        case StorageProviderItemType.File:
                            lvi.ImageKey = GetIconKey(child.Name);
                            lvi.SubItems.Add("File");
                            break;
                        default:
                            lvi.SubItems.Add("Unknown");
                            break;
                    }

                    lvi.SubItems.Add(child.LastModifiedDateTime.HasValue ? child.LastModifiedDateTime.Value.LocalDateTime.ToString() : null);
                }
            }

            m_lvDetails.EndUpdate();
        }

        private string GetIconKey(string filename)
        {
            var extension = CloudPath.GetExtension(filename);

            if (string.IsNullOrEmpty(extension)) return IconDocument;

            return extension.ToLower() == ".kdbx" ? IconDatabase : IconDocument;
        }

        private async Task SetProvider(IStorageProvider provider, string lastUsedFolder)
        {
            if (m_provider == provider) return;

            m_provider = provider;
            m_cache.Clear();
            m_stack.Clear();

            if (m_provider == null)
            {
                await SetSelectedItem(null);
            }
            else
            {
                StorageProviderItem root = null;
                try
                {
                    root = await m_provider.GetRootItem();
                }
                catch (Exception ex)
                {
                    ErrorMessageService.ShowError("Error getting the root folder", null, ex);
                }

                await SetSelectedItem(await OpenFolderPath(root, lastUsedFolder));
            }
        }

        // Opens the folders of the path one by one (pushed to m_stack); stops at a folder that doesn't exist anymore
        private async Task<StorageProviderItem> OpenFolderPath(StorageProviderItem root, string path)
        {
            var current = root;
            if (root == null || string.IsNullOrEmpty(path)) return current;

            foreach (var name in path.Split('/'))
            {
                var info = await GetItemInfo(current);
                if (info.Children == null) break;

                var folder = info.Children.FirstOrDefault(_ => _.Type == StorageProviderItemType.Folder && _.Name == name);
                if (folder == null) break;

                m_stack.Push(folder);
                current = folder;
            }

            return current;
        }

        private async void OnItemDoubleClick(object sender, EventArgs e)
        {
            if (m_lvDetails.FocusedItem == null) return;

            var item = m_lvDetails.FocusedItem.Tag as StorageProviderItem;
            if (item == null) return;

            switch (item.Type)
            {
                case StorageProviderItemType.Folder:
                    SetWaitState(true);

                    if (m_lvDetails.FocusedItem.Text == @"..")
                        m_stack.Pop();
                    else
                        m_stack.Push(item);

                    await SetSelectedItem(item);
                    SetWaitState(false);
                    break;
                case StorageProviderItemType.File:
                    // Same checks as the OK button (e.g. confirmation before overwriting a file when saving)
                    m_txtFilename.Text = item.Name;
                    OnOkClick(sender, e);
                    break;
            }
        }

        private async Task<ItemInfo> GetItemInfo(StorageProviderItem item)
        {
            if (m_cache.ContainsKey(item))
                return m_cache[item];

            var info = new ItemInfo();
            if (item.ParentReferenceId != null)
            {
                // FirstOrDefault: the same folder may be cached twice (e.g. directly and via a shortcut)
                var parent = m_cache.Keys.FirstOrDefault(_ => _.Id == item.ParentReferenceId);
                if (parent != null)
                    info.Parent = parent;
                else
                    throw new InvalidOperationException("Parent of node not found!");
                //await m_provider.GetItem(item.ParentReference.Id);
            }

            IEnumerable<StorageProviderItem> result;

            try
            {
                result = await m_provider.GetChildrenByParentItem(item);
                // For Debugging Only:
                // Clipboard.SetText(string.Join("\r\n", result.Select(_ => _.Id).ToArray()));

            }
            catch (Exception ex)
            {
                ErrorMessageService.ShowError("Error loading the file list", null, ex);
                return info;
            }

            info.Children = result.OrderByDescending(_ => _.Type).ThenBy(_ => _.Name).ToArray();

            m_cache[item] = info; // the folder may have been loaded in parallel meanwhile

            return info;
        }

        private void OnFormResize(object sender, EventArgs e)
        {
            UpdateBanner();
        }

        private class ItemInfo
        {
            public IEnumerable<StorageProviderItem> Children;
            public StorageProviderItem Parent;
        }

        private async void OnOkClick(object sender, EventArgs e)
        {
            DialogResult = DialogResult.None;
            if (string.IsNullOrEmpty(m_txtFilename.Text)) return;

            // Ckech whether an extension is given for saving
            if (m_mode == Mode.Save && !CloudPath.HasExtension(m_txtFilename.Text))
            {
                m_txtFilename.Text = CloudPath.ChangeExtension(m_txtFilename.Text, "kdbx");
            }

            var filename = m_txtFilename.Text;
            if (string.IsNullOrEmpty(filename))
                return;

            // No account selected or the folder couldn't be loaded (the error has been shown already)
            if (m_provider == null || m_selectedItem == null) return;

            var itemInfo = await GetItemInfo(m_selectedItem);
            if (itemInfo.Children == null) return;

            // FirstOrDefault: some providers allow several files with the same name (e.g. Google Drive)
            var subItem = itemInfo.Children.FirstOrDefault(_ => _.Name == filename);

            switch (m_mode)
            {
                case Mode.Open:
                    if (subItem == null)
                    {
                        MessageService.ShowWarning("File/Folder does not exist.");
                    }
                    else
                    {
                        switch (subItem.Type)
                        {
                            case StorageProviderItemType.File:
                                DialogResult = DialogResult.OK;
                                break;

                            case StorageProviderItemType.Folder:
                                SetWaitState(true);

                                m_txtFilename.Text = null;
                                m_stack.Push(subItem);
                                await SetSelectedItem(subItem);

                                SetWaitState(false);
                                break;
                        }
                    }

                    break;

                case Mode.Save:
                    if (!m_provider.IsFilenameValid(filename))
                    {
                        MessageService.ShowWarning("Filename is invalid.");
                    }
                    else if (subItem == null)
                    {
                        DialogResult = DialogResult.OK;
                    }
                    else 
                    {
                        switch (subItem.Type)
                        {
                            case StorageProviderItemType.File:
                                var result = MessageService.AskYesNo("The file already exists.\nWould you like to override?",
                                    "Overwrite file");

                                if (result)
                                    DialogResult = DialogResult.OK;
                                break;
                            case StorageProviderItemType.Folder:
                                SetWaitState(true);

                                m_txtFilename.Text = null;
                                m_stack.Push(subItem);
                                await SetSelectedItem(subItem);

                                SetWaitState(false);
                                break;
                        }
                    }

                    break;

                default:
                    throw new NotImplementedException();
            }
        }

        private void OnItemSelectionChanged(object sender, ListViewItemSelectionChangedEventArgs e)
        {
            if (e.Item == null) return;

            var item = e.Item.Tag as StorageProviderItem;

            if (item != null && item.Type == StorageProviderItemType.File)
                m_txtFilename.Text = item.Name;

            m_txtUrl.Text = GetResultUri();

        }

        private async void OnFilterChanged(object sender, EventArgs e)
        {
            await UpdateListView();
        }

        private void OnFilenameChanged(object sender, EventArgs e)
        {
            m_txtUrl.Text = GetResultUri();
        }

    }
}