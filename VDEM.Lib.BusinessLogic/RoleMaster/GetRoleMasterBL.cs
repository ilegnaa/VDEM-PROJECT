using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.RoleMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.RoleMaster
{
    public class GetRoleMasterBL : BusinessLogicBC
    {
        public GetRoleMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch company and role master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing company and role master data</returns>
        public int GetRoleMaster(ref GetRoleMasterIP ip, ref GetRoleMasterOP op)
        {

            List<TB_M_PLANT_MASTER> tmpPlant = new List<TB_M_PLANT_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by PLANT_NAME ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpPlant);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.plantMaster = tmpPlant;


            List<TB_M_COMPANY_MASTER> tmpCompany = new List<TB_M_COMPANY_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by COMPANY_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCompany);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.companyMaster = tmpCompany;

            List<TB_M_ROLE_MASTER> tmpRole = new List<TB_M_ROLE_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by ROLE_NAME ASC";
            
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
