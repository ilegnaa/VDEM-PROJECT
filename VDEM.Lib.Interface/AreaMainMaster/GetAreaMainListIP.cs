using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.AreaMainMaster
{
    [DataContract]
    public class GetAreaMainListIP : InputDto
    {
        [DataMember]
        public string isActive { get; set; }


        [DataMember]
        public string plantName { get; set; }

/*
        [DataMember]
        public string division { get; set; }*/
        public GetAreaMainListIP()
        {
            isActive = string.Empty;
            plantName = string.Empty;
            //division = string.Empty;
        }
    }
}
