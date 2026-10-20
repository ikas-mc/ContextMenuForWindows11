using ContextMenuCustomApp.Service.Common.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using Windows.Storage;

#if ContextMenuBuilder
using AppContext = ContextMenuBuilder.AppContext;
#endif

namespace ContextMenuCustomApp.Service.Menu
{
    public class MenuService
    {
        private static readonly char[] InvalidFileNameChars = Path.GetInvalidFileNameChars();

        private readonly StorageFolder _menusFolder;

        public static async Task<StorageFolder> CreateDefualtMenusFolderAsync()
        {
            var menusFolderName = "custom_commands";
            var storageItem = await ApplicationData.Current.LocalFolder.TryGetItemAsync(menusFolderName);
            if (storageItem is StorageFolder storageFolder)
            {
                return storageFolder;
            }

            if (storageItem is StorageFile storageFile)
            {
                await storageFile.RenameAsync(storageFile.Name, NameCollisionOption.GenerateUniqueName);
            }

            return await ApplicationData.Current.LocalFolder.CreateFolderAsync(menusFolderName, CreationCollisionOption.OpenIfExists);
        }

        public MenuService(StorageFolder menusFolder)
        {
            _menusFolder = menusFolder;
        }

        public async Task<List<MenuItem>> QueryAllAsync()
        {
            var files = await _menusFolder.GetFilesAsync();
            var result = new List<MenuItem>(files.Count);
            foreach (var file in files)
            {
                if (!(IsEnabled(file) || IsDisabled(file)))
                {
                    continue;
                }

                var content = await FileIO.ReadTextAsync(file);
                try
                {
                    var item = ConvertMenuFromJson(content);
                    item.File = file;
                    item.Enabled = IsEnabled(item);
                    result.Add(item);
                }
                catch (Exception e)
                {
                    var item = new MenuItem
                    {
                        Title = AppContext.AppLang.MenuEditorErrorConfigFile + file.Name,
                        File = file
                    };
                    result.Add(item);
                    Debug.WriteLine(e.StackTrace);
                }
            }

            result.Sort((l, r) => l.Index.CompareTo(r.Index));
            return result;
        }

        private async Task<StorageFile> CreateMenuFileAsync(string name)
        {
            if (IsInvalidFileName(name))
            {
                name = ReplaceInvalidFileNameChars(name);
            }
            return await _menusFolder.CreateFileAsync(name, CreationCollisionOption.GenerateUniqueName);
        }

        public async Task SaveAsync(MenuItem item)
        {
            if (null == item)
            {
                throw new Exception(AppContext.AppLang.MenuEditorErrorMenuIsNull);
            }

            var (result, message) = CheckMenu(item);
            if (!result)
            {
                throw new Exception(message);
            }

            var menuFile = item.File;
            if (menuFile == null)
            {
                var fileName = $"{item.Title}.json";
                menuFile = await CreateMenuFileAsync(fileName);
                item.Enabled = true;
            }

            var content = ConvertMenuToJson(item, true);
            await FileIO.WriteTextAsync(menuFile, content);
            item.File = menuFile;
        }

        public async Task<MenuItem> ReadAsync(StorageFile menuFile)
        {
            if (null == menuFile)
            {
                throw new Exception(AppContext.AppLang.MenuEditorErrorFileIsNull);
            }

            var content = await FileIO.ReadTextAsync(menuFile);
            try
            {
                var item = ConvertMenuFromJson(content);
                item.File = menuFile;
                item.Enabled = IsEnabled(item);
                return item;
            }
            catch (Exception e)
            {
                throw new Exception(AppContext.AppLang.MenuEditorErrorReadFile, e);
            }
        }

        public async Task<bool> CheckChangesAsync(MenuItem item)
        {
            var file = item?.File;
            if (file == null)
            {
                return false;
            }

            var savedItem = await ReadAsync(file);
            var same = item.IsEqualMenu(savedItem);
            return !same;
        }

        public async Task SaveAllOrdersAsync(List<MenuItem> items)
        {
            for (int i = 0; i < items.Count; i++)
            {
                var item = items[i];
                if (item.File == null)
                {
                    continue;
                }

                item.Index = i * 10;
                await SaveAsync(item);
            }
        }

        public async Task<StorageFile> RenameMenuFile(MenuItem item, string name)
        {
            if (null == item)
            {
                throw new Exception(AppContext.AppLang.MenuEditorErrorMenuIsNull);
            }
            if (string.IsNullOrEmpty(name))
            {
                throw new Exception(AppContext.AppLang.MenuEditorErrorNewNameEmpty);
            }

            var file = (item?.File) ?? throw new Exception(AppContext.AppLang.MenuEditorErrorFileIsNull);

            if (IsInvalidFileName(name))
            {
                throw new Exception(AppContext.AppLang.MenuEditorErrorNewNameInvalid);
            }
            await file.RenameAsync(name, NameCollisionOption.GenerateUniqueName);
            return file;
        }

