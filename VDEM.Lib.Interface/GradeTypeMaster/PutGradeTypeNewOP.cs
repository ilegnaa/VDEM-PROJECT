using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.GradeTypeMaster
{
    [DataContract]
    public class PutGradeTypeNewOP : OutputDto
    {
        [DataMember]
        public TB_M_GRADE_TYPE GradeTypeMaster { get; set; }

        public PutGradeTypeNewOP()
        {
            GradeTypeMaster = new TB_M_GRADE_TYPE();
        }
    }
}
