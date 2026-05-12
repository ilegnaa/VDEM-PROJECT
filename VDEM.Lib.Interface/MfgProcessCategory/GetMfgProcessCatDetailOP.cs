using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.MfgProcessCategory
{
    [DataContract]
    public class GetMfgProcessCatDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_MFG_PROCESS_CAT_MASTER mfgProcessCatMaster { get; set; }

        public GetMfgProcessCatDetailOP()
        {
            mfgProcessCatMaster = new TB_M_MFG_PROCESS_CAT_MASTER();
        }
    }
}
