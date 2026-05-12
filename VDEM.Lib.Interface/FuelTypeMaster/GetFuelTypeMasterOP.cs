using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.FuelTypeMaster
{
    [DataContract]
    public class GetFuelTypeMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_FUEL_TYPE> FuelTypeMaster { get; set; }

        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }


        public GetFuelTypeMasterOP()
        {
            FuelTypeMaster = new List<TB_M_FUEL_TYPE>();
            plantMaster = new List<TB_M_PLANT_MASTER>();
        }
    }
}
