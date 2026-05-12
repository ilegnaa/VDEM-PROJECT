using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.SubAssemblyMaster
{
    [DataContract]
    public class GetSubAssemblyListIP : InputDto
    {
        [DataMember]
        public string division { get; set; }
        [DataMember]
        public string plantName { get; set; }
        [DataMember]
        public string department { get; set; }

        [DataMember]
        public string line { get; set; }
        [DataMember]
        public int SubAssemblyId { get; set; }
        [DataMember]
        public string SubAssemblyPartName { get; set; }
        [DataMember]
        public string model { get; set; }

        [DataMember]
        public string AreaName { get; set; }
        [DataMember]
        public string RankName { get; set; }
        [DataMember]
        public string RespName { get; set; }
        [DataMember]
        public int DisplaySequence { get; set; }
        [DataMember]
        public string MarriageDivisionName { get; set; }
        [DataMember]
        public string MarriageLineName { get; set; }
        [DataMember]
        public string MarriageProcessName { get; set; }
        [DataMember]
        public string SubAssPhotoPath { get; set; }
        [DataMember]
        public string SuffixFrom { get; set; }
        [DataMember]
        public string SuffixTo { get; set; }
        [DataMember]
        public string ColorFrom { get; set; }
        [DataMember]
        public string ColorTo { get; set; }
        [DataMember]
        public string SubAssPartNoFrom { get; set; }
        [DataMember]
        public string SubAssPartNoTo { get; set; }

        public GetSubAssemblyListIP()
        {
            division = string.Empty;
            plantName = string.Empty;
            department = string.Empty;
            line = string.Empty;
            model = string.Empty;
            SubAssemblyId = 0;
            SubAssemblyPartName = string.Empty;
            AreaName = string.Empty;
            RankName = string.Empty;
            RespName = string.Empty;
            DisplaySequence = 0;
            MarriageDivisionName = string.Empty;
            MarriageLineName = string.Empty;
            MarriageProcessName = string.Empty;
            SubAssPhotoPath = string.Empty;
            SuffixFrom = string.Empty;
            SuffixTo = string.Empty;
            ColorFrom = string.Empty;
            ColorTo = string.Empty;
            SubAssPartNoFrom = string.Empty;
            SubAssPartNoTo = string.Empty;
        }
    }
}