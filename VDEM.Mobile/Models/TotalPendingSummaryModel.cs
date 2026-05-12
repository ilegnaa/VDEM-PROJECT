using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Mobile.Models
{
    public class TotalPendingSummaryModel
    {
        public int Index { get; set; }
        public string ProcessName { get; set; }
        public int PendingCount { get; set; }
    }
}
