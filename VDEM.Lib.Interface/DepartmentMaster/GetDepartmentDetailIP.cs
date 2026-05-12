using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.DepartmentMaster
{
    [DataContract]
    public class GetDepartmentDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetDepartmentDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
