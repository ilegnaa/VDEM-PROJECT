using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.DefectRankMaster
{
    [DataContract]
    public class GetDefectRankListIP : InputDto
    {
        [DataMember]
        public string isActive { get; set; }


        [DataMember]
        public string plantName { get; set; }


       

        public GetDefectRankListIP()
        {
            isActive = string.Empty;
            plantName = string.Empty;
          
        }
    }
}
