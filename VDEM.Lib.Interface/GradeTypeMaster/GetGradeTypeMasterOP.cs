using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.GradeTypeMaster
{
    [DataContract]
    public class GetGradeTypeMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_GRADE_TYPE> GradeTypeMaster { get; set; }

        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }


        public GetGradeTypeMasterOP()
        {
            GradeTypeMaster = new List<TB_M_GRADE_TYPE>();
        }
    }
}
