using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.FuelTypeMaster
{
    [DataContract]
    public class PutFuelTypeEditIP : InputDto
    {
        [DataMember]
        public TB_M_FUEL_TYPE  FuelTypeMaster { get; set; }

        public PutFuelTypeEditIP()
        {
            FuelTypeMaster = new TB_M_FUEL_TYPE();
        }
    }
}
