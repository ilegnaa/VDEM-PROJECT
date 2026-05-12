using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.VehicleSequence
{

    [DataContract]
    public class GetVehicleSequenceIP : InputDto
    {
        [DataMember]
        public string plantpkid { get; set; }

        [DataMember]
        public string divisionpkid { get; set; }
        [DataMember]
        public string linepkid { get; set; }

        [DataMember]
        public string vinNumber { get; set; }

        [DataMember]
        public string subassyNumber { get; set; }

        [DataMember]
        public bool isSubline { get; set; }

        public GetVehicleSequenceIP()
        {
            plantpkid = string.Empty;
            divisionpkid = string.Empty;
            linepkid = string.Empty;
            isSubline = false;
            vinNumber = string.Empty;
            subassyNumber = string.Empty;
        }
    }
}
