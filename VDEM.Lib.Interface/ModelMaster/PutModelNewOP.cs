using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ModelMaster
{
    [DataContract]
    public class PutModelNewOP : OutputDto
    {
        [DataMember]
        public TB_M_MODEL_MASTER modelMaster { get; set; }

        public PutModelNewOP()
        {
            modelMaster = new TB_M_MODEL_MASTER();
        }
    }
}
