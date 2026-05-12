using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SpecCheckItemMaster
{
    [DataContract]
    public class PutSpecCheckItemNewIP : InputDto
    {
        [DataMember]
        public string applicationPath { get; set; }
        [DataMember]
        public TB_M_SPEC_CHECKLIST_MASTER specCheckItemMaster { get; set; }

        public PutSpecCheckItemNewIP()
        {
            specCheckItemMaster = new TB_M_SPEC_CHECKLIST_MASTER();
        }
    }
}
