using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ProcessMappingMaster
{
    [DataContract]
    public class PutProcessMappingEditOP : OutputDto
    {
        [DataMember]
        public TB_M_PROCESS_GROUP_MAP processMapMaster { get; set; }


        public PutProcessMappingEditOP()
        {
            processMapMaster = new TB_M_PROCESS_GROUP_MAP();
        }
    }
}