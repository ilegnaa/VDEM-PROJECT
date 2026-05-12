using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.InspectionMethodMaster
{
    [DataContract]
    public class PutInspectionMethodNewIP : InputDto
    {
        [DataMember]
        public TB_M_INSPECTION_METHOD_MASTER inspMethodMaster { get; set; }

        public PutInspectionMethodNewIP()
        {
            inspMethodMaster = new TB_M_INSPECTION_METHOD_MASTER();
        }
    }
}
