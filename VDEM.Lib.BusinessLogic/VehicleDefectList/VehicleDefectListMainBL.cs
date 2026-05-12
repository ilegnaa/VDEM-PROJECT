using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.VehicleDefectList;
using VDEM.Lib.Interface.VehicleDefectList;
using Microsoft.Extensions.Configuration;

namespace VDEM.Lib.BusinessLogic.VehicleDefectList
{
    /// <summary>
    /// Common class declared for all business logics related to Plant Master
    /// </summary>
    public class VehicleDefectListMainBL
    {
        private int rc;
        private DBConnection dbc;

        public VehicleDefectListMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetVehicleDefectListMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing VehicleDefectListmaster data</returns>
        public int GetVehicleDefectListMaster(ref GetVehicleDefectListMasterIP ip, ref GetVehicleDefectListMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetVehicleDefectListMasterBL bl = new GetVehicleDefectListMasterBL(ref dbc);
                rc = bl.GetVehicleDefectListMaster(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int GetVehicleDefectList(ref GetVehicleDefectListIP ip, ref GetVehicleDefectListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetVehicleDefectListBL bl = new GetVehicleDefectListBL(ref dbc);
                rc = bl.GetVehicleDefectList(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int GetVehicleDefectListDetail(ref GetVehicleDefectListDetailIP ip, ref GetVehicleDefectListDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetVehicleDefectListDetailBL bl = new GetVehicleDefectListDetailBL(ref dbc);
                rc = bl.GetVehicleDefectListDetail(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int PutVehicleDefectListEdit(ref PutVehicleDefectListEditIP ip, ref PutVehicleDefectListEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutVehicleDefectListEditBL bl = new PutVehicleDefectListEditBL(ref dbc);
                rc = bl.PutVehicleDefectListEdit(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int GetDateWiseRangeReport(ref GetVehicleDefectListIP ip, ref GetVehicleDefectListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetVehicleDefectListBL bl = new GetVehicleDefectListBL(ref dbc);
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
