using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.TrialVehMaster;
using VDEM.Lib.Interface.TrialVehMaster;

namespace VDEM.Lib.BusinessLogic.TrialVehMaster
{
    /// <summary>
    /// Common class declared for all business logics related to traget vehicle master
    /// </summary>
    public class TrialVehMasterMainBL
    {
        private int rc;
        private DBConnection dbc;

        public TrialVehMasterMainBL()
        {
            
        }


        /// <summary>
        /// Calling PutTrialVehList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutTrialVehList(ref PutTrialVehListIP ip, ref PutTrialVehListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutTrialVehListBL bl = new PutTrialVehListBL(ref dbc);
                rc = bl.PutTrialVehList(ref ip, ref op);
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
