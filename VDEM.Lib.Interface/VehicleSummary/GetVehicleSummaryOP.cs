using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.VehicleSummary
{
    [DataContract]
    public class GetVehicleSummaryOP : OutputDto
    {

        [DataMember]
        public List<TB_M_RANK_SUMMARY> tB_M_RANK_SUMMARY { get; set; }
        [DataMember]
        public int TotalVehiclesCount { get; set; }
        [DataMember]
        public int TotalDefectsCount { get; set; }
        [DataMember]
        public int TotalDeclaration { get; set; }


        public GetVehicleSummaryOP()
        {
            TotalVehiclesCount = 0;
            TotalDefectsCount = 0;
            TotalDeclaration = 0;


        }

    }
}
