using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.DefectRespMaster
{
    [DataContract]
    public class GetDefectRespDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetDefectRespDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
