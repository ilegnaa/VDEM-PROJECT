using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.Notification;

namespace VDEM.Lib.BusinessLogic.Notification
{
   
    public class DeviceTokenMainBL
    {
        private int rc;
        private DBConnection dbc;
        public DeviceTokenMainBL()
        {

        }
        /// <summary>
        /// Calling UpdateDeviceToken method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Process Inspection Summary details</returns>
        public int UpdateDeviceToken(ref DeviceTokenIP ip, ref DeviceTokenOp op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                UpdateDeviceTokenBL bl = new UpdateDeviceTokenBL(ref dbc);
                rc = bl.UpdateDeviceToken(ref ip, ref op);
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
