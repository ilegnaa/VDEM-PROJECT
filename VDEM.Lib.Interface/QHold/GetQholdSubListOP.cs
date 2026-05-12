using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.QHold
{
    [DataContract]
    public class GetQholdSubListOP: OutputDto
    {
        [DataMember]
        public List<VehicleDetailList> subVinList { get; set; }

        public GetQholdSubListOP()
        {
            subVinList = new List<VehicleDetailList>();
        }
    }
    
    public class VehicleDetailList
    {
        public decimal PK_ID { get; set; }
        public string VIN { get; set; }
        public string BODY_NO { get; set; }
        public string ASSEMBLY_SEQ_NO { get; set; }
        public string SUFFIX_CD { get; set; }
        public string ENGINE_NAME { get; set; }
        public string COLOR_CD { get; set; }
        public DateTime? UPDATE_ON { get; set; }
        public string BRAND_NAME { get; set; }
        public string MODEL_NAME { get; set; }
        public string QHOLD_APPLY_STATUS { get; set; }
        public DateTime? QHOLD_APPLY_DATETIME { get; set; }
        public string KAKU_STATUS { get; set; }
        public string UPDATE_BY { get; set; }
        public DateTime? UPDATE_DATE { get; set; }
        public string SHIFT_NAME { get; set; }
        public string DEFECT_NO { get; set; }
    }
}
