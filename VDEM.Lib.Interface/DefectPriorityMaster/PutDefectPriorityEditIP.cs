using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DefectPriorityMaster
{
    [DataContract]
    public class PutDefectPriorityEditIP : InputDto
    {
        [DataMember]
        public TB_M_DEFECT_PRIORITY_MASTER defectPriorityMaster { get; set; }

        [DataMember]
        public string photoFile { get; set; }

        [DataMember]
        public string applicationPath { get; set; }

        [DataMember]
        public string defPriorImagePath { get; set; }

        public PutDefectPriorityEditIP()
        {
            defectPriorityMaster = new TB_M_DEFECT_PRIORITY_MASTER();
            photoFile = string.Empty;
            applicationPath = string.Empty;
            defPriorImagePath = string.Empty;
        }
    }
}
