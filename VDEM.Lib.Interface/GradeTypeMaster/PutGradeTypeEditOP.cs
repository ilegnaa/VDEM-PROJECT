using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.GradeTypeMaster
{
    [DataContract]
    public class PutGradeTypeEditOP : OutputDto
    {
        [DataMember]
        public TB_M_GRADE_TYPE GradeTypeMaster { get; set; }

        public PutGradeTypeEditOP()
        {
            GradeTypeMaster = new TB_M_GRADE_TYPE();
        }
    }
}
