using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TransactionWeb
{
    [DataContract]
    public class GetTransactionWebListPendingOP : OutputDto
    {
        [DataMember]
        public List<TB_R_VEH_DEFECT_H> pendingDefects { get; set; }

        [DataMember]
        public List<TB_R_VEH_DEFECT_D> DefectsDetails { get; set; }

        [DataMember]
        public List<TB_R_FAMILY_VEH_DEFECT_H> familyList { get; set; }

        [DataMember]
        public List<TB_M_SPECITEM_FAMILY> specFamilyList { get; set; }

        [DataMember]
        public List<ReinspectionValues> ReinspectionValues { get; set; }

        public GetTransactionWebListPendingOP()
        {
            pendingDefects = new List<TB_R_VEH_DEFECT_H>();
            DefectsDetails = new List<TB_R_VEH_DEFECT_D>();
            ReinspectionValues = new List<ReinspectionValues>();
            familyList = new List<TB_R_FAMILY_VEH_DEFECT_H>();
            specFamilyList = new List<TB_M_SPECITEM_FAMILY>();
        }
    }

    public class ReinspectionValues
    {
        public decimal pkId { get; set; }
        public decimal processPkId { get; set; }
        public string ReinspectionName { get; set; }
        public ReinspectionValues()
        {
            pkId = 0;
            processPkId = 0;
            ReinspectionName = string.Empty;;
        }
    }
}
