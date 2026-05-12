using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DepartmentMaster
{
    [DataContract]
    public class PutDepartmentEditIP : InputDto
    {
        [DataMember]
        public TB_M_USER_DEPT_MASTER departmentMaster { get; set; }

        public PutDepartmentEditIP()
        {
            departmentMaster = new TB_M_USER_DEPT_MASTER();
        }
    }
}
