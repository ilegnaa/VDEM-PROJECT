using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.SubAssemblyMaster
{
    [DataContract]
    public class GetDisplayOrderMapDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        [DataMember]
        public string pkIdModel { get; set; }
        public GetDisplayOrderMapDetailIP()
        {
            pkId = string.Empty;
            pkIdModel = string.Empty;
        }
    }
}
