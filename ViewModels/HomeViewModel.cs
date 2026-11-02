using System.Collections.ObjectModel;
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

    public ObservableCollection<ScenarioCategory> Categories { get; } = new()
    {
        new() { Id = "phishing", Title = "Phishing emails",         CompletedLessons = 2 },
        new() { Id = "phone",    Title = "Phone scam scenarios" },
        new() { Id = "tech",     Title = "Tech support scams" },
        new() { Id = "romance",  Title = "Romance and lottery scams" },
    };

    public ICommand ContinueLearningCommand { get; }
    public ICommand OpenLeaderboardCommand { get; }

    public HomeViewModel()
    {
        foreach (var category in Categories)
        {
            var id = category.Id;
            category.OpenCommand = new Command(async () => await OpenCategoryAsync(id));
        }

        continueCategory = Categories[0];

        ContinueLearningCommand = new Command(async () => await OpenCategoryAsync(ContinueCategory.Id));
        OpenLeaderboardCommand = new Command(async () => await Shell.Current.GoToAsync("//LeaderboardPage"));
    }

    private static Task OpenCategoryAsync(string categoryId) =>
        Shell.Current.GoToAsync($"{nameof(ScenarioPage)}?categoryId={categoryId}");
}
