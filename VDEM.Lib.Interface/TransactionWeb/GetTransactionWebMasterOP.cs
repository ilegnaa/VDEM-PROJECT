using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TransactionWeb
{
    [DataContract]
    public class GetTransactionWebMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_LINE_MASTER> lineMaster { get; set; }

        [DataMember]
        public List<TB_M_PROCESS_MASTER> processMaster { get; set; }

        [DataMember]
        public decimal suffixId { get; set; }

        [DataMember]
        public decimal colorId { get; set; }

        [DataMember]
        public decimal manualId { get; set; }

        [DataMember]
        public List<TB_M_DEFECT_RESP_MASTER> respMaster { get; set; }

        [DataMember]
        public List<TB_M_DEFECT_RANK_MASTER> rankMaster { get; set; }

        [DataMember]
        public List<TB_M_DEFECT_CATAGORY_MASTER> categoryMaster { get; set; }

        [DataMember]
        public List<TB_M_AREA_MAIN> areaMaster { get; set; }

        [DataMember]
        public List<TB_M_DIVISION_MASTER> divisionMaster { get; set; }

        [DataMember]
        public List<TB_R_VEH_DEFECT_H> tmpdefect { get; set; }

        [DataMember]
        public string STANDARD_CONDITION { get; set; }

        [DataMember]
        public List<TB_M_SPEC_CHECKLIST_MASTER> specItemMaster { get;set; }

        [DataMember]
        public TB_R_VEHICLE vehicledetail { get; set; }
        [DataMember]
        public TB_R_SUBASSEMBLY subassymaster { get;set; }

        [DataMember]
        public List<StandardCondition> standardCondition { get; set; }

        [DataMember]
        public List<TB_M_SUB_ASSEMBLY_PART_MASTER> subassydetail { get; set; }
        [DataMember]
        public TB_M_MODEL_MASTER model { get; set; }
        [DataMember]
        public List<TB_M_LINE_PITCH_MASTER> LinepitchData { get; set; }

        public GetTransactionWebMasterOP()
        {
            lineMaster = new List<TB_M_LINE_MASTER>();
            processMaster = new List<TB_M_PROCESS_MASTER>();
            suffixId = 0;
            colorId = 0;
            manualId = 0;
            respMaster = new List<TB_M_DEFECT_RESP_MASTER>();
            rankMaster = new List<TB_M_DEFECT_RANK_MASTER>();
            categoryMaster = new List<TB_M_DEFECT_CATAGORY_MASTER>();
            areaMaster = new List<TB_M_AREA_MAIN>();
            divisionMaster = new List<TB_M_DIVISION_MASTER>();
            tmpdefect= new List<TB_R_VEH_DEFECT_H>();
            STANDARD_CONDITION = string.Empty;
            specItemMaster = new List<TB_M_SPEC_CHECKLIST_MASTER>();
            vehicledetail = new TB_R_VEHICLE();
            standardCondition = new List<StandardCondition>();
            subassydetail = new List<TB_M_SUB_ASSEMBLY_PART_MASTER>();
            subassymaster = new TB_R_SUBASSEMBLY();
            model = new TB_M_MODEL_MASTER();
            LinepitchData = new List<TB_M_LINE_PITCH_MASTER>();
        }
    }
}