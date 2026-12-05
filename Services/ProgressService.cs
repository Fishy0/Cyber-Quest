using System.Text.Json;
using CyberQuest.Models;

namespace CyberQuest.Services;

/// <summary>
/// Saves and reads the player's progress on the device (Preferences + JSON).
/// To move to Firebase later, keep these method names and change only what is inside.
/// </summary>
public static class ProgressService
{
    private const string Key = "progress.v1";
    private static ProgressData? data;

    private static ProgressData Data => data ??= Load();

    private static ProgressData Load()
    {
        try
        {
            var json = Preferences.Get(Key, "");
            if (!string.IsNullOrEmpty(json))
                return JsonSerializer.Deserialize<ProgressData>(json) ?? new ProgressData();
        }
        catch (Exception)
        {
            // Corrupt or unreadable data: start fresh rather than crash.
        }
        return new ProgressData();
    }

    private static void Save()
    {
        try { Preferences.Set(Key, JsonSerializer.Serialize(Data)); }
        catch (Exception) { /* progress is nice to have; never crash a lesson */ }
    }

    // ---------- writing ----------

    /// <summary>Call after every answer.</summary>
    public static void RecordAnswer(string scenarioId, bool correct, bool wasScam)
    {
        if (!Data.CompletedScenarioIds.Contains(scenarioId))
            Data.CompletedScenarioIds.Add(scenarioId);

        if (correct && wasScam)
            Data.ScamsSpotted++;

        Save();
    }

    /// <summary>Call when the player reaches the results screen of a category.</summary>
    public static void RecordSession(string categoryId, int correct, int total)
    {
        if (total <= 0) return;

        Data.Sessions.Add(new SessionResult
        {
            CategoryId = categoryId,
            Correct = correct,
            Total = total,
            Date = DateTime.Now
        });

        // Keep the file small.
        if (Data.Sessions.Count > 100)
            Data.Sessions.RemoveRange(0, Data.Sessions.Count - 100);

        Save();
    }

    /// <summary>Wipes everything (handy while testing).</summary>
    public static void Reset()
    {
        data = new ProgressData();
        Save();
    }

    // ---------- reading ----------

    public static int ScamsSpotted => Data.ScamsSpotted;

    public static int CompletedInCategory(string categoryId) =>
        ScenarioLibrary.ForCategory(categoryId).Count(s => Data.CompletedScenarioIds.Contains(s.Id));

    public static int ScenariosDone => CategoryCatalog.Ids.Sum(CompletedInCategory);

    public static int ScenariosTotal => CategoryCatalog.Ids.Sum(id => ScenarioLibrary.ForCategory(id).Count);

    /// <summary>Overall accuracy 0-100, or null if nothing has been played.</summary>
    public static int? OverallPercent() => Percent(Data.Sessions);

    /// <summary>Accuracy 0-100 for one category, or null if never played.</summary>
    public static int? CategoryPercent(string categoryId) =>
        Percent(Data.Sessions.Where(s => s.CategoryId == categoryId));

    /// <summary>Change in accuracy between the last 7 days and the 7 days before, or null if unknown.</summary>
    public static int? WeekTrend()
    {
        var now = DateTime.Now;
        var thisWeek = Percent(Data.Sessions.Where(s => s.Date > now.AddDays(-7)));
        var lastWeek = Percent(Data.Sessions.Where(s => s.Date <= now.AddDays(-7) && s.Date > now.AddDays(-14)));
        return thisWeek is null || lastWeek is null ? null : thisWeek - lastWeek;
    }

    /// <summary>Consecutive days (ending today or yesterday) with at least one finished session.</summary>
    public static int StreakDays()
    {
        var days = Data.Sessions.Select(s => s.Date.Date).Distinct().OrderByDescending(d => d).ToList();
        if (days.Count == 0) return 0;
        if (days[0] < DateTime.Now.Date.AddDays(-1)) return 0;

        var streak = 1;
        for (var i = 1; i < days.Count; i++)
        {
            if (days[i - 1].AddDays(-1) == days[i]) streak++;
            else break;
        }
        return streak;
    }

    public static List<SessionResult> RecentSessions(int count) =>
        Data.Sessions.OrderByDescending(s => s.Date).Take(count).ToList();

    private static int? Percent(IEnumerable<SessionResult> sessions)
    {
        var list = sessions.ToList();
        var total = list.Sum(s => s.Total);
        if (total == 0) return null;
        return (int)Math.Round(100.0 * list.Sum(s => s.Correct) / total);
    }
}
