using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.DepartmentMaster
{
    [DataContract]
    public class GetDepartmentListIP : InputDto
    {
        [DataMember]
        public string department{ get; set; }
        [DataMember]
        public string division { get; set; }
        [DataMember]
        public string plantName { get; set; }
        [DataMember]
        public string activeStatus { get; set; }
        public GetDepartmentListIP()
        {
            department = string.Empty;
            division = string.Empty;
            plantName = string.Empty;
            activeStatus = string.Empty;
        }
    }
}
