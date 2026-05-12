using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.IQPR
{
    [DataContract]
    public class GetIQPRGenerationDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_IQPR_GENERATION iqprGeneration { get; set; }

        [DataMember]
        public TB_M_IQPR_STATUS iqprStatus { get; set; }

        [DataMember]
        public List<PAST_DATA> iqprPastData { get; set; }

        [DataMember]
        public IQPR_HEADER_DATA headerData { get; set; }

        [DataMember]
        public List<TB_M_IQPR_TRANSACTION> transaction { get; set; }

        [DataMember]
        public VEHICLE_DATA vehicleData { get; set; }

        public GetIQPRGenerationDetailOP()
        {
            iqprGeneration = new TB_M_IQPR_GENERATION();
            iqprStatus = new TB_M_IQPR_STATUS();
            iqprPastData = new List<PAST_DATA>();
            headerData = new IQPR_HEADER_DATA();
            transaction = new List<TB_M_IQPR_TRANSACTION>();
            vehicleData = new VEHICLE_DATA();
        }
    }

    public class PAST_DATA 
    {
        public string iqprNo { get; set; }
        public decimal PK_ID { get; set; }
        public DateTime? iqprDate { get; set; }
        public PAST_DATA()
        {
            iqprNo = string.Empty;
            PK_ID = 0;
            iqprDate = DateTime.Now;
        }
    }

    public class IQPR_HEADER_DATA
    {
        public string IQPR_NO { get; set; }
        public string DEFECT_TITLE { get; set; }
        public string DEFECT_DESCRIPTION { get; set; }
        public string ABNORMAL_CONDITION { get; set; }
        public string SPEC_CONDITION {  get; set; }
        public string DEFECT_CATEGORY { get; set; }
        public string RANK { get; set; }
        public string RESP { get; set; }
        public string LINE { get; set; }

        public IQPR_HEADER_DATA()
        {
            IQPR_NO = string.Empty;
            DEFECT_TITLE = string.Empty;
            DEFECT_DESCRIPTION = string.Empty;
            ABNORMAL_CONDITION = string.Empty;
            SPEC_CONDITION = string.Empty;
            DEFECT_CATEGORY = string.Empty;
            RANK = string.Empty;
            LINE = string.Empty;
            RESP = string.Empty;
        }
    }

    public class VEHICLE_DATA
    {
        public string ASSY_NO { get; set; }
        public string BODY_NO { get; set; }
        public string COLOUR { get; set; }
        public string SUFFIX { get; set; }
        public string SHIFT { get; set; }
        public decimal PK_ID { get; set; }
        public string VIN { get; set; }
        public string PLANT_NAME { get; set; }
        public string MODEL_NAME { get; set; }

        public VEHICLE_DATA()
        {
            ASSY_NO = string.Empty;
            BODY_NO = string.Empty;
            COLOUR = string.Empty;
            SUFFIX = string.Empty;
            SHIFT = string.Empty;
            PK_ID = 0;
            VIN  = string.Empty;
            PLANT_NAME = string.Empty;
            MODEL_NAME = string.Empty;
        }
    }
}
