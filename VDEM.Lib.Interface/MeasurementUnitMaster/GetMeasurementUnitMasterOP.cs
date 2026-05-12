using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.MeasurementUnitMaster
{
    [DataContract]
    public class GetMeasurementUnitMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_UOM_MASTER> measurementUnitMaster { get; set; }


        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        public GetMeasurementUnitMasterOP()
        {
            measurementUnitMaster = new List<TB_M_UOM_MASTER>();
           
            plantMaster = new List<TB_M_PLANT_MASTER>();
        }
    }
}
