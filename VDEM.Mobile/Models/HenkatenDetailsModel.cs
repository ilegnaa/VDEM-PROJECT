using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Mobile.Models
{
    public class HenkatenDetailsModel : BindableBase
    {
        private string _henkaten_process;
        public string Henkaten_Process_Name
        {
            get { return _henkaten_process; }
            set { SetProperty(ref _henkaten_process, value); }
        }
        private decimal _henkaten_PK_ID_Process;
        public decimal Henkaten_PK_ID_Process
        {
            get { return _henkaten_PK_ID_Process; }
            set { SetProperty(ref _henkaten_PK_ID_Process, value); }
        }
        private string _source_Screen;
        public string Source_Screem
        {
            get { return _source_Screen; }
            set { SetProperty(ref _source_Screen, value); }
        }

    }
}
