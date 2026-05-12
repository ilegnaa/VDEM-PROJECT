using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.TransactionWeb
{
    [DataContract]
    public class GetInlineRepairListIP: InputDto
    {
        [DataMember]
        public string plantName { get; set; }
        [DataMember]
        public string division { get; set; }
        [DataMember]
        public string line { get; set; }
        [DataMember]
        public List<string> processid { get; set; }
        [DataMember]
        public List<string> groupid { get; set; }
        [DataMember]
        public string shift { get; set; }
        [DataMember]
        public string defect { get; set; }
        [DataMember]
        public string status { get; set; }
        [DataMember]
        public bool IsVehicledetail { get; set; }
        [DataMember]
        public string Body_No { get; set; }
        [DataMember]
        public string VIN {get; set; }
        
        [DataMember]
        public string Scantype { get; set; }
        [DataMember]
        public string shop { get; set; }

        [DataMember]
        public string Subassyno { get; set; }

        [DataMember]
        public bool IsSubLine { get; set; }

        public GetInlineRepairListIP()
        {
            plantName = string.Empty;
            division = string.Empty;
            line = string.Empty;
            processid = new List<string>();
            groupid = new List<string>();
            shift = string.Empty;
            defect = string.Empty;
            status = string.Empty;
            IsVehicledetail = false;
            Body_No=string.Empty;
            Scantype = string.Empty;
            VIN = string.Empty;
            shop = string.Empty;
            Subassyno = string.Empty;
            IsSubLine = false;
        }

    }
}
