using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.AppSettings;

namespace VDEM.Lib.BusinessLogic.AppSettings
{
    /// <summary>
    /// Common class declared for all business logics related to App Setting Master
    /// </summary>
    public class AppSettingsMainBL
    {
        private int rc;
        private DBConnection dbc;

        public AppSettingsMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetAppSettingMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing App Setting master data</returns>
        public int GetTransactionCode(ref GetAppSettingsIP ip, ref GetAppSettingsOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetAppSettingsBL bl = new GetAppSettingsBL(ref dbc);
                rc = bl.GetTransactionCode(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        /// <summary>
        /// Calling Get App Setting Master method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing App Setting master data</returns>
        public int PutTransactionCodeEdit(ref PutAppSettingsEditIP ip, ref PutAppSettingsEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutAppSettingsEditBL bl = new PutAppSettingsEditBL(ref dbc);
                rc = bl.PutTransactionCodeEdit(ref ip, ref op);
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
