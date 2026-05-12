using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.HandleTypeMaster
{
    [DataContract]
    public class GetHandleTypeListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_HANDLE_TYPE> HandleTypeMaster { get; set; }

        public GetHandleTypeListOP()
        {
            HandleTypeMaster = new List<TB_M_HANDLE_TYPE>();
        }
    }
}
