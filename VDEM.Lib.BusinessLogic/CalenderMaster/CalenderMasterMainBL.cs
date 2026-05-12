using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.CalenderMaster;
using VDEM.Lib.Interface.CalenderMaster;

namespace VDEM.Lib.BusinessLogic.CalenderMaster
{
    /// <summary>
    /// Common class declared for all business logics related to Area Main Master
    /// </summary>
    public class CalenderMasterMainBL
    {
        private int rc;
        private DBConnection dbc;

        public CalenderMasterMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetCalenderMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Calender master data</returns>
        public int GetCalenderMaster(ref GetCalenderMasterIP ip, ref GetCalenderMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetCalenderMasterBL bl = new GetCalenderMasterBL(ref dbc);
                rc = bl.GetCalenderMaster(ref ip, ref op);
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
        /// Calling PutCalenderMasterNew method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Calender master data</returns>
        public int PutCalenderMasterNew(ref PutCalenderMasterNewIP ip, ref PutCalenderMasterNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutCalenderMasterNewBL bl = new PutCalenderMasterNewBL(ref dbc);
                rc = bl.PutCalenderMasterNew(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int GetCalenderList(ref GetCalenderListIP ip, ref GetCalenderListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetCalenderListBL bl = new GetCalenderListBL(ref dbc);
                rc = bl.GetCalenderList(ref ip, ref op);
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
