using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.GradeTypeMaster
{
    [DataContract]
    public class GetGradeTypeListIP : InputDto
    {
        [DataMember]
        public string isActive { get; set; }

        [DataMember]
        public string plantName { get; set; }

        public GetGradeTypeListIP()
        {
            isActive = string.Empty;
            plantName = string.Empty;

        }
    }
}
