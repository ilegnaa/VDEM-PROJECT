using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Mobile.Database
{
    public class TB_M_PENDING_REASON : BindableBase
    {
        private decimal _PK_ID;
        public decimal PK_ID
        {
            get { return _PK_ID; }
            set { SetProperty(ref _PK_ID, value); }
        }
        private string _REASON_NAME;
        public string REASON_NAME
        {
            get { return _REASON_NAME; }
            set { SetProperty(ref _REASON_NAME, value); }
        }
        private bool _IS_ACTIVE;
        public bool IS_ACTIVE
        {
            get { return _IS_ACTIVE; }
            set { SetProperty(ref _IS_ACTIVE, value); }
        }
    }
}
