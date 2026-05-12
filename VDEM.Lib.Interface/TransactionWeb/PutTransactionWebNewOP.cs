using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TransactionWeb
{
    [DataContract]
    public class PutTransactionWebNewOP : OutputDto
    {
        [DataMember]
        public TB_R_VEH_DEFECT_D vehDefect { get; set; }

        public PutTransactionWebNewOP()
        {
            vehDefect = new TB_R_VEH_DEFECT_D();
        }
    }
}
