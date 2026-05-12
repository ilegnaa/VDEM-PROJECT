using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Mobile.Models
{
    public class ManualColorMap : BindableBase
    {
        public decimal manual { get; set; }
        public decimal color { get; set; }

        public override bool Equals(object obj)
        {
            if (obj is ManualColorMap other)
                return manual == other.manual && color == other.color;
            return false;
        }

        public override int GetHashCode()
        {
            return manual.GetHashCode() ^ color.GetHashCode();
        }
    }

}
