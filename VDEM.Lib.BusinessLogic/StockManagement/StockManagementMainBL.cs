using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.StockManagement;
using VDEM.Lib.BusinessLogic.StockManagement;

namespace VDEM.Lib.BusinessLogic.SuffixMaster
{
    /// <summary>
    /// Common class declared for all business logics related to Suffix Master
    /// </summary>
    public class StockManagementMainBL
    {
        private int rc;
        private DBConnection dbc;

        public StockManagementMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetStockDetails method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing location master data and location wise stock details</returns>
        public int GetStockDetails(ref GetStockDetailsIP ip, ref GetStockDetailsOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetStockDetailsBL bl = new GetStockDetailsBL(ref dbc);
                rc = bl.GetStockDetails(ref ip, ref op);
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
        /// Calling GetVehDetailsForStockReport method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing location wise data for stock report</returns>
        public int GetVehDetailsForStockReport(ref GetVehDetailsForStockReportIP ip, ref GetVehDetailsForStockReportOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetVehDetailsForStockReportBL bl = new GetVehDetailsForStockReportBL(ref dbc);
                rc = bl.GetVehDetailsForStockReport(ref ip, ref op);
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
