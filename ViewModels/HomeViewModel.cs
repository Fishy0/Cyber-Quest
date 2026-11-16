using System.Windows.Input;
using CyberQuest.Models;
using CyberQuest.Services;
using CyberQuest.Views;

namespace CyberQuest.ViewModels;

public class HomeViewModel : ObservableObject
{
    private string greeting = $"Hi, {AppSettings.UserName}";
    private int scamsSpotted = 12;
    private int streakDays = 5;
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
    public ICommand OpenLeaderboardCommand { get; }

    public HomeViewModel()
    {
        // For now "continue" is the first category; later, pick the one the user last played.
        continueCategory = CategoryCatalog.CreateAll()[0];

        ContinueLearningCommand = new Command(async () =>
            await Shell.Current.GoToAsync($"{nameof(ScenarioPage)}?categoryId={ContinueCategory.Id}"));
        BrowseScenariosCommand = new Command(async () => await Shell.Current.GoToAsync("//ScenariosPage"));
        OpenLeaderboardCommand = new Command(async () => await Shell.Current.GoToAsync("//LeaderboardPage"));
    }
}
