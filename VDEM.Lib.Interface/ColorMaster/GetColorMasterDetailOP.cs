using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ColorMaster
{
    [DataContract]
    public class GetColorMasterDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_COLOR_MASTER colorMaster { get; set; }

        public GetColorMasterDetailOP()
        {
            colorMaster = new TB_M_COLOR_MASTER();
        }
    }
}
