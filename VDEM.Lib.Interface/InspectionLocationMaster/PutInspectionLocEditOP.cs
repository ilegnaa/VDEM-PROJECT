using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.InspectionLocationMaster
{
    [DataContract]
    public class PutInspectionLocEditOP : OutputDto
    {
        [DataMember]
        public TB_M_RE_INSPECTION_LOC_MASTER inspectionLocMaster { get; set; }

        public PutInspectionLocEditOP()
        {
            inspectionLocMaster = new TB_M_RE_INSPECTION_LOC_MASTER();
        }
    }
}
