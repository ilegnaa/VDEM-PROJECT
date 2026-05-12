using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CheckItemCommunicationMappingMaster
{
    [DataContract]
    public class GetCheckItemCommunicationMappingInfoOP : OutputDto
    {
        [DataMember]
        public List<TB_M_PROCESS_AB_COND_MAP> processMapMaster { get; set; }

        [DataMember]
        public TB_M_PROCESS_AB_COND_MAP defectComm { get; set; }


        [DataMember]
        public List<MapObject> ProcessMapData { get; set; }

        public GetCheckItemCommunicationMappingInfoOP()
        {
            processMapMaster = new List<TB_M_PROCESS_AB_COND_MAP>();
            ProcessMapData = new List<MapObject>();
            defectComm= new TB_M_PROCESS_AB_COND_MAP();
        }
    }
    public class MapObject
    {
        public string CheckItem { get; set; }
        public string AbnormalGroup { get; set; }

        public string AbnormalCond { get; set; }

        public bool isMapped { get; set; }
       

        public MapObject()
        {

            CheckItem = string.Empty;
            AbnormalGroup = string.Empty;
            AbnormalCond = string.Empty;
            isMapped = false;
   
        }
    }


}
