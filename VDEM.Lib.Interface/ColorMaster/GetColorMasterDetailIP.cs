using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.ColorMaster
{
    [DataContract]
    public class GetColorMasterDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetColorMasterDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
