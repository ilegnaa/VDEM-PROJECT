using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.AreaMainMaster
{
    [DataContract]
    public class GetAreaMainMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_AREA_MAIN> areaMainMaster { get; set; }

       /* [DataMember]
        public List<TB_M_DIVISION_MASTER> divisionMaster { get; set; }*/

        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        public GetAreaMainMasterOP()
        {
            areaMainMaster = new List<TB_M_AREA_MAIN>();
            //divisionMaster = new List<TB_M_DIVISION_MASTER>();
            plantMaster = new List<TB_M_PLANT_MASTER>();
        }
    }
}
