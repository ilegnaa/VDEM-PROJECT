using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.RoleMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.RoleMaster
{
    public class PutRoleNewBL : BusinessLogicBC
    {
        public PutRoleNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new role master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutRoleNew(ref PutRoleNewIP ip, ref PutRoleNewOP op)
        {
            
            if (ip.roleMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.roleMaster.PK_ID.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_M_ROLE_MASTER> tmp = new List<TB_M_ROLE_MASTER>();
            whereCondition = " Where ROLE_NAME = '" + ip.roleMaster.ROLE_NAME + "'";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmp);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if (tmp.Count > 0)
            {
                op.returnValue = -5;
                op.returnMessage = "Duplicate Role Entry";
                return -1;
            }

            List<TB_M_ROLE_MASTER> tmpRole = new List<TB_M_ROLE_MASTER>();
            ip.roleMaster.UPDATE_DATE = DateTime.Now;
            ip.roleMaster.CREATED_DATE = DateTime.Now;
            ip.roleMaster.IS_ACTIVE = true;
            tmpRole.Add(ip.roleMaster);

            rc = dbc.Save(ref errorMessage, ref tmpRole);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.roleMaster = tmpRole[0];
            return rc;
        }
    }
}
