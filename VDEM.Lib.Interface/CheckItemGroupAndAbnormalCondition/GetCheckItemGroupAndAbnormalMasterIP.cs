using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.CheckItemGroupAndAbnormalCondition
{
    [DataContract]
    public class GetCheckItemGroupAndAbnormalMasterIP : InputDto
    {
        [DataMember]
        public string inspCheckItemPkId { get; set; }

        public GetCheckItemGroupAndAbnormalMasterIP()
        {
            inspCheckItemPkId = string.Empty;
        }
    }
}
