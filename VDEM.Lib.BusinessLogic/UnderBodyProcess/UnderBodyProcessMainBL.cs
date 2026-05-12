using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.UnderBodyProcess;
using VDEM.Lib.Interface.UnderBodyProcess;

namespace VDEM.Lib.BusinessLogic.UnderBodyProcess
{
    /// <summary>
    /// Common class declared for all business logics related to Plant Master
    /// </summary>
    public class UnderBodyProcessMainBL
    {
        private int rc;
        private DBConnection dbc;

        public UnderBodyProcessMainBL()
        {
            
        }

        /// <summary>
        /// Calling UnderBodyProcess method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing UnderBodyProcess master data</returns>
        public int GetUnderBodyProcessMaster(ref GetUnderBodyProcessMasterIP ip, ref GetUnderBodyProcessMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetUnderBodyProcessMasterBL bl = new GetUnderBodyProcessMasterBL(ref dbc);
                rc = bl.GetUnderBodyProcessMaster(ref ip, ref op);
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
        /// Calling GetUnderBodyQRCode method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing GetUnderBody QRCode</returns>
        public int GetUnderBodyQRCode(ref GetUnderBodyQRCodeIP ip, ref GetUnderBodyQRCodeOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetUnderBodyQRCodeBL bl = new GetUnderBodyQRCodeBL(ref dbc);
                rc = bl.GetUnderBodyQRCode(ref ip, ref op);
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
