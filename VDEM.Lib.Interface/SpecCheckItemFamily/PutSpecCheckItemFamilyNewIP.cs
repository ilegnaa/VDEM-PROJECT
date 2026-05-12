using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SpecCheckItemFamily
{
    [DataContract]
    public class PutSpecCheckItemFamilyNewIP : InputDto
    {
        [DataMember]
        public List<string> suffix { get; set; }

        [DataMember]
        public string plantName { get; set; }

        [DataMember]
        public string divisionName { get; set; }

        [DataMember]
        public string divisionPkId { get; set; }

        [DataMember]
        public List<TB_M_SPECITEM_FAMILY> specItemFamily { get; set; }

        public PutSpecCheckItemFamilyNewIP()
        {
            suffix= new List<string>();
            plantName = string.Empty;
            divisionName = string.Empty;
            divisionPkId = string.Empty;
            specItemFamily = new List<TB_M_SPECITEM_FAMILY>(); 
        }
    }
}
