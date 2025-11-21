using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Button.LayoutButton_Repro;

public partial class MainPageViewModel : ObservableObject
{
    private int _groupIdCounter = 0;
    private int _itemIdCounter = 0;
    
    public ObservableCollection<ItemGroup> GroupedItems { get; set; }

    public MainPageViewModel()
    {
        GroupedItems = new ObservableCollection<ItemGroup>();
    }

    [RelayCommand]
    public void AddGroups()
    {
        for (var i = 0; i < 10; i++)
        {
            AddGroup();
        }
    }

    private void AddGroup()
    {
        var itemGroup = new ItemGroup { GroupId = _groupIdCounter++ };
        for (int i = 0; i < 10; i++)
        {
            itemGroup.Add(new Item { ItemId = _itemIdCounter++ });
        }
        GroupedItems.Add(itemGroup);
    }

    [RelayCommand]
    public void RemoveGroup()
    {
        var index = Random.Shared.Next(0, GroupedItems.Count - 1);
        GroupedItems.RemoveAt(index);
    }

    [RelayCommand]
    public void Navigate()
    {
        Shell.Current.Navigation.PushAsync(new MainPage());
    }

    public void NavigatedFrom()
    {
        GroupedItems.Clear();
    }
}

public class ItemGroup : ObservableCollection<Item>
{
    public required int GroupId { get; set; }
}

public partial class Item : ObservableObject
{
    public required int ItemId { get; set; }
    [ObservableProperty]
    private int _heightRequest = 100;

    [RelayCommand]
    private void ToggleHeight()
    {
        HeightRequest = HeightRequest == 100 ? 200 : 100;
    }
}