using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Interface.VehicleInspection;

namespace VDEM.Lib.Interface.TransactionWeb
{
    [DataContract]
    public class PutSubAssyMarriageNewIP : InputDto
    {
        [DataMember]
        public string SubAssyPartNo { get; set; }
        [DataMember]
        public decimal PK_ID_VEH_DEFECT { get; set; }
        [DataMember]
        public decimal PK_ID_PROCESS { get; set; }
        [DataMember]
        public decimal SubPartMasterPkId { get; set; }
        [DataMember]
        public decimal vehiclePKID { get; set; }
        [DataMember]
        public string linecode { get; set; }
        [DataMember]
        public string shopcode { get; set; }
        [DataMember]
        public bool isMarriageCondition { get; set; }
        [DataMember]
        public decimal divisionid { get; set; }
        [DataMember]
        public string createdby { get; set; }
        [DataMember]
        public int shiftId { get; set; }
        [DataMember]
        public string vehicleVIN { get; set; }
        [DataMember]
        public string defectDescription { get; set; }
        [DataMember]
        public List<SubAssyMarriageDefectDetails> subAssyMarriageDefects { get; set; }
        [DataMember]
        public decimal QIdivisionId { get; set; }

        public PutSubAssyMarriageNewIP()
        {
            SubAssyPartNo = string.Empty;
            PK_ID_VEH_DEFECT = 0;
            PK_ID_PROCESS = 0;
            SubPartMasterPkId = 0;
            vehiclePKID = 0;
            linecode = string.Empty;
            shopcode = string.Empty;
            isMarriageCondition = false;
            divisionid = 0;
            createdby = string.Empty;
            shiftId =0;
            subAssyMarriageDefects = new List<SubAssyMarriageDefectDetails>();
            QIdivisionId = 0;
        }
    }
}
