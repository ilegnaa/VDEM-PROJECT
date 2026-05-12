using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TransactionWeb
{
    [DataContract]
    public class GetTransactionWebListOP : OutputDto
    {
        [DataMember]
        public List<TB_R_VEH_DEFECT_H> defectSummary { get; set; }

        [DataMember]
        public List<TB_R_VEH_DEFECT_D> DefectsDetails { get; set; }

        [DataMember]
        public List<StandardCondition> standardCondition { get; set; }

        [DataMember]
        public List<PhotoPresent> PhotoPresent { get; set; }

        [DataMember]
        public List<TB_M_INSP_CHECKITEM> checkItemMaster { get; set; }

        [DataMember]
        public List<TB_M_SPEC_CHECKLIST_MASTER> specItemMaster { get; set; }

        [DataMember]
        public bool isFinalScanned { get; set; }

        [DataMember]
        public List<TB_M_SPEC_CONDITION> specAbConditions { get; set; }

        [DataMember]
        public List<TB_R_FAMILY_VEH_DEFECT_H> familyList { get; set; }

        [DataMember]
        public List<TB_M_SPECITEM_FAMILY> specFamilyList { get; set; }

        [DataMember]
        public List<ConvertedDefects> tmpConverteddefects { get; set; }

        [DataMember]
        public TB_M_REASON_QHOLD reasonQHold { get; set; }

        public GetTransactionWebListOP()
        {
            defectSummary = new List<TB_R_VEH_DEFECT_H>();
            DefectsDetails = new List<TB_R_VEH_DEFECT_D>();
            standardCondition = new List<StandardCondition>();
            PhotoPresent = new List<PhotoPresent>();
            checkItemMaster = new List<TB_M_INSP_CHECKITEM>();
            specItemMaster = new List<TB_M_SPEC_CHECKLIST_MASTER>();
            isFinalScanned = false;
            specAbConditions = new List<TB_M_SPEC_CONDITION>();
            familyList = new List<TB_R_FAMILY_VEH_DEFECT_H>();
            specFamilyList = new List<TB_M_SPECITEM_FAMILY>();
            tmpConverteddefects = new List<ConvertedDefects> ();
            reasonQHold = new TB_M_REASON_QHOLD ();
        }
    }
    public class ConvertedDefects
    {
        public decimal PK_ID { get; set; }
        public decimal PK_ID_DEFECT_REF { get; set; }
        public string CON_DEFECT_NO { get; set; }
        public decimal PK_ID_RESP_SHOP { get; set; }
        public decimal PK_ID_DIVISION { get; set; }
        public ConvertedDefects()
        {
            PK_ID= 0;
            PK_ID_DEFECT_REF = 0;
            CON_DEFECT_NO=string.Empty;
            PK_ID_RESP_SHOP = 0;
            PK_ID_DIVISION = 0;
        }
    }
    public class StandardCondition
    {
        public decimal abnormalID { get; set; }
        public string minMaxValue { get; set; }
        public decimal specConId { get; set; }
        public string specConName { get; set; }
        public string specConPhoto { get; set; }
        public StandardCondition()
        {
            abnormalID = 0;
            specConId = 0;
            minMaxValue = string.Empty;
            specConName = string.Empty;
            specConPhoto = string.Empty;
        }
    }

    public class PhotoPresent
    {
        public decimal pkId { get; set; }
        public bool isPresent { get; set; }
        public decimal specConId { get; set; }
        public string specConName { get; set; }
        public PhotoPresent()
        {
            pkId = 0;
            isPresent = false;;
        }
    }
}
