using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.MasterData
{
    [DataContract]
    public class GetMasterDataOP : OutputDto
    {
        [DataMember]
        public List<MasterDataDetails> masterData { get; set; }
        public GetMasterDataOP()
        {
            masterData = new List<MasterDataDetails>();
        }
    }
    [DataContract]
    public class MasterDataDetails
    {
        [DataMember]
        public decimal pkId { get; set; }
        [DataMember]
        public String queryString { get; set; }
        [DataMember]
        public String tableName { get; set; }
        [DataMember]
        public int schedulePkId { get; set; }
        [DataMember]
        public string modifiedFlag { get; set; }
        public MasterDataDetails()
        {
            pkId = 0;
            queryString = string.Empty;
            tableName = string.Empty;
            schedulePkId = 0;
            modifiedFlag = string.Empty;
        }
    }
}
