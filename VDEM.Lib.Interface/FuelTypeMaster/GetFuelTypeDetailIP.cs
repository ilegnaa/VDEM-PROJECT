using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.FuelTypeMaster
{
    [DataContract]
    public class GetFuelTypeDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetFuelTypeDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
