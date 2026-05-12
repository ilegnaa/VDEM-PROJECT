using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.ProcessMaster
{
    [DataContract]
    public class GetProcessListIP : InputDto
    {
        [DataMember]
        public string process { get; set; }
        [DataMember]
        public string division { get; set; }
        [DataMember]
        public string plantName { get; set; }
        [DataMember]
        public string department { get; set; }
        [DataMember]
        public string lineSection { get; set; }
        [DataMember]
        public string pitch { get; set; }

        [DataMember]
        public string divisionPkId { get; set; }
        [DataMember]
        public string departmentPkId { get; set; }
        [DataMember]

        public string linePkId { get; set; }
        [DataMember]
        public string activeStatus { get; set; }
        [DataMember]
        public string mandatoryStatus { get; set; }

        [DataMember]
        public string rankCategory { get; set; }
        [DataMember]
        public string processCategory { get; set; }
        
        //[DataMember]
        //public string mfgProcessCategory { get; set; }

        [DataMember]
        public string ToFolder { get; set; }



        public GetProcessListIP()
        {
            process = string.Empty;
            division = string.Empty;
            plantName = string.Empty;
            department = string.Empty;
            lineSection = string.Empty;
            pitch = string.Empty;
            activeStatus = string.Empty;
            rankCategory = string.Empty;
            processCategory = string.Empty;
            mandatoryStatus = string.Empty;
            //mfgProcessCategory = string.Empty;
            ToFolder= string.Empty;
            divisionPkId = string.Empty;
            departmentPkId = string.Empty;
            linePkId = string.Empty;
        }
    }
}
