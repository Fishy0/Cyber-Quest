using CyberQuest.ViewModels;

namespace CyberQuest.Views;

public partial class ScenariosPage : ContentPage
{
    public ScenariosPage(ScenariosViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
