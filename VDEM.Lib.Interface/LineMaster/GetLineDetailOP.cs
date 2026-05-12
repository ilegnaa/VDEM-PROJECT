using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.LineMaster
{
    [DataContract]
    public class GetLineDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_LINE_MASTER lineMaster { get; set; }

        [DataMember]
        public List<TB_M_LINE_SFX_MAP> lineSfxMap { get; set; }

        [DataMember]
        public TB_M_SUB_ASSEMBLY_PART_MASTER subAssemblyMaster { get; set; }

        [DataMember]
        public bool isMapped { get; set; }


        public GetLineDetailOP()
        {
            lineMaster = new TB_M_LINE_MASTER();
            lineSfxMap = new List<TB_M_LINE_SFX_MAP>();
            subAssemblyMaster = new TB_M_SUB_ASSEMBLY_PART_MASTER();
            isMapped = false;
        }
    }
}