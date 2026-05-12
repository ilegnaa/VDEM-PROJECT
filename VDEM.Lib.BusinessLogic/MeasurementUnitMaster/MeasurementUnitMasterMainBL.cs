using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.MeasurementUnitMaster;
using VDEM.Lib.Interface.MeasurementUnitMaster;

namespace VDEM.Lib.BusinessLogic.MeasurementUnitMaster
{
    /// <summary>
    /// Common class declared for all business logics related to Area Master
    /// </summary>
    public class MeasurementUnitMasterMainBL
    {
        private int rc;
        private DBConnection dbc;

        public MeasurementUnitMasterMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetAreaMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Area & company master data</returns>
        public int GetMeasurementUnitMaster(ref GetMeasurementUnitMasterIP ip, ref GetMeasurementUnitMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetMeasurementUnitMasterBL bl = new GetMeasurementUnitMasterBL(ref dbc);
                rc = bl.GetMeasurementUnitMaster(ref ip, ref op);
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
        /// Calling GetAreaList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Area master data</returns>
        public int GetMeasurementUnitList(ref GetMeasurementUnitListIP ip, ref GetMeasurementUnitListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetMeasurementUnitListBL bl = new GetMeasurementUnitListBL(ref dbc);
                rc = bl.GetMeasurementUnitList(ref ip, ref op);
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
        /// Calling GetAreaDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Area master data</returns>
        public int GetMeasurementUnitDetail(ref GetMeasurementUnitDetailIP ip, ref GetMeasurementUnitDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetMeasurementUnitDetailBL bl = new GetMeasurementUnitDetailBL(ref dbc);
                rc = bl.GetMeasurementUnitDetail(ref ip, ref op);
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
        /// Calling PutAreaNew method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutMeasurementUnitNew(ref PutMeasurementUnitNewIP ip, ref PutMeasurementUnitNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutMeasurementUnitNewBL bl = new PutMeasurementUnitNewBL(ref dbc);
                rc = bl.PutMeasurementUnitNew(ref ip, ref op);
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
        /// Calling PutAreaEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutMeasurementUnitEdit(ref PutMeasurementUnitEditIP ip, ref PutMeasurementUnitEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutMeasurementUnitEditBL bl = new PutMeasurementUnitEditBL(ref dbc);
                rc = bl.PutMeasurementUnitEdit(ref ip, ref op);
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
