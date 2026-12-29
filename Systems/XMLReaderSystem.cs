using GHVRQ_Save_Manager.Data;
using GHVRQ_Save_Manager.Data.math;
using GHVRQ_Save_Manager.Pages;
using System.Diagnostics;
using System.Xml.Linq;

namespace GHVRQ_Save_Manager.XML
{
    public static class XMLReaderSystem
    {
        public static XDocument? CurrentDoc;

        public static event EventHandler? OnXMLDocumentLoaded;

        private struct Consts
        {
            public struct Items
            {
                public const string BackpackObjectsList = "BACKPACK_OBJECTS_LIST";
                public const string BackpackObject = "BACKPACK_OBJECT";
                public const string HolstersList = "HOLSTERS_LIST";
                public const string ObjectsList = "OBJECTS_LIST";
                public const string Holsters = "HOLSTERS";
                public const string ID = "OBJECT_ID";
            }
            public struct Components
            {
                public const string ConsumablesList = "CONSUMABLES_LIST";
                public const string DamagablesList = "DAMAGABLES_LIST";
                public const string DrinkablesList = "DRINKABLES_LIST";

                public const string ID = "COMPONENT_ID";
                public const string Consumable = "CONSUMABLE";
                public const string Damagable = "DAMAGABLE";
                public const string Drinkable = "DRINKABLE";

                public const string Mixture = "MIXTURE";
                public const string Liquid = "LIQUID";
            }
            public struct Categories
            {
                public const string PlayerStatus = "playerStatus";
                public const string PlayerInjury = "playerInjury";
                public const string World = "world";
                public const string Items = "items";
                public const string TutorialNotebook = "tutorialNotebook";
                public const string MapNotebook = "mapNotebook";

            }
        }

        public static ref XDocument? Load(string xmlFilePath)
        {
            if (String.IsNullOrEmpty(xmlFilePath) || !File.Exists(xmlFilePath)) return ref CurrentDoc;

            CurrentDoc = XDocument.Load(xmlFilePath);

            OnXMLDocumentLoaded?.Invoke(null, EventArgs.Empty);
            return ref CurrentDoc;
        }

        public static ref XDocument? LoadFromString(string xmlString)
        {
            CurrentDoc = XDocument.Parse(xmlString);

            OnXMLDocumentLoaded?.Invoke(null, EventArgs.Empty);
            return ref CurrentDoc;
        }

        public static void Save(string xmlFilePath)
        {
            CurrentDoc?.Save(xmlFilePath);
        }

        public static XElement? GetCategoryElement(Category category)
        {
            string CategoryName = "";

            switch (category)
            {
                case Category.Status:
                    CategoryName = Consts.Categories.PlayerStatus;
                    break;
                case Category.Injury:
                    CategoryName = Consts.Categories.PlayerInjury;
                    break;
                case Category.World:
                    CategoryName = Consts.Categories.World;
                    break;
                case Category.Items:
                    CategoryName = Consts.Categories.Items;
                    break;
                case Category.Notebook:
                    CategoryName = Consts.Categories.TutorialNotebook;
                    break;
                case Category.Map:
                    CategoryName = Consts.Categories.MapNotebook;
                    break;
                default: return null;
            }

            return CurrentDoc?.Root?.Element(CategoryName);
        }

        public static XElement? AddElementLink(IUniversalInputFieldData field, XElement element)
        {
            if (field is TextFieldData textFieldData)
            {
                textFieldData.Field.TextChanged += (sender, e) =>
                {
                    element.Value = textFieldData.Field.Text;
                };
                field.Value = element.Value;
            }
            else if (field is ToggleFieldData checkBox)
            {
                checkBox.Field.CheckChanged += (sender, e) =>
                {
                    element.Value = checkBox.Field.IsChecked.ToString();
                };
                checkBox.Field.IsChecked = bool.Parse(element.Value);
            }
            MainPage.FieldLinks.TryAdd(field, element);

            return element;
        }

        public static XElement? AddElementLink(IUniversalInputFieldData field, string path)
        {
            return AddElementLink(field, GetElementFromPath(path));
        }

        public static XElement GetElementFromPath(string path)
        {
            XElement element = CurrentDoc?.Root!;
            path.Split(".").ToList().ForEach(name =>
            {
                element = element?.Element(name)!;
            });
            if (element == null)
            {
                Debug.WriteLine($"Could not find element with UPS \"{path}\"");
            }
            return element!;
        }

