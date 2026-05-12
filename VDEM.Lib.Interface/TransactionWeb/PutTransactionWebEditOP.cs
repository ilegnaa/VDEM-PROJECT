using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TransactionWeb
{
    [DataContract]
    public class PutTransactionWebEditOP : OutputDto
    {
        [DataMember]
        public TB_R_VEHICLE vehicleDetail { get; set; }

        public PutTransactionWebEditOP()
        {
            vehicleDetail = new TB_R_VEHICLE();
        }
    }
}
