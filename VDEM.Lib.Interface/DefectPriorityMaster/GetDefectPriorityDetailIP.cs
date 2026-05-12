using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.DefectPriorityMaster
{
    [DataContract]
    public class GetDefectPriorityDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        [DataMember]
        public string applicationPath { get; set; }

        [DataMember]
        public string defPriorImagePath { get; set; }

        public GetDefectPriorityDetailIP()
        {
            pkId = string.Empty;
            applicationPath = string.Empty;
            defPriorImagePath = string.Empty;
        }
    }
}
