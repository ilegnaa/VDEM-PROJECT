using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.MfgProcessCategory
{
    [DataContract]
    public class PutMfgProcessCatEditOP : OutputDto
    {
        [DataMember]
        public TB_M_MFG_PROCESS_CAT_MASTER mfgProcessCatMaster { get; set; }

        public PutMfgProcessCatEditOP()
        {
            mfgProcessCatMaster = new TB_M_MFG_PROCESS_CAT_MASTER();
        }
    }
}
