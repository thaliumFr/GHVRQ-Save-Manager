using CommunityToolkit.Mvvm.ComponentModel;
using MvvmHelpers;
using System.Diagnostics;
using System.Xml.Linq;

namespace GHVRQ_Save_Manager.Data
{
    public interface IObjectComponent
    {
        public string OBJECT_ID { get; set; }
        public string COMPONENT_ID { get; set; }
        public XElement XMLElement { get; set; }
    }

    public struct ConsumableComponent : IObjectComponent
    {
        public enum ConsumableState
        {
            RAW,
            COOKED,
            SPOILED
        }

        public string OBJECT_ID { get; set; }
        public string COMPONENT_ID { get; set; }
        public XElement XMLElement { get; set; }
        public ConsumableState STATE { get; set; }
        public float PROGRESS_ROAST { get; set; }
        public float PROGRESS_SMOKE { get; set; }
        public float PROGRESS_DRY { get; set; }
        public float PROGRESS_SPOIL { get; set; }
    }

    public struct DrinkableComponent : IObjectComponent
    {
        public string OBJECT_ID { get; set; }
        public string COMPONENT_ID { get; set; }
        public XElement XMLElement { get; set; }
        public ObservableRangeCollection<Liquid> MIXTURE { get; set; }
        
    }
    public partial class Liquid: ObservableObject
    {
        private ELiquids _liquidID = ELiquids.CLEAN_WATER;
        public ELiquids liquidID { 
            get { return _liquidID; } 
            set { SetProperty(ref _liquidID, value); } 
        }

        private float _amount = 0.0f;
        public float amount { 
            get { return _amount; } 
            set { SetProperty(ref _amount, value); } 
        }

        private float _concentration = 0.0f;
        public float concentration { 
            get { return _concentration; } 
            set { SetProperty(ref _concentration, value); } 
        }
        
        private XElement _xmlElement;
        public XElement XMLElement { 
            get { return _xmlElement; }
            set{ SetProperty(ref _xmlElement, value); } 
        }


        public void SetLiquidID(ELiquids newLiquidID)
        {
            Debug.WriteLine($"LiquidComponent {liquidID} - SetLiquidID called. New liquidID: {newLiquidID}");
            liquidID = newLiquidID;
            XMLElement.SetElementValue("liquidID", newLiquidID.ToString());
        }
    }

    public struct DamagableComponent : IObjectComponent
    {
        public string OBJECT_ID { get; set; }
        public string COMPONENT_ID { get; set; }
        public XElement XMLElement { get; set; }
        public int HEALTH { get; set; }
    }
}
