using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.DefectPriorityMaster
{
    [DataContract]
    public class GetDefectPriorityListIP : InputDto
    {
        [DataMember]
        public string defectPriorityId { get; set; }

        [DataMember]
        public string isActive { get; set; }


        [DataMember]
        public string plantName { get; set; }


      


        public GetDefectPriorityListIP()
        {
            defectPriorityId = string.Empty;
            isActive = string.Empty;
            plantName = string.Empty;
            
        }
    }
}
