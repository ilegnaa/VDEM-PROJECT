using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.TransactionWeb
{
    [DataContract]
    public class GetInlineRepairDefectIP:InputDto
    {
        [DataMember]
        public decimal PK_ID_VEH_DEFECT { get;set; }

        [DataMember]
        public decimal PK_ID_PLANT { get;set; }

        public GetInlineRepairDefectIP()
        {
            PK_ID_VEH_DEFECT = 0;
            PK_ID_PLANT = 0;
        }
    }
}
