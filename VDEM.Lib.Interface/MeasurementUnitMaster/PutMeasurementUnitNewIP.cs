using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.MeasurementUnitMaster
{
    [DataContract]
    public class PutMeasurementUnitNewIP : InputDto
    {
        [DataMember]
        public TB_M_UOM_MASTER measurementUnitMaster { get; set; }

        public PutMeasurementUnitNewIP()
        {
            measurementUnitMaster = new TB_M_UOM_MASTER();
        }
    }
}
