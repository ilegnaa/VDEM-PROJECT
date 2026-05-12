using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.InspectionLocationMaster
{
    [DataContract]
    public class GetInspectionLocMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_RE_INSPECTION_LOC_MASTER> inspectionLocMaster { get; set; }
        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }
        [DataMember]
        public List<TB_M_DIVISION_MASTER> divisionMaster { get; set; }


        public GetInspectionLocMasterOP()
        {
            inspectionLocMaster = new List<TB_M_RE_INSPECTION_LOC_MASTER>();
            plantMaster = new List<TB_M_PLANT_MASTER>();
            divisionMaster = new List<TB_M_DIVISION_MASTER>();
        }
    }
}
