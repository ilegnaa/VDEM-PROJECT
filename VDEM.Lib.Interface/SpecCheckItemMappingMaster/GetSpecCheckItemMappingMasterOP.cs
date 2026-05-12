using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.CheckItemMappingMaster;

namespace VDEM.Lib.Interface.SpecCheckItemMappingMaster
{
    [DataContract]
    public class GetSpecCheckItemMappingMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_MODEL_COLOR> modelColorMaster { get; set; }

        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        [DataMember]
        public List<TB_M_LINE_MASTER> lineMaster { get; set; }

        [DataMember]
        public List<TB_M_PROCESS_MASTER> processMaster { get; set; }

        [DataMember]
        public List<TB_M_MODEL_MASTER> modelMaster { get; set; }

        [DataMember]
        public List<TB_M_KATASHIKI_MASTER> katashikiMaster { get; set; }

        [DataMember]
        public List<TB_M_SUFFIX_MASTER> suffixMaster { get; set; }

        [DataMember]
        public List<TB_M_SPEC_ELEMENT_MASTER> specElementMaster { get; set; }

        [DataMember]
        public List<TB_M_SPEC_CHECKLIST_MASTER> specCheckItemMaster { get; set; }

        [DataMember]
        public List<TB_M_SPEC_CONDITION> specConMaster { get; set; }

        [DataMember]
        public List<TB_M_MANUAL_SFX_MAP> manualMaster { get; set; }

        [DataMember]
        public List<TB_M_MANUAL_SFX_MAP> tmpMaster { get; set; }

        [DataMember]
        public List<SUFFIX_MASTER_NEW_DATA> suffixMasterData { get; set; }

        [DataMember]
        public List<TB_M_DIVISION_MASTER> divisionMaster { get; set; }

        [DataMember]
        public List<Modifiedbydata> Modifedbydata { get; set; }

        [DataMember]
        public bool IsScheduleModified { get; set; }

        public GetSpecCheckItemMappingMasterOP()
        {
            modelColorMaster = new List<TB_M_MODEL_COLOR>();
            plantMaster = new List<TB_M_PLANT_MASTER>();
            divisionMaster = new List<TB_M_DIVISION_MASTER>();
            modelMaster = new List<TB_M_MODEL_MASTER>();
            katashikiMaster = new List<TB_M_KATASHIKI_MASTER>();
            suffixMaster = new List<TB_M_SUFFIX_MASTER>();
            processMaster = new List<TB_M_PROCESS_MASTER>();
            lineMaster = new List<TB_M_LINE_MASTER>();
            specElementMaster = new List<TB_M_SPEC_ELEMENT_MASTER>();
            specCheckItemMaster = new List<TB_M_SPEC_CHECKLIST_MASTER>();
            specConMaster = new List<TB_M_SPEC_CONDITION>();
            manualMaster = new List<TB_M_MANUAL_SFX_MAP>();
            suffixMasterData = new List<SUFFIX_MASTER_NEW_DATA>();
            IsScheduleModified = false;
        }
    }

    public class SUFFIX_MASTER_NEW_DATA
    {
        public decimal PK_ID { get; set; }
        public decimal PK_ID_PLANT { get; set; }
        public decimal PK_ID_MODEL { get; set; }
        public decimal PK_ID_KATASHIKI { get; set; }
        public string VEHICLE_SUFFIX_CODE { get; set; }
        public bool IS_ACTIVE { get; set; }
        public string ENGINE_TYPE { get; set; }
        public string TRANSMISSION_TYPE { get; set; }
        public string DRIVE_TYPE { get; set; }
        public string HANDLE_TYPE { get; set; }
        public string BRAND_NAME { get; set; }
        public string FUEL_NAME { get; set; }
        public string GRADE_NAME { get; set; }
        public string DESTINATION_NAME { get; set; }
        public string EMISSION_NAME { get; set; }
        public string SEAT_NAME { get; set; }


        public SUFFIX_MASTER_NEW_DATA()
        {
            PK_ID = 0;
            PK_ID_PLANT = 0;
            PK_ID_MODEL = 0;
            PK_ID_KATASHIKI = 0;
            VEHICLE_SUFFIX_CODE = string.Empty;
            IS_ACTIVE = false;
            ENGINE_TYPE = string.Empty;
            TRANSMISSION_TYPE = string.Empty;
            DRIVE_TYPE = string.Empty;
            HANDLE_TYPE = string.Empty;
            BRAND_NAME = string.Empty;
            FUEL_NAME = string.Empty;
            GRADE_NAME = string.Empty;
            DESTINATION_NAME = string.Empty;
            EMISSION_NAME = string.Empty;
            SEAT_NAME = string.Empty;
        }
    }
}
