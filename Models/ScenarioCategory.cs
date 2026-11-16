using System.Windows.Input;

namespace CyberQuest.Models;

public class ScenarioCategory
{
    public required string Id { get; init; }
    public required string Title { get; init; }
    public string Glyph { get; init; } = "";
    public string Description { get; init; } = "";
    public int CompletedLessons { get; set; }
    public int TotalLessons { get; init; } = 1;

    // Assigned by the view model so each button can bind straight to it.
    public ICommand? OpenCommand { get; set; }

    // Home page: "Lesson 3 of 5"
    public string ProgressText =>
        $"Lesson {Math.Min(CompletedLessons + 1, TotalLessons)} of {TotalLessons}";

    // Scenarios page: "Not started" / "2 of 3 done"
    public string StatusText => CompletedLessons == 0
        ? $"{TotalLessons} scenarios · Not started"
        : $"{TotalLessons} scenarios · {CompletedLessons} done";
}
