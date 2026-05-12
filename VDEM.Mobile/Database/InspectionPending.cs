using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Mobile.Database
{
    public class InspectionPending
    {
        public decimal AreaId { get; set; }
        public string Reason { get; set; }
        public int DeclarationType { get; set; }
    }
}
