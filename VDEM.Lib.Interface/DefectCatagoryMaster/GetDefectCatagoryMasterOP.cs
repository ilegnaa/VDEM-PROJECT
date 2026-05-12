using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DefectCatagoryMaster
{
    [DataContract]
    public class GetDefectCatagoryMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_DEFECT_CATAGORY_MASTER> defectCatagoryMaster { get; set; }

      
        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        public GetDefectCatagoryMasterOP()
        {
            defectCatagoryMaster = new List<TB_M_DEFECT_CATAGORY_MASTER>();
           
            plantMaster = new List<TB_M_PLANT_MASTER>();
        }
    }
}
