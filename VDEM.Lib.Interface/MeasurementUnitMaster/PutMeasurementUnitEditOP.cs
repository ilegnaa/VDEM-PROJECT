using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.MeasurementUnitMaster
{
    [DataContract]
    public class PutMeasurementUnitEditOP : OutputDto
    {
        [DataMember]
        public TB_M_UOM_MASTER measurementUnitMaster { get; set; }

        public PutMeasurementUnitEditOP()
        {
            measurementUnitMaster = new TB_M_UOM_MASTER();
        }
    }
}
