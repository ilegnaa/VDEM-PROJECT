using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.DivisionMaster
{
    [DataContract]
    public class GetDivisionDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetDivisionDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
