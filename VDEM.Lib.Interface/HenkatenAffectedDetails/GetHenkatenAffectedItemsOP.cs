using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;
namespace VDEM.Lib.Interface.HenkatenAffectedDetails
{
    [DataContract]
    public class GetHenkatenAffectedItemsOP : OutputDto
    {
        [DataMember]
        public List<TB_M_DIVISION_MASTER> divisionMaster { get; set; }

        [DataMember]
        public List<TB_M_LINE_MASTER> lineMaster { get; set; }

        [DataMember]
        public List<TB_M_PROCESS_MASTER> processMaster { get; set; }
        [DataMember]
        public List<TB_M_HENKATHEN_CATEGORY> henkatenCategory { get; set; }

        [DataMember]
        public List<TB_M_HENKATHEN_CONDITION> henkatenCondition { get; set; }

        [DataMember]
        public List<TB_M_SHIFT_MASTER> shiftMaster { get; set; }

        [DataMember]
        public List<HENKATEN_CRITICAL_CHECK_ITEMS> henkatenCriticalCheckItemsList { get; set; }
        [DataMember]
        public List<AFFECTED_HENAKTEN_DETAILS> affectedHenkatenDetails { get; set; }

        [DataMember]
        public bool IsInspectionProcessNotManaged { get; set; }
        public GetHenkatenAffectedItemsOP()
        {
            divisionMaster = new List<TB_M_DIVISION_MASTER>();
            lineMaster = new List<TB_M_LINE_MASTER>();
            processMaster = new List<TB_M_PROCESS_MASTER>();
            henkatenCategory = new List<TB_M_HENKATHEN_CATEGORY>();
            henkatenCondition = new List<TB_M_HENKATHEN_CONDITION>();
            shiftMaster = new List<TB_M_SHIFT_MASTER>();
            henkatenCriticalCheckItemsList = new List<HENKATEN_CRITICAL_CHECK_ITEMS>();
            affectedHenkatenDetails = new List<AFFECTED_HENAKTEN_DETAILS>();
            IsInspectionProcessNotManaged = false;
        }
    }

    [DataContract]
    public class AFFECTED_HENAKTEN_DETAILS
    {
        [DataMember]
        public string HENKATEN_ID { get; set; }

        [DataMember]
        public string HENKATEN_REG_NO { get; set; }

        [DataMember]
        public string HENKATEN_DESCRIPTION { get; set; }

        [DataMember]
        public string DIVISION_CODE { get; set; }

        [DataMember]
        public string LINE_NAME { get; set; }

        [DataMember]
        public string PROCESS_NAME { get; set; }

        [DataMember]
        public string HENKATHEN_CATEGORY_NAME { get; set; }

        [DataMember]
        public string HENKATHEN_CONDITION_NAME { get; set; }

        [DataMember]
        public string HENKATEN_ACTION { get; set; }

        [DataMember]
        public string START_VIN { get; set; }

        [DataMember]
        public string START_SHIFT { get; set; }

        [DataMember]
        public string CREATED_BY { get; set; }

        [DataMember]
        public DateTime? CREATED_DATE { get; set; }

        [DataMember]
        public string END_VIN { get; set; }

        [DataMember]
        public string END_SHIFT { get; set; }

        [DataMember]
        public string UPDATE_BY { get; set; }

        [DataMember]
        public DateTime? UPDATEDATE { get; set; }

        [DataMember]
        public decimal TOTAL_VEHICLE_REGISTERED { get; set; }

        [DataMember]
        public decimal TOTAL_VEHICLE_KAKU { get; set; }

        [DataMember]
        public string HENKATEN_STATUS { get; set; }
    }

    [DataContract]
    public class HENKATEN_CRITICAL_CHECK_ITEMS
    {
        [DataMember]
        public string HENKATEN_REG_NO { get; set; }
        [DataMember]
        public string DIVISION_CODE { get; set; }
        [DataMember]
        public string PROCESS_NAME { get; set; }
        [DataMember]
        public string CRITICAL_CHECK_SPEC_ITEM { get; set; }
        [DataMember]
        public string ABNORMAL_CONDITION_NAME { get; set; }
        [DataMember]
        public string INSPECTED_BY { get; set; }
        [DataMember]
        public string INSPECTED_SHIFT { get; set; }
        [DataMember]
        public DateTime? INSPECTED_DATE { get; set; }
        [DataMember]
        public string DEFECT { get; set; }
        [DataMember]
        public string INSPECTION_STATUS { get; set; }


    }


}

