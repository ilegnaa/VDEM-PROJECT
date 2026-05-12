using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.VehicleFunctionMaster;
using VDEM.Lib.Interface.VehicleFunctionMaster;

namespace VDEM.Lib.BusinessLogic.VehicleFunctionMaster
{
    /// <summary>
    /// Common class declared for all business logics related to Area Master
    /// </summary>
    public class VehicleFunctionMasterMainBL
    {
        private int rc;
        private DBConnection dbc;

        public VehicleFunctionMasterMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetVehicleFunctionMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Vehicle Function master data</returns>
        public int GetVehicleFunctionMaster(ref GetVehicleFunctionMasterIP ip, ref GetVehicleFunctionMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetVehicleFunctionMasterBL bl = new GetVehicleFunctionMasterBL(ref dbc);
                rc = bl.GetVehicleFunctionMaster(ref ip, ref op);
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
        /// Calling GetVehicleFunctionList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Vehicle Function master data</returns>
        public int GetVehicleFunctionList(ref GetVehicleFunctionListIP ip, ref GetVehicleFunctionListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetVehicleFunctionListBL bl = new GetVehicleFunctionListBL(ref dbc);
                rc = bl.GetVehicleFunctionList(ref ip, ref op);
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
        /// Calling GetVehicleFunctionDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Vehicle Function master data</returns>
        public int GetVehicleFunctionDetail(ref GetVehicleFunctionDetailIP ip, ref GetVehicleFunctionDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetVehicleFunctionDetailBL bl = new GetVehicleFunctionDetailBL(ref dbc);
                rc = bl.GetVehicleFunctionDetail(ref ip, ref op);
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
        /// Calling PutVehicleFunctionNew method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutVehicleFunctionNew(ref PutVehicleFunctionNewIP ip, ref PutVehicleFunctionNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutVehicleFunctionNewBL bl = new PutVehicleFunctionNewBL(ref dbc);
                rc = bl.PutVehicleFunctionNew(ref ip, ref op);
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
        /// Calling PutVehicleFunctionEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutVehicleFunctionEdit(ref PutVehicleFunctionEditIP ip, ref PutVehicleFunctionEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutVehicleFunctionEditBL bl = new PutVehicleFunctionEditBL(ref dbc);
                rc = bl.PutVehicleFunctionEdit(ref ip, ref op);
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
