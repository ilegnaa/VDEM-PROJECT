using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.EmissionTypeMaster;
using VDEM.Lib.Interface.EmissionTypeMaster;

namespace VDEM.Lib.BusinessLogic.EmissionTypeMaster
{
    /// <summary>
    /// Common class declared for all business logics related to Area Main Master
    /// </summary>
    public class EmissionTypeMasterMainBL
    {
        private int rc;
        private DBConnection dbc;

        public EmissionTypeMasterMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetEmissionTypeMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Area Main master data</returns>
        public int GetEmissionTypeMaster(ref GetEmissionTypeMasterIP ip, ref GetEmissionTypeMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetEmissionTypeMasterBL bl = new GetEmissionTypeMasterBL(ref dbc);
                rc = bl.GetEmissionTypeMaster(ref ip, ref op);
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
        /// Calling GetEmissionTypeList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Area Main master data</returns>
        public int GetEmissionTypeList(ref GetEmissionTypeListIP ip, ref GetEmissionTypeListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetEmissionTypeListBL bl = new GetEmissionTypeListBL(ref dbc);
                rc = bl.GetEmissionTypeList(ref ip, ref op);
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
        /// Calling GetEmissionTypeDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Area Main master data</returns>
        public int GetEmissionTypeDetail(ref GetEmissionTypeDetailIP ip, ref GetEmissionTypeDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetEmissionTypeDetailBL bl = new GetEmissionTypeDetailBL(ref dbc);
                rc = bl.GetEmissionTypeDetail(ref ip, ref op);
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
        /// Calling PutEmissionTypeNew method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutEmissionTypeNew(ref PutEmissionTypeNewIP ip, ref PutEmissionTypeNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutEmissionTypeNewBL bl = new PutEmissionTypeNewBL(ref dbc);
                rc = bl.PutEmissionTypeNew(ref ip, ref op);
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
        /// Calling PutEmissionTypeEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutEmissionTypeEdit(ref PutEmissionTypeEditIP ip, ref PutEmissionTypeEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutEmissionTypeEditBL bl = new PutEmissionTypeEditBL(ref dbc);
                rc = bl.PutEmissionTypeEdit(ref ip, ref op);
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
