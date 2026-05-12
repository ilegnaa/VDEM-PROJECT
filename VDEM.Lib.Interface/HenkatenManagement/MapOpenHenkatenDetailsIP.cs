using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database.Enumerators;

namespace VDEM.Lib.Interface.HenkatenManagement
{
    [DataContract]
    public class MapOpenHenkatenDetailsIP:InputDto
    {
        [DataMember]
        public int PK_ID_PLANT {  get; set; }
        [DataMember]
        public int PK_ID_LINE { get; set; }
        [DataMember]
        public List<int> PK_ID_HENKATEN_PREV { get; set; }
        [DataMember]
        public int PK_ID_PROCESS { get; set; }
        [DataMember]
        public int shiftID { get; set; }
        [DataMember]
        public int divisionId { get;set; }
        [DataMember]
        public int SOURCE { get; set; }
        [DataMember]
        public List<int> PK_ID_PROCESS_LIST { get; set; }
        [DataMember]
        public Dictionary<int, List<decimal>> PK_ID_HENKATEN_REF_MAP { get; set; }
        [DataMember]
        public string User_Id { get; set; }

        public MapOpenHenkatenDetailsIP()
        {
            PK_ID_PLANT = 0;
            PK_ID_LINE=0;
            PK_ID_HENKATEN_PREV = new List<int>();
            PK_ID_PROCESS = 0;
            shiftID = 0;
            divisionId = 0;
            SOURCE = (int)Enumerators.HenkatenManagement.Source.WebDeclared;
            PK_ID_PROCESS_LIST = new List<int>();
            PK_ID_HENKATEN_REF_MAP = new Dictionary<int, List<decimal>>();
            User_Id = string.Empty;
        }
    }
}
