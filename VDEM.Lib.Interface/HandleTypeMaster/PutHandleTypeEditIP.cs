using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.HandleTypeMaster
{
    [DataContract]
    public class PutHandleTypeEditIP : InputDto
    {
        [DataMember]
        public TB_M_HANDLE_TYPE  HandleTypeMaster { get; set; }

        public PutHandleTypeEditIP()
        {
            HandleTypeMaster = new TB_M_HANDLE_TYPE();
        }
    }
}
