using CyberQuest.ViewModels;

namespace CyberQuest.Views;

[QueryProperty(nameof(CategoryId), "categoryId")]
public partial class ScenarioPage : ContentPage
{
    private readonly ScenarioViewModel viewModel;
    private string categoryId = string.Empty;

    public string CategoryId
    {
        get => categoryId;
        set
        {
            categoryId = value;
            viewModel.Load(value);
        }
    }

    public ScenarioPage(ScenarioViewModel viewModel)
    {
        InitializeComponent();
        this.viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        viewModel.StopNarration();
    }
}
