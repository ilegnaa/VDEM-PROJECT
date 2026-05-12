using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ModelMaster
{
    [DataContract]
    public class PutModelNewIP : InputDto
    {
        [DataMember]
        public TB_M_MODEL_MASTER modelMaster { get; set; }

        public PutModelNewIP()
        {
            modelMaster = new TB_M_MODEL_MASTER();
        }
    }
}
