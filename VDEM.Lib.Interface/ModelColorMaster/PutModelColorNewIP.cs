using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ModelColorMaster
{
    [DataContract]
    public class PutModelColorNewIP : InputDto
    {
        [DataMember]
        public TB_M_MODEL_COLOR modelColorMaster { get; set; }

        public PutModelColorNewIP()
        {
            modelColorMaster = new TB_M_MODEL_COLOR();
        }
    }
}
