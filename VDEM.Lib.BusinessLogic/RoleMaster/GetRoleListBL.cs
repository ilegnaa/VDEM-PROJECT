using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.RoleMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.RoleMaster
{
    public class GetRoleListBL : BusinessLogicBC
    {
        public GetRoleListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch role master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing role master data</returns>
        public int GetRoleList(ref GetRoleListIP ip, ref GetRoleListOP op)
        {
            
            List<TB_M_ROLE_MASTER> tmpRole = new List<TB_M_ROLE_MASTER>();

            if (ip.isActive == "Deactivated")
            {
                ip.isActive = "0";
            }
            if (ip.isActive == "Active")
            {
                ip.isActive = "1";
            }

            whereCondition = "where PK_ID > 0";


            if (ip.plantName != "ALL")
            {
                whereCondition += " and PK_ID_PLANT = " + ip.plantName;
            }


            if (ip.rolePkId != "ALL")
            {
                whereCondition += " and PK_ID = " + ip.rolePkId;
            }
            if (ip.companyPkId != "ALL")
            {
                whereCondition += " and PK_ID_COMPANY = " + ip.companyPkId;
            }
            if (ip.isActive != "ALL")
            {
                whereCondition += " and IS_ACTIVE = " + ip.isActive;
            }

            whereCondition += " order by ROLE_NAME ASC";
            

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpRole);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.roleMaster = tmpRole;

            return rc;
        }
    }
}
