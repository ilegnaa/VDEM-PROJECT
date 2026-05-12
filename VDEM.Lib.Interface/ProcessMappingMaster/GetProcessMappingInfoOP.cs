using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ProcessMappingMaster
{
    [DataContract]
    public class GetProcessMappingInfoOP : OutputDto
    {

        [DataMember]
        public List<TB_M_PROCESS_GROUP_MAP> processMapMaster { get; set; }


        [DataMember]
        public List<MapObject> ProcessMapData { get; set; }


        public GetProcessMappingInfoOP()
        {
            processMapMaster = new List<TB_M_PROCESS_GROUP_MAP>();
            ProcessMapData = new List<MapObject>();
        }
    }

    public class MapObject
    {
        public List<string> groupCode { get; set; }

        public List<string> Value { get; set; }

        public MapObject()
        {
          
            groupCode = new List<string>();
            Value = new List<string>();
        }
    }
}
