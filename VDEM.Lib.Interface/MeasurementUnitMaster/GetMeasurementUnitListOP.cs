using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.MeasurementUnitMaster
{
    [DataContract]
    public class GetMeasurementUnitListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_UOM_MASTER> measurementUnitMaster { get; set; }

        public GetMeasurementUnitListOP()
        {
            measurementUnitMaster = new List<TB_M_UOM_MASTER>();
        }
    }
}
