using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.AreaMaster
{
    [DataContract]
    public class PutAreaEditOP : OutputDto
    {
        [DataMember]
        public TB_M_AREA_MASTER areaMaster { get; set; }

        public PutAreaEditOP()
        {
            areaMaster = new TB_M_AREA_MASTER();
        }
    }
}
