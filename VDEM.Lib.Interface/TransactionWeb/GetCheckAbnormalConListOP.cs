using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TransactionWeb
{
    [DataContract]
    public class GetCheckAbnormalConListOP : OutputDto
    {
        [DataMember]
        public List<CheckItems> checkItems { get; set; }

        [DataMember]
        public List<Area> areaMaster { get; set; }

        [DataMember]
        public List<CheckItemsConditions> checkConMaster { get; set; }

        [DataMember]
        public List<TB_M_SUB_ASSEMBLY_PART_MASTER> SubAssyPartDetails { get; set; }

        [DataMember]
        public TB_M_SCHEDULE applicableSchedule { get; set; }
        public GetCheckAbnormalConListOP()
        {
            checkItems = new List<CheckItems>();
            areaMaster = new List<Area>();
            checkConMaster = new List<CheckItemsConditions>();
            SubAssyPartDetails = new List<TB_M_SUB_ASSEMBLY_PART_MASTER>();
            applicableSchedule = new TB_M_SCHEDULE();
        }
    }
}
