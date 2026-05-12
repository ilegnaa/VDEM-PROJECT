using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SpecCheckItemFamily
{
    [DataContract]
    public class PutSpecCheckItemFamilyNewOP : OutputDto
    {
        [DataMember]
        public TB_M_SPECITEM_FAMILY specItemFamily { get; set; }

        public PutSpecCheckItemFamilyNewOP()
        {
            specItemFamily = new TB_M_SPECITEM_FAMILY();
        }
    }
} 