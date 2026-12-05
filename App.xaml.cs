namespace CyberQuest;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    // .NET 9: Application.MainPage is obsolete; create the window here instead. Note: Used Claude for that.
    protected override Window CreateWindow(IActivationState? activationState)
        => new Window(new AppShell());
}
