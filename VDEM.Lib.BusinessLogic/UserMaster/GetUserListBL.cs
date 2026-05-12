using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.UserMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.UserMaster
{
    public class GetUserListBL : BusinessLogicBC
    {
        public GetUserListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch user master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing user master data</returns>
        public int GetUserList(ref GetUserListIP ip, ref GetUserListOP op)
        {
            
            if (ip.activeStatus == "Deactivated")
            {
                ip.activeStatus = "0";
            }
            if (ip.activeStatus == "Active")
            {
                ip.activeStatus = "1";
            }

            List<TB_M_USER_MASTER> tmpUser= new List<TB_M_USER_MASTER>();

            if (ip.userId != "")
            {
                whereCondition = " where USER_ID = '" + ip.userId + "'";
            }
            if (ip.userId == "")
            {
                whereCondition = " Where PK_ID > 0";
            }
            if (ip.shift != "ALL")
            {
                whereCondition += " and PK_ID_SHIFT = " + ip.shift;
            }
            if (ip.plantCode != "ALL")
            {
                whereCondition += " and PK_ID_PLANT = " + ip.plantCode;
            }
            if (ip.department != "ALL")
            {
                whereCondition += " and PK_ID_USER_DEPARTMENT = " + ip.department;
            }
            if (ip.division != "ALL")
            {
                whereCondition += " and PK_ID_USER_DIVISON = " + ip.division;
            }
            if (ip.role != "ALL")
            {
                whereCondition += " and PK_ID_USER_ROLE = " + ip.role;
            }
            if (ip.activeStatus != "ALL")
            {
                whereCondition += " and IS_ACTIVE = " + ip.activeStatus;
            }
            if (ip.lineSection != "ALL")
            {
                whereCondition += " and PK_ID_USER_LINE = " + ip.lineSection;
            }
            if (ip.userName != "")
            {
                whereCondition += " and USER_FIRST_NAME = '" + ip.userName + "'";
            }
            if (ip.accessLevel != "ALL")
            {
                whereCondition += " and ACCESS_ROLE = '" + ip.accessLevel + "'";
            }

            if (ip.functionAccess != "ALL")
            {
                whereCondition += " and FUNCTIONALITY_ACCESS = '" + ip.functionAccess + "'";
            }
            whereCondition += " order by USER_FIRST_NAME ASC";
            

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpUser);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.userMaster = tmpUser;

            return rc;
        }
    }
}
