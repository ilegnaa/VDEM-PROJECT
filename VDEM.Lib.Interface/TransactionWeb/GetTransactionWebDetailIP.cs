using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.TransactionWeb
{
    [DataContract]
    public class GetTransactionWebDetailIP : InputDto
    {
        [DataMember]
        public string vinNo { get; set; }

        [DataMember]
        public string linePkId { get; set; }

        [DataMember]
        public bool iSEntryNew { get; set; }

        [DataMember]
        public string DefectStatusChangeTo { get; set; }

        [DataMember]
        public int CngInspection { get; set; }

        [DataMember]
        public int divisionId { get; set; }
        [DataMember]
        public bool isQIshopclicked { get;set; }
        [DataMember]
        public decimal PK_ID_MODEL { get; set; }
        [DataMember]
        public string PlantCode { get; set; }
        [DataMember]
        public int QIDivisionId { get; set; }

        public GetTransactionWebDetailIP()
        {
            vinNo = string.Empty;
            linePkId = string.Empty;
            iSEntryNew = false;
            DefectStatusChangeTo = string.Empty;
            CngInspection = 0;
            divisionId = 0;
            isQIshopclicked= false;
            PK_ID_MODEL = 0;
			PlantCode=string.Empty;
            QIDivisionId = 0;
        }
    }
}
