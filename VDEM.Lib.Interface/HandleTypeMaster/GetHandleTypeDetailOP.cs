using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.HandleTypeMaster
{
    [DataContract]
    public class GetHandleTypeDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_HANDLE_TYPE HandleTypeMaster { get; set; }

        public GetHandleTypeDetailOP()
        {
            HandleTypeMaster = new TB_M_HANDLE_TYPE();
        }
    }
}
