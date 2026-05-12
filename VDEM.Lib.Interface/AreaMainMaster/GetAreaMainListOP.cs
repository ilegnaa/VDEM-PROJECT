using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.AreaMainMaster
{
    [DataContract]
    public class GetAreaMainListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_AREA_MAIN> areaMainMaster { get; set; }

        public GetAreaMainListOP()
        {
            areaMainMaster = new List<TB_M_AREA_MAIN>();
        }
    }
}
