using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database.Enumerators;

namespace VDEM.Lib.Interface.VehicleInspection
{
    [DataContract]
    public class PostQholdInspectionDetailsIP : InputDto
    {
        [DataMember]
        public string vehicleVIN { get; set; }
        [DataMember]
        public int shiftId { get; set; }
        [DataMember]
        public string lineCode { get; set; }
        [DataMember]
        public int defectSource { get; set; }
        [DataMember]
        public string applicationPath { get; set; }
        [DataMember]
        public string defectImagePath { get; set; }
        [DataMember]
        public int scanHistoryId { get; set; }
       
        [DataMember]
        public List<QholdDetails> qHoldInspectionDetails { get; set; }

        [DataMember]
        public string Inspection_Decision { get; set; }

        [DataMember]
        public string vehicleURN { get; set; }

        [DataMember]
        public List<QholdDetails> qholdInspectionDetails { get; set; }
        public PostQholdInspectionDetailsIP()
        {
            vehicleVIN = string.Empty;
            userId = string.Empty;
            processCode = string.Empty;
            scanHistoryId = 0;
            defectSource = (int)Enumerators.VehicleInspection.DefectSource.WebDeclared;
            qHoldInspectionDetails = new List<QholdDetails>(); 
            Inspection_Decision = string.Empty;
            vehicleURN = string.Empty;
            userId = string.Empty;
            defectSource = (int)Enumerators.VehicleInspection.DefectSource.WebDeclared;
            processCode = string.Empty;
            qholdInspectionDetails = new List<QholdDetails>();
        }
    }
    [DataContract]
    public class QholdDetails
    {
       
        [DataMember]
        public int qHoldId { get; set; }

        [DataMember]
        public int areaId { get; set; }


        [DataMember]
        public string actualValue { get; set; }
        [DataMember]
        public int declarationType { get; set; }
        [DataMember]
        public int isClosed { get; set; }
        [DataMember]
        public bool isPhotoGrid { get; set; } 
        [DataMember]
        public int zonePkid { get; set; }
        [DataMember]
        public string zoneName { get; set; }
        [DataMember]
        public byte[] defectImageInByte { get; set; }
        public QholdDetails()
        {

            qHoldId = 0;
            areaId = 0;
            actualValue = string.Empty;
            isClosed = (int)Enumerators.VehicleInspection.DefectStatus.NotClosed;
            declarationType = (int)Enumerators.VehicleInspection.DeclarationType.QholdDeclaration;
            isPhotoGrid = false;
            zonePkid = 0;
            zoneName = string.Empty;
            defectImageInByte = null;
        }
    }
}
