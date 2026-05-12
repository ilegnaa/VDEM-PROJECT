using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TransactionWeb
{
    [DataContract]
    public class GetInlineRepairMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_DEFECT_RESP_MASTER> defectrespMaster { get; set; }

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
        public List<TB_M_PROCESS_GROUP_MAP> processgroupMaster { get; set; }

        [DataMember]
        public VW_R_VEHICLE vehicleData { get;set; }

        [DataMember]
        public List<TB_M_USER_MASTER> userMaster { get; set; }

        [DataMember]
        public VW_R_SUBASSEMBLY subAssyData { get; set; }

        public GetInlineRepairMasterOP()
        {
            plantMaster = new List<TB_M_PLANT_MASTER>();
            divisionMaster = new List<TB_M_DIVISION_MASTER>();
            lineMaster = new List<TB_M_LINE_MASTER>();
            groupMaster = new List<TB_M_GROUP_MASTER>();
            processMaster = new List<TB_M_PROCESS_MASTER>();
            shiftMaster = new List<TB_M_SHIFT_MASTER>();
            processgroupMaster = new List<TB_M_PROCESS_GROUP_MAP>();
            defectrespMaster = new List<TB_M_DEFECT_RESP_MASTER>();
            vehicleData = new VW_R_VEHICLE();
            userMaster = new List<TB_M_USER_MASTER>();
            subAssyData = new VW_R_SUBASSEMBLY();
        }
       
    }
}

