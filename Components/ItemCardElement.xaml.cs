using GHVRQ_Save_Manager.Data;
using GHVRQ_Save_Manager.Pages;
using GHVRQ_Save_Manager.XML;
using System.Diagnostics;
using UraniumUI.Controls;
using UraniumUI.Material.Controls;

namespace GHVRQ_Save_Manager.Components;

public partial class ItemCardComponent : ContentView
{
    private static string[] EItemIDs = Enum.GetNames<EItemID>();
    private static string[] EItemCategories = Enum.GetNames<BackpackObject.Category>();

    private static bool IsAlreadySorted = false;

    public ItemCardComponent()
    {
        BindingContext = this;
        InitializeComponent();

        if (!IsAlreadySorted) EItemIDs.Sort();
        ItemIDDropdown.ItemsSource = EItemIDs;
        ItemCatDropdown.ItemsSource = EItemCategories;
    }

    public static readonly BindableProperty ItemProperty = BindableProperty.Create(
        nameof(Item),
        typeof(GHVRObject),
        typeof(ItemCardComponent),
        new GHVRObject());

    public GHVRObject Item
    {
        get => (GHVRObject)GetValue(ItemProperty);
        set => SetValue(ItemProperty, value);
    }

    private void BackpackButton_Clicked(object sender, EventArgs e)
    {
        Button button = (Button)sender;

        if(Item.IsInBackpack)
        {
            Debug.WriteLine($"Removing item from backpack: {button.CommandParameter}");
            Item.RemoveFromBackpack();
        }
        else
        {
            Debug.WriteLine($"Adding item to backpack: {button.CommandParameter}");
            Item.AddToBackpack(BackpackObject.Category.BACKPACK_TOOLS, -1, -1);
        }
        Debug.WriteLine($"Item: {Item.Position}");
    }

    private void PageTextField_TextChanged(object sender, TextChangedEventArgs e)
    {
        Item.BackpackObject?.XMLElement?.Element("PAGE")?.Value = PageTextField.Text;
    }

    private void SlotTextField_TextChanged(object sender, TextChangedEventArgs e)
    {
        Item.BackpackObject?.XMLElement?.Element("SLOT")?.Value = SlotTextField.Text;
    }

    private void ItemCatDropdown_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == "SelectedItem")
        {
            var selectedCategory = Enum.Parse<BackpackObject.Category>(ItemCatDropdown?.SelectedItem?.ToString());
            if (Item.BackpackObject != null)
            {
                Item.BackpackObject.category = selectedCategory;
                Item.BackpackObject.XMLElement?.Element("CATEGORY")?.SetValue(selectedCategory.ToString());
            }
        }
    }

    private void ItemIDDropdown_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == "SelectedItem")
        {
            var selectedCategory = Enum.Parse<EItemID>(ItemIDDropdown?.SelectedItem?.ToString());
            Item.ItemID = selectedCategory;
        }
    }

    private void DeleteButton_Clicked(object sender, EventArgs e)
    {
        XMLReaderSystem.DeleteObject(Item);
        ItemsPage.DeleteItem(Item);
    }

    private void TextField_Loaded(object sender, EventArgs e)
    {
        TextField textField = (TextField)sender;
    }
}