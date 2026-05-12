using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.InspectionMethodMaster
{
    [DataContract]
    public class GetInspectionMethodDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_INSPECTION_METHOD_MASTER inspMethodMaster { get; set; }

        public GetInspectionMethodDetailOP()
        {
            inspMethodMaster = new TB_M_INSPECTION_METHOD_MASTER();
        }
    }
}
