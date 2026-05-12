using System;
using System.Collections.Generic;
using System.Text;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.ProcessInspectionSummary;
using VDEM.Lib.Interface.ProcessInspectionSummary;
using VDEM.Lib.BusinessLogic.Helper;

namespace VDEM.Lib.BusinessLogic.ProcessInspectionSummary
{
    public class ProcessInspectionSummaryMainBL
    {
        private int rc;
        private DBConnection dbc;
        public ProcessInspectionSummaryMainBL()
        {

        }
        /// <summary>
        /// Calling GetDailyProcessInspectionSummary method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Process Inspection Summary details</returns>
        public int GetDailyProcessInspectionSummary(ref GetDailyProcessInspectionSummaryIP ip, ref GetDailyProcessInspectionSummaryOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetDailyProcessInspectionSummaryBL bl = new GetDailyProcessInspectionSummaryBL(ref dbc);
                rc = bl.GetDailyProcessInspectionSummary(ref ip, ref op);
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
