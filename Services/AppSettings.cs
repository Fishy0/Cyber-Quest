namespace CyberQuest.Services;

public static class AppSettings
{
    public static bool AudioNarration
    {
        get => Preferences.Get(nameof(AudioNarration), true);
        set => Preferences.Set(nameof(AudioNarration), value);
    }

    public static string UserName
    {
        get => Preferences.Get(nameof(UserName), "Margaret");
        set => Preferences.Set(nameof(UserName), value);
    }
}
