using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.VehicleManualMaster;

namespace VDEM.Lib.BusinessLogic.VehicleManualMaster
{
    /// <summary>
    /// Common class declared for all business logics related to Area Master
    /// </summary>
    public class VehicleManualMasterMainBL
    {
        private int rc;
        private DBConnection dbc;

        public VehicleManualMasterMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetVehicleManualMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing model color master data</returns>
        public int GetVehicleManualMaster(ref GetVehicleManualMasterIP ip, ref GetVehicleManualMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetVehicleManualMasterBL bl = new GetVehicleManualMasterBL(ref dbc);
                rc = bl.GetVehicleManualMaster(ref ip, ref op);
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
        /// Calling GetVehicleManualList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing model color master data</returns>
        public int GetVehicleManualList(ref GetVehicleManualListIP ip, ref GetVehicleManualListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetVehicleManualListBL bl = new GetVehicleManualListBL(ref dbc);
                rc = bl.GetVehicleManualList(ref ip, ref op);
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
        /// Calling GetVehicleManualDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing model color master data</returns>
        public int GetVehicleManualDetail(ref GetVehicleManualDetailIP ip, ref GetVehicleManualDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetVehicleManualDetailBL bl = new GetVehicleManualDetailBL(ref dbc);
                rc = bl.GetVehicleManualDetail(ref ip, ref op);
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
        /// Calling PutVehicleManualNew method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutVehicleManualNew(ref PutVehicleManualNewIP ip, ref PutVehicleManualNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutVehicleManualNewBL bl = new PutVehicleManualNewBL(ref dbc);
                rc = bl.PutVehicleManualNew(ref ip, ref op);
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
        /// Calling PutVehicleManualEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutVehicleManualEdit(ref PutVehicleManualEditIP ip, ref PutVehicleManualEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutVehicleManualEditBL bl = new PutVehicleManualEditBL(ref dbc);
                rc = bl.PutVehicleManualEdit(ref ip, ref op);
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
        /// Calling PutVehicleManualList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutVehicleManualList(ref PutVehicleManualListIP ip, ref PutVehicleManualListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutVehicleManualListBL bl = new PutVehicleManualListBL(ref dbc);
                rc = bl.PutVehicleManualList(ref ip, ref op);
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
        /// Calling PutVehicleManualAddEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutVehicleManualAddEdit(ref PutVehicleManualAddEditIP ip, ref PutVehicleManualAddEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutVehicleManualAddEditBL bl = new PutVehicleManualAddEditBL(ref dbc);
                rc = bl.PutVehicleManualAddEdit(ref ip, ref op);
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
        /// Calling GetModalColorBasedonCon method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int GetVehicleManualBasedonCon(ref GetVehicleManualBasedonConIP ip, ref GetVehicleManualBasedonConOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetVehicleManualBasedonConBL bl = new GetVehicleManualBasedonConBL(ref dbc);
                rc = bl.GetVehicleManualBasedonCon(ref ip, ref op);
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
        /// Calling GetModalColorDelete method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int GetVehicleManualDelete(ref GetVehicleManualDeleteIP ip, ref GetVehicleManualDeleteOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetVehicleManualDeleteBL bl = new GetVehicleManualDeleteBL(ref dbc);
                rc = bl.GetVehicleManualDelete(ref ip, ref op);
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
