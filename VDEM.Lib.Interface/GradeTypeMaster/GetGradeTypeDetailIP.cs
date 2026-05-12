using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.GradeTypeMaster
{
    [DataContract]
    public class GetGradeTypeDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetGradeTypeDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
