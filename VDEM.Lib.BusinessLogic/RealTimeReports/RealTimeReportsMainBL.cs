using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.RealTimeReports;
using System.Configuration;
using Microsoft.Extensions.Configuration;

namespace VDEM.Lib.BusinessLogic.RealTimeReports
{
    /// <summary>
    /// Common class declared for all business logics related to RealTimeReportsMainBL Master
    /// </summary>
    public class RealTimeReportsMainBL
    {
        private int rc;
        private DBConnection dbc;
        public RealTimeReportsMainBL()
        {

        }

        /// <summary>
        /// Calling GetRealTimeReportsData method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing GetRealTimeReportsData master data</returns>
        public int GetRealTimeReportsData(ref GetRealTimeReportsDataIP ip, ref GetRealTimeReportsDataOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetRealTimeReportsDataBL bl = new GetRealTimeReportsDataBL(ref dbc);
                rc = bl.GetRealTimeReportsData(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        //public int GetRealTimeReportsDataP2(ref GetRealTimeReportsDataIP ip, ref GetRealTimeReportsDataOP op)
        //{
        //    InputDto _ip = ip;
        //    OutputDto _op = op;

        //    if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
        //    {
        //        return -1;
        //    }
        //    try
        //    {
        //        GetRealTimeReportsDataBLP2 bl = new GetRealTimeReportsDataBLP2(ref dbc);
        //        rc = bl.GetRealTimeReportsData(ref ip, ref op);
        //    }
        //    catch (Exception ex)
        //    {
        //        op.returnMessage = ex.Message;
        //        op.returnValue = rc;
        //    }

        //    DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
        //    return rc;
        //}
    }
}
