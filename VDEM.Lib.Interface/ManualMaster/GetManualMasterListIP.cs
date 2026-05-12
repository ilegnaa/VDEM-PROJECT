using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.ManualMaster
{
    [DataContract]
    public class GetManualMasterListIP : InputDto
    {
        [DataMember]
        public string isActive { get; set; }


        [DataMember]
        public string plantName { get; set; }


        public GetManualMasterListIP()
        {
            isActive = string.Empty;
            plantName = string.Empty;

        }
    }
}
