using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.TransactionWeb
{
    [DataContract]
    public class GetTransactionDefectPhotoIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        [DataMember]
        public string applicationPath { get; set; }

        [DataMember]
        public string ImagePath { get; set; }

        public GetTransactionDefectPhotoIP()
        {
            pkId = string.Empty;
            applicationPath = string.Empty;
            ImagePath = string.Empty;
        }
    }
}
