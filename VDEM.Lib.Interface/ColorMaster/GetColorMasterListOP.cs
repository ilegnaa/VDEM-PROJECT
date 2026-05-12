using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ColorMaster
{
    [DataContract]
    public class GetColorMasterListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_COLOR_MASTER> colorMaster { get; set; }

        public GetColorMasterListOP()
        {
            colorMaster = new List<TB_M_COLOR_MASTER>();
        }
    }
}
