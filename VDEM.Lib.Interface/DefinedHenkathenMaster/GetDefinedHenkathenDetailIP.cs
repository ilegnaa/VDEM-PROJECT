using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.DefinedHenkathenMaster
{
    [DataContract]
    public class GetDefinedHenkathenDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        [DataMember]
        public string applicationPath { get; set; }

        [DataMember]
        public string definedHenkathenImagePath { get; set; }

        public GetDefinedHenkathenDetailIP()
        {
            pkId = string.Empty;
            applicationPath = string.Empty;
            definedHenkathenImagePath = string.Empty;
        }
    }
}
