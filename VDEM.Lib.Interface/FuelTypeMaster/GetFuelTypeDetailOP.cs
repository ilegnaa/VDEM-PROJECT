using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.FuelTypeMaster
{
    [DataContract]
    public class GetFuelTypeDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_FUEL_TYPE FuelTypeMaster { get; set; }

        public GetFuelTypeDetailOP()
        {
            FuelTypeMaster = new TB_M_FUEL_TYPE();
        }
    }
}
