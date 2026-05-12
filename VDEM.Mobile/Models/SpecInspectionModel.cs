using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using Xamarin.Forms;

namespace VDEM.Mobile.Models
{
    public class SpecInspectionModel : BindableBase
    {
        public decimal SpecItemId { get; set; }
        public string SpecName { get; set; }
        public string SpecCondition { get; set; }
        private ImageSource _specImage;
        public ImageSource SpecImage
        {
            get { return _specImage; }
            set { SetProperty(ref _specImage, value); }
        }
        private Color _itemBgColor;
        public Color ItemBackGroundColor
        {
            get { return _itemBgColor; }
            set { SetProperty(ref _itemBgColor, value); }
        }

    }
    public class SpecMainModel : BindableBase
    {
        public decimal SpecMappingId { get; set; }
        public decimal SpecId { get; set; }
        private decimal _selectedItem;
        public decimal SelectedItem
        {
            get { return _selectedItem; }
            set { SetProperty(ref _selectedItem, value); }
        }
        public decimal StandardItem { get; set; }
        public string SpecName { get; set; }
        public string SpecItemSeq { get; set; }

        private string _defectDescrip;
        public string DefectDescrip
        {
            get { return _defectDescrip; }
            set { SetProperty(ref _defectDescrip, value); }
        }

        private bool _defectDescVisibility;
        public bool DefectDescripVisibility
        {
            get { return _defectDescVisibility; }
            set { SetProperty(ref _defectDescVisibility, value); }
        }

        private ObservableCollection<SpecInspectionModel> _specInspecList;
        public ObservableCollection<SpecInspectionModel> SpecInspecList
        {
            get { return _specInspecList; }
            set { SetProperty(ref _specInspecList, value); }
        }
        private string _sliderColor = "#A9A9A9";
        public string SliderColor
        {
            get { return _sliderColor; }
            set { SetProperty(ref _sliderColor, value); }
        }

        private bool _GALC_FLAG;
        public bool GALC_FLAG
        {
            get { return _GALC_FLAG; }
            set { SetProperty(ref _GALC_FLAG, value); }
        }
        private bool _PART_SCAN_FLAG;
        public bool PART_SCAN_FLAG
        {
            get { return _PART_SCAN_FLAG; }
            set { SetProperty(ref _PART_SCAN_FLAG, value); }
        }
        private string _GALC_STD_FIELD;
        public string GALC_STD_FIELD
        {
            get { return _GALC_STD_FIELD; }
            set { SetProperty(ref _GALC_STD_FIELD, value); }
        }
        private string _GALC_STD_FIELD_VALUE;
        public string GALC_STD_FIELD_VALUE
        {
            get { return _GALC_STD_FIELD_VALUE; }
            set { SetProperty(ref _GALC_STD_FIELD_VALUE, value); }
        }
        private string _ENTERED_FIELD_VALUE;
        public string ENTERED_FIELD_VALUE
        {
            get { return _ENTERED_FIELD_VALUE; }
            set { SetProperty(ref _ENTERED_FIELD_VALUE, value); }
        }
        private string _PART_SCAN_STD_FIELD_VALUE;
        public string PART_SCAN_STD_FIELD_VALUE
        {
            get { return _PART_SCAN_STD_FIELD_VALUE; }
            set { SetProperty(ref _PART_SCAN_STD_FIELD_VALUE, value); }
        }

        private string _STD_CONDITION_RANGE;
        public virtual string STD_CONDITION_RANGE
        {
            get
            {
                return this._STD_CONDITION_RANGE;
            }
            set
            {
                this._STD_CONDITION_RANGE = value;
            }
        }
        private int _specReason;
        public int SpecReason
        {
            get { return _specReason; }
            set { SetProperty(ref _specReason, value); }
        }
        private string _STD_COND_RANGE_1;
        public virtual string STD_COND_RANGE_1
        {
            get
            {
                return this._STD_COND_RANGE_1;
            }
            set
            {
                this._STD_COND_RANGE_1 = value;
            }
        }
        private string _STD_COND_RANGE_2;
        public virtual string STD_COND_RANGE_2
        {
            get
            {
                return this._STD_COND_RANGE_2;
            }
            set
            {
                this._STD_COND_RANGE_2 = value;
            }
        }
        private string _CONDITION;
        public virtual string CONDITION
        {
            get
            {
                return this._CONDITION;
            }
            set
            {
                this._CONDITION = value;
            }
        }
        private string _COND_1;
        public virtual string COND_1
        {
            get
            {
                return this._COND_1;
            }
            set
            {
                this._COND_1 = value;
            }
        }
        private string _Family_Name;
        public virtual string Family_Name
        {
            get
            {
                return this._Family_Name;
            }
            set
            {
                this._Family_Name = value;
            }
        }
        private bool _IS_FAMILY_DEFECT;
        public bool IS_FAMILY_DEFECT
        {
            get { return _IS_FAMILY_DEFECT; }
            set { SetProperty(ref _IS_FAMILY_DEFECT, value); }
        }
        private bool _IS_BASE_VALUE;
        public bool IS_BASE_VALUE
        {
            get { return _IS_BASE_VALUE; }
            set { SetProperty(ref _IS_BASE_VALUE, value); }
        }
        private string _STD_BASE_VALUE;
        public virtual string STD_BASE_VALUE
        {
            get
            {
                return this._STD_BASE_VALUE;
            }
            set
            {
                this._STD_BASE_VALUE = value;
            }
        }
        private bool _IS_STD_COND_MISMATCH;
        public bool IS_STD_COND_MISMATCH
        {
            get { return _IS_STD_COND_MISMATCH; }
            set { SetProperty(ref _IS_STD_COND_MISMATCH, value); }
        }
    }
}
