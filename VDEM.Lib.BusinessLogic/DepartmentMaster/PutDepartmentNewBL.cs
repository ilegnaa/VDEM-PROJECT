using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DepartmentMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.DepartmentMaster
{
    public class PutDepartmentNewBL : BusinessLogicBC
    {
        public PutDepartmentNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new Department.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutDepartmentNew(ref PutDepartmentNewIP ip, ref PutDepartmentNewOP op)
        {
            
            if (ip.departmentMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.departmentMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_USER_DEPT_MASTER> tmp = new List<TB_M_USER_DEPT_MASTER>();
            whereCondition = " Where USER_DEPARTMENT_NAME = '" + ip.departmentMaster.USER_DEPARTMENT_NAME + "'";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmp);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmp.Count > 0)
            {
                op.returnValue = -5;
                op.returnMessage = "Duplicate Entry";
                return -1;
            }

            List<TB_M_USER_DEPT_MASTER> tmpDepartment = new List<TB_M_USER_DEPT_MASTER>();
            ip.departmentMaster.CREATED_DATE = DateTime.Now;
            ip.departmentMaster.UPDATE_DATE = DateTime.Now;
            ip.departmentMaster.IS_ACTIVE = true;
            tmpDepartment.Add(ip.departmentMaster);
            rc = dbc.Save(ref errorMessage, ref tmpDepartment);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.departmentMaster = tmpDepartment[0];
            return rc;
        }
    }
}
