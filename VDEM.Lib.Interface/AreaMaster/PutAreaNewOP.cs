using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.AreaMaster
{
    [DataContract]
    public class PutAreaNewOP : OutputDto
    {
        [DataMember]
        public TB_M_AREA_MASTER areaMaster { get; set; }

        public PutAreaNewOP()
        {
            areaMaster = new TB_M_AREA_MASTER();
        }
    }
}
