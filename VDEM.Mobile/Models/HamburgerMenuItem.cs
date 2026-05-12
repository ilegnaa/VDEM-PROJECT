using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;

namespace VDEM.Mobile.Models
{
    public class HamburgerMenuItem
    {
        public HamburgerMenuItem()
        {
            TargetType = typeof(HamburgerMenuItem);
        }
        public int Id { get; set; }
        public string Title { get; set; }
        public string Value { get; set; }
        public Type TargetType { get; set; }
        public Color ItemBG { get; set; }
    }
}
