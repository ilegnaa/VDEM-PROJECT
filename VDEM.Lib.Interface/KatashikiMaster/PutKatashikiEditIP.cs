using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.KatashikiMaster
{
    [DataContract]
    public class PutKatashikiEditIP : InputDto
    {
        [DataMember]
        public TB_M_KATASHIKI_MASTER katashikiMaster { get; set; }

        public PutKatashikiEditIP()
        {
            katashikiMaster = new TB_M_KATASHIKI_MASTER();
        }
    }
}
