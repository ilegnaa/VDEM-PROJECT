using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SubAssemblyMaster
{
    [DataContract]
    public class PutSubAssemblyEditOP : OutputDto
    {
        [DataMember]
        public TB_M_SUB_ASSEMBLY_PART_MASTER SubAssemblyMaster { get; set; }

        [DataMember]
        public TB_M_SUB_ASSEMBLY_SFX_MAP SubAssemblySuffixMap { get; set; }

        public PutSubAssemblyEditOP()
        {
            SubAssemblyMaster = new TB_M_SUB_ASSEMBLY_PART_MASTER();
            SubAssemblySuffixMap = new TB_M_SUB_ASSEMBLY_SFX_MAP();
        }
    }
}