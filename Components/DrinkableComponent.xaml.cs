using GHVRQ_Save_Manager.Data;
using GHVRQ_Save_Manager.XML;
using MvvmHelpers;
using System.ComponentModel;
using System.Diagnostics;
using System.Text;

namespace GHVRQ_Save_Manager.Components;

public partial class DrinkableComponent : ContentView, INotifyPropertyChanged

{
    public Data.DrinkableComponent? Component => BindingContext as Data.DrinkableComponent?;

    public ObservableRangeCollection<Liquid> Liquids { get; set; }


    public DrinkableComponent()
    {
        Liquids = [];
        InitializeComponent();
        Loaded += (s, e) =>
        {
            Liquids = new ObservableRangeCollection<Liquid>(Component?.MIXTURE ?? []);
            DrinkableListView.ItemsSource = Liquids;
            Debug.WriteLine($"DrinkableComponent {Component?.COMPONENT_ID}\n- MIXTURE: {string.Join(", ", Component?.MIXTURE?.Select((a) => a.liquidID))}");
        };

        Liquids.CollectionChanged += (_, _) =>
        {
            UpdateLiquidsList();
        };
    }

    private void UpdateLiquidsList()
    {
        Liquids.ReplaceRange(Component?.MIXTURE ?? []);
        OnPropertyChanged(nameof(Liquids));

        DrinkableListView.ItemsSource = Liquids;

        StringBuilder stringBuilder = new();

        stringBuilder.AppendLine("DrinkableComponent Liquids Refreshed");
        foreach (var item in Liquids)
        {
            stringBuilder.AppendLine($"- {item.liquidID}");
        }


        Debug.WriteLine(stringBuilder.ToString());

    }

    public void RemoveLiquid(Liquid liquid)
    {
        if (Component == null)
        {
            Debug.WriteLine("DrinkableComponent is null. Cannot remove liquid.");
            return;
        }

        Debug.WriteLine($"DrinkableComponent {Component?.COMPONENT_ID} - Removing liquid {liquid.liquidID} from mixture.");
        XMLReaderSystem.RemoveLiquid(liquid, (Data.DrinkableComponent)Component);
        Component?.MIXTURE?.Remove(liquid);

        Debug.WriteLine($"DrinkableComponent {Component?.COMPONENT_ID} - Removed liquid. Count: {Component?.MIXTURE?.Count}");
        UpdateLiquidsList();
    }

    private void AddLiquidButton_Clicked(object sender, EventArgs e)
    {
        if (Component == null)
        {
            Debug.WriteLine("DrinkableComponent is null. Cannot add new liquid.");
            return;
        }

        Liquid newLiquid = new() { liquidID = ELiquids.CLEAN_WATER, amount = 0, concentration = 0 };
        XMLReaderSystem.CreateNewLiquid(ref newLiquid, (Data.DrinkableComponent)Component);
        Component?.MIXTURE?.Add(newLiquid);

        UpdateLiquidsList();
        Debug.WriteLine($"DrinkableComponent {Component?.COMPONENT_ID} - Added liquid. Count: {Component?.MIXTURE?.Count}");
    }
}