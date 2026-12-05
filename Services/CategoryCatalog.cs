using CyberQuest.Models;

namespace CyberQuest.Services;

/// <summary>
/// The list of scam categories, shared by Home, Scenarios and Progress pages.
/// Ids must match the CategoryId values used in ScenarioLibrary.
/// </summary>
public static class CategoryCatalog
{
    private sealed record Definition(string Id, string Title, string Glyph, string Description);

    private static readonly Definition[] Definitions =
    {
        new("phishing", "Phishing emails", "✉", "Spot fake emails that try to steal your information."),
        new("phone", "Phone scams", "☎", "Learn the tricks used by fake officials and callers."),
        new("tech", "Tech support scams", "💻", "Recognize fake virus warnings and refund calls."),
        new("romance", "Romance and lottery scams", "♥", "Stay safe from fake admirers and prize winnings."),
    };

    public static readonly string[] Ids = Definitions.Select(d => d.Id).ToArray();

    public static string TitleFor(string categoryId) =>
        Definitions.FirstOrDefault(d => d.Id == categoryId)?.Title ?? categoryId;

    /// <summary>Fresh category objects with live lesson counts and saved progress.</summary>
    public static List<ScenarioCategory> CreateAll() =>
        Definitions.Select(d => new ScenarioCategory
        {
            Id = d.Id,
            Title = d.Title,
            Glyph = d.Glyph,
            Description = d.Description,
            TotalLessons = Math.Max(1, ScenarioLibrary.ForCategory(d.Id).Count),
            CompletedLessons = ProgressService.CompletedInCategory(d.Id)
        }).ToList();
}
