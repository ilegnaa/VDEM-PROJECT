using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SubAssemblyMaster
{
    [DataContract]
    public class PutSubAssemblyNewIP : InputDto
    {
        [DataMember]
        public TB_M_SUB_ASSEMBLY_PART_MASTER SubAssemblyMaster { get; set; }

        [DataMember]
        public string subAssemblyImagePath { get; set; }

        [DataMember]
        public string photoFile { get; set; }

        [DataMember]
        public TB_M_SUB_ASSEMBLY_SFX_MAP SubAssemblySuffixMap { get; set; }

        [DataMember]
        public List<TB_M_SUB_ASSEMBLY_SFX_MAP> ListOfSuffixesForMap { get; set; }

        public PutSubAssemblyNewIP()
        {
            SubAssemblyMaster = new TB_M_SUB_ASSEMBLY_PART_MASTER();
            photoFile = string.Empty;

            subAssemblyImagePath = string.Empty;
            SubAssemblySuffixMap = new TB_M_SUB_ASSEMBLY_SFX_MAP();
            ListOfSuffixesForMap = new List<TB_M_SUB_ASSEMBLY_SFX_MAP>();
        }
    }
}
