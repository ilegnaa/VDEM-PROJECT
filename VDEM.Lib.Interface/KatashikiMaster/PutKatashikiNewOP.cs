using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.KatashikiMaster
{
    [DataContract]
    public class PutKatashikiNewOP : OutputDto
    {
        [DataMember]
        public TB_M_KATASHIKI_MASTER katashikiMaster { get; set; }

        public PutKatashikiNewOP()
        {
            katashikiMaster = new TB_M_KATASHIKI_MASTER();
        }
    }
}
