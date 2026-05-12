using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;

namespace VDEM.Mobile.Models
{
    public class General_AssemblyModel : BindableBase
    {
        public decimal areaId { get; set; }
        public decimal CheckItemId { get; set; }
        public decimal GroupId { get; set; }
        public decimal Ab_con_Id { get; set; }
        public int DefectPriority { get; set; }
        public string Ab_Con_Name { get; set; }
        public decimal MinValue { get; set; }
        public decimal MaxValue { get; set; }
        public bool IsActualValue { get; set; }
        public string Ab_Con_ActualValue { get; set; }

        public decimal ZoneID { get; set; }
        private Color _itemBgColor = Color.FromHex("#e3e4e8");
        public Color ItemBgColor
        {
            get { return _itemBgColor; }
            set { SetProperty(ref _itemBgColor, value); }
        }
        public byte[] DefectImageasByte { get; set; }
        public byte[] CheckItemWholeDefect { get; set; }
    }
}
