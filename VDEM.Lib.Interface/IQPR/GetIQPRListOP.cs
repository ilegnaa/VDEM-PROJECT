using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.IQPR
{
    [DataContract]
    public class GetIQPRListOP : OutputDto
    {
        [DataMember]
        public List<IQPRLIST> IQPRList { get; set; }

        [DataMember]
        public List<TB_M_IQPR_STATUS> iqprStatus { get; set; }

        [DataMember]
        public List<TB_M_IQPR_AUDIT> iqprAudit { get; set; }

        [DataMember]
        public List<TB_M_IQPR_REPLY> iqprReply { get; set; }

        [DataMember]
        public List<IQPRDATA> iqprData { get; set; }

        [DataMember]
        public List<TB_M_MANUAL_SFX_MAP> tmpMaster { get; set; }

        [DataMember]
        public List<TB_M_KATASHIKI_MASTER> katashikiMaster { get; set; }

        [DataMember]
        public List<TB_M_SUFFIX_MASTER> suffixMaster { get; set; }

        [DataMember]
        public List<TB_M_BRAND_NAME> brandMaster { get; set; }

        [DataMember]
        public List<TB_M_LINE_MASTER> lineMaster { get; set; }

        [DataMember]
        public IQPR_HEADER_DATA headerData { get; set; }

        [DataMember]
        public List<TB_M_IQPR_TRANSACTION> transactionData { get; set; }

        [DataMember]
        public List<CummulativeData> Cummulative { get; set; }

        public GetIQPRListOP()
        {
            IQPRList = new List<IQPRLIST>();
            iqprStatus = new List<TB_M_IQPR_STATUS>();
            iqprAudit = new List<TB_M_IQPR_AUDIT>();
            iqprData = new List<IQPRDATA>();
            tmpMaster = new List<TB_M_MANUAL_SFX_MAP>();
            katashikiMaster = new List<TB_M_KATASHIKI_MASTER>();
            suffixMaster = new List<TB_M_SUFFIX_MASTER>();
            brandMaster = new List<TB_M_BRAND_NAME>();
            lineMaster = new List<TB_M_LINE_MASTER>();
            headerData = new IQPR_HEADER_DATA();
            transactionData = new List<TB_M_IQPR_TRANSACTION>();
            iqprReply = new List<TB_M_IQPR_REPLY>();
            Cummulative = new List<CummulativeData>();
        }
    }

    public class IQPRLIST
    {
        public decimal PK_ID_DEFECT_H { get; set; }
        public DateTime? DEFECT_CREATED_DATE { get; set; }
        public string SHIFT { get; set; }
        public string COLOUR { get; set; }
        public string SUFFIX { get; set; }
        public string VIN { get; set; }
        public string IQPR_NO { get; set; }
        public string DEFECT_RESP { get; set; }
        public string DEFECT_RANK { get; set; }
        public string DEFECT_TITLE { get; set; }
        public string DEFECT_DESCRIPTION { get; set; }
        public string DEFECT_IMAGE { get; set; }
        public string BODY_NO { get; set; }
        public string LINE { get; set; }
        public string ABNORMAL_CONDITION { get; set; }
        public string SPEC_CONDITION { get; set; }
        public DateTime? REPLY_DUE_DATE { get; set; }
        public int? priorityId { get; set; }
        public int RepeatCount { get; set; }
        public bool isFilePresent { get; set; }
        public IQPRLIST()
        {
            PK_ID_DEFECT_H = 0;
            DEFECT_CREATED_DATE = DateTime.Now;
            SHIFT = string.Empty;
            COLOUR = string.Empty;
            SUFFIX = string.Empty;
            VIN = string.Empty;
            IQPR_NO = string.Empty;
            DEFECT_RESP = string.Empty;
            DEFECT_RANK = string.Empty;
            DEFECT_TITLE = string.Empty;
            DEFECT_DESCRIPTION = string.Empty;
            DEFECT_IMAGE = string.Empty;
            BODY_NO = string.Empty;
            LINE = string.Empty;
            ABNORMAL_CONDITION = string.Empty;
            priorityId = 0;
            RepeatCount = 0;
            isFilePresent = true;
            REPLY_DUE_DATE = new DateTime();
        }
    }

    public class CHECKITEM
    {
        public int? PRIORITY_VALUE { get; set; }
        public int PK_ID { get; set; }
        public  CHECKITEM() 
        {
            PRIORITY_VALUE = 0;
            PK_ID = 0;
        }
    }

    public class IQPRDATA
    {
        public string DEFECT_TITLE { get; set; }
        public decimal PK_ID { get; set; }
        public string IQPR_NO { get; set; }
        public IQPRDATA()
        {
            DEFECT_TITLE = string.Empty;
            IQPR_NO = string.Empty;
            PK_ID = 0;
        }
    }

    public class CummulativeData
    {
        public string shopName { get; set; }
        public List<string> iqprValues { get; set; }
        public CummulativeData()
        {
            shopName = string.Empty;
            iqprValues = new List<string>();
        }
    }
}
