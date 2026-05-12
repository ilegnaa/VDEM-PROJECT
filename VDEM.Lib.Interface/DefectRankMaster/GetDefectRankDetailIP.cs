using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.DefectRankMaster
{
    [DataContract]
    public class GetDefectRankDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetDefectRankDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
