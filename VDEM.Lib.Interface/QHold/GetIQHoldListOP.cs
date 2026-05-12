using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.QHold
{
    [DataContract]
    public class GetIQHoldListOP : OutputDto
    {
        [DataMember]
        public List<VEHICLE> QHoldApplication { get; set; }

        public GetIQHoldListOP()
        {
            QHoldApplication = new List<VEHICLE>();
        }
    }
    public class VEHICLE
    {
        public decimal PK_ID { get; set; }
        public string MODEL_NAME { get; set; }
        public string VIN { get; set; }
        public string BODY_NO { get; set; }
        public decimal ASSEMBLY_SEQ_NO { get; set; }
        public string SUFFIX_CD { get; set; }
        public string ENGINE_NAME { get; set; }
        public string COLOR_CD { get; set; }
        public string BRAND_NAME { get; set; }
        public DateTime? UPDATE_ON { get; set; }
        public DateTime? SCANNED_DATE { get; set; }
        public string LINE_NAME { get; set; }
        public String MANUAL_CD { get; set; }
        public VEHICLE()
        {
            PK_ID = 0;
            MODEL_NAME = string.Empty;
            VIN = string.Empty;
            BODY_NO = string.Empty;
            ASSEMBLY_SEQ_NO = 0;
            SUFFIX_CD = string.Empty;
            ENGINE_NAME = string.Empty;
            COLOR_CD = string.Empty;
            BRAND_NAME = string.Empty;
            UPDATE_ON = DateTime.Now;
            SCANNED_DATE = DateTime.Now;
            LINE_NAME = string.Empty;
            MANUAL_CD = String.Empty;
        }

    }
}
