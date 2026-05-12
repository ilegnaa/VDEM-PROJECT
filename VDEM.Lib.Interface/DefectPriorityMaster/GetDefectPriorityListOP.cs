using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DefectPriorityMaster
{
    [DataContract]
    public class GetDefectPriorityListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_DEFECT_PRIORITY_MASTER> defectPriorityMaster { get; set; }

        public GetDefectPriorityListOP()
        {
            defectPriorityMaster = new List<TB_M_DEFECT_PRIORITY_MASTER>();
        }
    }
}
