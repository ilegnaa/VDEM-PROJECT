using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ModelColorMaster
{
    [DataContract]
    public class GetModelColorDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_MODEL_COLOR modelColorMaster { get; set; }

        [DataMember]
        public List<TB_M_MODEL_COLOR> ColorCodes { get; set; }

        public GetModelColorDetailOP()
        {
            modelColorMaster = new TB_M_MODEL_COLOR();
            ColorCodes = new List<TB_M_MODEL_COLOR>();
        }
    }
}
