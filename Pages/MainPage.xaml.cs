using GHVRQ_Save_Manager.Data;
using GHVRQ_Save_Manager.Data.math;
using GHVRQ_Save_Manager.Pages;
using GHVRQ_Save_Manager.Systems;
using GHVRQ_Save_Manager.XML;
using System.Diagnostics;
using System.Numerics;
using System.Xml.Linq;
using UraniumUI.Controls;
using UraniumUI.Material.Controls;
using UraniumUI.Pages;
using CheckBox = UraniumUI.Material.Controls.CheckBox;

namespace GHVRQ_Save_Manager
{
    public partial class MainPage : UraniumContentPage
    {
        private static MainPage? _instance;
        public static event EventHandler<bool>? OnQuestDetected;
        public static bool IsQuestDetected;
        public static Dictionary<IUniversalInputFieldData, XElement> FieldLinks = [];


        private string SaveFilePath = "";

        static int HeaderHeight = 200;
        static int SearchBarheight = 100;

        public BindableProperty IsAlertDialogVisibleProperty = BindableProperty.Create(
            nameof(IsAlertDialogVisible),
            typeof(bool),
            typeof(MainPage),
            false);
        public bool IsAlertDialogVisible { get => (bool)GetValue(IsAlertDialogVisibleProperty); set => SetValue(IsAlertDialogVisibleProperty, value); }

        public BindableProperty AlertDialogTitleProperty = BindableProperty.Create(
            nameof(IsAlertDialogVisible),
            typeof(string),
            typeof(MainPage),
            string.Empty);
        public string AlertDialogTitle { get => (string)GetValue(AlertDialogTitleProperty); set => SetValue(AlertDialogTitleProperty, value); }

        public MainPage()
        {
            BindingContext = this;
            _instance = this;
            InitializeComponent();

            ObjectCreationUUIDField.Text = RandomIDs.GetRandomID().ToString();

            string[] ItemIDs = Enum.GetNames<EItemID>();
            ItemIDs.Sort();
            ObjectCreationIDDropdown.ItemsSource = ItemIDs;

            // Setting up event handlers

            ADB.OnDevicesChanged += ADB_OnDevicesChanged;

            SaveFileLoader.OnSaveFileLoaded += (_, files) =>
            {
                Debug.WriteLine($"Save file loaded: {files.Count}");
                SaveFileDropdown.ItemsSource = files.Select(file => $"{file.FileName} ({file.Type})").ToList();
            };

            SaveFileLoader.OnSaveFilesExtracted += (_, results) =>
            {
                SaveFileLoader.LoadSaveFiles();
            };

            XMLReaderSystem.OnXMLDocumentLoaded += (_, _) =>
            {
                Debug.WriteLine("XML Document loaded");

                ItemsPage.UpdateGHVRObjectsList();
            };


            OnQuestDetected += (_, status) =>
            {
                IsQuestDetected = status;

                if (IsQuestDetected)
                {
                    Debug.WriteLine("Quest Detected, extracting save files");
                    SaveFileLoader.ExtractSaveFiles(out Result[] results);
                }
                else
                {
                    SaveFileLoader.ClearSaveFilesFolder();
                }
            };

            App.recurringTask.StartAsync(new());

            TabbedView.SelectedTabChanged += (_, e) =>
            {
                Debug.WriteLine($"Current tab: {e.Title}");
            };

            OnNewGHVRObjectCreationRequest += (_, obj) =>
            {
                Debug.WriteLine($"New GHVRObject creation requested: \n- UUID: {obj.Object_Id}\n- Type: {obj.ItemID}");
                XMLReaderSystem.CreateNewObject(obj);
                ObjectCreationUUIDField.Text = RandomIDs.GetRandomID().ToString();
            };

            //Setting Tab content

            if (Tools.IsDebug)
            {
                SaveFileLoader.LoadSaveFiles();
                SaveFileDropdown.IsEnabled = true;
            }

            OutputLabel.Text = "Checking for devices...";

            this.BindingContext = this;

        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await Task.Delay(100);

            SizeChanged += (_, e) =>
             {
                 if (Height > HeaderHeight)
                 {
                     PlayerStatusScrollView.MaximumHeightRequest = GetDesiredElementHeight(Height, false);
                     ItemsPageView.MaximumHeightRequest = GetDesiredElementHeight(Height, true);
                     //MapScrollView.MaximumHeightRequest = GetDesiredElementHeight(Height, false);
                     WorldScrollView.MaximumHeightRequest = GetDesiredElementHeight(Height, false);
                 }
             };
        }

        public static void ShowAlertDialog(string title)
        {
            _instance.AlertDialogTitle = title;
            _instance.IsAlertDialogVisible = true;
            Debug.WriteLine($"Alert dialog shown with title: {title}");

        }

