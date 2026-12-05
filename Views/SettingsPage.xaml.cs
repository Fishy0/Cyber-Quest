using CyberQuest.Services;

namespace CyberQuest.Views;

public partial class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        AudioSwitch.IsToggled = AppSettings.AudioNarration;
    }

    private void OnAudioToggled(object? sender, ToggledEventArgs e)
        => AppSettings.AudioNarration = e.Value;

    private async void OnResetProgressClicked(object? sender, EventArgs e)
    {
        var confirmed = await DisplayAlert(
            "Reset progress",
            "This will erase your scores, streak and completed scenarios. Continue?",
            "Erase",
            "Cancel");

        if (!confirmed) return;

        ProgressService.Reset();
        await DisplayAlert("Done", "Your progress has been reset.", "OK");
    }
}
