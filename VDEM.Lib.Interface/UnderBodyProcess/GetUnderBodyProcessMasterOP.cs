using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.UnderBodyProcess
{
    [DataContract]
    public class GetUnderBodyProcessMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_UNDERBODY_PROCESS> underBodyProcess { get; set; }
        [DataMember]
        public List<TB_M_DIVISION_MASTER> divisionMaster { get; set; }

        [DataMember]
        public List<TB_M_LINE_MASTER> lineMaster { get; set; }
        [DataMember]
        public List<TB_M_LINE_MASTER> lineCodeMaster { get; set; }

        [DataMember]
        public List<TB_M_PROCESS_MASTER> processMaster { get; set; }

        [DataMember]
        public List<TB_M_LINE_PITCH_MASTER> pitchMaster { get; set; }

        [DataMember]
        public TB_R_VEHICLE bodyNo { get; set; }
        [DataMember]
        public TB_R_VEHICLE vinNo { get; set; }
        [DataMember]
        public TB_R_VEHICLE assemblyNo { get; set; }

        public GetUnderBodyProcessMasterOP()
        {
            underBodyProcess = new List<TB_M_UNDERBODY_PROCESS>();
            divisionMaster = new List<TB_M_DIVISION_MASTER>();
            lineMaster = new List<TB_M_LINE_MASTER>();
            lineCodeMaster = new List<TB_M_LINE_MASTER>();
            processMaster = new List<TB_M_PROCESS_MASTER>();
            bodyNo = new TB_R_VEHICLE();
            vinNo = new TB_R_VEHICLE();
            assemblyNo = new TB_R_VEHICLE();
            pitchMaster = new List<TB_M_LINE_PITCH_MASTER>();
        }
    }
}