        public async Task DeleteAsync(MenuItem item)
        {
            if (null == item)
            {
                throw new Exception(AppContext.AppLang.MenuEditorErrorMenuIsNull);
            }

            var menuFile = item.File;
            if (null != menuFile)
            {
                await menuFile.DeleteAsync();
            }
        }

        public bool IsEnabled(MenuItem item)
        {
            if (null == item)
            {
                throw new Exception(AppContext.AppLang.MenuEditorErrorMenuIsNull);
            }

            //TODO
            if (item.File == null)
            {
                return true;
            }

            return IsEnabled(item.File);
        }

        private bool IsEnabled(StorageFile file)
        {
            if (null == file)
            {
                throw new Exception(AppContext.AppLang.MenuEditorErrorFileIsNull);
            }
            return file.Name.EndsWith(".json", StringComparison.OrdinalIgnoreCase) == true;
        }

        private bool IsDisabled(StorageFile file)
        {
            if (null == file)
            {
                throw new Exception(AppContext.AppLang.MenuEditorErrorFileIsNull);
            }
            return file.Name.EndsWith(".json.disabled", StringComparison.OrdinalIgnoreCase) == true;
        }

        public async Task<StorageFile> EnableAsync(MenuItem item, bool enabled)
        {
            if (null == item)
            {
                throw new Exception(AppContext.AppLang.MenuEditorErrorMenuIsNull);
            }

            var file = (item?.File) ?? throw new Exception(AppContext.AppLang.MenuEditorErrorFileIsNull);

            var fileName = file.Name;
            if (enabled && IsDisabled(file))
            {
                fileName = Path.GetFileNameWithoutExtension(fileName);
            }
            else if (!enabled && IsEnabled(file))
            {
                fileName += ".disabled";
            }

            if (file.Name != fileName)
            {
                await file.RenameAsync(fileName, NameCollisionOption.FailIfExists);
            }

            return file;
        }

        public async Task BuildToCacheAsync()
        {
            var files = await _menusFolder.GetFilesAsync();

            var menus = ApplicationData.Current.LocalSettings.CreateContainer("menus", ApplicationDataCreateDisposition.Always).Values;
            menus.Clear();

            for (var i = 0; i < files.Count; i++)
            {
                var file = files[i];
                if (!IsEnabled(file))
                {
                    continue;
                }
                var content = await FileIO.ReadTextAsync(file);
                menus[i.ToString()] = content;
            }
        }

        public void ClearCache()
        {
            var menus = ApplicationData.Current.LocalSettings.CreateContainer("menus", ApplicationDataCreateDisposition.Always).Values;
            menus.Clear();
        }

        public MenuItem ConvertMenuFromJson(string content)
        {
            var menu = JsonUtil.Deserialize<MenuItem>(content);

            //update from old version v3.6
            if (menu.AcceptFileFlag == (int)FileMatchFlagEnum.None && menu.AcceptFile)
            {
                menu.AcceptFileFlag = (int)FileMatchFlagEnum.Ext;
            }

            //update from old version v3.8
            if (menu.AcceptDirectoryFlag == (int)DirectoryMatchFlagEnum.None && menu.AcceptDirectory)
            {
                menu.AcceptDirectoryFlag = (int)DirectoryMatchFlagEnum.Directory |
                                           (int)DirectoryMatchFlagEnum.Background |
                                           (int)DirectoryMatchFlagEnum.Desktop;
            }

            return menu;
        }

        public string ConvertMenuToJson(MenuItem content, bool indented = false)
        {
            var json = JsonUtil.Serialize(content, indented);
            return json;
        }

        private (bool, string) CheckMenu(MenuItem content)
        {
            if (string.IsNullOrEmpty(content.Title))
            {
                return (false, AppContext.AppLang.MenuEditorErrorTitleEmpty);
            }

            if (string.IsNullOrEmpty(content.Exe))
            {
                return (false, AppContext.AppLang.MenuEditorErrorExeEmpty);
            }

            return (true, string.Empty);
        }

        public IStorageFolder GetMenusFolder()
        {
            return _menusFolder;
        }

        public static bool IsInvalidFileName(string fileName)
        {
            return fileName.IndexOfAny(InvalidFileNameChars) >= 0;
        }

        public static string ReplaceInvalidFileNameChars(string name, char replacement = '_')
        {
            char[] chars = name.ToCharArray();
            for (int i = 0; i < chars.Length; i++)
            {
                if (Array.IndexOf(InvalidFileNameChars, chars[i]) >= 0)
                {
                    chars[i] = replacement;
                }
            }
            return new string(chars);
        }
    }
}