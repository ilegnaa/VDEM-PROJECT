using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.UserMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.UserMaster
{
    public class PutUserEditBL : BusinessLogicBC
    {
        public PutUserEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a user master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutUserEdit(ref PutUserEditIP ip, ref PutUserEditOP op)
        {
            
            if (ip.userMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.userMaster.PK_ID.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_M_USER_MASTER> tmpUser = new List<TB_M_USER_MASTER>();
            whereCondition = "WHERE PK_ID = " + ip.userMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpUser);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpUser.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.userMaster.PK_ID.ToString();
                op.returnValue = -2;
                log.Error("Error: " + op.returnMessage);
                return -2;
            }

            tmpUser[0].USER_PASSWORD = ip.userMaster.USER_PASSWORD;
            tmpUser[0].USER_FIRST_NAME = ip.userMaster.USER_FIRST_NAME;
            tmpUser[0].USER_LAST_NAME = ip.userMaster.USER_LAST_NAME;
            tmpUser[0].PK_ID_COMPANY = ip.userMaster.PK_ID_COMPANY;
            tmpUser[0].PK_ID_SHIFT = ip.userMaster.PK_ID_SHIFT;
            tmpUser[0].PK_ID_USER_ROLE = ip.userMaster.PK_ID_USER_ROLE;
            tmpUser[0].PK_ID_PLANT = ip.userMaster.PK_ID_PLANT;
            tmpUser[0].PK_ID_USER_DEPARTMENT = ip.userMaster.PK_ID_USER_DEPARTMENT;
            tmpUser[0].PK_ID_USER_DIVISON = ip.userMaster.PK_ID_USER_DIVISON;
            tmpUser[0].PK_ID_USER_LINE = ip.userMaster.PK_ID_USER_LINE;
            tmpUser[0].ACCESS_ROLE = ip.userMaster.ACCESS_ROLE;
            tmpUser[0].IS_ACTIVE = ip.userMaster.IS_ACTIVE;
            tmpUser[0].FUNCTIONALITY_ACCESS = ip.userMaster.FUNCTIONALITY_ACCESS;
            tmpUser[0].UPDATE_BY = ip.userMaster.UPDATE_BY;
            tmpUser[0].UPDATE_DATE = DateTime.Now;

            rc = dbc.Save(ref errorMessage, ref tmpUser);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.userMaster = tmpUser[0];

            return rc;
        }
    }
}
