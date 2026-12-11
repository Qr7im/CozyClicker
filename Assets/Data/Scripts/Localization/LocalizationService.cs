using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameLocalization
{
    public class LocalizationService : ILocalizationService
    {
        private readonly LocalizationConfig _config;
        private readonly Dictionary<string, Dictionary<string, string>> _values = new();
        private const string LanguageKey = "game_language";
        private bool _isBuilt;

        public IReadOnlyList<string> AvailableLanguages => _config?.AvailableLanguages ?? Array.Empty<string>();
        public string CurrentLanguage => _config?.CurrentLanguage ?? "ar";

        public LocalizationService(LocalizationConfig config)
        {
            _config = config;
            ApplySavedLanguage();
            Rebuild();
        }

        public void SetLanguage(string language)
        {
            if (_config == null || string.IsNullOrWhiteSpace(language))
            {
                return;
            }

            string normalizedLanguage = NormalizeLanguage(language);
            if (string.Equals(CurrentLanguage, normalizedLanguage, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            _config.SetCurrentLanguage(normalizedLanguage);
            PlayerPrefs.SetString(LanguageKey, normalizedLanguage);
            PlayerPrefs.Save();

        }

        public string Localize(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return key ?? string.Empty;
            }

            EnsureBuilt();

            if (_values.TryGetValue(key, out var translations))
            {
                if (translations.TryGetValue(CurrentLanguage, out string value) && !string.IsNullOrEmpty(value))
                {
                    return ArabicTextFixer.Fix(value);
                }

                string defaultLanguage = _config?.DefaultLanguage ?? CurrentLanguage;
                if (translations.TryGetValue(defaultLanguage, out value) && !string.IsNullOrEmpty(value))
                {
                    return ArabicTextFixer.Fix(value);
                }
            }

            if (TryRebuildAndLocalize(key, out string rebuiltValue))
            {
                return ArabicTextFixer.Fix(rebuiltValue);
            }

            if (!_values.ContainsKey(key))
            {
                Debug.LogWarning($"key <color=red>{key}</color> is not in Dictionary!");
            }

            return key;
        }

        public string Format(string key, params object[] args)
        {
            string format = Localize(key);
            return args == null || args.Length == 0 ? format : string.Format(format, args);
        }

        private void Rebuild()
        {
            _values.Clear();

            var entries = _config?.Entries;
            if (entries == null)
            {
                _isBuilt = true;
                return;
            }

            foreach (var entry in entries)
            {
                if (entry == null || string.IsNullOrEmpty(entry.Key))
                {
                    continue;
                }

                if (!_values.TryGetValue(entry.Key, out var translations))
                {
                    translations = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    _values.Add(entry.Key, translations);
                }

                var values = entry.Values;
                if (values == null)
                {
                    continue;
                }

                foreach (var value in values)
                {
                    if (value == null || string.IsNullOrEmpty(value.Language))
                    {
                        continue;
                    }

                    translations[value.Language] = value.Text;
                }
            }

            _isBuilt = true;
        }

        private void ApplySavedLanguage()
        {
            if (_config == null)
            {
                return;
            }

            string savedLanguage = PlayerPrefs.GetString(LanguageKey, string.Empty);
            if (!string.IsNullOrWhiteSpace(savedLanguage))
            {
                string normalizedLanguage = NormalizeLanguage(savedLanguage);
                _config.SetCurrentLanguage(normalizedLanguage);

                return;
            }

            // Arabic is the default language of this offline build.
            _config.SetCurrentLanguage("ar");
        }

        private static string NormalizeLanguage(string language)
        {
            string normalized = language.Trim().ToLowerInvariant();
            return normalized == "us" || normalized == "as" || normalized == "ai" ? "en" : normalized;
        }

        private void EnsureBuilt()
        {
            if (_isBuilt && _values.Count > 0)
            {
                return;
            }

            Rebuild();
        }

        private bool TryRebuildAndLocalize(string key, out string value)
        {
            value = null;
            Rebuild();

            if (!_values.TryGetValue(key, out var translations))
            {
                return false;
            }

            if (translations.TryGetValue(CurrentLanguage, out value) && !string.IsNullOrEmpty(value))
            {
                return true;
            }

            string defaultLanguage = _config?.DefaultLanguage ?? CurrentLanguage;
            return translations.TryGetValue(defaultLanguage, out value) && !string.IsNullOrEmpty(value);
        }
    }
}
