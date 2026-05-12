using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.AbnormalityGroupMaster
{
    [DataContract]
    public class GetAbnormalityGroupListIP : InputDto
    {
        [DataMember]
        public string isActive { get; set; }

        [DataMember]
        public string plantName { get; set; }

/*
        [DataMember]
        public string division { get; set; }*/

        public GetAbnormalityGroupListIP()
        {
            isActive = string.Empty;
            plantName = string.Empty;
            //division = string.Empty;
        }
    }
}
