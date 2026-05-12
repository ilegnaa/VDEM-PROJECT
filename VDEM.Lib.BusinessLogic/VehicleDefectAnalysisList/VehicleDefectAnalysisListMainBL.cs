using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.VehicleDefectAnalysisListList;
using VDEM.Lib.Interface.VehicleDefectAnalysisList;
using Microsoft.Extensions.Configuration;
using VDEM.Lib.BusinessLogic.VehicleDefectAnalysisList;

namespace VDEM.Lib.BusinessLogic.VehicleDefectAnalysisListList
{
    /// <summary>
    /// Common class declared for all business logics related to Plant Master
    /// </summary>
    public class VehicleDefectAnalysisListMainBL
    {
        private int rc;
        private DBConnection dbc;

        public VehicleDefectAnalysisListMainBL()
        {

        }

        /// <summary>
        /// Calling GetVehicleDefectAnalysisMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing VehicleDefectAnalysismaster data</returns>
        public int GetVehicleDefectAnalysisMaster(ref GetVehicleDefectAnalysisListMasterIP ip, ref GetVehicleDefectAnalysisListMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetVehicleDefectAnalysisListMasterBL bl = new GetVehicleDefectAnalysisListMasterBL(ref dbc);
                rc = bl.GetVehicleDefectAnalysisMaster(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }


        public int GetDateWiseRangeReport(ref GetVehicleDefectAnalysisListIP ip, ref GetVehicleDefectAnalysisListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                VehicleDefectAnalysisListBL bl = new VehicleDefectAnalysisListBL(ref dbc);
                rc = bl.GetDateWiseRangeReport(ref ip, ref op);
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
