using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.InspectionLocationMaster
{
    [DataContract]
    public class GetInspectionLocDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetInspectionLocDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
