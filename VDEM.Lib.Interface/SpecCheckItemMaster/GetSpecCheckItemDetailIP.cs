using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.SpecCheckItemMaster
{
    [DataContract]
    public class GetSpecCheckItemDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }
        [DataMember]

        public string divisionPkId { get; set; }

 
        public GetSpecCheckItemDetailIP()
        {
            pkId = string.Empty;
            divisionPkId = string.Empty;

        }
    }
}
