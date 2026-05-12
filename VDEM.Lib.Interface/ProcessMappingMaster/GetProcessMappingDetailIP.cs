using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.ProcessMappingMaster
{
    [DataContract]
    public class GetProcessMappingDetailIP : InputDto
    {
        [DataMember]
        public string pkIdGroup { get; set; }

        [DataMember]
        public string modelcod { get; set; }

        public GetProcessMappingDetailIP()
        {
            pkIdGroup = string.Empty;
            modelcod = string.Empty;
        }     
    }
}
