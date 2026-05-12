using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.VehicleDefectList
{
    [DataContract]
    public class GetVehicleDefectListMasterIP : InputDto
    {
        [DataMember]
        public int DivisionId { get;set; }
        public GetVehicleDefectListMasterIP()
        {
            DivisionId = 0;
        }
    }
}
