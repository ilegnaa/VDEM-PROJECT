using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CheckItemCommunicationMappingMaster
{
    [DataContract]
    public class GetCheckItemCommunicationMappingDetailOP : OutputDto
    {
        [DataMember]
        public List<TB_M_PROCESS_AB_COND_MAP> CheckItemCommunicationMapMaster { get; set; }

        [DataMember]
        public List<TB_M_INSP_CHECKITEM> CheckItemMaster { get; set; }


        [DataMember]
        public List<TB_M_CHKITEM_GR_ABNORML_CON_MAP> AbnormalGrpMapMaster { get; set; }



        [DataMember]
        public List<TB_M_ABNORMAL_CONDITION> AbnormalConditionMaster { get; set; }

        [DataMember]
        public List<TB_M_ABNORMAL_GROUP> AbnormalGroupMaster { get; set; }

        [DataMember]
        public List<TB_M_PROCESS_GROUP_MAP> processMapMaster { get; set; }

        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        [DataMember]
        public List<TB_M_DIVISION_MASTER> divisionMaster { get; set; }

        [DataMember]
        public List<TB_M_USER_DEPT_MASTER> deptMaster { get; set; }

        [DataMember]
        public List<TB_M_LINE_MASTER> lineMaster { get; set; }
        [DataMember]
        public List<TB_M_PROCESS_MASTER> processList { get; set; }


        [DataMember]
        public string plantPkID { get; set; }
        [DataMember]
        public string plantName { get; set; }

        [DataMember]
        public string divisionPkID { get; set; }

        [DataMember]
        public string deptPkID { get; set; }

        [DataMember]
        public string linePkID { get; set; }


        [DataMember]
        public string lineName { get; set; }


        [DataMember]
        public string processPkID { get; set; }


        public GetCheckItemCommunicationMappingDetailOP()
        {
            CheckItemCommunicationMapMaster = new List<TB_M_PROCESS_AB_COND_MAP>();
            CheckItemMaster = new List<TB_M_INSP_CHECKITEM>();
            AbnormalGrpMapMaster = new List<TB_M_CHKITEM_GR_ABNORML_CON_MAP>();
            AbnormalConditionMaster = new List<TB_M_ABNORMAL_CONDITION>();
            AbnormalGroupMaster = new List<TB_M_ABNORMAL_GROUP>();
            processMapMaster = new List<TB_M_PROCESS_GROUP_MAP>();
            plantMaster = new List<TB_M_PLANT_MASTER>();
            divisionMaster = new List<TB_M_DIVISION_MASTER>();
            deptMaster = new List<TB_M_USER_DEPT_MASTER>();
            lineMaster = new List<TB_M_LINE_MASTER>();
            processList = new List<TB_M_PROCESS_MASTER>();
            plantPkID = string.Empty;
            plantName = string.Empty;
            divisionPkID = string.Empty;
            deptPkID = string.Empty;
            linePkID = string.Empty;
            lineName = string.Empty;
            processPkID = string.Empty;
        }
    }
}
