using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DefectCatagoryMaster
{
    [DataContract]
    public class GetDefectCatagoryListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_DEFECT_CATAGORY_MASTER> defectCatagoryMaster { get; set; }


        [DataMember]
        public string plant { get; set; }


        [DataMember]
        public string division { get; set; }

        public GetDefectCatagoryListOP()
        {
            defectCatagoryMaster = new List<TB_M_DEFECT_CATAGORY_MASTER>();
            plant = string.Empty;
            division = string.Empty;
        }
    }
}
