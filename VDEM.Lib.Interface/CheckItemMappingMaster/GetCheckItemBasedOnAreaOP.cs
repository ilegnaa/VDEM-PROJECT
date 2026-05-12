using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CheckItemMappingMaster
{
    [DataContract]
    public class GetCheckItemBasedOnAreaOP : OutputDto
    {
        [DataMember]
        public List<TB_M_INSP_CHECKITEM> checkItemList { get; set; }

        public GetCheckItemBasedOnAreaOP()
        {
            checkItemList = new List<TB_M_INSP_CHECKITEM>();
        }
    }
}
