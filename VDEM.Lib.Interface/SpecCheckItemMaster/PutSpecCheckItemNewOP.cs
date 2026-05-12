using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SpecCheckItemMaster
{
    [DataContract]
    public class PutSpecCheckItemNewOP : OutputDto
    {
        [DataMember]
        public TB_M_SPEC_CHECKLIST_MASTER specCheckItemMaster { get; set; }

        public PutSpecCheckItemNewOP()
        {
            specCheckItemMaster = new TB_M_SPEC_CHECKLIST_MASTER();
        }
    }
}
