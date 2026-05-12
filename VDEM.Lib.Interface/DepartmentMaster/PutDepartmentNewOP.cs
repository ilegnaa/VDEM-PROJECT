using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DepartmentMaster
{
    [DataContract]
    public class PutDepartmentNewOP : OutputDto
    {
        [DataMember]
        public TB_M_USER_DEPT_MASTER departmentMaster { get; set; }

        public PutDepartmentNewOP()
        {
            departmentMaster = new TB_M_USER_DEPT_MASTER();
        }
    }
}
