using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.AreaMaster
{
    [DataContract]
    public class PutAreaEditIP : InputDto
    {
        [DataMember]
        public TB_M_AREA_MASTER areaMaster { get; set; }

        [DataMember]
        public string photoFile { get; set; }

        [DataMember]
        public string applicationPath { get; set; }

        [DataMember]
        public string areaImagePath { get; set; }

        public PutAreaEditIP()
        {
            areaMaster = new TB_M_AREA_MASTER();
            photoFile = string.Empty;
            applicationPath = string.Empty;
            areaImagePath = string.Empty;
        }
    }
}
