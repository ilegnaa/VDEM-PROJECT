using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.TransactionWeb;

namespace VDEM.Lib.Interface.TransactionWeb
{
    [DataContract]
    public class GetInlineRepairMasterIP : InputDto
    {
        [DataMember]
        public string Scantype {  get; set; }

        [DataMember]
        public string VIN  { get; set; }
        public GetInlineRepairMasterIP()
        {
            Scantype=string.Empty;
            VIN = string.Empty;
        }
    }
}
