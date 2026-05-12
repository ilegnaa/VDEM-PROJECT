using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ModelColorMaster
{
    [DataContract]
    public class GetModalColorBasedonConOP : OutputDto
    {
        [DataMember]
        public List<TB_M_MODEL_COLOR> colorMaster { get; set; }

        public GetModalColorBasedonConOP()
        {
            colorMaster = new List<TB_M_MODEL_COLOR>();
        }
    }
}
