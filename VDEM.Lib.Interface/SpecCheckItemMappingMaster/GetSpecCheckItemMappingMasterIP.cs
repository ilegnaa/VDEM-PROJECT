using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SpecCheckItemMappingMaster
{
    public class GetSpecCheckItemMappingMasterIP : InputDto
    {

        [DataMember]
        public bool isSchedule { get; set; }

        [DataMember]
        public decimal PK_ID_SCHEDULE { get; set; }

        public GetSpecCheckItemMappingMasterIP()
        {
            isSchedule = false;
            PK_ID_SCHEDULE = 0;
        }
    }
}
