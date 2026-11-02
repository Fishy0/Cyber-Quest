using CyberQuest.Services;
using CyberQuest.Views;

namespace CyberQuest;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Pages reached by pushing (not part of the tab bar or drawer)
        Routing.RegisterRoute(nameof(ScenarioPage), typeof(ScenarioPage));

        ProfileNameLabel.Text = AppSettings.UserName;
        AudioSwitch.IsToggled = AppSettings.AudioNarration;
    }

    private void OnAudioToggled(object? sender, ToggledEventArgs e)
        => AppSettings.AudioNarration = e.Value;
}
