using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ExportInspCheckItemMaster
{
    [DataContract]
    public class PutCopyDataOP : OutputDto
    {
        [DataMember]
        public TB_M_INSP_CHECKITEM inspCheckItemMaster { get; set; }

        [DataMember]
        public int duplicateCount { get; set; }
        [DataMember]
        public int uniqueCount { get; set; }
        [DataMember]
        public int totalCount { get; set; }

        public PutCopyDataOP()
        {
            inspCheckItemMaster = new TB_M_INSP_CHECKITEM();
            duplicateCount = 0;
            uniqueCount = 0;
            totalCount = 0;
        }
    }
}
