using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DepartmentMaster
{
    [DataContract]
    public class PutDepartmentEditOP : OutputDto
    {
        [DataMember]
        public TB_M_USER_DEPT_MASTER departmentMaster { get; set; }

        public PutDepartmentEditOP()
        {
            departmentMaster = new TB_M_USER_DEPT_MASTER();
        }
    }
}
