using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DefectPriorityMaster
{
    [DataContract]
    public class PutDefectPriorityEditOP : OutputDto
    {
        [DataMember]
        public TB_M_DEFECT_PRIORITY_MASTER defectPriorityMaster { get; set; }

        public PutDefectPriorityEditOP()
        {
            defectPriorityMaster = new TB_M_DEFECT_PRIORITY_MASTER();
        }
    }
}
