using System.Windows.Input;
using CyberQuest.Models;
using CyberQuest.Services;
using CyberQuest.Views;

namespace CyberQuest.ViewModels;

public partial class HomeViewModel : ObservableObject
{
    private string greeting = $"Hi, {AppSettings.UserName}";
    private int scamsSpotted;
    private int streakDays;
    private ScenarioCategory continueCategory;

    public string Greeting
    {
        get => greeting;
        set => SetProperty(ref greeting, value);
    }

    public int ScamsSpotted
    {
        get => scamsSpotted;
        set => SetProperty(ref scamsSpotted, value);
    }

    public int StreakDays
    {
        get => streakDays;
        set => SetProperty(ref streakDays, value);
    }

    public ScenarioCategory ContinueCategory
    {
        get => continueCategory;
        set => SetProperty(ref continueCategory, value);
    }

    public ICommand ContinueLearningCommand { get; }
    public ICommand BrowseScenariosCommand { get; }
    public ICommand OpenProgressCommand { get; }
    public ICommand OpenLeaderboardCommand { get; }

    public HomeViewModel()
    {
        continueCategory = PickContinueCategory();

        ContinueLearningCommand = new Command(async () =>
            await Shell.Current.GoToAsync($"{nameof(ScenarioPage)}?categoryId={ContinueCategory.Id}"));
        BrowseScenariosCommand = new Command(async () => await Shell.Current.GoToAsync("//ScenariosPage"));
        OpenProgressCommand = new Command(async () => await Shell.Current.GoToAsync(nameof(ProgressPage)));
        OpenLeaderboardCommand = new Command(async () => await Shell.Current.GoToAsync("//LeaderboardPage"));

        Refresh();
    }

    /// <summary>Re-reads saved progress. The page calls this every time it appears.</summary>
    public void Refresh()
    {
        Greeting = $"Hi, {AppSettings.UserName}";
        ScamsSpotted = ProgressService.ScamsSpotted;
        StreakDays = ProgressService.StreakDays();
        ContinueCategory = PickContinueCategory();
    }

    // First category that is not finished yet; otherwise the first one.
    private static ScenarioCategory PickContinueCategory()
    {
        var all = CategoryCatalog.CreateAll();
        return all.FirstOrDefault(c => c.CompletedLessons < c.TotalLessons) ?? all[0];
    }
}
