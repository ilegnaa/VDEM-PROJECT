using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.DefectRespMaster
{
    [DataContract]
    public class GetDefectRespListIP : InputDto
    {
        [DataMember]
        public string isActive { get; set; }


        [DataMember]
        public string plantName { get; set; }



        public GetDefectRespListIP()
        {
            isActive = string.Empty;
            plantName = string.Empty;
            
        }
    }
}
