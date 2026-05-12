using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.TransactionDataDump
{
    [DataContract]
    public class GetTransactionShopWiseDOKDetailsOP : OutputDto
    {
        [DataMember]
        public List<VehicleCounts> VehicleCounts { get; set; }
        public GetTransactionShopWiseDOKDetailsOP()
        {
            VehicleCounts = new List<VehicleCounts>();
        }
    }
    public class VehicleCounts
    {
        [DataMember]
        public DateTime Date { get; set; }
        [DataMember]
        public int N0Nos { get; set; }
        [DataMember]
        public int R0Nos { get; set; }
        [DataMember]
        public int vehicleInspected { get; set; }
        [DataMember]
        public int freshVehicleInspected { get; set; }
        [DataMember]
        public int PlantStockVehicleInspected { get; set; }
    }
}
