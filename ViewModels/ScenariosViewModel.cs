using System.Collections.ObjectModel;
using CyberQuest.Models;
using CyberQuest.Services;
using CyberQuest.Views;

namespace CyberQuest.ViewModels;

public class ScenariosViewModel : ObservableObject
{
    public ObservableCollection<ScenarioCategory> Categories { get; }

    public ScenariosViewModel()
    {
        Categories = new ObservableCollection<ScenarioCategory>(CategoryCatalog.CreateAll());

        foreach (var category in Categories)
        {
            var id = category.Id;
            category.OpenCommand = new Command(async () =>
                await Shell.Current.GoToAsync($"{nameof(ScenarioPage)}?categoryId={id}"));
        }
    }
}
