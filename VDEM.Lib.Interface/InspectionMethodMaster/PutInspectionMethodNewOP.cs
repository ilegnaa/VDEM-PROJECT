using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.InspectionMethodMaster
{
    [DataContract]
    public class PutInspectionMethodNewOP : OutputDto
    {
        [DataMember]
        public TB_M_INSPECTION_METHOD_MASTER inspMethodMaster { get; set; }

        public PutInspectionMethodNewOP()
        {
            inspMethodMaster = new TB_M_INSPECTION_METHOD_MASTER();
        }
    }
}
