using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.MeasurementUnitMaster
{
    [DataContract]
    public class PutMeasurementUnitNewOP : OutputDto
    {
        [DataMember]
        public TB_M_UOM_MASTER measurementUnitMaster { get; set; }

        public PutMeasurementUnitNewOP()
        {
            measurementUnitMaster = new TB_M_UOM_MASTER();
        }
    }
}
