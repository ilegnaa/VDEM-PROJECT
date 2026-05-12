using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.IQPR
{
    [DataContract]
    public class PutIQPRGenerationNewIP : InputDto
    {
        [DataMember]
        public TB_M_IQPR_GENERATION iqprGeneration { get; set; }

        [DataMember]
        public TB_M_IQPR_TRANSACTION iqprTransaction { get; set; }

        [DataMember]
        public string shopCode { get; set; }

        [DataMember]
        public string applicationPath { get; set; }

        [DataMember]
        public string iqprImagePath { get; set; }

        public PutIQPRGenerationNewIP()
        {
            iqprGeneration = new TB_M_IQPR_GENERATION();
            applicationPath = string.Empty;
            iqprImagePath = string.Empty;
            shopCode =  string.Empty;
            iqprTransaction = new TB_M_IQPR_TRANSACTION();
        }
    }
}
