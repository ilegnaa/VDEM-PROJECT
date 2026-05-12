using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.VehicleSequence
{
    [DataContract]
    public class GetVehicleSequenceOP : OutputDto
    {
        [DataMember]
        public List<vehicleSequenceData> vehicleSequenceData { get; set; }

        public GetVehicleSequenceOP()
        {
            vehicleSequenceData = new List<vehicleSequenceData>();
        }
    }
    public class vehicleSequenceData
    {
        public string PK_ID { get; set; }
        public string PK_ID_PLANT { get; set; }
        public string PK_ID_DIVISION { get; set; }
        public string PK_ID_LINE { get; set; }

        public string ASSEMBLY_SEQ_NO { get; set; }
        public string BODY_NO { get; set; }
        public string VIN { get; set; }

        public string SUB_ASSEMBLY_NO { get; set; }

        public bool IS_HANEDASHI { get; set; }

        public vehicleSequenceData()
        {
            PK_ID = string.Empty;
            PK_ID_PLANT = string.Empty;
            PK_ID_DIVISION = string.Empty;
            PK_ID_LINE = string.Empty;
            ASSEMBLY_SEQ_NO = string.Empty;
            BODY_NO = string.Empty;
            VIN = string.Empty;
            SUB_ASSEMBLY_NO = string.Empty;
            IS_HANEDASHI = false;

        }

    }
}
