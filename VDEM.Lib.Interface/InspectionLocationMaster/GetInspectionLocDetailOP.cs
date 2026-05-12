using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.InspectionLocationMaster
{
    [DataContract]
    public class GetInspectionLocDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_RE_INSPECTION_LOC_MASTER inspectionLocMaster { get; set; }

        public GetInspectionLocDetailOP()
        {
            inspectionLocMaster = new TB_M_RE_INSPECTION_LOC_MASTER();
        }
    }
}
