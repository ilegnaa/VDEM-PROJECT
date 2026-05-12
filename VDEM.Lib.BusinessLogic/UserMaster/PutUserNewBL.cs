using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.UserMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.UserMaster
{
    public class PutUserNewBL : BusinessLogicBC
    {
        public PutUserNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new user master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutUserNew(ref PutUserNewIP ip, ref PutUserNewOP op)
        {
            
            if (ip.userMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.userMaster.PK_ID.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_M_USER_MASTER> tmp = new List<TB_M_USER_MASTER>();
            whereCondition = " Where USER_ID = '" + ip.userMaster.USER_ID + "'";
            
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
                op.returnMessage = "Duplicate Code Entry";
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_M_USER_MASTER> tmpUser = new List<TB_M_USER_MASTER>();
            ip.userMaster.CREATED_DATE = DateTime.Now;
            ip.userMaster.UPDATE_DATE = DateTime.Now;
            ip.userMaster.IS_ACTIVE = true;
            tmpUser.Add(ip.userMaster);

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
