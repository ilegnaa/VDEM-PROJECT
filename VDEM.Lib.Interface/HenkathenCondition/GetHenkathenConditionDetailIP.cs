using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.HenkathenConditionMaster
{
    [DataContract]
    public class GetHenkathenConditionDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetHenkathenConditionDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
