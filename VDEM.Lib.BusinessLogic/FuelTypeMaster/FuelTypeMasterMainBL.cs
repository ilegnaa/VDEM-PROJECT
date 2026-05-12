using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.FuelTypeMaster;
using VDEM.Lib.Interface.FuelTypeMaster;

namespace VDEM.Lib.BusinessLogic.FuelTypeMaster
{
    /// <summary>
    /// Common class declared for all business logics related to Area Main Master
    /// </summary>
    public class FuelTypeMasterMainBL
    {
        private int rc;
        private DBConnection dbc;

        public FuelTypeMasterMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetFuelTypeMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Area Main master data</returns>
        public int GetFuelTypeMaster(ref GetFuelTypeMasterIP ip, ref GetFuelTypeMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetFuelTypeMasterBL bl = new GetFuelTypeMasterBL(ref dbc);
                rc = bl.GetFuelTypeMaster(ref ip, ref op);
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
        /// Calling GetFuelTypeList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Area Main master data</returns>
        public int GetFuelTypeList(ref GetFuelTypeListIP ip, ref GetFuelTypeListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetFuelTypeListBL bl = new GetFuelTypeListBL(ref dbc);
                rc = bl.GetFuelTypeList(ref ip, ref op);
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
        /// Calling GetFuelTypeDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Area Main master data</returns>
        public int GetFuelTypeDetail(ref GetFuelTypeDetailIP ip, ref GetFuelTypeDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetFuelTypeDetailBL bl = new GetFuelTypeDetailBL(ref dbc);
                rc = bl.GetFuelTypeDetail(ref ip, ref op);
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
        /// Calling PutFuelTypeNew method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutFuelTypeNew(ref PutFuelTypeNewIP ip, ref PutFuelTypeNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutFuelTypeNewBL bl = new PutFuelTypeNewBL(ref dbc);
                rc = bl.PutFuelTypeNew(ref ip, ref op);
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
        /// Calling PutFuelTypeEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutFuelTypeEdit(ref PutFuelTypeEditIP ip, ref PutFuelTypeEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutFuelTypeEditBL bl = new PutFuelTypeEditBL(ref dbc);
                rc = bl.PutFuelTypeEdit(ref ip, ref op);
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
