using System;
using System.Collections.Generic;
using System.Text;
using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.Authentication;
using System.Data;

namespace VDEM.Lib.BusinessLogic.Authentication
{
    public class ChangeUserPasswordBL: BusinessLogicBC
    {
        public ChangeUserPasswordBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Change the user password.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns></returns>
        public int ChangeUserPassword(ref ChangeUserPasswordIP ip, ref ChangeUserPasswordOP op)
        {
            if (string.IsNullOrEmpty(ip.userId))
            {
                op.returnMessage = "USER_ID is empty";
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_USER_MASTER> tmpUser = new List<TB_M_USER_MASTER>();
            whereCondition = " WHERE USER_ID = '" + ip.userId + "' and USER_PASSWORD = '" + ip.oldPassword + "' AND IS_ACTIVE = 1";

            log.Info("Start : ChangePassword() Select query  UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpUser);

            log.Info("End : ChangePassword() Select query  UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);

            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpUser.Count != 1)
            {
                log.Error("Invalid user, USER_ID = " + ip.userId + "' and USER_PASSWORD = '" + ip.oldPassword);
                op.returnMessage = "Invalid user, USER_ID = " + ip.userId;
                op.returnValue = -2;
                return -2;
            }

            tmpUser[0].USER_PASSWORD = ip.newPassword;
            tmpUser[0].UPDATE_DATE = DateTime.Now;
            tmpUser[0].UPDATE_BY = ip.userId;

            log.Info("Start : ChangePassword() Update query  UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);
            rc = dbc.Save(ref errorMessage, ref tmpUser);
            log.Info("End : ChangePassword() Update query  UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);

            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.userId = tmpUser[0].USER_ID;

            return rc;
        }
    }
}
