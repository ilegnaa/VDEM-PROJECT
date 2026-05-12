using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.KatashikiMaster
{
    [DataContract]
    public class PutKatashikiNewIP : InputDto
    {
        [DataMember]
        public TB_M_KATASHIKI_MASTER katashikiMaster { get; set; }


        public PutKatashikiNewIP()
        {
            katashikiMaster = new TB_M_KATASHIKI_MASTER();
        }
    }
}
