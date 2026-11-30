using GHVRQ_Save_Manager.Data;
using GHVRQ_Save_Manager.Data.math;
using GHVRQ_Save_Manager.XML;
using Microsoft.Maui.Controls.Platform;
using MvvmHelpers;
using System.Diagnostics;

namespace GHVRQ_Save_Manager.Pages;

public partial class ItemsPage : ContentView
{
    static List<GHVRObject> objects = [];
    static List<GHVRObject> filteredObjects = [];

    public static ObservableRangeCollection<GHVRObject> ObjectsToDisplay { get; set; }

    static event EventHandler OnUpdateObjectsCollection;
    public static EventHandler<GHVRObject> OnNewGHVRObjectCreated;

    public ItemsPage()
	{
        ObjectsToDisplay = [];
		InitializeComponent();

        OnUpdateObjectsCollection += (_, e) =>
        {
            UpdateObjectsToDisplay();
        };

        SizeChanged += (w, e) =>
        {
            ItemsCollectionView.HeightRequest = Height;
        };

        OnNewGHVRObjectCreated += (_, obj) =>
        {
            UpdateGHVRObjectsList();
            GoToObject(obj);
        };
    }

    public static void UpdateGHVRObjectsList()
    {
        objects = XMLReaderSystem.GetAllGHVRObjects(out long[] IDs);
        IDs.Sort();
        RandomIDs.AllItemsIDs = IDs;

        filteredObjects = objects;

        OnUpdateObjectsCollection?.Invoke(null, new());
    }

    private void UpdateObjectsToDisplay()
    {
        ObjectsToDisplay.Clear();
        ObjectsToDisplay.AddRange(filteredObjects);

        ItemsCollectionView.ItemsSource = ObjectsToDisplay;

        Debug.WriteLine($"found {ObjectsToDisplay.Count} objects");
    }

    private void FilterSearchBar(string text, bool OnlyInBackpack = false, bool OnlyInHolsters = false)
    {
        if (String.IsNullOrEmpty(text)) filteredObjects = objects;
        else if (long.TryParse(text.Trim(), out long result))
        {
            Debug.WriteLine("Searching with Object ID");
            filteredObjects = objects.Where(o => o.Object_Id.StartsWith(text.Trim()) || o.Object_Id.ToString().Trim() == text.Trim()).ToList();
        }
        else
        {
            Debug.WriteLine("Searching with ItemID");
            filteredObjects = objects.Where(o => o.ItemID.ToString().Trim().Contains(text.ToUpper().Trim()) || o.ItemID.ToString().Trim() == text.Trim()).ToList();
        }
        
        
        if (OnlyInBackpack) filteredObjects = filteredObjects.Where(o => o.IsInBackpack).ToList();
        if (OnlyInHolsters) filteredObjects = filteredObjects.Where(o => o.IsInHolster).ToList();

        Debug.WriteLine($"Found {filteredObjects.Count} with filter");
        UpdateObjectsToDisplay();
    }

    private void ItemSearchBar_TextChanged(object sender, TextChangedEventArgs e)
    {
        FilterSearchBar(ItemSearchBar.Text, IsInBPToggle.IsChecked, IsInHToggle.IsChecked);
    }

    private void ItemSearchBar_Search(object sender, EventArgs e)
    {
        FilterSearchBar(ItemSearchBar.Text, IsInBPToggle.IsChecked, IsInHToggle.IsChecked);
    }

    private void IsInBPToggle_CheckChanged(object sender, EventArgs e)
    {
        FilterSearchBar(ItemSearchBar.Text, IsInBPToggle.IsChecked, IsInHToggle.IsChecked);
    }

    private void IsInHToggle_CheckChanged(object sender, EventArgs e)
    {
        FilterSearchBar(ItemSearchBar.Text, IsInBPToggle.IsChecked, IsInHToggle.IsChecked);
    }

    public static void AddItem(GHVRObject obj)
    {

    }

    void GoToObject(GHVRObject obj)
    {
        IsInBPToggle.IsChecked = false;
        IsInHToggle.IsChecked = false;
        ItemSearchBar.Text = obj.Object_Id;
        FilterSearchBar(obj.Object_Id);
        ItemsCollectionView.ScrollTo(obj, position: ScrollToPosition.Center, animate: true);
    }

    public static void DeleteItem(GHVRObject obj)
    {
        objects.Remove(obj);
        filteredObjects.Remove(obj);
        OnUpdateObjectsCollection?.Invoke(null, new());
    }

    private void CreateObjectButton_Clicked(object sender, EventArgs e)
    {
        MainPage.ShowAlertDialog("Create Object");
    }
}