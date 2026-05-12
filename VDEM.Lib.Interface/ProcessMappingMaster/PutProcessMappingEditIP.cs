using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ProcessMappingMaster
{
    [DataContract]
    public class PutProcessMappingEditIP : InputDto
    {
        [DataMember]
        public List<TB_M_PROCESS_GROUP_MAP> processMapMaster { get; set; }

        [DataMember]
        public List<DelObject> delValues { get; set; }


        [DataMember]
        public string plantName { get; set; }


        [DataMember]
        public string divisionName { get; set; }


        [DataMember]
        public string divisionPkId { get; set; }

        [DataMember]
        public string groupPkId { get; set; }

        public PutProcessMappingEditIP()
        {
            processMapMaster = new List<TB_M_PROCESS_GROUP_MAP>();
            delValues = new List<DelObject>();
            plantName = string.Empty;
            divisionName = string.Empty;
            divisionPkId = string.Empty;
            groupPkId = string.Empty;
        }
    }

    public class DelObject 
    {
        public string plantPkid { get; set; }
        public string linePkid { get; set; }
        public string divisionPkid { get; set; }
        public string deptPkid { get; set; }
        public string groupPkid { get; set; }

        public DelObject()
        {
            plantPkid = string.Empty;
            divisionPkid = string.Empty;
            deptPkid = string.Empty;
            groupPkid = string.Empty;
        }
    }
}
