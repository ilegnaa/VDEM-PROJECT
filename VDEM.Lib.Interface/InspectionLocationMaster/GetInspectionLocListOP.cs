using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.InspectionLocationMaster
{
    [DataContract]
    public class GetInspectionLocListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_RE_INSPECTION_LOC_MASTER> inspectionLocMaster { get; set; }

        public GetInspectionLocListOP()
        {
            inspectionLocMaster = new List<TB_M_RE_INSPECTION_LOC_MASTER>();
        }
    }
}
