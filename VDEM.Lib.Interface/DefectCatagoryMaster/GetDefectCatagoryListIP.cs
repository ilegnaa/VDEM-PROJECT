using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.DefectCatagoryMaster
{
    [DataContract]
    public class GetDefectCatagoryListIP : InputDto
    {
        [DataMember]
        public string isActive { get; set; }


        [DataMember]
        public string plantName { get; set; }

     

        public GetDefectCatagoryListIP()
        {
            isActive = string.Empty;
            plantName = string.Empty;
           
        }
    }
}
