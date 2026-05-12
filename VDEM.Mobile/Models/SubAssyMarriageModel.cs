using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;

namespace VDEM.Mobile.Models
{
    public class SubAssyMarriageModel : BindableBase
    {

        private decimal _selectedItem;
        public decimal SelectedItem
        {
            get { return _selectedItem; }
            set { SetProperty(ref _selectedItem, value); }
        }
        private string _subAssyPartName;
        public string SubAssyPartName
        {
            get { return _subAssyPartName; }
            set { SetProperty(ref _subAssyPartName, value); }
        }
        public string SubAssyPartSeq { get; set; }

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


        private string _sliderColor = "#A9A9A9";
        public string SliderColor
        {
            get { return _sliderColor; }
            set { SetProperty(ref _sliderColor, value); }
        }

        private string _ENTERED_FIELD_VALUE;
        public string ENTERED_FIELD_VALUE
        {
            get { return _ENTERED_FIELD_VALUE; }
            set { SetProperty(ref _ENTERED_FIELD_VALUE, value); }
        }
        private bool _isSkipped;
        public bool IS_SKIPPED
        {
            get { return _isSkipped; }
            set { SetProperty(ref _isSkipped, value); }
        }
        private bool _isSuffixMismatch;
        public bool IS_SUFFIX_MISMATCH
        {
            get { return _isSuffixMismatch; }
            set { SetProperty(ref _isSuffixMismatch, value); }
        }
        private bool _isColorMismatch;
        public bool IS_COLOR_MISMATCH
        {
            get { return _isColorMismatch; }
            set { SetProperty(ref _isColorMismatch, value); }
        }
        private bool _isMarriageCompleted;
        public bool IS_MARRIAGE_COMPLETED
        {
            get { return _isMarriageCompleted; }
            set { SetProperty(ref _isMarriageCompleted, value); }
        }
        private decimal _suffix_From;
        public decimal SUFFIX_FROM
        {
            get { return _suffix_From; }
            set { SetProperty(ref _suffix_From, value); }
        }
        private decimal _suffix_To;
        public decimal SUFFIX_TO
        {
            get { return _suffix_To; }
            set { SetProperty(ref _suffix_To, value); }
        }
        private decimal _color_From;
        public decimal COLOR_FROM
        {
            get { return _color_From; }
            set { SetProperty(ref _color_From, value); }
        }
        private decimal _color_To;
        public decimal COLOR_TO
        {
            get { return _color_To; }
            set { SetProperty(ref _color_To, value); }
        }
        private decimal _qrcodelength;
        public decimal QRCODE_LENGTH
        {
            get { return _qrcodelength; }
            set { SetProperty(ref _qrcodelength, value); }
        }
        private ImageSource _subAssyPartImage;
        public ImageSource SubAssyPartImage
        {
            get { return _subAssyPartImage; }
            set { SetProperty(ref _subAssyPartImage, value); }
        }
        private string _suffix;
        public string SUFFIX
        {
            get { return _suffix; }
            set { SetProperty(ref _suffix, value); }
        }
        private string _color;
        public string COLOR
        {
            get { return _color; }
            set { SetProperty(ref _color, value); }
        }
        private decimal _pK_ID_LINE;
        public decimal PK_ID_LINE
        {
            get { return _pK_ID_LINE; }
            set { SetProperty(ref _pK_ID_LINE, value); }
        }
        private bool _iS_COLOR_REQUIRED;
        public bool IS_COLOR_REQUIRED
        {
            get { return _iS_COLOR_REQUIRED; }
            set { SetProperty(ref _iS_COLOR_REQUIRED, value); }
        }

        private string _SUB_ASSY_PART_NUMBER;
        public string SUB_ASSY_PART_NUMBER
        {
            get { return _SUB_ASSY_PART_NUMBER; }
            set { SetProperty(ref _SUB_ASSY_PART_NUMBER, value); }
        }
        private decimal _SUB_ASSY_FROM;
        public decimal SUB_ASSY_FROM
        {
            get { return _SUB_ASSY_FROM; }
            set { SetProperty(ref _SUB_ASSY_FROM, value); }
        }
        private decimal _SUB_ASSY_TO;
        public decimal SUB_ASSY_TO
        {
            get { return _SUB_ASSY_TO; }
            set { SetProperty(ref _SUB_ASSY_TO, value); }
        }
        private int _specReason;
        public int SpecReason
        {
            get { return _specReason; }
            set { SetProperty(ref _specReason, value); }
        }
        private decimal _PK_ID_SUB_ASSY_MASTER;
        public decimal PK_ID_SUB_ASSY_MASTER
        {
            get { return _PK_ID_SUB_ASSY_MASTER; }
            set { SetProperty(ref _PK_ID_SUB_ASSY_MASTER, value); }
        }
        private decimal _katashiki_From;
        public decimal KATASHIKI_FROM
        {
            get { return _katashiki_From; }
            set { SetProperty(ref _katashiki_From, value); }
        }
        private decimal _katashiki_To;
        public decimal KATASHIKI_TO
        {
            get { return _katashiki_To; }
            set { SetProperty(ref _katashiki_To, value); }
        }
        private bool _isKatashikiMismatch;
        public bool IS_KATASHIKI_MISMATCH
        {
            get { return _isKatashikiMismatch; }
            set { SetProperty(ref _isKatashikiMismatch, value); }
        }
        private decimal _SUB_ASSY_PART_LENGTH;
        public decimal SUB_ASSY_PART_LENGTH
        {
            get { return _SUB_ASSY_PART_LENGTH; }
            set { SetProperty(ref _SUB_ASSY_PART_LENGTH, value); }
        }

    }
}
