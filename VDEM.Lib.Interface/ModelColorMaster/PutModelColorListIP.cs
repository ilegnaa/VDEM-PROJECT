using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ModelColorMaster
{
    [DataContract]
    public class PutModelColorListIP : InputDto
    {
        [DataMember]
        public List<TB_M_MODEL_COLOR> modelColorMaster { get; set; }

        public PutModelColorListIP()
        {
            modelColorMaster = new List<TB_M_MODEL_COLOR>();
        }
    }
}
