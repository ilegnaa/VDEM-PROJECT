using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ModelColorMaster
{
    [DataContract]
    public class PutModelColorEditIP : InputDto
    {
        [DataMember]
        public TB_M_MODEL_COLOR modelColorMaster { get; set; }

        public PutModelColorEditIP()
        {
            modelColorMaster = new TB_M_MODEL_COLOR();
        }
    }
}
