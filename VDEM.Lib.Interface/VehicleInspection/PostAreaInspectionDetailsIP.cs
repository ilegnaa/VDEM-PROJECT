using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database.Enumerators;

namespace VDEM.Lib.Interface.VehicleInspection
{
    [DataContract]
    public class PostAreaInspectionDetailsIP : InputDto
    {
        [DataMember]
        public string vehicleURN { get; set; }
        [DataMember]
        public int defectSource { get; set; }
        [DataMember]
        public List<CheckItemDetails> areaInspectionDetails { get; set; }
        public PostAreaInspectionDetailsIP()
        {
            vehicleURN = string.Empty;
            userId = string.Empty;
            defectSource = (int)Enumerators.VehicleInspection.DefectSource.WebDeclared;
            processCode = string.Empty;
            areaInspectionDetails = new List<CheckItemDetails>();
        }
    }
    [DataContract]
    public class CheckItemDetails
    {
        [DataMember]
        public int chkItemAbnConId { get; set; }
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
        public CheckItemDetails()
        {
            chkItemAbnConId = 0;
            areaId = 0;
            actualValue = string.Empty;
            isClosed = (int)Enumerators.VehicleInspection.DefectStatus.NotClosed;
            declarationType = (int)Enumerators.VehicleInspection.DeclarationType.AreaInspection;
            isPhotoGrid = false;
            zonePkid = 0;
            zoneName = string.Empty;
            defectImageInByte = null;
        }
    }
}
