using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.Process_WiseHenkathenStatus
{
    public class GetProcessWiseHenkathenStatusOP : OutputDto
    {
        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        [DataMember]
        public List<TB_M_DIVISION_MASTER> divisionMaster { get; set; }

        [DataMember]
        public List<TB_M_LINE_MASTER> lineMaster { get; set; }

        [DataMember]
        public List<TB_M_GROUP_MASTER> groupMaster { get; set; }

        [DataMember]
        public List<TB_M_PROCESS_MASTER> processMaster { get; set; }

        [DataMember]
        public List<TB_M_SHIFT_MASTER> shiftMaster { get; set; }

        [DataMember]
        public List<TB_M_HENKATHEN_CATEGORY> henkathenCategory { get; set; }

        public GetProcessWiseHenkathenStatusOP()
        {
            plantMaster = new List<TB_M_PLANT_MASTER>();
            divisionMaster = new List<TB_M_DIVISION_MASTER>();
            lineMaster = new List<TB_M_LINE_MASTER>();
            groupMaster = new List<TB_M_GROUP_MASTER>();
            processMaster = new List<TB_M_PROCESS_MASTER>();
            shiftMaster = new List<TB_M_SHIFT_MASTER>();
            henkathenCategory = new List<TB_M_HENKATHEN_CATEGORY>();
        }
    }
}
