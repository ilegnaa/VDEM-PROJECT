using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DefectPriorityMaster
{
    [DataContract]
    public class GetDefectPriorityDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_DEFECT_PRIORITY_MASTER defectPriorityMaster { get; set; }

        [DataMember]
        public string defPriorityImage { get; set; }

        public GetDefectPriorityDetailOP()
        {
            defectPriorityMaster = new TB_M_DEFECT_PRIORITY_MASTER();
            defPriorityImage = string.Empty;
        }
    }
}
