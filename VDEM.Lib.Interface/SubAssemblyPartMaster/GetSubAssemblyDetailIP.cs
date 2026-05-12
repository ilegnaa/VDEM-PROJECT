using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SubAssemblyMaster
{
    [DataContract]
    public class GetSubAssemblyDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }



        [DataMember]
        public string subAssemblyImagePath { get; set; }

        public GetSubAssemblyDetailIP()
        {
            pkId = string.Empty;

            subAssemblyImagePath = string.Empty;

        }
    }
}
