using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.HenkatenDetails
{
    [DataContract]
    public class GetHenkatenActionDetailsOP : OutputDto
    {
        // A list to hold Henkaten details
        [DataMember]
        public List<HenkatenDetail> HenkatenDetails { get; set; } = new List<HenkatenDetail>();
    }

    // Class to hold individual Henkaten detail items
    [DataContract]
    public class HenkatenDetail
    {
        // The name of the process for this Henkaten detail
        [DataMember]
        public string ProcessName { get; set; }

        // The name of the Henkaten
        [DataMember]
        public string HenkatenName { get; set; }

        // Replacing HenkatenConditionName with ActionDescription as per the updated query
        [DataMember]
        public string ActionDescription { get; set; }

        // User who created the record
        [DataMember]
        public string CreatedBy { get; set; }

        [DataMember]
        public string USER_NAME { get; set; }

        // The date and time when the record was created
        [DataMember]
        public string CreatedDate { get; set; }

        // The shift name during which the action was performed
        [DataMember]
        public string ShiftName { get; set; }

        [DataMember]
        public string IS_CLOSED { get; set; }
    }
}
