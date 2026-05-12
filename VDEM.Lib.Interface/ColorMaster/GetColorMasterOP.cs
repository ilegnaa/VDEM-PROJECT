using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ColorMaster
{
    [DataContract]
    public class GetColorMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_COLOR_MASTER> colorMaster { get; set; }


        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        public GetColorMasterOP()
        {
            colorMaster = new List<TB_M_COLOR_MASTER>();
        }
    }
}
