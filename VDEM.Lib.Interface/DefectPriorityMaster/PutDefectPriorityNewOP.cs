using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DefectPriorityMaster
{
    [DataContract]
    public class PutDefectPriorityNewOP : OutputDto
    {
        [DataMember]
        public TB_M_DEFECT_PRIORITY_MASTER defectPriorityMaster { get; set; }

        public PutDefectPriorityNewOP()
        {
            defectPriorityMaster = new TB_M_DEFECT_PRIORITY_MASTER();
        }
    }
}
