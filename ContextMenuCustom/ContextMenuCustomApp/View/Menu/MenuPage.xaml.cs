using ContextMenuCustomApp.Service.Menu;
using ContextMenuCustomApp.View.Common;
using ContextMenuCustomApp.View.Setting;
using System;
using System.Linq;
using Windows.ApplicationModel.DataTransfer;
using Windows.System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Navigation;

namespace ContextMenuCustomApp.View.Menu
{
    public sealed partial class MenuPage
    {
        private readonly MenuPageViewModel _viewModel;

        public MenuPage()
        {
            NavigationCacheMode = NavigationCacheMode.Required;
            InitializeComponent();
            _viewModel = new MenuPageViewModel(AppContext.GetService<MenuService>(), false);
            this.RegisterMessageHandler(_viewModel);
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            if (e.NavigationMode == NavigationMode.New)
            {
                _ = _viewModel.LoadAsync();
            }

            var enableDragSort = _viewModel.AppSetting.EnableDragSort;
            CommandList.AllowDrop = enableDragSort;
            CommandList.CanDragItems = enableDragSort;
            CommandList.CanReorderItems = enableDragSort;
        }

        private async void Refresh_Click(object sender, RoutedEventArgs e)
        {
            var selectedItem = CommandList.SelectedItem as MenuItem;
            await _viewModel.LoadAsync();
            if (null != selectedItem?.File)
            {
                CommandList.SelectedItem = _viewModel.MenuItems.FirstOrDefault(item => Equals(selectedItem.File.Path, item.File.Path));
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var item = _viewModel.CreateMenu();
            CommandList.SelectedItem = item;
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            if (GetSeletedMenu(true, out MenuItem menuItem))
            {
                await _viewModel.SaveAsync(menuItem);
                if (null != menuItem.File)
                {
                    CommandList.SelectedItem = _viewModel.MenuItems.FirstOrDefault(menu => Equals(menuItem.File.Path, menu.File.Path));
                }
            }
        }

        private async void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (GetSeletedMenu(true, out MenuItem menuItem))
            {
                var appLang = _viewModel.AppLang;
                var result = await Alert.ChooseAsync(appLang.MenuEditorDeleteConfirm, appLang.CommonWarning, appLang.CommonOk, appLang.CommonCancel);
                if (result)
                {
                    await _viewModel.DeleteAsync(menuItem);
                }
            }
        }

        private async void Open_Folder_Click(object sender, RoutedEventArgs e)
        {
            await _viewModel.OpenMenusFolderAsync();
        }

        private async void Open_Click(object sender, RoutedEventArgs e)
        {
            if (GetSeletedMenu(true, out MenuItem menuItem))
            {
                await _viewModel.OpenMenuFileAsync(menuItem);
            }
        }

        private async void Rename_Click(object sender, RoutedEventArgs e)
        {
            if (GetSeletedMenu(true, out MenuItem menuItem))
            {
                var file = menuItem.File;
                if (file == null)
                {
                    this.ShowMessage(_viewModel.AppLang.MenuEditorNotSaved, MessageType.Warning);
                    return;
                }

                var dialog = new MenuFileRenameDialog(menuItem);
                (bool result, string name) = await dialog.ShowAsync();
                if (result)
                {
                    await _viewModel.RenameMenuFile(menuItem, name);
                }
            }
        }

        private async void CommandList_DragItemsCompleted(ListViewBase sender, DragItemsCompletedEventArgs args)
        {
            if (!_viewModel.AppSetting.EnableDragSort)
            {
                return;
            }

            if (args.DropResult != DataPackageOperation.Move)
            {
                return;
            }

            if (args.Items.FirstOrDefault() is MenuItem menuItem)
            {
                CommandList.AllowDrop = false;
                CommandList.CanDragItems = false;
                CommandList.CanReorderItems = false;

                CommandList.SelectedItem = menuItem;

                try
                {
                    await _viewModel.SaveAllOrdersAsync();
                }
                finally
                {
                    CommandList.AllowDrop = _viewModel.AppSetting.EnableDragSort;
                    CommandList.CanDragItems = _viewModel.AppSetting.EnableDragSort;
                    CommandList.CanReorderItems = _viewModel.AppSetting.EnableDragSort;
                }
            }
        }

