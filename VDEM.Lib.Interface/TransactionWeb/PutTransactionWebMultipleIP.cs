using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TransactionWeb
{
    [DataContract]
    public class PutTransactionWebMultipleIP : InputDto
    {
        [DataMember]
        public List<TB_R_VEH_DEFECT_D> vehDefect { get; set; }

        [DataMember]
        public bool isProcessDefect { get; set; }

        [DataMember]
        public decimal vehiclePKID { get; set; }

        [DataMember]
        public List<AllAreaObject> AllAreaDefects { get; set; }

        public PutTransactionWebMultipleIP()
        {
            vehDefect = new List<TB_R_VEH_DEFECT_D>();
            isProcessDefect = false;
            vehiclePKID = 0;
            AllAreaDefects = new List<AllAreaObject>();
        }

        public class AllAreaObject
        {
            public decimal processId { get; set; }
            public string orgLineCd { get; set; }
            public decimal orgLine { get; set; }
            public AllAreaObject()
            {
                processId = 0;
                orgLine = 0;
                orgLineCd = string.Empty;
            }
        }
    }
}
