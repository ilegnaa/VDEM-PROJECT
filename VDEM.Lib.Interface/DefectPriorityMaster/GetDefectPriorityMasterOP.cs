using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DefectPriorityMaster
{
    [DataContract]
    public class GetDefectPriorityMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_DEFECT_PRIORITY_MASTER> defectPriorityMaster { get; set; }

       

        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        public GetDefectPriorityMasterOP()
        {
            defectPriorityMaster = new List<TB_M_DEFECT_PRIORITY_MASTER>();
          
            plantMaster = new List<TB_M_PLANT_MASTER>();
        }
    }
}
