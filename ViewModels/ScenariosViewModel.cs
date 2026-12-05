using System.Collections.ObjectModel;
using CyberQuest.Models;
using CyberQuest.Services;
using CyberQuest.Views;

namespace CyberQuest.ViewModels;

public class ScenariosViewModel : ObservableObject
{
    public ObservableCollection<ScenarioCategory> Categories { get; } = new();

    public ScenariosViewModel()
    {
        Refresh();
    }

    /// <summary>Rebuilds the cards so lesson counts reflect saved progress.</summary>
    public void Refresh()
    {
        Categories.Clear();

        foreach (var category in CategoryCatalog.CreateAll())
        {
            var id = category.Id;
            category.OpenCommand = new Command(async () =>
                await Shell.Current.GoToAsync($"{nameof(ScenarioPage)}?categoryId={id}"));
            Categories.Add(category);
        }
    }
}
