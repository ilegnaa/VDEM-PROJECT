using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.InspectionLocationMaster
{
    [DataContract]
    public class PutInspectionLocEditIP : InputDto
    {
        [DataMember]
        public TB_M_RE_INSPECTION_LOC_MASTER inspectionLocMaster { get; set; }

        public PutInspectionLocEditIP()
        {
            inspectionLocMaster = new TB_M_RE_INSPECTION_LOC_MASTER();
        }
    }
}
