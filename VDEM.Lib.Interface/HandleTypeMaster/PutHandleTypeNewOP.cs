using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.HandleTypeMaster
{
    [DataContract]
    public class PutHandleTypeNewOP : OutputDto
    {
        [DataMember]
        public TB_M_HANDLE_TYPE HandleTypeMaster { get; set; }

        public PutHandleTypeNewOP()
        {
            HandleTypeMaster = new TB_M_HANDLE_TYPE();
        }
    }
}
