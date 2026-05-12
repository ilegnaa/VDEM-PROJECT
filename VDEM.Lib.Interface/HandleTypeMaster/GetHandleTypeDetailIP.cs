using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.HandleTypeMaster
{
    [DataContract]
    public class GetHandleTypeDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetHandleTypeDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
