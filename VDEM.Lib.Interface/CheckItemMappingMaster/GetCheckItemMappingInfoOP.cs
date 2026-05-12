using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CheckItemMappingMaster
{
    [DataContract]
    public class GetCheckItemMappingInfoOP : OutputDto
    {
        [DataMember]
        public List<MapObject> CheckItemMapData { get; set; }

        public GetCheckItemMappingInfoOP()
        {
            CheckItemMapData = new List<MapObject>();
        }
    }

    public class MapObject
    {
        public List<string> katashikiCode { get; set; }

        public List<string> suffixCode { get; set; }

        public string ColorCode { get; set; }

        public List<string> Value { get; set; }

        public MapObject()
        {
            katashikiCode = new List<string>();
            suffixCode = new List<string>();
            ColorCode = string.Empty;
            Value = new List<string>();
        }
    }
}
