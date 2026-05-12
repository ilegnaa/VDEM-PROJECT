using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ScheduleMap
{
    [DataContract]
    public class GetScheduleMapListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_SCHEDULE> schedulemapping { get; set; }

        [DataMember]
        public List<VW_R_VEHICLE> vehicleMaster { get; set; }

        [DataMember]
        public List<checkMappedPresent> isCheckMapped { get; set; }

        [DataMember]
        public List<checkMappedPresent> isSpecMapped { get; set; }


        [DataMember]
        public List<TB_M_SCHEDULE> isLastRecordByProcess { get; set; }

        [DataMember]
        public List<VW_R_SUBASSEMBLY> AssemblyMaster { get; set; }
        public GetScheduleMapListOP()
        {
            schedulemapping = new List<TB_M_SCHEDULE>();
            isCheckMapped = new List<checkMappedPresent>();
            isSpecMapped = new List<checkMappedPresent>();
            isLastRecordByProcess = new List<TB_M_SCHEDULE>();
            vehicleMaster = new List<VW_R_VEHICLE>();
            AssemblyMaster = new List<VW_R_SUBASSEMBLY>();

        }
        public class checkMappedPresent
        {
            public decimal pkId { get; set; }

            public bool isMappedtoCheck { get; set; }

            public bool isMappedtoSpec { get; set; }

            public checkMappedPresent()
            {
                isMappedtoCheck = false;
                isMappedtoSpec = false;
                pkId = 0;
            }
        }
    }
}
