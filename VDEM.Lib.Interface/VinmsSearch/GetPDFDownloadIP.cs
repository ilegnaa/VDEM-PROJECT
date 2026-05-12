using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.VinmsSearch
{
    [DataContract]
    public class GetPDFDownloadIP : InputDto
    {
        [DataMember]
        public string vinNumber { get; set; }

        [DataMember]
        public string pdfFromPath { get; set; }

        [DataMember]
        public string pdfToPath { get; set; }

        [DataMember]
        public string tempPdfPath { get; set; }

        [DataMember]
        public string CheckSheetTempLocation { get; set; }

        public GetPDFDownloadIP()
        {
            vinNumber = string.Empty;
            pdfFromPath = string.Empty;
            pdfToPath = string.Empty;
            tempPdfPath = string.Empty;
            CheckSheetTempLocation = string.Empty;
        }
    }
}
