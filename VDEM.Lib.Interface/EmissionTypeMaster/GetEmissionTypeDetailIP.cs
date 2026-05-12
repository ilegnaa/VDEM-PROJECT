using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.EmissionTypeMaster
{
    [DataContract]
    public class GetEmissionTypeDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetEmissionTypeDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
