using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.IQPR
{
    [DataContract]
    public class PutIQPRCounterNewIP : InputDto
    {
        [DataMember]
        public TB_M_IQPR_COUNTERMEASURE iqprCounter { get; set; }

        [DataMember]
        public TB_M_IQPR_TRANSACTION iqprTransaction { get; set; }

        [DataMember]
        public string operationType { get; set; }

        [DataMember]
        public string iqprNumber { get; set; }

        [DataMember]
        public List<PdfFile> pdfFiles { get; set; }

        [DataMember]
        public string applicationPath { get; set; }

        [DataMember]
        public string iqprID { get; set; }

        public PutIQPRCounterNewIP()
        {
            iqprCounter = new TB_M_IQPR_COUNTERMEASURE();
            iqprTransaction = new TB_M_IQPR_TRANSACTION();
            operationType = string.Empty;
            pdfFiles = new List<PdfFile>();
            iqprNumber = string.Empty;
            applicationPath = string.Empty;
            iqprID = string.Empty;
        }
    }

    public class PdfFile
    {
        public string FileName { get; set; }
        public List<byte> Content { get; set; }

        public PdfFile()
        {
            Content = new List<byte>();
            FileName = string.Empty;
        }
    }
}
