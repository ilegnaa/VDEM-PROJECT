using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CheckItemMappingMaster
{
    [DataContract]
    public class GetCheckItemMappingMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_MODEL_COLOR> modelColorMaster { get; set; }

        [DataMember]
        public List<TB_M_MANUAL_SFX_MAP> manualMaster { get; set; }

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
        public List<TB_M_AREA_MASTER> areaMaster { get; set; }

        [DataMember]
        public List<TB_M_AREA_MAIN> areaMainMaster { get; set; }

        [DataMember]
        public List<TB_M_INSP_CHECKITEM> checkItemMaster { get; set; }

        [DataMember]
        public List<TB_M_MANUAL_SFX_MAP> tmpMaster { get; set; }

        [DataMember]
        public List<SUFFIX_MASTER_NEW> SuffixData { get; set; }

        [DataMember]
        public List<TB_M_DIVISION_MASTER> divisionMaster { get; set; }

        [DataMember]
        public List<Modifiedbydata> Modifedbydata { get; set; }

        [DataMember]
        public bool IsScheduleModified { get; set; }

        [DataMember]
        public List<TB_M_BRAND_NAME> brandMaster { get; set; }

        [DataMember]
        public List<SfxColor_Master> Sfxcolor { get; set; }

        [DataMember]
        public List<TB_M_SCHEDULE> scheduleMaster { get; set; }
        [DataMember]
        public List<dropSchedule> dropSchedule { get; set; }

        public GetCheckItemMappingMasterOP()
        {
            modelColorMaster = new List<TB_M_MODEL_COLOR>();
            plantMaster = new List<TB_M_PLANT_MASTER>();
            modelMaster = new List<TB_M_MODEL_MASTER>();
            katashikiMaster = new List<TB_M_KATASHIKI_MASTER>();
            suffixMaster = new List<TB_M_SUFFIX_MASTER>();
            processMaster = new List<TB_M_PROCESS_MASTER>();
            lineMaster = new List<TB_M_LINE_MASTER>();
            areaMaster = new List<TB_M_AREA_MASTER>();
            areaMainMaster = new List<TB_M_AREA_MAIN>();
            checkItemMaster = new List<TB_M_INSP_CHECKITEM>();
            manualMaster = new List<TB_M_MANUAL_SFX_MAP>();
            tmpMaster = new List<TB_M_MANUAL_SFX_MAP>();
            SuffixData = new List<SUFFIX_MASTER_NEW>();
            divisionMaster = new List<TB_M_DIVISION_MASTER>();
            IsScheduleModified = false;
            brandMaster = new List<TB_M_BRAND_NAME>();
            Sfxcolor = new List<SfxColor_Master>();
            scheduleMaster = new List<TB_M_SCHEDULE>();
        }
    }

    public class dropSchedule
    {
        public string PK_ID { get; set; }

        public string DEFECT_RESP_SHOP_CD { get; set; }

        public string PROCESS_CODE { get; set; }

        public string SCHEDULE_YEAR { get; set; }

        public string SCHEDULE_SEQUENCE { get; set; }

        public string PK_ID_DIVISION { get; set; }

        public string PK_ID_MODEL { get; set; }

        public string PK_ID_LINE { get; set; }

        public string PK_ID_PROCESS { get; set; }


        public dropSchedule()
        {
            PK_ID = string.Empty;
            DEFECT_RESP_SHOP_CD = string.Empty;
            PROCESS_CODE = string.Empty;
            SCHEDULE_YEAR = string.Empty;
            SCHEDULE_SEQUENCE = string.Empty;
            PK_ID_DIVISION = string.Empty;
            PK_ID_MODEL = string.Empty;
            PK_ID_LINE=string.Empty;
            PK_ID_PROCESS = string.Empty;
        }
    }
    public class SfxColor_Master
    {
        public string VEHICLE_SUFFIX_CODE { get; set; }
        public string PK_ID { get; set; }
        public string VEHICLE_COLOR_CODE { get; set; }
        public SfxColor_Master()
        {
            VEHICLE_SUFFIX_CODE = string.Empty;
            PK_ID = string.Empty;
            VEHICLE_COLOR_CODE = string.Empty;
        }
    }

    public class SUFFIX_MASTER_NEW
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

        public SUFFIX_MASTER_NEW()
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
    public class Modifiedbydata
    {
        public decimal PK_ID_MODEL { get;set; }
        public decimal PK_ID_PROCESS { get; set; }
        public string MODIFIED_BY { get; set; }

        public Modifiedbydata()
        {
            PK_ID_MODEL = 0;
            PK_ID_PROCESS = 0;
            MODIFIED_BY = string.Empty;
        }
    }
}