        static List<BackpackObject> GetAllObjectsInBackpack()
        {
            List<BackpackObject> objects = [];
            XElement? itemsElement = GetCategoryElement(Category.Items)?.Element(Consts.Items.BackpackObjectsList);

            if (itemsElement == null) return [];

            foreach (XElement itemElement in itemsElement.Elements(Consts.Items.BackpackObject))
            {
                BackpackObject obj = new()
                {
                    XMLElement = itemElement,
                    Object_Id = itemElement.Element(Consts.Items.ID)?.Value ?? "",
                    category = Enum.TryParse(itemElement.Element("CATEGORY")?.Value, out BackpackObject.Category category) ? category : BackpackObject.Category.BACKPACK_TOOLS,
                    page = int.TryParse(itemElement.Element("PAGE")?.Value, out int page) ? page : 0,
                    slot = int.TryParse(itemElement.Element("SLOT")?.Value, out int slot) ? slot : 0
                };
                objects.Add(obj);
            }

            return objects;
        }

        static List<IObjectComponent> GetAllComponents()
        {
            List<IObjectComponent> components = [];
            XElement? consumables = GetCategoryElement(Category.Items)?.Element(Consts.Components.ConsumablesList);
            XElement? drinkables = GetCategoryElement(Category.Items)?.Element(Consts.Components.DrinkablesList);
            XElement? damagables = GetCategoryElement(Category.Items)?.Element(Consts.Components.DamagablesList);

            foreach (var consumable in consumables?.Elements(Consts.Components.Consumable))
            {
                components.Add(new ConsumableComponent()
                {
                    COMPONENT_ID = consumable.Element(Consts.Components.ID)?.Value ?? "",
                    OBJECT_ID = consumable.Element(Consts.Items.ID)?.Value ?? "",
                    XMLElement = consumable,
                    STATE = Enum.TryParse(consumable.Element("STATE")?.Value, out ConsumableComponent.ConsumableState state) ? state : ConsumableComponent.ConsumableState.RAW,
                    PROGRESS_ROAST = float.TryParse(consumable.Element("PROGRESS_ROAST")?.Value, out float roast) ? roast : 0,
                    PROGRESS_SMOKE = float.TryParse(consumable.Element("PROGRESS_SMOKE")?.Value, out float smoke) ? smoke : 0,
                    PROGRESS_DRY = float.TryParse(consumable.Element("PROGRESS_DRY")?.Value, out float dry) ? dry : 0,
                    PROGRESS_SPOIL = float.TryParse(consumable.Element("PROGRESS_SPOIL")?.Value, out float spoil) ? spoil : 0
                });
            }
            foreach (var drinkable in drinkables?.Elements(Consts.Components.Drinkable))
            {
                List<Liquid> mixture = [];
                foreach (var liquid in drinkable.Element("MIXTURE")?.Elements(Consts.Components.Liquid))
                {
                    mixture.Add(new Liquid()
                    {
                        liquidID = Enum.TryParse(liquid.Element("LIQUID_ID")?.Value, out ELiquids liquidID) ? liquidID : ELiquids.CLEAN_WATER,
                        concentration = float.TryParse(liquid.Element("CONCENTRATION")?.Value, out float concentration) ? concentration : 0,
                        amount = float.TryParse(liquid.Element("AMOUNT")?.Value, out float amount) ? amount : 0,
                        XMLElement = liquid
                    });
                }
                components.Add(new DrinkableComponent()
                {
                    COMPONENT_ID = drinkable.Element(Consts.Components.ID)?.Value ?? "",
                    OBJECT_ID = drinkable.Element(Consts.Items.ID)?.Value ?? "",
                    XMLElement = drinkable,
                    MIXTURE = new MvvmHelpers.ObservableRangeCollection<Liquid>(mixture)
                });
            }
            foreach (var damagable in damagables?.Elements(Consts.Components.Damagable))
            {
                components.Add(new DamagableComponent()
                {
                    COMPONENT_ID = damagable.Element(Consts.Components.ID)?.Value ?? "",
                    OBJECT_ID = damagable.Element(Consts.Items.ID)?.Value ?? "",
                    XMLElement = damagable,
                    HEALTH = int.TryParse(damagable.Element("HEALTH")?.Value, out int health) ? health : 0
                });
            }
            return components;
        }

