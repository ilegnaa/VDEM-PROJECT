using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TransactionWeb
{
    [DataContract]
    public class GetInlineRepairListOP : OutputDto
    {
        [DataMember]
        public List<VehicleDefectData> InlineRepairDefectData { get;set; }
        [DataMember]
        public VehicleDetails VehicleDetails { get; set; }

        [DataMember]
        public string body_no { get; set; }

        [DataMember]
        public bool IsSubassyExists { get; set; }
        public GetInlineRepairListOP()
        {
            VehicleDetails = new VehicleDetails();
            body_no = string.Empty;
            InlineRepairDefectData= new List<VehicleDefectData> ();
            IsSubassyExists = false;
        }
    }
    public class VehicleDetails
    {
        public List<string> VIN { get; set; }
        public List<string> SUBASSY { get; set; }

        public VehicleDetails()
        {
            VIN = new List<string>();
            SUBASSY = new List<string>();
        }
    }
    public class VehicleDefectData
    {
        public string checkItem { get; set; }
        public string abcondition { get; set; }
        public string division { get; set; }
        public string VIN { get; set; }
        public string SubAssyNo { get; set; }
        public string ModelName { get; set; }
        public string BrandName { get; set; }
        public string BodyNo { get; set; }
        public string SuffixCd { get; set; }
        public string ColorCd { get; set; }
        public bool IsVehicleInQI { get; set; }
        public int PK_ID { get; set; }
        public string PK_ID_VEHICLE { get; set; }
        public string Assemblyseqno { get; set; }
        public string LineName { get; set; }
        public string ProcessName { get; set; }
        public string DefectRank { get; set; }
        public string ReinspectionDecision { get; set; }
        public string InlineRepairComment { get; set; }
        public string Defectshop { get; set; }
        public string Declartiontype { get; set; }
        public string Repairby { get; set; }
        public string RepairDate { get; set; }
        public string IS_DEFECT_PHOTO { get; set; }
        public string DEFECT_NO { get; set; }
        public string REPAIRED_AUTH_BY { get; set; }
    }
}
