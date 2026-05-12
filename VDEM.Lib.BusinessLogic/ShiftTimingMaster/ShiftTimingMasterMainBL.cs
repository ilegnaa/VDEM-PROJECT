using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.ShiftTimingMaster;
using VDEM.Lib.Interface.ShiftTimingMaster;

namespace VDEM.Lib.BusinessLogic.ShiftTimingMaster
{
    /// <summary>
    /// Common class declared for all business logics related to Company Master
    /// </summary>
    public class ShiftTimingMasterMainBL
    {
        private int rc;
        private DBConnection dbc;

        public ShiftTimingMasterMainBL()
        {
            
        }

        /// <summary>
        /// Calling PutShiftTimingList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing shift timing master</returns>
        public int PutShiftTimingList(ref PutShiftTimingListIP ip, ref PutShiftTimingListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutShiftTimingListBL bl = new PutShiftTimingListBL(ref dbc);
                rc = bl.PutShiftTimingList(ref ip, ref op);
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
