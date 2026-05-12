using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.GradeTypeMaster
{
    [DataContract]
    public class GetGradeTypeDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_GRADE_TYPE GradeTypeMaster { get; set; }

        public GetGradeTypeDetailOP()
        {
            GradeTypeMaster = new TB_M_GRADE_TYPE();
        }
    }
}
