namespace CyberQuest.Models;

public enum ScenarioFormat
{
    Email,
    PhoneCall,
    TextMessage
}

/// <summary>
/// One reusable scam-or-legit exercise. The same page renders any of these:
/// just fill in the fields and add it to ScenarioLibrary.
/// </summary>
public class Scenario
{
    public required string Id { get; init; }
    public required string CategoryId { get; init; }      // phishing | phone | tech | romance
    public required ScenarioFormat Format { get; init; }

    public string Intro { get; init; } = "Can you spot what's wrong?";   // prompt shown above the message

    public required string Sender { get; init; }          // email address, phone number or contact name
    public string Subject { get; init; } = "";            // emails only
    public required string Body { get; init; }            // what the message / caller says
    public string? ActionLabel { get; init; }             // fake button or link inside the message

    public required bool IsScam { get; init; }
    public required string Explanation { get; init; }     // shown after the answer
    public IReadOnlyList<string> Clues { get; init; } = Array.Empty<string>(); // warning signs, or reasons it is safe

    public bool HasAction => !string.IsNullOrWhiteSpace(ActionLabel);

    // Text read aloud by the audio narration feature
    public string NarrationText => Format switch
    {
        ScenarioFormat.Email => $"Email from {Sender}. Subject: {Subject}. {Body}",
        ScenarioFormat.PhoneCall => $"Phone call from {Sender}. The caller says: {Body}",
        _ => $"Text message from {Sender}. {Body}"
    };
}
