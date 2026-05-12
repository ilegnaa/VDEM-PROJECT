using Newtonsoft.Json;
using Prism.Mvvm;
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Mobile.Database
{
    public class CaptureDefectList : BindableBase
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string ShopName { get; set; }
    }
}
