using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TransactionWeb
{
    [DataContract]
    public class GetSpecConditionItemsListIP : InputDto
    {
        [DataMember]
        public string specMapID { get; set; }

        [DataMember]
        public string applicationPath { get; set; }

        public GetSpecConditionItemsListIP()
        {
            specMapID = string.Empty;
            applicationPath = string.Empty;
        }
    }
}
