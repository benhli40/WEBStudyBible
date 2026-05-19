using WEBStudyBible.Models;

namespace WEBStudyBible.Services
{
    public static class SettingsService
    {
        private static AppSettings currentSettings =
            SettingsStorageService.LoadSettings();

        public static AppSettings GetSettings()
        {
            return currentSettings;
        }

        public static void SaveSettings(AppSettings settings)
        {
            currentSettings = settings;
            SettingsStorageService.SaveSettings(currentSettings);
        }

        public static void ResetDefaults()
        {
            currentSettings = new AppSettings();
            SettingsStorageService.SaveSettings(currentSettings);
        }

        public static string GetStoragePath()
        {
            return SettingsStorageService.GetStoragePath();
        }
    }
}