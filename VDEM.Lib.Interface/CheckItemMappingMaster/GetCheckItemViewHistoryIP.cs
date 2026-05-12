using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.CheckItemMappingMaster
{
    [DataContract]
    public class GetCheckItemViewHistoryIP:InputDto
    {
        [DataMember]
        public decimal PK_ID { get; set; }

        [DataMember]
        public bool IsCheckItem { get; set; }
        [DataMember]
        public int PK_ID_SCHEDULE { get;set; }
        public GetCheckItemViewHistoryIP()
        {
            PK_ID= 0;
            IsCheckItem = false;
            PK_ID_SCHEDULE= 0;
        }
    }
}
