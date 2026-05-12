using System;
using System.Collections.Generic;
using System.Text;
using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Authentication;
using VDEM.Lib.Interface.Authentication;

namespace VDEM.Lib.BusinessLogic.Authentication
{
    /// <summary>
    /// Common class declared for all business logics related to Authentication
    /// </summary>
    public class AuthenticationMainBL
    {
        private int rc;
        private DBConnection dbc;

        public AuthenticationMainBL()
        {

        }

        /// <summary>
        /// Calling UserAuthentication method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int UserAuthentication(ref UserAuthenticationIP ip, ref UserAuthenticationOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                UserAuthenticationBL bl = new UserAuthenticationBL(ref dbc);
                rc = bl.UserAuthentication(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
                throw ex;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        /// <summary>
        /// Change User password method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int ChangeUserPassword(ref ChangeUserPasswordIP ip, ref ChangeUserPasswordOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                ChangeUserPasswordBL bl = new ChangeUserPasswordBL(ref dbc);
                rc = bl.ChangeUserPassword(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }
    }
}
