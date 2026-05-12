using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ColorMaster
{
    [DataContract]
    public class PutColorMasterNewOP : OutputDto
    {
        [DataMember]
        public TB_M_COLOR_MASTER colorMaster { get; set; }

        public PutColorMasterNewOP()
        {
            colorMaster = new TB_M_COLOR_MASTER();
        }
    }
}
