using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.VinmsSearch
{
    [DataContract]
    public class GetVinmsListIP : InputDto
    {
        [DataMember]
        public string vinNumber { get; set; }

        [DataMember]
        public string FromDate { get; set; }


        [DataMember]
        public string ToDate { get; set; }

        [DataMember]
        public string Shift { get; set; }

        [DataMember]
        public string Scannedstatus { get; set; }

        [DataMember]
        public string PdfFromPath { get; set; }

        [DataMember]
        public string PlantCode { get; set; }

        [DataMember]
        public string modelID { get; set; }

        [DataMember]
        public string suffix { get; set; }

        [DataMember]
        public string brand { get; set; }
        public GetVinmsListIP()
        {
            vinNumber = string.Empty;
            FromDate = string.Empty;
            ToDate = string.Empty;
            Shift = string.Empty;
            Scannedstatus = string.Empty;
            PdfFromPath = string.Empty;
            PlantCode = string.Empty;
            modelID = string.Empty;
            suffix = string.Empty;
            brand = string.Empty;
        }
    }
}
