using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.Report
{
    [DataContract]
    public class GetPrinterDetailsOP: OutputDto
    {
        [DataMember]
        public List<TB_M_PRINTER_DETAILS> printers { get; set; }

        public GetPrinterDetailsOP()
        {
            printers = new List<TB_M_PRINTER_DETAILS>();
        }
    }
    [DataContract]
    public class GetPrinterAvailabilityOP : OutputDto
    {
        [DataMember]
        public int printerAvailabilityFlag { get; set; }

        public GetPrinterAvailabilityOP()
        {
            printerAvailabilityFlag = -1;
        }
    }
}
