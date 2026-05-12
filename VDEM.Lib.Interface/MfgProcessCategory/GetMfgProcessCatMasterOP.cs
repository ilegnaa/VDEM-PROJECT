using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.MfgProcessCategory
{
    [DataContract]
    public class GetMfgProcessCatMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_MFG_PROCESS_CAT_MASTER> mfgProcessCatMaster { get; set; }

        [DataMember]
        public List<TB_M_DIVISION_MASTER> divisionMaster { get; set; }

        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }
        public GetMfgProcessCatMasterOP()
        {
            mfgProcessCatMaster = new List<TB_M_MFG_PROCESS_CAT_MASTER>();
            divisionMaster = new List<TB_M_DIVISION_MASTER>();
            plantMaster = new List<TB_M_PLANT_MASTER>();
        }
    }
}
