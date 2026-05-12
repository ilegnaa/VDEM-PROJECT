using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SubAssemblyMaster
{
    [DataContract]
    public class PutSubAssemblyNewOP : OutputDto
    {
        [DataMember]
        public TB_M_SUB_ASSEMBLY_PART_MASTER SubAssemblyMaster { get; set; }

        public TB_M_SUB_ASSEMBLY_SFX_MAP SubAssemblySuffixMap { get; set; }

        public PutSubAssemblyNewOP()
        {
            SubAssemblyMaster = new TB_M_SUB_ASSEMBLY_PART_MASTER();
            SubAssemblySuffixMap = new TB_M_SUB_ASSEMBLY_SFX_MAP();
        }
    }
}