        public static double GetDesiredElementHeight(double height, bool withSearchBar = false)
        {
            double newHeight = height - HeaderHeight;
            if (withSearchBar)
            {
                return newHeight - SearchBarheight;
            }
            else
            {
                return newHeight;
            }

        }

        private void ADB_OnDevicesChanged(object? sender, ADB.DeviceData[] devices)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                if (Tools.IsDebug)
                {
                    OutputLabel.Text = "Debug mode, skipping device detection.";
                    return;
                }
                if (devices != null && devices.Length > 0)
                {
                    if (devices[0].Model.Contains("Quest"))
                    {
                        OnQuestDetected?.Invoke(null, true);
                    }
                    OutputLabel.Text = $"Device ID: {devices[0].ID}\nModel: {devices[0].Model}";
                }
                else
                {
                    OnQuestDetected?.Invoke(null, false);
                    OutputLabel.Text = "No device connected.";
                    SaveFileDropdown.IsEnabled = false;
                    SaveFileDropdown.ItemsSource = new List<string>();
                }
            });
        }

        private void SaveFileDropdown_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName != "SelectedItem") return;

            Debug.WriteLine($"Selected save file: {SaveFileDropdown.SelectedItem}");
            TabbedView.IsVisible = !String.IsNullOrEmpty(SaveFileDropdown?.SelectedItem?.ToString());


            if (XMLReaderSystem.CurrentDoc != null)
            {
                XMLReaderSystem.CurrentDoc.Save(SaveFilePath);
                Debug.WriteLine("XML Document saved");
            }

            if (TabbedView.IsVisible)
            {
                SaveFileLoader.NameToPath(SaveFileDropdown?.SelectedItem?.ToString()!, out string fileName, out string filePath);
                SaveFilePath = filePath;
                XMLReaderSystem.Load(filePath);
            }
        }

        public static void AddFieldToList(object sender, EventArgs e)
        {
            object field = sender;



            if (field is CheckBox checkBox)
            {
                IUniversalInputFieldData.AddToList(sender, checkBox.CommandParameter?.ToString());
            }
            else if (field is TextField textField)
            {
                IUniversalInputFieldData.AddToList(sender, textField.ReturnCommandParameter?.ToString());
            }
            else if (field is Dropdown dropdown)
            {
                IUniversalInputFieldData.AddToList(sender, dropdown.CommandParameter?.ToString());
            }
            else
            {
                Debug.WriteLine($"Unknown field type: {field.GetType()}");
            }
        }

        private void SaveButton_Clicked(object sender, EventArgs e)
        {
            if (XMLReaderSystem.CurrentDoc != null)
            {
                XMLReaderSystem.CurrentDoc.Save(SaveFilePath);
                Debug.WriteLine("XML Document saved");
            }

#if !DEBUG
            SaveFileLoader.PushSaveFiles(out var results);
#endif
        }

        // POPUPS

        public static event EventHandler<GHVRObject> OnNewGHVRObjectCreationRequest;

        private void ClosePanel()
        {
            AlertDialogTitle = "";
            IsAlertDialogVisible = false;
        }

        private void CancelButton_Clicked(object sender, EventArgs e)
        {
            ClosePanel();
        }

        private void CreateObjectValidateBtn_Clicked(object sender, EventArgs e)
        {
            if (!ObjectCreationIDDropdown.HasValue || string.IsNullOrEmpty(ObjectCreationUUIDField.Text))
            {
                //ShowAlertDialog("Please fill in all fields.");
                return;
            }

            GHVRObject obj = new()
            {
                ItemID = Enum.Parse<EItemID>(ObjectCreationIDDropdown.SelectedItem?.ToString()!),
                Object_Id = ObjectCreationUUIDField.Text,
                Position = Vector3.Zero,
                Rotation = Data.math.Rotation.Identity,
            };

            OnNewGHVRObjectCreationRequest.Invoke(sender, obj);
            ClosePanel();
        }

        private void ObjectCreationUUIDRandomButton_Clicked(object sender, EventArgs e)
        {
            ObjectCreationUUIDField.Text = RandomIDs.GetRandomID().ToString();
        }

        private void GithubLink_Clicked(object sender, EventArgs e)
        {
            OpenLinkInBrowser("https://github.com/thaliumFr/GHVRQ-Save-Manager");
        }

        private void GHVRLink_Clicked(object sender, EventArgs e)
        {
            OpenLinkInBrowser("https://discord.gg/cn7DTwuKGp");
        }

        private void GHVRMLink_Clicked(object sender, EventArgs e)
        {
            OpenLinkInBrowser("https://discord.gg/8gdVxXAmRb");
        }

        public static async void OpenLinkInBrowser(string link)
        {
            try
            {
                Uri uri = new(link);
                await Browser.Default.OpenAsync(uri, BrowserLaunchMode.SystemPreferred);
            }
            catch (Exception ex)
            {
                // An unexpected error occurred. No browser may be installed on the device.
            }
        }
    }
}
