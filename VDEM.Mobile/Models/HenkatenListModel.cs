using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Mobile.Models
{

    public class HenkatenListModel : BindableBase
    {
        private decimal _pkID_Henkaten;
        public decimal PkID_Henkaten
        {
            get { return _pkID_Henkaten; }
            set
            {
                SetProperty(ref _pkID_Henkaten, value);
            }
        }
        private string _henkaten_Title;
        public string Henkaten_Title
        {
            get { return _henkaten_Title; }
            set { SetProperty(ref _henkaten_Title, value); }
        }
        private string _henkaten_Description;
        public string Henkaten_Description
        {
            get { return _henkaten_Description; }
            set { SetProperty(ref _henkaten_Description, value); }
        }
        private string  _henkaten_Process;
        public string Henkaten_Process
        {
            get { return _henkaten_Process; }
            set { SetProperty(ref _henkaten_Process, value); }
        }
       
    }
}
