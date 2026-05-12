using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.AbnormalityGroupMaster
{
    [DataContract]
    public class GetAbnormalityGroupDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetAbnormalityGroupDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
