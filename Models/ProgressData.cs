namespace CyberQuest.Models;

/// <summary>One finished run through a category (saved as JSON on the device).</summary>
public class SessionResult
{
    public string CategoryId { get; set; } = "";
    public int Correct { get; set; }
    public int Total { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;
}

/// <summary>Everything we remember about the player. Kept small and serializable.</summary>
public class ProgressData
{
    public List<SessionResult> Sessions { get; set; } = new();
    public List<string> CompletedScenarioIds { get; set; } = new();
    public int ScamsSpotted { get; set; }
}
