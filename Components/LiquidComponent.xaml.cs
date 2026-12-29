using GHVRQ_Save_Manager.Data;
using System.ComponentModel;
using System.Diagnostics;
using UraniumUI.Controls;
using UraniumUI.Material.Controls;
namespace GHVRQ_Save_Manager.Components;

public partial class LiquidComponent : ContentView, INotifyPropertyChanged

{
    public Liquid liquid { get { return (Liquid)GetValue(liquidProperty); } set { SetValue(liquidProperty, value); } }
    public static readonly BindableProperty liquidProperty = BindableProperty.Create(nameof(liquid), typeof(Liquid), typeof(LiquidComponent), null);

    public DrinkableComponent DrinkableComponent { get { return (DrinkableComponent)GetValue(DrinkableComponentProperty); } set { SetValue(DrinkableComponentProperty, value); } }
    public static readonly BindableProperty DrinkableComponentProperty = BindableProperty.Create(nameof(DrinkableComponent), typeof(DrinkableComponent), typeof(LiquidComponent), null);

    private static readonly string[] LiquidTypes = Enum.GetNames<ELiquids>();

    public LiquidComponent()
    {
        InitializeComponent();


    }

    private void TextField_Loaded(object sender, EventArgs e)
    {
        TextField TextField = (TextField)sender;

        IUniversalInputFieldData.AddToList(sender, liquid.XMLElement?.Element(TextField.ReturnCommandParameter.ToString())!);
    }

    private void LiquidTypeDropdown_Loaded(object sender, EventArgs e)
    {
        Dropdown LiquidTypeDropdown = (Dropdown)sender;
        LiquidTypeDropdown.ItemsSource = LiquidTypes;
        IUniversalInputFieldData.AddToList(sender, liquid.XMLElement?.Element(LiquidTypeDropdown.CommandParameter.ToString())!);
        LiquidTypeDropdown.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(Dropdown.SelectedItem))
            {
                liquid.SetLiquidID(Enum.Parse<ELiquids>(LiquidTypeDropdown?.SelectedItem?.ToString()!));
                Debug.WriteLine($"LiquidComponent {liquid.liquidID} - Changed");
            }
        };
        PropertyChanged += (obj, evnt) =>
        {
            LiquidTypeDropdown.SelectedItem = liquid.liquidID.ToString();
        };
    }

    private void Dropdown_Loaded(object sender, EventArgs e)
    {
        Dropdown dropdown = (Dropdown)sender;

    }

    private void RemoveLiquidButton_Clicked(object sender, EventArgs e)
    {
        Debug.WriteLine($"LiquidComponent {liquid.liquidID} - RemoveLiquidButton clicked.");
        DrinkableComponent.RemoveLiquid(liquid);
    }
}