using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.GradeTypeMaster
{
    [DataContract]
    public class PutGradeTypeNewIP : InputDto
    {
        [DataMember]
        public TB_M_GRADE_TYPE GradeTypeMaster { get; set; }

        public PutGradeTypeNewIP()
        {
            GradeTypeMaster = new TB_M_GRADE_TYPE();
        }
    }
}
