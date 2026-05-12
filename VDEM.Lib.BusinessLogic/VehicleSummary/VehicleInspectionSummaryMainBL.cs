using System;
using System.Collections.Generic;
using System.Text;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;

using VDEM.Lib.Interface.VehicleSummary;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.ProcessInspectionSummary;

namespace VDEM.Lib.BusinessLogic.VehicleSummary
{
    public class VehicleInspectionSummaryMainBL
    {
        private int rc;
        private DBConnection dbc;
        public VehicleInspectionSummaryMainBL()
        {
           
        }
        /// <summary>
        /// Calling GetDailyProcessInspectionSummary method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Process Inspection Summary details</returns>
        public int GetVehicleInspectionSummary(ref GetVehicleSummaryIP ip, ref GetVehicleSummaryOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetVehicleInspectionSummaryBL bl = new GetVehicleInspectionSummaryBL(ref dbc);
                rc = bl.GetVehicleInspectionSummary(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }
        public int GetVehicleInspectionPendingSummary(ref GetVehiclePendingSummaryIP ip, ref GetVehiclePendingSummaryOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetVehicleInspectionPendingSummaryBL bl = new GetVehicleInspectionPendingSummaryBL(ref dbc);
                rc = bl.GetVehicleInspectionPendingSummary(ref ip, ref op);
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
