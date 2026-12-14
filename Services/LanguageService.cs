using System.Windows;

namespace FlowRoute.Services;

public sealed class LanguageService
{
    private const string RussianDictionary = "Resources/Strings.ru.xaml";
    private const string EnglishDictionary = "Resources/Strings.en.xaml";

    public static LanguageService Instance { get; } = new();

    public event EventHandler? LanguageChanged;

    public string CurrentLanguage { get; private set; } = "ru";

    private LanguageService()
    {
    }

    public void ApplyLanguage(string languageCode)
    {
        if (string.IsNullOrWhiteSpace(languageCode)) languageCode = "ru";
        languageCode = languageCode.ToLowerInvariant();

        var source = languageCode == "en" ? EnglishDictionary : RussianDictionary;
        var dictionary = new ResourceDictionary
        {
            Source = new Uri($"pack://application:,,,/{source}", UriKind.Absolute)
        };

        var resources = Application.Current?.Resources;
        if (resources is null) return;

        var existing = resources.MergedDictionaries
            .FirstOrDefault(d =>
                d.Source is not null &&
                (d.Source.OriginalString.EndsWith(RussianDictionary, StringComparison.OrdinalIgnoreCase) ||
                 d.Source.OriginalString.EndsWith(EnglishDictionary, StringComparison.OrdinalIgnoreCase)));

        if (existing is not null)
        {
            var index = resources.MergedDictionaries.IndexOf(existing);
            resources.MergedDictionaries[index] = dictionary;
        }
        else
        {
            resources.MergedDictionaries.Add(dictionary);
        }

        CurrentLanguage = languageCode == "en" ? "en" : "ru";
        LanguageChanged?.Invoke(this, EventArgs.Empty);
    }

    public string Get(string key)
    {
        var value = Application.Current?.TryFindResource(key);
        return value?.ToString() ?? key;
    }
}