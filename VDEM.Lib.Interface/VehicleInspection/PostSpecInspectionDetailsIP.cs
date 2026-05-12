using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database.Enumerators;

namespace VDEM.Lib.Interface.VehicleInspection
{
    [DataContract]
    public class PostSpecInspectionDetailsIP : InputDto
    {
        [DataMember]
        public string vehicleURN { get; set; }
        [DataMember]
        public int defectSource { get; set; }
        [DataMember]
        public List<SpecificationDetails> specInspectionDetails { get; set; }
        public PostSpecInspectionDetailsIP()
        {
            vehicleURN = string.Empty;
            userId = string.Empty;
            defectSource = (int)Enumerators.VehicleInspection.DefectSource.WebDeclared;
            processCode = string.Empty;
            specInspectionDetails = new List<SpecificationDetails>();
        }
    }
    [DataContract]
    public class SpecificationDetails
    {
        [DataMember]
        public int specCheckItemMapId { get; set; }
        [DataMember]
        public int selectedSpecConditionId { get; set; }
        [DataMember]
        public string GALCDefectDescription { get; set; }
        [DataMember]
        public int declarationType { get; set; }
        [DataMember]
        public int isClosed { get; set; }
        [DataMember]
        public string FamilyName { get; set; }
        [DataMember]
        public bool Is_Base_Value { get; set; }
        [DataMember]
        public int PROCESS_ID { get; set; }
        [DataMember]
        public string PROCESS_CODE { get; set; }
        [DataMember]
        public int VEHICLE_ENTRY { get; set; }
        [DataMember]
        public string DEFECT_NO { get; set; }
        [DataMember]
        public string STD_BASE_VALUE { get; set; }
        public SpecificationDetails()
        {
            specCheckItemMapId = 0;
            selectedSpecConditionId = 0;
            GALCDefectDescription = string.Empty;
            declarationType = (int)Enumerators.VehicleInspection.DeclarationType.SpecInspection;
            isClosed = (int)Enumerators.VehicleInspection.DefectStatus.NotClosed;
            FamilyName = string.Empty;
            Is_Base_Value = false;
            PROCESS_ID = 0;
            PROCESS_CODE = string.Empty;
            VEHICLE_ENTRY = 0;
            DEFECT_NO = string.Empty;
            STD_BASE_VALUE = string.Empty;
        }
    }
}
