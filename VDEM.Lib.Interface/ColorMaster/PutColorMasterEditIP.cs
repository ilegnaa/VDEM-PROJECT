using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ColorMaster
{
    [DataContract]
    public class PutColorMasterEditIP : InputDto
    {
        [DataMember]
        public TB_M_COLOR_MASTER  colorMaster { get; set; }

        public PutColorMasterEditIP()
        {
            colorMaster = new TB_M_COLOR_MASTER();
        }
    }
}
