using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.ShiftMaster
{
    [DataContract]
    public class GetShiftListIP : InputDto
    {
        [DataMember]
        public string companyPkId { get; set; }

        [DataMember]
        public string plantPkId { get; set; }

        [DataMember]
        public string shiftName { get; set; }

        [DataMember]
        public string isActive { get; set; }

        
        
        public GetShiftListIP()
        {
            companyPkId = string.Empty;
            isActive = string.Empty;
            plantPkId = string.Empty;
            shiftName = string.Empty;
        }
    }
}
