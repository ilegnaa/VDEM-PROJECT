using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.ProcessMappingMaster
{
    [DataContract]
    public class GetProcessBasedOnLineIP : InputDto
    {
        [DataMember]
        public string linePkId { get; set; }


        public GetProcessBasedOnLineIP()
        {
            linePkId = string.Empty;
        }
    }
}
