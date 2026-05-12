using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;

namespace VDEM.Mobile.Models
{
    public class AreaInspectionModel : BindableBase
    {
        public decimal AreaId { get; set; }
        public string AreaName { get; set; }
        public string AreaSeq { get; set; }
        public ImageSource AreaImage { get; set; }
        private bool _isPriorityS;
        public bool IsPriorityS
        {
            get { return _isPriorityS; }
            set { SetProperty(ref _isPriorityS, value); }
        }
        private Color _itemBgColor = Color.White;
        public Color ItemBgColor
        {
            get { return _itemBgColor; }
            set { SetProperty(ref _itemBgColor, value); }
        }
        public bool IsWholeDefect { get; set; }
        public ImageSource PriorityImage { get; set; }
    }
}
