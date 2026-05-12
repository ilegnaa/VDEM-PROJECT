using System.Collections.Generic;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.GroupMaster;

namespace VDEM.Lib.BusinessLogic.GroupMaster
{
    public class GetGroupListBL : BusinessLogicBC
    {
        public GetGroupListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch user Group data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Group master data</returns>
        public int GetGroupList(ref GetGroupListIP ip, ref GetGroupListOP op)
        {

            List<TB_M_GROUP_MASTER> tmpGroup = new List<TB_M_GROUP_MASTER>();

            if (ip.activeStatus == "Deactivated")
            {
                ip.activeStatus = "0";
            }
            if (ip.activeStatus == "Active")
            {
                ip.activeStatus = "1";
            }

            whereCondition = "where PK_ID > 0";

            if (ip.plantName != "ALL")
            {
                whereCondition += " and PK_ID_PLANT = " + ip.plantName;
            }
            if (ip.lineName != "ALL")
            {
                whereCondition += " and PK_ID_LINE = " + ip.lineName;
            }
            if (ip.groupName != "ALL")
            {
                whereCondition += " and GROUP_NAME = '" + ip.groupName + "'";
            }

            if (ip.division != "ALL")
            {
                whereCondition += " and PK_ID_DIVISION = " + ip.division;
            }
            if (ip.department != "ALL")
            {
                whereCondition += " and PK_ID_DEPT = " + ip.department;
            }
            if (ip.activeStatus != "ALL")
            {
                whereCondition += " and IS_ACTIVE = " + ip.activeStatus;
            }

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpGroup);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.groupMaster = tmpGroup;

            return rc;
        }
    }
}
