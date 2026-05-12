using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SpecCheckItemFamily
{
    [DataContract]
    public class PutSpecCheckItemFamilyEditIP : InputDto
    {
        [DataMember]
        public List<TB_M_SPECITEM_FAMILY> specItemFamily { get; set; }

        [DataMember]
        public List<TB_M_SPECITEM_FAMILY> specItemDelete { get; set; }

        public PutSpecCheckItemFamilyEditIP()
        {
            specItemFamily = new List<TB_M_SPECITEM_FAMILY>();
            specItemDelete = new List<TB_M_SPECITEM_FAMILY>();
        }
    }
}
