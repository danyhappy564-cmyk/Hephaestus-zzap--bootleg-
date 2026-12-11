using System.Globalization;
using System.Runtime.InteropServices;

namespace HephaestusClient
{
    /// <summary>Finds the language the game is using and the Windows display language.</summary>
    internal static class LanguageDetector
    {
        /// <summary>
        /// Language the game has actually applied ("kr", "en", ...), or null while the game hasn't applied one yet.
        /// _currentApplicationCulture is empty until the game applies the language from its settings (the public Culture
        /// property is "en" by default even before that, so it can't be trusted). Reads the static _instance field
        /// instead of the Instance property, which would create the manager early.
        /// </summary>
        public static string GameCulture()
        {
            try
            {
                var culture = EFT.LocalizationManager._instance?._currentApplicationCulture;
                return string.IsNullOrEmpty(culture) ? null : culture;
            }
            catch
            {
                return null;
            }
        }

        private static bool? _windowsKorean;

        /// <summary>Windows display language is Korean (checked once).</summary>
        public static bool WindowsKorean()
        {
            if (_windowsKorean.HasValue)
            {
                return _windowsKorean.Value;
            }

            bool korean;
            try
            {
                // LANGID: low 10 bits = primary language, 0x12 = Korean
                korean = (GetUserDefaultUILanguage() & 0x3FF) == 0x12;
            }
            catch
            {
                try
                {
                    korean = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ko"
                             || CultureInfo.InstalledUICulture.TwoLetterISOLanguageName == "ko";
                }
                catch
                {
                    korean = false;
                }
            }

            _windowsKorean = korean;
            return korean;
        }

        [DllImport("kernel32.dll")]
        private static extern ushort GetUserDefaultUILanguage();
    }
}
