using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.DefectCatagoryMaster
{
    [DataContract]
    public class GetDefectCatagoryDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetDefectCatagoryDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
