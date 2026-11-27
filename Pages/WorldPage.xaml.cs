using System.Diagnostics;

namespace GHVRQ_Save_Manager.Pages;

public partial class WorldPage : ContentView
{
	public WorldPage()
	{
		InitializeComponent();
	}

    public static void AddFieldToList(object sender, EventArgs e)
    {
        MainPage.AddFieldToList(sender, e);
        Debug.WriteLine($"Added {sender}");
    }
}