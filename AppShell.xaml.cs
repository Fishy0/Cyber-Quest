using CyberQuest.Views;

namespace CyberQuest;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Pages opened by pushing on top of a tab (they get a back arrow).
        Routing.RegisterRoute(nameof(ScenarioPage), typeof(ScenarioPage));
        Routing.RegisterRoute(nameof(ProgressPage), typeof(ProgressPage));
    }
}
