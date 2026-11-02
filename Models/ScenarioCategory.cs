using System.Windows.Input;

namespace CyberQuest.Models;

public class ScenarioCategory
{
    public required string Id { get; init; }
    public required string Title { get; init; }
    public int CompletedLessons { get; set; }
    public int TotalLessons { get; init; } = 5;

    // Assigned by the view model so each button can bind straight to it.
    public ICommand? OpenCommand { get; set; }

    public string ProgressText =>
        $"Lesson {Math.Min(CompletedLessons + 1, TotalLessons)} of {TotalLessons}";
}
