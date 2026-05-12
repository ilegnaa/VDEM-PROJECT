using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.TransactionWeb
{
    [DataContract]
    public class PostInlineRepairDefectIP : InputDto
    {
        [DataMember]
        public decimal PK_ID_VEH_DEFECT_H { get; set; }
        [DataMember]
        public decimal PK_ID_RESP_SHOP { get; set; }
        [DataMember]
        public decimal PK_ID_RANK { get; set; }
        [DataMember]
        public decimal PK_ID_AREA { get; set; }
        [DataMember]
        public decimal PK_ID_CATEGORY { get; set; }
        [DataMember]
        public decimal PK_ID_PROCESS { get; set; }
        [DataMember]
        public string REPAIRED_BY { get; set; }
        [DataMember]
        public string UPDATE_BY { get; set; }
        [DataMember]
        public string REINSPECTION_DECISION { get; set; }
        [DataMember]
        public string Repaircomments { get; set; }
        [DataMember]
        public decimal PK_ID_VEHICLE { get; set; }
        [DataMember]
        public decimal PK_ID_SUBASSEMBLY { get; set; }
        [DataMember]
        public string subassypartno { get; set; }
        [DataMember]
        public bool IsSubassy { get; set; }
        [DataMember]
        public string REPAIRED_AUTH_BY { get; set; }
        public PostInlineRepairDefectIP()
        {
            PK_ID_VEH_DEFECT_H = 0;
            PK_ID_RESP_SHOP = 0;
            PK_ID_RANK = 0;
            PK_ID_AREA = 0;
            PK_ID_CATEGORY = 0;
            PK_ID_PROCESS = 0;
            REPAIRED_BY = string.Empty;
            UPDATE_BY = string.Empty;
            REINSPECTION_DECISION = string.Empty;
            Repaircomments = string.Empty;
            PK_ID_VEHICLE = 0;
            subassypartno = string.Empty;
            PK_ID_SUBASSEMBLY = 0;
            IsSubassy = false;
            REPAIRED_AUTH_BY = string.Empty;
        }
    }
}
