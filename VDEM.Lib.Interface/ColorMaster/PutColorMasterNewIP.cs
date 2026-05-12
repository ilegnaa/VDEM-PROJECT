using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ColorMaster
{
    [DataContract]
    public class PutColorMasterNewIP : InputDto
    {
        [DataMember]
        public TB_M_COLOR_MASTER colorMaster { get; set; }

        public PutColorMasterNewIP()
        {
            colorMaster = new TB_M_COLOR_MASTER();
        }
    }
}
