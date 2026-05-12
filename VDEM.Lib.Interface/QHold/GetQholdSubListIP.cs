using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.QHold
{
    [DataContract]
    public class GetQholdSubListIP : InputDto
    {
        [DataMember]
        public string shiftName { get; set; }

        [DataMember]
        public string brandName { get; set; }

        [DataMember]
        public string engineName { get; set; }

        [DataMember]
        public string suffixName { get; set; }

        [DataMember]
        public string colorName { get; set; }

        [DataMember]
        public string vin { get; set; }

        [DataMember]
        public string bodyNo { get; set; }

        [DataMember]
        public string assyNo { get; set; }

        [DataMember]
        public string statusName { get; set; }

        [DataMember]
        public string QHOLD_APPLY_STATUS { get; set; }
        [DataMember]
        public decimal qholdNo { get; set; }
        [DataMember]
        public string modelName { get; set; }

        public GetQholdSubListIP()
        {
            shiftName = string.Empty;
            brandName = string.Empty;
            engineName = string.Empty;
            suffixName = string.Empty;  
            colorName = string.Empty;   
            vin = string.Empty;
            bodyNo = string.Empty;
            assyNo = string.Empty;
            statusName = string.Empty;
            QHOLD_APPLY_STATUS = string.Empty;
            qholdNo = new decimal();
            modelName = string.Empty;
        }
    }
}
