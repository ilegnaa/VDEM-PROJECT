using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.InspectionMethodMaster
{
    [DataContract]
    public class PutInspectionMethodEditOP : OutputDto
    {
        [DataMember]
        public TB_M_INSPECTION_METHOD_MASTER inspMethodMaster { get; set; }

        public PutInspectionMethodEditOP()
        {
            inspMethodMaster = new TB_M_INSPECTION_METHOD_MASTER();
        }
    }
}
