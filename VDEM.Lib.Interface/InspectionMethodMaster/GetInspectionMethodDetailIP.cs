using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.InspectionMethodMaster
{
    [DataContract]
    public class GetInspectionMethodDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetInspectionMethodDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
