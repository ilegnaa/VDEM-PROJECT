using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.StockManagement
{
    [DataContract]
    public class GetStockDetailsOP : OutputDto
    {
        [DataMember]
        public List<stockDetails> stockdetail { get; set; }

        public GetStockDetailsOP()
        {
            stockdetail = new List<stockDetails>();
        }
    }

    public class stockDetails
        {
        public string PK_ID { get; set; }
        public string LOCATION_NAME { get; set; }
        public string SLOTS { get; set; }
        public string PLANT_STOCK { get; set; }
        public string YARD_STOCK { get; set; }
        public string TOTAL { get; set; }

    }
}
