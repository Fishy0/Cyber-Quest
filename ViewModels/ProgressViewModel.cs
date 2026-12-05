using System.Collections.ObjectModel;
using System.Windows.Input;
using CyberQuest.Models;
using CyberQuest.Services;
using CyberQuest.Views;

namespace CyberQuest.ViewModels;

public class ProgressViewModel : ObservableObject
{
    private static readonly Color Green = Color.FromArgb("#639922");
    private static readonly Color Blue = Color.FromArgb("#185FA5");
    private static readonly Color Amber = Color.FromArgb("#BA7517");
    private static readonly Color Grey = Color.FromArgb("#B4B2A9");
    private static readonly Color AmberText = Color.FromArgb("#854F0B");
    private static readonly Color GreyText = Color.FromArgb("#4A4A47");

    private bool hasResults;
    private bool isEmpty = true;
    private string overallText = "";
    private double overallProgress;
    private string scoreSubtitle = "";
    private int scamsSpotted;
    private string scenariosDoneText = "";
    private string streakText = "";
    private bool needsPractice;
    private string needsPracticeText = "";
    private string weakestCategoryId = "";

    public bool HasResults { get => hasResults; private set => SetProperty(ref hasResults, value); }

    // True until the player finishes their first scenario.
    public bool IsEmpty { get => isEmpty; private set => SetProperty(ref isEmpty, value); }
    public string OverallText { get => overallText; private set => SetProperty(ref overallText, value); }
    public double OverallProgress { get => overallProgress; private set => SetProperty(ref overallProgress, value); }
    public string ScoreSubtitle { get => scoreSubtitle; private set => SetProperty(ref scoreSubtitle, value); }

    public int ScamsSpotted { get => scamsSpotted; private set => SetProperty(ref scamsSpotted, value); }
    public string ScenariosDoneText { get => scenariosDoneText; private set => SetProperty(ref scenariosDoneText, value); }
    public string StreakText { get => streakText; private set => SetProperty(ref streakText, value); }

    public bool NeedsPractice { get => needsPractice; private set => SetProperty(ref needsPractice, value); }
    public string NeedsPracticeText { get => needsPracticeText; private set => SetProperty(ref needsPracticeText, value); }

    public ObservableCollection<CategoryProgress> Categories { get; } = new();
    public ObservableCollection<RecentResult> Recent { get; } = new();

    public ICommand PracticeCommand { get; }

    public ProgressViewModel()
    {
        PracticeCommand = new Command(async () =>
        {
            if (!string.IsNullOrEmpty(weakestCategoryId))
                await Shell.Current.GoToAsync($"{nameof(ScenarioPage)}?categoryId={weakestCategoryId}");
        });

        Refresh();
    }

    /// <summary>Re-reads saved progress. The page calls this every time it appears.</summary>
    public void Refresh()
    {
        // ----- overall score -----
        var overall = ProgressService.OverallPercent();
        HasResults = overall is not null;
        IsEmpty = !HasResults;
        OverallText = overall is null ? "-" : $"{overall}%";
        OverallProgress = (overall ?? 0) / 100.0;

        var trend = ProgressService.WeekTrend();
        ScoreSubtitle = trend switch
        {
            > 0 => $"Up {trend}% since last week",
            < 0 => $"Down {-trend}% since last week",
            0 => "Same as last week",
            _ => HasResults ? "Keep practicing to see your trend" : "Finish a scenario to get your score"
        };

        // ----- stat cards -----
        ScamsSpotted = ProgressService.ScamsSpotted;
        ScenariosDoneText = $"{ProgressService.ScenariosDone} of {ProgressService.ScenariosTotal}";
        var streak = ProgressService.StreakDays();
        StreakText = streak == 0 ? "No streak" : $"Day {streak}";

        // ----- accuracy by category -----
        Categories.Clear();
        string? weakestId = null;
        int weakestPercent = 101;

        foreach (var id in CategoryCatalog.Ids)
        {
            var percent = ProgressService.CategoryPercent(id);

            if (percent is null)
            {
                Categories.Add(new CategoryProgress
                {
                    Title = CategoryCatalog.TitleFor(id),
                    PercentText = "Not started",
                    Progress = 0,
                    BarColor = Grey,
                    PercentColor = GreyText
                });
                continue;
            }

            if (percent < weakestPercent)
            {
                weakestPercent = percent.Value;
                weakestId = id;
            }

            Categories.Add(new CategoryProgress
            {
                Title = CategoryCatalog.TitleFor(id),
                PercentText = $"{percent}%",
                Progress = percent.Value / 100.0,
                BarColor = percent >= 80 ? Green : percent >= 60 ? Blue : Amber,
                PercentColor = percent >= 60 ? GreyText : AmberText
            });
        }

        // ----- needs practice -----
        if (weakestId is not null && weakestPercent < 80)
        {
            weakestCategoryId = weakestId;
            NeedsPracticeText = $"{CategoryCatalog.TitleFor(weakestId)} are the hardest for you right now.";
            NeedsPractice = true;
        }
        else
        {
            weakestCategoryId = "";
            NeedsPractice = false;
        }

        // ----- recent results -----
        Recent.Clear();
        foreach (var session in ProgressService.RecentSessions(5))
        {
            var good = session.Total > 0 && (double)session.Correct / session.Total >= 0.7;
            Recent.Add(new RecentResult
            {
                Title = CategoryCatalog.TitleFor(session.CategoryId),
                WhenText = DescribeDate(session.Date),
                ScoreText = $"{session.Correct} of {session.Total}",
                BadgeBackground = Color.FromArgb(good ? "#EAF3DE" : "#FAEEDA"),
                BadgeTextColor = Color.FromArgb(good ? "#27500A" : "#633806")
            });
        }
    }

    private static string DescribeDate(DateTime date)
    {
        var days = (DateTime.Now.Date - date.Date).Days;
        return days switch
        {
            <= 0 => "Today",
            1 => "Yesterday",
            < 7 => $"{days} days ago",
            _ => date.ToString("MMM d")
        };
    }
}
