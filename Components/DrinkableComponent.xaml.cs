using GHVRQ_Save_Manager.Data;
using System.Diagnostics;
using UraniumUI.Controls;
using UraniumUI.Material.Controls;

namespace GHVRQ_Save_Manager.Components;

public partial class DrinkableComponent : ContentView
{
    public Data.DrinkableComponent? Component =>
    BindingContext as Data.DrinkableComponent?;

    public DrinkableComponent()
	{
		InitializeComponent();
        Loaded += (s, e) =>
        {
            Debug.WriteLine($"DrinkableComponent {Component?.COMPONENT_ID}\n- MIXTURE: {string.Join(", ", Component?.MIXTURE?.Select((a) => a.liquidID))}");
        };
    }

}