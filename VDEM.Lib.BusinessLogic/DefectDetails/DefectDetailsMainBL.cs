using System;
using System.Collections.Generic;
using System.Text;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DefectDetails;
using VDEM.Lib.Interface.DefectSummary;
using VDEM.Lib.Interface.ShopDefectCount;
using VDEM.Lib.Interface.ProcessDefectCount;
using VDEM.Lib.Interface.PendingSummaryDetail;

namespace VDEM.Lib.BusinessLogic.DefectDetails
{
    /// <summary>
    /// Common class declared for all business logics related to Defect Details
    /// </summary>
    public class DefectDetailsMainBL
    {
        private int rc;
        private DBConnection dbc;
        public DefectDetailsMainBL()
        {

        }
        /// <summary>
        /// Calling PostDefectDetails method 
        /// </summary>
        /// <param name="ip">Defect Details</param>
        /// <param name="op"></param>
        /// <returns></returns>
        public int PostAddedDefectDetails(ref PostAddedDefectDetailsIP ip, ref PostAddedDefectDetailsOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PostAddedDefectDetailsBL bl = new PostAddedDefectDetailsBL(ref dbc);
                rc = bl.PostAddedDefectDetails(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }
        public int GetDefectSummary(ref GetDefectSummaryIP ip, ref GetDefectSummaryOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetDefectSummaryDetailsBL bl = new GetDefectSummaryDetailsBL(ref dbc);
                rc = bl.GetDefectSummaryDetails(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }
        public int GetShopDefectCount(ref GetShopDefectCountIP ip, ref GetShopDefectCountOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetShopDefectCountBL bl = new GetShopDefectCountBL(ref dbc);
                rc = bl.GetShopDefectCount(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }
        public int GetProcessPendingCount(ref GetPendingProcessCountIP ip, ref GetPendingProcessCountOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetProcessPendingCountBL bl = new GetProcessPendingCountBL(ref dbc);
                rc = bl.GetProcessPendingCount(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }
        public int GetPendingSummaryDetail(ref GetPendingSummaryDetailIP ip, ref GetPendingSummaryDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetPendingSummaryDetailBL bl = new GetPendingSummaryDetailBL(ref dbc);
                rc = bl.GetPendingSummaryDetail(ref ip, ref op);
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
