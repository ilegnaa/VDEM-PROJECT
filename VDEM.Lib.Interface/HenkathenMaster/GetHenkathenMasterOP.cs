using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.HenkatenDetails;

namespace VDEM.Lib.Interface.HenkathenMaster
{
    public class GetHenkathenMasterOP : OutputDto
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

        [DataMember]
        public List<TB_M_PROCESS_GROUP_MAP> processGroupMapMaster { get; set; }
        [DataMember]
        public List<TB_M_DEFINED_HENKATHEN> DefinedhktnMaster { get; set; }

        [DataMember]
        public List<TB_M_HENKATHEN_CONDITION> henkathenCondition { get; set; }
        //[DataMember]
        //public List<VW_R_VEHICLE> VehicleDetails { get; set; }
        [DataMember]
        public List<SubAssydata> SubassyDetails { get; set; }

        [DataMember]
        public List<TB_R_HENKATEN_DETAILS> Henkatendetails { get; set; }

        [DataMember]
        public List<string> henkatenvehicles { get; set; }

        [DataMember]
        public List<TB_M_MODEL_MASTER> modelmaster { get; set; }

        [DataMember]
        public List<TB_M_SUFFIX_MASTER> suffixdata { get; set; }

        [DataMember]
        public List<Vehicledata> VehicleDetails { get; set; }

        [DataMember]
        public List<TB_M_MANUAL_SFX_MAP> tmpMaster { get; set; }

        [DataMember]
        public TB_M_USER_MASTER userdetail { get; set; }

        [DataMember]
        public List<TB_M_LINE_SFX_MAP> LinesfxMap { get; set; }

        public GetHenkathenMasterOP()
        {
            plantMaster = new List<TB_M_PLANT_MASTER>();
            divisionMaster = new List<TB_M_DIVISION_MASTER>();
            lineMaster = new List<TB_M_LINE_MASTER>();
            groupMaster = new List<TB_M_GROUP_MASTER>();
            processMaster = new List<TB_M_PROCESS_MASTER>();
            shiftMaster = new List<TB_M_SHIFT_MASTER>();
            henkathenCategory = new List<TB_M_HENKATHEN_CATEGORY>();
            processGroupMapMaster = new List<TB_M_PROCESS_GROUP_MAP>();
            DefinedhktnMaster= new List<TB_M_DEFINED_HENKATHEN>();
            henkathenCondition = new List<TB_M_HENKATHEN_CONDITION>();
            VehicleDetails = new List<Vehicledata>();
            SubassyDetails = new List<SubAssydata>();
            Henkatendetails= new List<TB_R_HENKATEN_DETAILS>();
            henkatenvehicles = new List<string>();
            modelmaster = new List<TB_M_MODEL_MASTER>();
            suffixdata = new List<TB_M_SUFFIX_MASTER>();
            tmpMaster = new List<TB_M_MANUAL_SFX_MAP>();
            userdetail = new TB_M_USER_MASTER();
            LinesfxMap = new List<TB_M_LINE_SFX_MAP>();
        }
    }
    public class SubAssydata
    {
        public decimal PK_ID { get; set; }
        public decimal PK_ID_VEHICLE { get; set; }
        public string SUFFIX_CD { get; set; }
        public string COLOR_CD { get; set; }
        public string SUB_ASSEMBLY_PART_NUMBER { get; set; }

        public SubAssydata()
        {
            PK_ID = 0;
            PK_ID_VEHICLE = 0;
            SUFFIX_CD = string.Empty;
            COLOR_CD = string.Empty;
            SUB_ASSEMBLY_PART_NUMBER = string.Empty;
        }

    }

    public class Vehicledata
    {
        public decimal PK_ID { get; set; }

        public string SUFFIX_CD { get; set; }

        public string COLOR_CD { get;set; }

        public string BODY_NO { get; set; }

        public string VIN { get;set; }

        public bool KAKU_STATUS { get;set; }

        public decimal ASSEMBLY_SEQ_NO { get; set; }

        //public string MANUAL_CD { get; set; }

        public Vehicledata()
        {
            PK_ID=0; 
            SUFFIX_CD = string.Empty; 
            COLOR_CD=string.Empty; 
            BODY_NO = string.Empty; 
            VIN = string.Empty;
            KAKU_STATUS = false;
            ASSEMBLY_SEQ_NO = 0;
           // MANUAL_CD = string.Empty;
        }
    }
}