        static List<HolsterObject> GetAllObjectsInHolsters()
        {
            List<HolsterObject> objects = [];
            XElement? itemsElement = GetCategoryElement(Category.Items)?.Element(Consts.Items.HolstersList);

            if (itemsElement == null) return [];

            foreach (XElement itemElement in itemsElement.Elements(Consts.Items.Holsters))
            {
                HolsterObject obj = new()
                {
                    XMLElement = itemElement,
                    Object_Id = itemElement.Element(Consts.Items.ID)?.Value ?? "",
                    slot = Enum.TryParse(itemElement.Element("SLOT")?.Value, out HolsterObject.SlotType slot) ? slot : HolsterObject.SlotType.LEFT
                };
                objects.Add(obj);
            }

            return objects;
        }

        public static List<GHVRObject> GetAllGHVRObjects(out long[] IDs)
        {
            List<GHVRObject> objects = [];
            XElement? itemsElement = GetCategoryElement(Category.Items)?.Element(Consts.Items.ObjectsList);

            IDs = [];

            if (itemsElement == null) return [];

            List<BackpackObject> backpackObjects = GetAllObjectsInBackpack();
            List<HolsterObject> holsterObjects = GetAllObjectsInHolsters();
            List<IObjectComponent> components = GetAllComponents();

            foreach (XElement itemElement in itemsElement.Elements("OBJECT"))
            {
                XElement? pos = itemElement.Element("POSITION");
                XElement? rot = itemElement.Element("ROTATION");

                GHVRObject obj = new()
                {
                    XMLElement = itemElement,
                    Object_Id = itemElement.Element(Consts.Items.ID)?.Value ?? "",
                    ItemID = Enum.TryParse(itemElement.Element("TYPE")?.Value, out EItemID itemType) ? itemType : EItemID.NONE,
                    Position = new System.Numerics.Vector3(
                        Single.TryParse(pos?.Element("x")?.Value.Replace(".", ",") ?? "0", out float x) ? x : 0,
                        Single.TryParse(pos?.Element("y")?.Value.Replace(".", ",") ?? "0", out float y) ? y : 0,
                        Single.TryParse(pos?.Element("z")?.Value.Replace(".", ",") ?? "0", out float z) ? z : 0
                    ),
                    Rotation = new Data.math.Rotation
                    {
                        x = Single.TryParse(rot?.Element("x")?.Value.Replace(".", ",") ?? "0", out float rx) ? rx : 0,
                        y = Single.TryParse(rot?.Element("y")?.Value.Replace(".", ",") ?? "0", out float ry) ? ry : 0,
                        z = Single.TryParse(rot?.Element("z")?.Value.Replace(".", ",") ?? "0", out float rz) ? rz : 0,
                        w = Single.TryParse(rot?.Element("w")?.Value.Replace(".", ",") ?? "1", out float rw) ? rw : 1
                    }
                };
                IDs = [..IDs, long.Parse(obj.Object_Id)];

                BackpackObject? backpackObj = backpackObjects.Find(BObj => BObj.Object_Id == obj.Object_Id);
                HolsterObject? holsterObj = holsterObjects.Find(HObj => HObj.Object_Id == obj.Object_Id);
                List<IObjectComponent>? componentsObj = components.FindAll(C => C.OBJECT_ID == obj.Object_Id);

                if (backpackObj != null)
                {
                    obj.BackpackObject = backpackObj;
                }
                if (holsterObj != null)
                {
                    obj.HolsterObject = holsterObj;
                }
                if (componentsObj != null)
                {
                    obj.Components = componentsObj;
                }

                objects.Add(obj);
            }
            return objects;
        }

        public static void RemoveAllObjectComponents(GHVRObject obj)
        {
            int removedCount = 0;
            XElement? consumables = GetCategoryElement(Category.Items)?.Element(Consts.Components.ConsumablesList);
            XElement? drinkables = GetCategoryElement(Category.Items)?.Element(Consts.Components.DrinkablesList);
            XElement? damagables = GetCategoryElement(Category.Items)?.Element(Consts.Components.DamagablesList);
            foreach (var consumable in consumables?.Elements("CONSUMABLE").Where(c => c.Element(Consts.Items.ID)?.Value == obj.Object_Id))
            {
                consumable.Remove();
                removedCount++;
            }
            foreach (var drinkable in drinkables?.Elements("DRINKABLE").Where(d => d.Element(Consts.Items.ID)?.Value == obj.Object_Id))
            {
                drinkable.Remove();
                removedCount++;
            }
            foreach (var damagable in damagables?.Elements("DAMAGABLE").Where(d => d.Element(Consts.Items.ID)?.Value == obj.Object_Id))
            {
                damagable.Remove();
                removedCount++;
            }
            Debug.WriteLine($"Removed {removedCount} components for object {obj.Object_Id}");
        }

