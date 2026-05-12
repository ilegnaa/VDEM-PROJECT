using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ScheduleMap
{
    [DataContract]
    public class GetScheduleMapDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_SCHEDULE schedulemapping { get; set; }

        [DataMember]
        public TB_M_SCHEDULE oldschedule { get; set; }

        [DataMember]
        public TB_R_VEHICLE vehicle { get; set; }

        [DataMember]

        public TB_R_SUBASSEMBLY assembly { get; set; }
        [DataMember]
        public bool isSub { get; set; }

        [DataMember]
        public bool isMapped { get; set; }

        [DataMember]
        public bool isMappedtoCheck { get; set; }

        [DataMember]
        public bool isMappedtoSpec { get; set; }

        [DataMember]
        public bool isLastRecord { get; set; }

        [DataMember]
        public List<VW_R_VEHICLE> vehicleMaster { get; set; }

        [DataMember]
        public TB_M_SCHEDULE isLastRecordByProcess { get; set; }

        [DataMember]
        public List<VW_R_SUBASSEMBLY> AssemblyMaster { get; set; }

        public GetScheduleMapDetailOP()
        {
            schedulemapping = new TB_M_SCHEDULE();
            oldschedule = new TB_M_SCHEDULE();
            vehicle = new TB_R_VEHICLE();
            assembly = new TB_R_SUBASSEMBLY();
            isSub = false;
            isMapped = false;
            isMappedtoCheck = false;
            isMappedtoSpec = false;
            isLastRecord = false;
            isLastRecordByProcess=new TB_M_SCHEDULE();
            vehicleMaster = new List<VW_R_VEHICLE>();
            AssemblyMaster = new List<VW_R_SUBASSEMBLY>();

        }
    }
}
