using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SpecCheckItemFamily
{
    [DataContract]
    public class GetSpecCheckItemFamilyMasterIP : InputDto
    {
        [DataMember]
        public string modelid { get; set; }

        [DataMember]
        public List<TB_M_MANUAL_SFX_MAP> manSuffixMaster { get; set; }

        public GetSpecCheckItemFamilyMasterIP()
        {
            modelid = string.Empty;
            manSuffixMaster = new List<TB_M_MANUAL_SFX_MAP>();
        }
    }
}
