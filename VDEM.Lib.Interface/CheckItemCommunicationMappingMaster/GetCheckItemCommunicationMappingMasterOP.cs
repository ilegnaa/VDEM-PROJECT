using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.CheckItemCommunicationMappingMaster;

namespace VDEM.Lib.Interface.CheckItemCommunicationMappingMaster
{
    [DataContract]
    public class GetCheckItemCommunicationMappingMasterOP : OutputDto
    {

        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        [DataMember]
        public List<TB_M_LINE_MASTER> lineMaster { get; set; }

        [DataMember]
        public List<TB_M_PROCESS_MASTER> processMaster { get; set; }

        [DataMember]
        public List<TB_M_DIVISION_MASTER> divisionMaster { get; set; }

        [DataMember]
        public List<TB_M_USER_DEPT_MASTER> deptMaster { get; set; }


        [DataMember]
        public List<TB_M_ABNORMAL_CONDITION> AbnormalConMaster { get; set; }

        [DataMember]
        public List<TB_M_ABNORMAL_GROUP> AbnormalGroupMaster { get; set; }

        [DataMember]
        public List<TB_M_CHKITEM_GR_ABNORML_CON_MAP> AbnormalGroupMapMaster { get; set; }


        [DataMember]
        public List<TB_M_INSP_CHECKITEM> CheckItemMaster { get; set; }

        [DataMember]
        public List<TB_M_DEFECT_RESP_MASTER> defectRespMaster { get; set; }

        [DataMember]
        public List<TB_M_DEFECT_RANK_MASTER> defectRankMaster { get; set; }

        [DataMember]
        public List<TB_M_PROCESS_AB_COND_MAP> checkItemCommunicationMapMaster { get; set; }


        public GetCheckItemCommunicationMappingMasterOP()
        {
            deptMaster = new List<TB_M_USER_DEPT_MASTER>();
            plantMaster = new List<TB_M_PLANT_MASTER>();
            divisionMaster = new List<TB_M_DIVISION_MASTER>();
            processMaster = new List<TB_M_PROCESS_MASTER>();
            lineMaster = new List<TB_M_LINE_MASTER>();
            AbnormalConMaster = new List<TB_M_ABNORMAL_CONDITION>();
            AbnormalGroupMaster = new List<TB_M_ABNORMAL_GROUP>();
            AbnormalGroupMapMaster = new List<TB_M_CHKITEM_GR_ABNORML_CON_MAP>();
            CheckItemMaster = new List<TB_M_INSP_CHECKITEM>();
            defectRespMaster = new List<TB_M_DEFECT_RESP_MASTER>();
            defectRankMaster = new List<TB_M_DEFECT_RANK_MASTER>();
            checkItemCommunicationMapMaster = new List<TB_M_PROCESS_AB_COND_MAP>();
        }
    }

}
