using CyberQuest.Models;

namespace CyberQuest.Services;

/// <summary>
/// The list of scam categories, shared by the Home and Scenarios pages.
/// Ids must match the CategoryId values used in ScenarioLibrary.
/// </summary>
public static class CategoryCatalog
{
    public static List<ScenarioCategory> CreateAll()
    {
        var categories = new List<ScenarioCategory>
        {
            new() { Id = "phishing", Title = "Phishing emails", Glyph = "✉",
                    Description = "Spot fake emails that try to steal your information.",
                    CompletedLessons = 2 }, // placeholder until progress is saved
            new() { Id = "phone", Title = "Phone scams", Glyph = "☎",
                    Description = "Learn the tricks used by fake officials and callers." },
            new() { Id = "tech", Title = "Tech support scams", Glyph = "💻",
                    Description = "Recognize fake virus warnings and refund calls." },
            new() { Id = "romance", Title = "Romance and lottery scams", Glyph = "♥",
                    Description = "Stay safe from fake admirers and prize winnings." },
        };

        // Lesson totals come straight from the scenarios that exist.
        return categories
            .Select(c => new ScenarioCategory
            {
                Id = c.Id,
                Title = c.Title,
                Glyph = c.Glyph,
                Description = c.Description,
                CompletedLessons = c.CompletedLessons,
                TotalLessons = Math.Max(1, ScenarioLibrary.ForCategory(c.Id).Count)
            })
            .ToList();
    }
}
