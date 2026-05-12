using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.CheckItemGroupAndAbnormalCondition
{
    [DataContract]
    public class GetCheckItemGroupAndAbnormalConDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetCheckItemGroupAndAbnormalConDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
