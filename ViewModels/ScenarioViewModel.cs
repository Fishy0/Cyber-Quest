using System.Windows.Input;
using CyberQuest.Models;
using CyberQuest.Services;

namespace CyberQuest.ViewModels;

public class ScenarioViewModel : ObservableObject
{
    private static readonly Color SuccessBg = Color.FromArgb("#E1F5EE");
    private static readonly Color SuccessText = Color.FromArgb("#085041");
    private static readonly Color DangerBg = Color.FromArgb("#FCEBEB");
    private static readonly Color DangerText = Color.FromArgb("#791F1F");

    private List<Scenario> scenarios = new();
    private string categoryId = "";
    private int index;
    private int correctCount;
    private CancellationTokenSource? speech;

    // ----- state shown by the page -----
    private Scenario? currentScenario;
    private bool isEmail, isPhoneCall, isTextMessage;
    private bool isPlaying, isFinished, isAnswering, hasAnswered;
    private double progressValue;
    private string progressText = "";
    private string feedbackTitle = "", feedbackText = "", cluesHeading = "", cluesText = "";
    private string nextButtonText = "Next question", summaryText = "";
    private Color feedbackBackground = SuccessBg, feedbackTextColor = SuccessText;

    public Scenario? CurrentScenario { get => currentScenario; private set => SetProperty(ref currentScenario, value); }
    public bool IsEmail { get => isEmail; private set => SetProperty(ref isEmail, value); }
    public bool IsPhoneCall { get => isPhoneCall; private set => SetProperty(ref isPhoneCall, value); }
    public bool IsTextMessage { get => isTextMessage; private set => SetProperty(ref isTextMessage, value); }

    public bool IsPlaying { get => isPlaying; private set => SetProperty(ref isPlaying, value); }
    public bool IsFinished { get => isFinished; private set => SetProperty(ref isFinished, value); }
    public bool IsAnswering { get => isAnswering; private set => SetProperty(ref isAnswering, value); }
    public bool HasAnswered { get => hasAnswered; private set => SetProperty(ref hasAnswered, value); }

    public double ProgressValue { get => progressValue; private set => SetProperty(ref progressValue, value); }
    public string ProgressText { get => progressText; private set => SetProperty(ref progressText, value); }

    public string FeedbackTitle { get => feedbackTitle; private set => SetProperty(ref feedbackTitle, value); }
    public string FeedbackText { get => feedbackText; private set => SetProperty(ref feedbackText, value); }
    public string CluesHeading { get => cluesHeading; private set => SetProperty(ref cluesHeading, value); }
    public string CluesText { get => cluesText; private set => SetProperty(ref cluesText, value); }
    public Color FeedbackBackground { get => feedbackBackground; private set => SetProperty(ref feedbackBackground, value); }
    public Color FeedbackTextColor { get => feedbackTextColor; private set => SetProperty(ref feedbackTextColor, value); }

    public string NextButtonText { get => nextButtonText; private set => SetProperty(ref nextButtonText, value); }
    public string SummaryText { get => summaryText; private set => SetProperty(ref summaryText, value); }

    // ----- commands -----
    public ICommand AnswerScamCommand { get; }
    public ICommand AnswerLegitCommand { get; }
    public ICommand NextCommand { get; }
    public ICommand ReadAloudCommand { get; }
    public ICommand RestartCommand { get; }
    public ICommand BackHomeCommand { get; }

    public ScenarioViewModel()
    {
        AnswerScamCommand = new Command(() => Answer(saidScam: true));
        AnswerLegitCommand = new Command(() => Answer(saidScam: false));
        NextCommand = new Command(Next);
        ReadAloudCommand = new Command(async () => await SpeakAsync());
        RestartCommand = new Command(() => Load(categoryId));
        BackHomeCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
    }

    /// <summary>Called by the page when it receives ?categoryId=...</summary>
    public void Load(string id)
    {
        categoryId = id;
        scenarios = ScenarioLibrary.ForCategory(id);
        index = 0;
        correctCount = 0;

        if (scenarios.Count == 0)
        {
            Finish();
            SummaryText = "There are no scenarios in this category yet.";
            return;
        }

        ShowCurrent();
    }

    private void ShowCurrent()
    {
        var s = scenarios[index];
        CurrentScenario = s;
        IsEmail = s.Format == ScenarioFormat.Email;
        IsPhoneCall = s.Format == ScenarioFormat.PhoneCall;
        IsTextMessage = s.Format == ScenarioFormat.TextMessage;

        IsPlaying = true;
        IsFinished = false;
        IsAnswering = true;
        HasAnswered = false;

        ProgressValue = (double)index / scenarios.Count;
        ProgressText = $"Question {index + 1} of {scenarios.Count}";

        if (AppSettings.AudioNarration)
            _ = SpeakAsync();
    }

    private void Answer(bool saidScam)
    {
        if (CurrentScenario is null || HasAnswered)
            return;

        var s = CurrentScenario;
        var correct = saidScam == s.IsScam;
        if (correct) correctCount++;

        // Save this answer (scams spotted, scenarios completed).
        ProgressService.RecordAnswer(s.Id, correct, s.IsScam);

        FeedbackTitle = correct ? "That's right" : "Not quite";
        FeedbackText = s.IsScam
            ? $"This was a scam. {s.Explanation}"
            : $"This one was legitimate. {s.Explanation}";
        CluesHeading = s.IsScam ? "Warning signs:" : "Why it looks safe:";
        CluesText = string.Join("\n", s.Clues.Select(c => "• " + c));
        FeedbackBackground = correct ? SuccessBg : DangerBg;
        FeedbackTextColor = correct ? SuccessText : DangerText;

        IsAnswering = false;
        HasAnswered = true;
        ProgressValue = (double)(index + 1) / scenarios.Count;
        NextButtonText = index + 1 >= scenarios.Count ? "See my results" : "Next question";
    }

    private void Next()
    {
        StopNarration();
        index++;
        if (index >= scenarios.Count)
        {
            SummaryText = $"You got {correctCount} of {scenarios.Count} right.";

            // Save the finished session (feeds the Progress page).
            ProgressService.RecordSession(categoryId, correctCount, scenarios.Count);

            Finish();
        }
        else
        {
            ShowCurrent();
        }
    }

    private void Finish()
    {
        IsPlaying = false;
        IsFinished = true;
        ProgressValue = 1;
    }

    private async Task SpeakAsync()
    {
        if (CurrentScenario is null)
            return;

        StopNarration();
        speech = new CancellationTokenSource();
        try
        {
            await TextToSpeech.Default.SpeakAsync(CurrentScenario.NarrationText, cancelToken: speech.Token);
        }
        catch (Exception)
        {
            // Narration is optional; never crash the lesson because speech failed or was cancelled. All text to speech stuff was done by Claude; 
            // we're not sure if we'll be recording one of our voices for the narration text in the future.
        }
    }

    public void StopNarration()
    {
        speech?.Cancel();
        speech = null;
    }
}
