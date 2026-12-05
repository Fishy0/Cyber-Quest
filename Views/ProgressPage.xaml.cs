using CyberQuest.ViewModels;

namespace CyberQuest.Views;

public partial class ProgressPage : ContentPage
{
    private readonly ProgressViewModel viewModel;

    public ProgressPage(ProgressViewModel viewModel)
    {
        InitializeComponent();
        this.viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        viewModel.Refresh();
    }
}
