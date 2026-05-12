using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TransactionWeb
{
    [DataContract]
    public class GetCheckandSpecItemsListOP : OutputDto
    {
        [DataMember]
        public List<CheckItems> checkItems { get; set; }

        [DataMember]
        public List<SpecItems> specItems { get; set; }

        [DataMember]
        public List<Area> areaMaster { get; set; }

        [DataMember]
        public List<TB_M_SPEC_CONDITION> specConMaster { get; set; }

        [DataMember]
        public List<CheckItemsConditions> checkConMaster { get; set; }

        [DataMember]
        public List<TB_M_SPECITEM_FAMILY> specFamilyMaster { get; set; }

        [DataMember]
        public List<TB_M_SUB_ASSEMBLY_PART_MASTER> SubAssyPartDetails { get; set; }
        [DataMember]
        public TB_M_SCHEDULE applicableSchedule { get; set; }

        public GetCheckandSpecItemsListOP()
        {
            checkItems = new List<CheckItems>();
            specItems = new List<SpecItems>();
            areaMaster = new List<Area>();
            specConMaster = new List<TB_M_SPEC_CONDITION>();
            checkConMaster = new List<CheckItemsConditions>();
            specFamilyMaster = new List<TB_M_SPECITEM_FAMILY>();
            SubAssyPartDetails = new List<TB_M_SUB_ASSEMBLY_PART_MASTER>();
            applicableSchedule = new TB_M_SCHEDULE();
        }
    }

    public class Area
    {
        public decimal pkId { get; set; }

        public string areaName { get; set; }

        public string PHOTO_PATH { get; set; }

        public Area()
        {
            areaName = string.Empty;
            pkId = 0;
            PHOTO_PATH = string.Empty;
        }
    }

    public class CheckItems
    {
        public decimal areaPkId { get; set; }

        public decimal pkId { get; set; }

        public decimal checkPriority { get; set; }

        public string checkItemName { get; set; }

        public decimal checksequence { get; set; }
        public CheckItems()
        {
            checkItemName = string.Empty;
            pkId = 0;
            areaPkId = 0;
            checkPriority = 0;
            checksequence = 0;
        }
    }

    public class CheckItemsConditions
    {
        public decimal condPkId { get; set; }

        public decimal AbnormalpkId { get; set; }

        public decimal checkItempkId { get; set; }

        public string condName { get; set; }

        public string actualvalue { get; set; }

        public bool? isStandardQty { get; set; }

        public decimal minvalue { get; set; }

        public decimal maxvalue { get; set; }

        public decimal displayOrder { get; set; }

        public decimal newAreaId { get; set; }

        public CheckItemsConditions()
        {
            condName = string.Empty;
            actualvalue = string.Empty;
            checkItempkId = 0;
            condPkId = 0;
            AbnormalpkId = 0;
            isStandardQty = false;
            minvalue = 0;
            maxvalue = 0;
            displayOrder = 0;
            newAreaId = 0;
        }
    }

    public class SpecItems
    {
        public decimal pkId { get; set; }

        public decimal specItemMappkId { get; set; }

        public string specItemName { get; set; }

        public decimal specConStdId { get; set; }

        public bool isGalc { get; set; }

        public string galcCondition { get; set; }

        public bool isGalcMultiple { get; set; }

        public bool isPartScan { get; set; }

        public SpecItems()
        {
            specItemName = string.Empty;
            pkId = 0;
            specItemMappkId = 0;
            specConStdId = 0;
            isGalc = false;
            galcCondition = string.Empty;
            isGalcMultiple = false;
            isPartScan = false;
        }
    }

}
