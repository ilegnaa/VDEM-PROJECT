using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.MeasurementUnitMaster
{
    [DataContract]
    public class PutMeasurementUnitEditIP : InputDto
    {
        [DataMember]
        public TB_M_UOM_MASTER measurementUnitMaster { get; set; }

        public PutMeasurementUnitEditIP()
        {
            measurementUnitMaster = new TB_M_UOM_MASTER();
        }
    }
}
