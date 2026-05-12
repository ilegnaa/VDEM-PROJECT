using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SpecCheckItemFamily
{
    [DataContract]
    public class GetSpecCheckItemFamilyListOP : OutputDto
    {
        [DataMember]
        public List<SPECITEM_FAMILY> specFamilyMaster { get; set; }

        public GetSpecCheckItemFamilyListOP()
        {
            specFamilyMaster = new List<SPECITEM_FAMILY>();
        }
    }

    public class SPECITEM_FAMILY
    {
        public decimal PK_ID { get; set; }
        public string PLANT_NAME { get; set; }
        public string MODEL_NAME { get; set; }
        public string SPEC_CHECK_ITEM_NAME { get; set; }
        public string FAMILY_NAME { get; set; }
        public string SUFFIX_NAME { get; set; }
        public bool BASE_VALUE { get; set; }

        public SPECITEM_FAMILY()
        {
            PK_ID = 0;
            PLANT_NAME = string.Empty;
            MODEL_NAME = string.Empty; 
            SPEC_CHECK_ITEM_NAME = string.Empty;
            FAMILY_NAME = string.Empty;
            SUFFIX_NAME = string.Empty;
            BASE_VALUE = false;
        }
    }
}