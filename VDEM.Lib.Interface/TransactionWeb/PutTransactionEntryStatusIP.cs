using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TransactionWeb
{
    [DataContract]
    public class PutTransactionEntryStatusIP : InputDto
    {
        [DataMember]
        public string linePkId { get; set; }

        [DataMember]
        public string VehPkId { get; set; }

        [DataMember]
        public string DefectStatusChangeTo { get; set; }

        [DataMember]
        public List<TB_R_VEH_DEFECT_H> vehDefects { get; set; }

        public PutTransactionEntryStatusIP()
        {
            linePkId = string.Empty;
            VehPkId = string.Empty;
            DefectStatusChangeTo = string.Empty;
            vehDefects = new List<TB_R_VEH_DEFECT_H>();
        }
    }

    public class SelectedDefects
    {
        public decimal PkId { get; set; }
        public decimal? respId { get; set; }
        public decimal? rankId { get; set; }
        public SelectedDefects()
        {
            PkId = 0;
            respId = 0;
            rankId = 0;
        }
    }
}
