using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Mobile.Models
{

    public class OpenHenkatenModel
    {
        public decimal PK_ID_PROCESS { get; set; }
        public string Process_Name { get; set; }
        public string Henkaten_Reg_No { get; set; }
        public string Henkaten_Description { get; set; }
        public decimal Prev_Henkaten_Id { get; set; }

    }
}
