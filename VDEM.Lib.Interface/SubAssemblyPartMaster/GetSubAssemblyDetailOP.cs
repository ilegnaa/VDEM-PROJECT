using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SubAssemblyMaster
{
    [DataContract]
    public class GetSubAssemblyDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_SUB_ASSEMBLY_PART_MASTER SubAssemblyMaster { get; set; }

        [DataMember]
        public string applicationPath { get; set; }

        [DataMember]
        public string subAssemblyImagePath { get; set; }

        [DataMember]
        public List<TB_M_LINE_SFX_MAP> lineSfxMap { get; set; }

        [DataMember]
        public List<TB_M_MODEL_MASTER> modelMaster { get; set; }

        [DataMember]
        public List<TB_M_SUB_ASSEMBLY_SFX_MAP> suffixforsubAssembly { get; set; }

        public GetSubAssemblyDetailOP()
        {
            SubAssemblyMaster = new TB_M_SUB_ASSEMBLY_PART_MASTER();
            applicationPath = string.Empty;
            subAssemblyImagePath = string.Empty;
            modelMaster = new List<TB_M_MODEL_MASTER>();
            suffixforsubAssembly = new List<TB_M_SUB_ASSEMBLY_SFX_MAP>();
        }
    }
}