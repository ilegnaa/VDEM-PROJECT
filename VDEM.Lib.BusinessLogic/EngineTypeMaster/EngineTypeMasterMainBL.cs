using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.EngineTypeMaster;
using VDEM.Lib.Interface.EngineTypeMaster;

namespace VDEM.Lib.BusinessLogic.EngineTypeMaster
{
    /// <summary>
    /// Common class declared for all business logics related to Area Main Master
    /// </summary>
    public class EngineTypeMasterMainBL
    {
        private int rc;
        private DBConnection dbc;

        public EngineTypeMasterMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetEngineTypeMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Area Main master data</returns>
        public int GetEngineTypeMaster(ref GetEngineTypeMasterIP ip, ref GetEngineTypeMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetEngineTypeMasterBL bl = new GetEngineTypeMasterBL(ref dbc);
                rc = bl.GetEngineTypeMaster(ref ip, ref op);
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
        /// Calling GetEngineTypeList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Area Main master data</returns>
        public int GetEngineTypeList(ref GetEngineTypeListIP ip, ref GetEngineTypeListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetEngineTypeListBL bl = new GetEngineTypeListBL(ref dbc);
                rc = bl.GetEngineTypeList(ref ip, ref op);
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
        /// Calling GetEngineTypeDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Area Main master data</returns>
        public int GetEngineTypeDetail(ref GetEngineTypeDetailIP ip, ref GetEngineTypeDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetEngineTypeDetailBL bl = new GetEngineTypeDetailBL(ref dbc);
                rc = bl.GetEngineTypeDetail(ref ip, ref op);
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
        /// Calling PutEngineTypeNew method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutEngineTypeNew(ref PutEngineTypeNewIP ip, ref PutEngineTypeNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutEngineTypeNewBL bl = new PutEngineTypeNewBL(ref dbc);
                rc = bl.PutEngineTypeNew(ref ip, ref op);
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
        /// Calling PutEngineTypeEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutEngineTypeEdit(ref PutEngineTypeEditIP ip, ref PutEngineTypeEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutEngineTypeEditBL bl = new PutEngineTypeEditBL(ref dbc);
                rc = bl.PutEngineTypeEdit(ref ip, ref op);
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
