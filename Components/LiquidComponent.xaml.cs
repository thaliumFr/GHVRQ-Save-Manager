using GHVRQ_Save_Manager.Data;
using System.Diagnostics;
using UraniumUI.Controls;
using UraniumUI.Material.Controls;
namespace GHVRQ_Save_Manager.Components;

public partial class LiquidComponent : ContentView
{
    public Data.Liquid? Component => BindingContext as Data.Liquid?;

    private static readonly string[] LiquidTypes = Enum.GetNames<ELiquids>();

    public LiquidComponent()
	{
		InitializeComponent();
	}

    private void TextField_Loaded(object sender, EventArgs e)
    {
        TextField TextField = (TextField)sender;

        IUniversalInputFieldData.AddToList(sender, Component?.XMLElement?.Element(TextField.ReturnCommandParameter.ToString())!);
    }

    private void LiquidTypeDropdown_Loaded(object sender, EventArgs e)
    {
        Dropdown LiquidTypeDropdown = (Dropdown)sender;
        LiquidTypeDropdown.ItemsSource = LiquidTypes;
    }

    private void Dropdown_Loaded(object sender, EventArgs e)
    {
        Dropdown dropdown = (Dropdown)sender;
        IUniversalInputFieldData.AddToList(sender, Component?.XMLElement?.Element(dropdown.CommandParameter.ToString())!);
    }
}