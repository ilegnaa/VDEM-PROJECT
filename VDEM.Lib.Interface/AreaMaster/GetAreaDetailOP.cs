using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.AreaMaster
{
    [DataContract]
    public class GetAreaDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_AREA_MASTER areaMaster { get; set; }

        [DataMember]
        public string areaImage { get; set; }

        public GetAreaDetailOP()
        {
            areaMaster = new TB_M_AREA_MASTER();
            areaImage = string.Empty;
        }
    }
}
