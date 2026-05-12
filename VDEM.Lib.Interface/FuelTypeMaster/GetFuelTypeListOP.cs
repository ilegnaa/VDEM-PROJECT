using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.FuelTypeMaster
{
    [DataContract]
    public class GetFuelTypeListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_FUEL_TYPE> FuelTypeMaster { get; set; }

        public GetFuelTypeListOP()
        {
            FuelTypeMaster = new List<TB_M_FUEL_TYPE>();
        }
    }
}