        private void OpenSetting_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(SettingPage));
        }

        private void OpenHelp_Click(object sender, RoutedEventArgs e)
        {
            _ = Launcher.LaunchUriAsync(new Uri("https://github.com/ikas-mc/ContextMenuForWindows11/wiki"));
        }

        private async void Reset_Menu_Click(object sender, RoutedEventArgs e)
        {
            if (GetSeletedMenu(true, out MenuItem menuItem) && menuItem.File != null)
            {
                var hasChanges = await _viewModel.CheckChangesAsync(menuItem);
                if (hasChanges == null)
                {
                    return;
                }

                if (hasChanges == true)
                {
                    var result = await Alert.ChooseAsync(_viewModel.AppLang.MenuResetConfirm, _viewModel.AppLang.CommonWarning, _viewModel.AppLang.CommonOk, _viewModel.AppLang.CommonCancel, ContentDialogButton.Close);
                    if (result)
                    {
                        await _viewModel.RefreshMenuAsync(menuItem);
                    }
                }
                else
                {
                    await _viewModel.RefreshMenuAsync(menuItem);
                }
            }
        }

        private async void CopyToClipboard_Click(object sender, RoutedEventArgs e)
        {
            if (GetSeletedMenu(true, out MenuItem menuItem))
            {
                var json = await _viewModel.ToJson(menuItem, true);
                if (string.IsNullOrEmpty(json))
                {
                    return;
                }

                var dataPackage = new DataPackage
                {
                    RequestedOperation = DataPackageOperation.Copy
                };
                dataPackage.SetText(json);
                Clipboard.SetContent(dataPackage);
                this.ShowMessage(_viewModel.AppLang.MenuEditorCopyToClipboardSuccess, MessageType.Success);
            }

        }


        //TODO refactor
        private async void CopyFromClipboard_Click(object sender, RoutedEventArgs e)
        {
            if (GetSeletedMenu(true, out MenuItem menuItem))
            {
                var json = string.Empty;
                DataPackageView dataPackageView = Clipboard.GetContent();
                if (dataPackageView.Contains(StandardDataFormats.Text))
                {
                    json = await dataPackageView.GetTextAsync();
                }

                if (string.IsNullOrEmpty(json))
                {
                    this.ShowMessage(_viewModel.AppLang.MenuEditorClipboardTextEmpty, MessageType.Warning);
                    return;
                }

                //bad
                if (await _viewModel.UpdateMenuFromJson(menuItem, json))
                {
                    this.ShowMessage(_viewModel.AppLang.MenuEditorCopyFromClipboardSuccess, MessageType.Success);
                }
            }
        }

        private bool GetSeletedMenu(bool showWarnning, out MenuItem selectedMenuItem)
        {
            if (CommandList.SelectedItem is MenuItem menuItem)
            {
                selectedMenuItem = menuItem;
                return true;
            }

            if (showWarnning)
            {
                this.ShowMessage(_viewModel.AppLang.MenuEditorNotSelected, MessageType.Warning);
            }

            selectedMenuItem = null;
            return false;
        }

        private async void Enable_Click(object sender, RoutedEventArgs e)
        {
            if (GetSeletedMenu(true, out MenuItem menuItem))
            {
                var file = menuItem.File;
                if (file == null)
                {
                    this.ShowMessage(_viewModel.AppLang.MenuEditorNotSaved, MessageType.Warning);
                    return;
                }
                await _viewModel.EnableMenuFile(menuItem, !menuItem.Enabled);
            }
        }
    }
}
