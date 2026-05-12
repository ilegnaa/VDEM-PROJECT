using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.VehicleDefectList
{
    [DataContract]
    public class PutVehicleDefectListEditIP : InputDto
    {
        [DataMember]
        public List<string> DefectID { get; set; }

        [DataMember]
        public decimal ShopID { get; set; }

        [DataMember]
        public decimal RankID { get; set; }

        public PutVehicleDefectListEditIP()
        {
            DefectID = new List<string>();
            ShopID = 0;
            RankID = 0;
        }
    }
}
