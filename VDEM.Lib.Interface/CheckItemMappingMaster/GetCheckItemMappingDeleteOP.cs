using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CheckItemMappingMaster
{
    [DataContract]
    public class GetCheckItemMappingDeleteOP : OutputDto
    {
        [DataMember]
        public object deletedRecord { get; set; }
        public GetCheckItemMappingDeleteOP()
        {
            
        }
    }
}
