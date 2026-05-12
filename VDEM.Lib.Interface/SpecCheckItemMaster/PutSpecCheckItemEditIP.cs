using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SpecCheckItemMaster
{
    [DataContract]
    public class PutSpecCheckItemEditIP : InputDto
    {
        [DataMember]
        public TB_M_SPEC_CHECKLIST_MASTER specCheckItemMaster { get; set; }

        public PutSpecCheckItemEditIP()
        {
            specCheckItemMaster = new TB_M_SPEC_CHECKLIST_MASTER();
        }
    }
}
