using CyberQuest.ViewModels;

namespace CyberQuest.Views;

public partial class ScenariosPage : ContentPage
{
    private readonly ScenariosViewModel viewModel;

    public ScenariosPage(ScenariosViewModel viewModel)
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
