namespace ContextMenuCustomApp.Common
{
    public partial class AppLang
    {

        //menu editor
        public string MenuEditorNotSaved { get; set; } = "Menu has not been saved";
        public string MenuEditorNotSelected { get; set; } = "No menu selected";
        public string MenuEditorDeleteConfirm { get; set; } = "Delete menu?";
        public string MenuEditorCopyToClipboardSuccess { get; set; } = "Copied to clipboard successfully";
        public string MenuEditorCopyFromClipboardSuccess { get; set; } = "Pasted from clipboard successfully";
        public string MenuEditorClipboardTextEmpty { get; set; } = "Clipboard is empty";

        //shell nav
        public string ShellNavMenu { get; set; } = "Menus";

        //setting about
        public string SettingAbout { get; set; } = "About";
        public string SettingAboutVersion { get; set; } = "Version";
        public string SettingAboutSystem { get; set; } = "System";
        public string SettingAboutAuthor { get; set; } = "ikas@2024";
        public string SettingAboutHelp { get; set; } = "Wiki";
        public string SettingAboutIssue { get; set; } = "Issue";
        public string SettingAboutChangeLog { get; set; } = "ChangeLog";
        public string SettingAboutPrivacy { get; set; } = "Privacy";

        //setting style
        public string SettingStyleGroup { get; set; } = "Style";
        public string SettingStyleTheme { get; set; } = "Theme";
        public string SettingStyleThemeAuto { get; set; } = "Auto";
        public string SettingStyleThemeDark { get; set; } = "Dark";
        public string SettingStyleThemeLight { get; set; } = "Light";

        //setting menu
        public string SettingMenuGroup { get; set; } = "Menu";
        public string SettingMenuTitle { get; set; } = "Menu Title";
        public string SettingMenuTitleInputTip { get; set; } = "Menu Title";

        //setting icon
        public string SettingMenuIcon { get; set; } = "Menu Icon";
        public string SettingMenuIconPathOpenTip { get; set; } = "Open";
        public string SettingMenuIconLightInputTip { get; set; } = "Icon path For Light theme";
        public string SettingMenuIconDarkInputTip { get; set; } = "Icon path For Dark theme";

        //setting language
        public string SettingLanguagesGroup { get; set; } = "Languages";
        public string SettingLanguages { get; set; } = "App Language";
        public string SettingLanguagesHelp { get; set; } = "How To Add Custom Languages";
        public string SettingLanguagesShare { get; set; } = "Share or Download Languages";
        public string SettingLanguagesReloadTip { get; set; } = "Reload Custom Languages";
        public string SettingLanguagesExportTip { get; set; } = "Export Current Language";
        public string SettingLanguagesImportTip { get; set; } = "Import Language";
        public string SettingLanguagesFolderOpenTip { get; set; } = "Open Languages Folder";
        public string SettingLanguagesEnableRtl { get; set; } = "Enable RTL";
        public string SettingLanguagesFileFormatError { get; set; } = "Language file format is not JSON";
        public string SettingLanguagesParseError { get; set; } = "Language file parse error: ";

        //setting data
        public string SettingDataGroup { get; set; } = "Data";
        public string SettingEnableDebug { get; set; } = "Enable Debug";
        public string SettingEnableDebugTip { get; set; } = "Enable debug log, use DebugView to view logs";
        public string SettingEnableDebugHelp { get; set; } = "Wiki";
        public string SettingDataTitle { get; set; } = "App Data";
        public string SettingDataButton { get; set; } = "Open Data Folder";
        public string SettingDataButtonTip { get; set; } = "Open Data Folder";

        //setting app
        public string SettingOther { get; set; } = "Other";
        public string SettingOtherRestart { get; set; } = "Restart App";

        //update tip
        public string UpdateTipTitle { get; } = "V5.8";
        public string UpdateTipCloseButton { get; set; } = "Close";
        public string UpdateTip1 { get; } = "ChangeLog";
        public string UpdateTip1Content { get; } = "1. Refactor to support menu package builder.\r\n2. Add support for multiple-files match rule.\r\n3. Support running as administrator.\r\n4. Other fixes.";
        public string UpdateTip2 { get; set; } = "Tips";
        public string UpdateTip2Content { get; set; } = "1. Restart explorer after update if no menu";

        //win11 shell menu
        public string MenuExtensionsNavLabel { get; set; } = "Manage";
        public string MenuExtensionsTitle { get; set; } = "Manage Context Menus";
        public string MenuExtensionsRefreshButton { get; set; } = "Refresh";
        public string MenuExtensionsFilterPlaceholder { get; set; } = "Filter by name, CLSID or package...";
        public string MenuExtensionsBlockLabel { get; set; } = "Block";
        public string MenuExtensionsBlockedOn { get; set; } = "Blocked";
        public string MenuExtensionsBlockedOff { get; set; } = "Enabled";
        public string MenuExtensionsStatusLoaded { get; set; } = "Loaded {0} item(s) from {1} package(s).";
        public string MenuExtensionsStatusLoadFailed { get; set; } = "Failed to load: {0}";
        public string MenuExtensionsStatusSetBlockedFailed { get; set; } = "Failed to update blocked state: {0}";
        public string MenuExtensionsStatusAdminRequired { get; set; } = "Administrator privileges are required to modify shell extension block state.";
        public string MenuExtensionsOpenAppLabel { get; set; } = "Open app";
        public string MenuExtensionsOpenFolderLabel { get; set; } = "Open install folder";
        public string MenuExtensionsEnableLabel { get; set; } = "Enable";
        public string MenuExtensionsDisableLabel { get; set; } = "Disable";
    }
}
