using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.AbnormalityConditionMaster
{
    [DataContract]
    public class GetAbnormalityConditionListIP : InputDto
    {
        [DataMember]
        public string isActive { get; set; }

        [DataMember]
        public string plantName { get; set; }

/*
        [DataMember]
        public string division { get; set; }*/

        [DataMember]
        public string abGroupPkId { get; set; }

        [DataMember]
        public string abConName { get; set; }



        public GetAbnormalityConditionListIP()
        {
            isActive = string.Empty;
            abGroupPkId = string.Empty;
            abConName = string.Empty;
            plantName = string.Empty;
            //division = string.Empty;
        }
    }
}