        public static void DeleteObject(GHVRObject obj)
        {
            obj.RemoveAllComponents();
            obj.BackpackObject?.XMLElement?.Remove();
            obj.HolsterObject?.XMLElement?.Remove();
            obj.XMLElement?.Remove();
            Debug.WriteLine($"Deleted object {obj.Object_Id}");
        }

        public static void CreateNewObject(GHVRObject obj)
        {
            XElement? itemsElement = GetCategoryElement(Category.Items)?.Element(Consts.Items.ObjectsList);
            if (itemsElement == null) return;
            
            XElement newObject = new("OBJECT",
                new XElement("OBJECT_ID", obj.Object_Id),
                new XElement("TYPE", obj.ItemID),
                new XElement("POSITION",
                    new XElement("x", obj.Position.X.ToString().Replace(",", ".")),
                    new XElement("y", obj.Position.Y.ToString().Replace(",", ".")),
                    new XElement("z", obj.Position.Z.ToString().Replace(",", "."))
                ),
                new XElement("ROTATION",
                    new XElement("x", obj.Rotation.x.ToString().Replace(",", ".")),
                    new XElement("y", obj.Rotation.y.ToString().Replace(",", ".")),
                    new XElement("z", obj.Rotation.z.ToString().Replace(",", ".")),
                    new XElement("w", obj.Rotation.w.ToString().Replace(",", "."))
                )
            );
            itemsElement.Add(newObject);
            ItemsPage.OnNewGHVRObjectCreated.Invoke(null, obj);
        }

        public static void CreateNewComponent(IObjectComponent component)
        {
            XElement? consumables = GetCategoryElement(Category.Items)?.Element(Consts.Components.ConsumablesList);
            XElement? drinkables = GetCategoryElement(Category.Items)?.Element(Consts.Components.DrinkablesList);
            XElement? damagables = GetCategoryElement(Category.Items)?.Element(Consts.Components.DamagablesList);
            if (component is ConsumableComponent consumable)
            {
                consumables?.Add(consumable.XMLElement);
            }
            else if (component is DrinkableComponent drinkable)
            {
                drinkables?.Add(drinkable.XMLElement);
            }
            else if (component is DamagableComponent damagable)
            {
                damagables?.Add(damagable.XMLElement);
            }
        } 

        public static void CreateNewLiquid(ref Liquid liquid, DrinkableComponent drinkable)
        {
            XElement? drinkables = GetCategoryElement(Category.Items)?.Element(Consts.Components.DrinkablesList);
            if (drinkables == null) return;

            XElement? drinkableElement = drinkables.Elements("DRINKABLE").FirstOrDefault(d => d.Element(Consts.Components.ID)?.Value == drinkable.COMPONENT_ID);
            if (drinkableElement == null) return;

            XElement? mixtureElement = drinkableElement.Element("MIXTURE");
            if (mixtureElement == null) return;

            XElement liquidElement = new("LIQUID",
                new XElement("liquidID", liquid.liquidID),
                new XElement("concentration", liquid.concentration.ToString().Replace(",", ".")),
                new XElement("amount", liquid.amount.ToString().Replace(",", "."))
            );
            mixtureElement.Add(liquidElement);
            liquid.XMLElement = liquidElement;
        }

        public static void RemoveLiquid(Liquid liquid, DrinkableComponent drinkable)
        {
            XElement? drinkables = GetCategoryElement(Category.Items)?.Element(Consts.Components.DrinkablesList);
            if (drinkables == null) return;
            XElement? drinkableElement = drinkables.Elements("DRINKABLE").FirstOrDefault(d => d.Element(Consts.Components.ID)?.Value == drinkable.COMPONENT_ID);
            if (drinkableElement == null) return;
            XElement? mixtureElement = drinkableElement.Element("MIXTURE");
            if (mixtureElement == null) return;
            XElement? liquidElement = mixtureElement.Elements("LIQUID").FirstOrDefault(l => l.Element("liquidID")?.Value == liquid.liquidID.ToString());
            if (liquidElement == null) return;
            liquidElement.Remove();
        }

        public enum Category
        {
            Status,
            Injury,
            World,
            Items,
            Notebook,
            Map,
        }
    }
}
