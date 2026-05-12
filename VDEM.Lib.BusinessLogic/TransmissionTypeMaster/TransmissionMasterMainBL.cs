using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.TransmissionTypeMaster;
using VDEM.Lib.Interface.TransmissionTypeMaster;

namespace VDEM.Lib.BusinessLogic.TransmissionTypeMaster
{
    /// <summary>
    /// Common class declared for all business logics related to Area Main Master
    /// </summary>
    public class TransmissionTypeMasterMainBL
    {
        private int rc;
        private DBConnection dbc;

        public TransmissionTypeMasterMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetTransmissionTypeMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Area Main master data</returns>
        public int GetTransmissionTypeMaster(ref GetTransmissionTypeMasterIP ip, ref GetTransmissionTypeMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetTransmissionTypeMasterBL bl = new GetTransmissionTypeMasterBL(ref dbc);
                rc = bl.GetTransmissionTypeMaster(ref ip, ref op);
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
        /// Calling GetTransmissionTypeList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Area Main master data</returns>
        public int GetTransmissionTypeList(ref GetTransmissionTypeListIP ip, ref GetTransmissionTypeListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetTransmissionTypeListBL bl = new GetTransmissionTypeListBL(ref dbc);
                rc = bl.GetTransmissionTypeList(ref ip, ref op);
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
        /// Calling GetTransmissionTypeDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Area Main master data</returns>
        public int GetTransmissionTypeDetail(ref GetTransmissionTypeDetailIP ip, ref GetTransmissionTypeDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetTransmissionTypeDetailBL bl = new GetTransmissionTypeDetailBL(ref dbc);
                rc = bl.GetTransmissionTypeDetail(ref ip, ref op);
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
        /// Calling PutTransmissionTypeNew method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutTransmissionTypeNew(ref PutTransmissionTypeNewIP ip, ref PutTransmissionTypeNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutTransmissionTypeNewBL bl = new PutTransmissionTypeNewBL(ref dbc);
                rc = bl.PutTransmissionTypeNew(ref ip, ref op);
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
        /// Calling PutTransmissionTypeEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutTransmissionTypeEdit(ref PutTransmissionTypeEditIP ip, ref PutTransmissionTypeEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutTransmissionTypeEditBL bl = new PutTransmissionTypeEditBL(ref dbc);
                rc = bl.PutTransmissionTypeEdit(ref ip, ref op);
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
