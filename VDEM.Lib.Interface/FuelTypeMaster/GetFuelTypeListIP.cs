using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.FuelTypeMaster
{
    [DataContract]
    public class GetFuelTypeListIP : InputDto
    {
        [DataMember]
        public string isActive { get; set; }

        [DataMember]
        public string plantName { get; set; }

        public GetFuelTypeListIP()
        {
            isActive = string.Empty;
            plantName = string.Empty;

        }
    }
}
