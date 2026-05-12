using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.GradeTypeMaster
{
    [DataContract]
    public class GetGradeTypeListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_GRADE_TYPE> GradeTypeMaster { get; set; }

        public GetGradeTypeListOP()
        {
            GradeTypeMaster = new List<TB_M_GRADE_TYPE>();
        }
    }
}
