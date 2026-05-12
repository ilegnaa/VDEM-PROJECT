using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.ManualMaster
{
    [DataContract]
    public class GetManualMasterDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetManualMasterDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
