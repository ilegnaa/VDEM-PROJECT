using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using VDEM.Mobile.Database;
using VDEM.Mobile.Views;
using Xamarin.Forms;
using Xamarin.Forms.Shapes;

namespace VDEM.Mobile.Models
{
    public class CheckItemModel : BindableBase
    {
        public decimal CheckItemId { get; set; }
        public string CheckItemSeq { get; set; }
        public string ItemDescription { get; set; }
        public List<ItemGroupDetails> ItemGroupList { get; set; } = new List<ItemGroupDetails>();

        private int _listHeight;
        public int ListHeight
        {
            get { return _listHeight; }
            set { SetProperty(ref _listHeight, value); }
        }
        private Color _checkItemBgColor = Color.FromHex("#5dc4fc");
        public Color CheckItemBgColor
        {
            get { return _checkItemBgColor; }
            set { SetProperty(ref _checkItemBgColor, value); }
        }
        public decimal PriorityId { get; set; }
        public bool IsPriorityS { get; set; }
        public ImageSource PriorityImage { get; set; }
        public decimal areaId { get; set; }
        public bool IsImage { get; set; }
        private ImageSource _checkItemImage;
        public ImageSource CheckItemImage
        {
            get { return _checkItemImage; }
            set { SetProperty(ref _checkItemImage, value); }
        }
        private ImageSource _checkItemOriginalImage;
        public ImageSource CheckItemOriginalImage
        {
            get { return _checkItemOriginalImage; }
            set { SetProperty(ref _checkItemOriginalImage, value); }
        }
        public byte[] ImageasByte { get; set; }
        public byte[] MarkedImageasByte { get; set; }
        public List<Zone> ZonesList { get; set; } = new List<Zone>();
        public List<CheckItemDefectModel> DefectDetails { get; set; }

       
    }
    public class ItemGroupDetails : BindableBase
    {
        public decimal DefectPriority { get; set; }
        public decimal areaId { get; set; }
        public decimal CheckItemId { get; set; }
        public decimal GroupId { get; set; }
        private string _itemGroup;
        public string ItemGroup
        {
            get { return _itemGroup; }
            set { SetProperty(ref _itemGroup, value); }
        }
        public bool IsPriorityS { get; set; }
    }
    public class Zone
    {
        public decimal ZoneId { get; set; }
        public decimal ZoneSeq { get; set; }
        public string ZoneName { get; set; }
        public int ZoneRatio { get; set; }
    }
    public class CheckItemDefectModel
    {
        public int DefectId { get; set; }
        public Zone DefectZone { get; set; }
        public Ellipse DefectPosition { get; set; }
        public string AbnormalCondition { get; set; }
        public decimal Ab_Cond_Id { get; set; }
        public byte[] DefectImage { get; set; }
    }
}
