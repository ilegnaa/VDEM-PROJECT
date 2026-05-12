using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.SuffixMaster
{
    [DataContract]
    public class GetSuffixListIP : InputDto
    { 
        [DataMember]
        public string plantCode{ get; set; }

        [DataMember]
        public string katashikiPkId { get; set; }

        [DataMember]
        public string suffixPkId { get; set; }

        [DataMember]
        public string modelCode { get; set; }

        [DataMember]
        public string modelName { get; set; }

        [DataMember]
        public string engineType { get; set; }

        [DataMember]
        public string brandName { get; set; }

        [DataMember]
        public string transType { get; set; }

        [DataMember]
        public string driveType { get; set; }

        [DataMember]
        public string handleType { get; set; }

        [DataMember]
        public string fuelType { get; set; }

        [DataMember]
        public string gradeType { get; set; }

        [DataMember]
        public string destination { get; set; }

        [DataMember]
        public string emissionType { get; set; }

        [DataMember]
        public string seatType { get; set; }

        [DataMember]
        public string isActive { get; set; }

        public GetSuffixListIP()
        {
            plantCode = string.Empty;
            katashikiPkId = string.Empty;
            modelCode = string.Empty;
            modelName = string.Empty;
            suffixPkId = string.Empty;
            isActive = string.Empty;
            engineType = string.Empty;
            brandName = string.Empty;
            transType = string.Empty;
            driveType = string.Empty;
            handleType = string.Empty;
            fuelType = string.Empty;
            gradeType = string.Empty;
            destination = string.Empty;
            emissionType = string.Empty;
            seatType = string.Empty;
        }
    }
}
