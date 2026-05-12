using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.AbnormalityGroupMaster
{
    [DataContract]
    public class GetAbnormalityGroupMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_ABNORMAL_GROUP> abnormalityGroupMaster { get; set; }

       /* [DataMember]
        public List<TB_M_DIVISION_MASTER> divisionMaster { get; set; }*/

        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        public GetAbnormalityGroupMasterOP()
        {
            abnormalityGroupMaster = new List<TB_M_ABNORMAL_GROUP>();
            //divisionMaster = new List<TB_M_DIVISION_MASTER>();
            plantMaster = new List<TB_M_PLANT_MASTER>();
        }
    }
}
