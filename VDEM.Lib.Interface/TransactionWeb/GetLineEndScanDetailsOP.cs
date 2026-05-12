using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TransactionWeb
{
    [DataContract]
    public class GetLineEndScanDetailsOP : OutputDto
    {
        [DataMember]
        public List<TB_R_VEH_PR_SCAN_HIST> scanHistory { get; set; }        

        public GetLineEndScanDetailsOP()
        {
            scanHistory = new List<TB_R_VEH_PR_SCAN_HIST>();            
        }
    }    
}
