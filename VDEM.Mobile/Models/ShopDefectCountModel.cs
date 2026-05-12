using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace VDEM.Mobile.Models
{
    public class ShopDefectCountModel : BindableBase
    {
        private int __PK_ID_DIVISION;
        public int PK_ID_DIVISION
        {
            get { return __PK_ID_DIVISION; }
            set { SetProperty(ref __PK_ID_DIVISION, value); }
        }
        private int _PK_ID_DEFECT_RESP;
        public int PK_ID_DEFECT_RESP
        {
            get { return _PK_ID_DEFECT_RESP; }
            set { SetProperty(ref _PK_ID_DEFECT_RESP, value); }
        }
        private string _SHOP_NAME;
        public string SHOP_NAME
        {
            get { return _SHOP_NAME; }
            set { SetProperty(ref _SHOP_NAME, value); }
        }
        private int _DEFECT_COUNT;
        public int DEFECT_COUNT
        {
            get { return _DEFECT_COUNT; }
            set { SetProperty(ref _DEFECT_COUNT, value); }
        }


    }
}
