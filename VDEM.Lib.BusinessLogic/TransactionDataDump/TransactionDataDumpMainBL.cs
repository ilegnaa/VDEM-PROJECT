using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.TransactionDataDump;
using VDEM.Lib.Interface.TransactionDataDump;
using Microsoft.Extensions.Configuration;

namespace VDEM.Lib.BusinessLogic.TransactionDataDump
{
    /// <summary>
    /// Common class declared for all business logics related to Suffix Master
    /// </summary>
    public class TransactionDataDumpMainBL
    {
        private int rc;
        private DBConnection dbc;
        public TransactionDataDumpMainBL()
        {

        }

        /// <summary>
        /// Calling GetTransactionDataDumpList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing transaction data</returns>
        public int GetTransactionDataDumpList(ref TransactionDataDumpIP ip, ref TransactionDataDumpOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetTransactionDataDumpListBL bl = new GetTransactionDataDumpListBL(ref dbc);
                rc = bl.GetTransactionDataDumpList(ref ip, ref op);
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
        /// Calling GetTransactionShopWiseDOKDetails method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing transaction data</returns>
        public int GetTransactionShopWiseDOKDetails(ref GetTransactionShopWiseDOKDetailsIP ip, ref GetTransactionShopWiseDOKDetailsOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetTransactionShopWiseDOKDetailsBL bl = new GetTransactionShopWiseDOKDetailsBL(ref dbc);
                rc = bl.GetTransactionShopWiseDOKDetails(ref ip, ref op);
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
        /// Calling GetDefectDetails method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Defect Histry Data data</returns>
        public int GetDefectDetails(ref GetDefectDetailsIP ip, ref GetDefectDetailsOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetDefectDetailsBL bl = new GetDefectDetailsBL(ref dbc);
                rc = bl.GetDefectDetails(ref ip, ref op);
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
        /// Calling GetPendingInspDetails method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Pending Insp data</returns>
        public int GetPendingInspDetails(ref GetPendingInspDetailsIP ip, ref GetPendingInspDetailsOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetPendingInspDetailsBL bl = new GetPendingInspDetailsBL(ref dbc);
                rc = bl.GetPendingInspDetails(ref ip, ref op);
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
        /// Calling GetPlantStockData method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Pending Insp data</returns>
        public int GetPlantStockData(ref GetPlantStockDataIP ip, ref GetPlantStockDataOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetPlantStockDataBL bl = new GetPlantStockDataBL(ref dbc);
                rc = bl.GetPlantStockData(ref ip, ref op);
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
        /// Calling GetVehScanHistory method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Veh scan history data</returns>
        public int GetVehScanHistory(ref GetVehScanHistoryIP ip, ref GetVehScanHistoryOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetVehScanHistoryBL bl = new GetVehScanHistoryBL(ref dbc);
                rc = bl.GetVehScanHistory(ref ip, ref op);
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
