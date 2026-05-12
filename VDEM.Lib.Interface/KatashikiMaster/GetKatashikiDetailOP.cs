using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.KatashikiMaster
{
    [DataContract]
    public class GetKatashikiDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_KATASHIKI_MASTER katashikiMaster { get; set; }

        public GetKatashikiDetailOP()
        {
            katashikiMaster = new TB_M_KATASHIKI_MASTER();
        }
    }
}
