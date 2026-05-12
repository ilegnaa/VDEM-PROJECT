using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SpecCheckItemCommunicationMappingMaster
{
    [DataContract]
    public class GetSpecCheckItemCommunicationMappingInfoOP : OutputDto
    {
        [DataMember]
        public List<TB_M_PROCESS_SPEC_CONDITION_MAP> processMapMaster { get; set; }

        [DataMember]
        public TB_M_PROCESS_SPEC_CONDITION_MAP defectComm{ get; set; }


        [DataMember]
        public List<MapObject> ProcessMapData { get; set; }

        public GetSpecCheckItemCommunicationMappingInfoOP()
        {
            processMapMaster = new List<TB_M_PROCESS_SPEC_CONDITION_MAP>();
            ProcessMapData = new List<MapObject>();
            defectComm= new TB_M_PROCESS_SPEC_CONDITION_MAP();
        }
    }
    public class MapObject
    {
        public string specItem { get; set; }
        public string specCondition { get; set; }

        public bool isMapped { get; set; }
       

        public MapObject()
        {

            specItem = string.Empty;
            specCondition = string.Empty;
            isMapped = false;
   
        }
    }


}
