using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DepartmentMaster
{
    [DataContract]
    public class GetDepartmentListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_USER_DEPT_MASTER> departmentMaster { get; set; }

        public GetDepartmentListOP()
        {
            departmentMaster = new List<TB_M_USER_DEPT_MASTER>();
        }
    }
}
