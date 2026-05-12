using Prism.Mvvm;
using Xamarin.Forms;
using System;
using System.Collections.Generic;
using Xamarin.Forms.Shapes;

namespace VDEM.Mobile.Models
{
    public class CriticalCheckitemModel : BindableBase
    {
       
        private decimal _PK_ID_HENKATEN;
        public decimal PK_ID_HENKATEN
        {
            get { return _PK_ID_HENKATEN; }
            set { SetProperty(ref _PK_ID_HENKATEN, value); }
        }

        private string _HENKATEN_NAME;
        public string HENKATEN_NAME
        {
            get { return _HENKATEN_NAME; }
            set { SetProperty(ref _HENKATEN_NAME, value); }
        }

        private decimal _PK_ID_CHECKITEM;
        public decimal PK_ID_CHECKITEM
        {
            get { return _PK_ID_CHECKITEM; }
            set { SetProperty(ref _PK_ID_CHECKITEM, value); }
        }

        private string _CHECKITEM_NAME;
        public string CHECKITEM_NAME
        {
            get { return _CHECKITEM_NAME; }
            set { SetProperty(ref _CHECKITEM_NAME, value); }
        }

        private decimal _PK_ID_ABNORMAL_CONDITION;
        public decimal PK_ID_ABNORMAL_CONDITION
        {
            get { return _PK_ID_ABNORMAL_CONDITION; }
            set { SetProperty(ref _PK_ID_ABNORMAL_CONDITION, value); }
        }

        private string _ABNORMAL_CONDITION;
        public string ABNORMAL_CONDITION
        {
            get { return _ABNORMAL_CONDITION; }
            set { SetProperty(ref _ABNORMAL_CONDITION, value); }
        }

        private decimal _PK_ID_PROBLEM_SOURCE;
        public decimal PK_ID_PROBLEM_SOURCE
        {
            get { return _PK_ID_PROBLEM_SOURCE; }
            set { SetProperty(ref _PK_ID_PROBLEM_SOURCE, value); }
        } 
        private decimal _PK_ID_PROCESS;
        public decimal PK_ID_PROCESS
        {
            get { return _PK_ID_PROCESS; }
            set { SetProperty(ref _PK_ID_PROCESS, value); }
        }
        private string _PROCESS_NAME;
        public string PROCESS_NAME
        {
            get { return _PROCESS_NAME; }
            set { SetProperty(ref _PROCESS_NAME, value); }
        }

        private decimal _PK_ID_CHEKITEM_GR_ABR_CON;
        public decimal PK_ID_CHEKITEM_GR_ABR_CON
        {
            get { return _PK_ID_CHEKITEM_GR_ABR_CON; }
            set { SetProperty(ref _PK_ID_CHEKITEM_GR_ABR_CON, value); }
        }
        private decimal _PK_ID_AREA;
        public decimal PK_ID_AREA
        {
            get { return _PK_ID_AREA; }
            set { SetProperty(ref _PK_ID_AREA, value); }
        }
        private decimal _PK_ID_DEFECT_PRIORITY;
        public decimal PK_ID_DEFECT_PRIORITY
        {
            get { return _PK_ID_DEFECT_PRIORITY; }
            set { SetProperty(ref _PK_ID_DEFECT_PRIORITY, value); }
        }

        private Color _CHECKITEMBGCOLOR = Color.FromHex("#5dc4fc");
        public Color CHECKITEMBGCOLOR
        {
            get { return _CHECKITEMBGCOLOR; }
            set { SetProperty(ref _CHECKITEMBGCOLOR, value); }
        }
        public ImageSource PRIORITY_IMAGE { get; set; }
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
        public List<Zone1> ZonesList { get; set; } = new List<Zone1>();
        public List<CheckItemDefectModel1> DefectDetails { get; set; }
        public decimal PRIORITY_ID { get; set; }

    }
    public class Zone1
    {
        public decimal ZoneId { get; set; }
        public decimal ZoneSeq { get; set; }
        public string ZoneName { get; set; }
        public int ZoneRatio { get; set; }
    }
    public class CheckItemDefectModel1
    {
        public int DefectId { get; set; }
        public Zone1 DefectZone { get; set; }
        public Ellipse DefectPosition { get; set; }
        public string AbnormalCondition { get; set; }
        public decimal Ab_Cond_Id { get; set; }
        public byte[] DefectImage { get; set; }
    }

}
    

