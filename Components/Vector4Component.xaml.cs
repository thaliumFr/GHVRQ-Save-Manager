using GHVRQ_Save_Manager.Data;
using GHVRQ_Save_Manager.XML;
using System.Diagnostics;
using System.Numerics;
using System.Xml.Linq;
using UraniumUI.Material.Controls;

namespace GHVRQ_Save_Manager.Components;

public partial class Vector4InputComponent : ContentView
{
	public Vector4InputComponent()
	{
		InitializeComponent();
        XField.TextChanged += (s, e) =>
        {
            if (float.TryParse(XField.Text, out float x))
            {
                Vector4val = new Vector4(x, Vector4val.Y, Vector4val.Z, Vector4val.W);
            }
        };
        YField.TextChanged += (s, e) =>
        {
            if (float.TryParse(YField.Text, out float y))
            {
                Vector4val = new Vector4(Vector4val.X, y, Vector4val.Z, Vector4val.W);
            }
        };
        ZField.TextChanged += (s, e) =>
        {
            if (float.TryParse(ZField.Text, out float z))
            {
                Vector4val = new Vector4(Vector4val.X, Vector4val.Y, z, Vector4val.W);
            }
        };
        WField.TextChanged += (s, e) =>
        {
            if (float.TryParse(WField.Text, out float w))
            {
                Vector4val = new Vector4(Vector4val.X, Vector4val.Y, Vector4val.Z, w);
            }
        };
    }

    public static readonly BindableProperty XElementValueProperty = BindableProperty.Create(
        nameof(XElementValue),
        typeof(XElement),
        typeof(Vector4InputComponent),
        null);

    public XElement XElementValue
    {
        get => (XElement)GetValue(XElementValueProperty);
        set => SetValue(XElementValueProperty, value);
    }

    public static readonly BindableProperty PathProperty = BindableProperty.Create(
        nameof(Path),
        typeof(string),
        typeof(Vector4InputComponent),
        string.Empty);

    public string Path
    {
        get => (string)GetValue(PathProperty);
        set => SetValue(PathProperty, value);
    }

    public static readonly BindableProperty Vector4valProperty = BindableProperty.Create(
        nameof(Vector4val),
        typeof(Vector4),
        typeof(Vector4InputComponent),
        Vector4.Zero);

    public Vector4 Vector4val
    {
        get => (Vector4)GetValue(Vector4valProperty);
        set => SetValue(Vector4valProperty, value);
    }

    private void AddFieldToList(object sender, EventArgs e)
    {
        if (XElementValue == null)
        {
            
            Debug.WriteLine("XElementValue is null. Fetching from path: " + Path);
            XElementValue = XMLReaderSystem.GetElementFromPath(Path)!;
        }

        if (Path == "POSITION" || Path == "ROTATION")
        {
            IUniversalInputFieldData.AddToList(sender, XElementValue.Element(Path)!);
            return;
        }

        IUniversalInputFieldData.AddToList(sender, XElementValue!);
        
    }
}