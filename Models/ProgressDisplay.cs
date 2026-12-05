namespace CyberQuest.Models;

/// <summary>One bar in "How you do by scam type".</summary>
public class CategoryProgress
{
    public required string Title { get; init; }
    public required string PercentText { get; init; }   // "90%" or "Not started"
    public double Progress { get; init; }                // 0 to 1 for the bar
    public required Color BarColor { get; init; }
    public required Color PercentColor { get; init; }
}

/// <summary>One row in "Recent results".</summary>
public class RecentResult
{
    public required string Title { get; init; }
    public required string WhenText { get; init; }
    public required string ScoreText { get; init; }      // "3 of 3"
    public required Color BadgeBackground { get; init; }
    public required Color BadgeTextColor { get; init; }
}
