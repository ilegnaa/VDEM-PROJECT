using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.ZoneMaster;
using VDEM.Lib.Interface.ZoneMaster;

namespace VDEM.Lib.BusinessLogic.ZoneMaster
{
    /// <summary>
    /// Common class declared for all business logics related to Zone Master
    /// </summary>
    public class ZoneMasterMainBL
    {
        private int rc;
        private DBConnection dbc;

        public ZoneMasterMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetZoneMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Zone & company master data</returns>
        public int GetZoneMaster(ref GetZoneMasterIP ip, ref GetZoneMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetZoneMasterBL bl = new GetZoneMasterBL(ref dbc);
                rc = bl.GetZoneMaster(ref ip, ref op);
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
        /// Calling GetZoneList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Zone master data</returns>
        public int GetZoneList(ref GetZoneListIP ip, ref GetZoneListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetZoneListBL bl = new GetZoneListBL(ref dbc);
                rc = bl.GetZoneList(ref ip, ref op);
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
        /// Calling GetZoneDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Zone master data</returns>
        public int GetZoneDetail(ref GetZoneDetailIP ip, ref GetZoneDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetZoneDetailBL bl = new GetZoneDetailBL(ref dbc);
                rc = bl.GetZoneDetail(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int GetTransactionCode(ref GetZoneDetailIP ip, ref GetZoneDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetZoneDetailBL bl = new GetZoneDetailBL(ref dbc);
                rc = bl.GetTransactionCode(ref ip, ref op);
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
        /// Calling PutZoneNew method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutZoneNew(ref PutZoneNewIP ip, ref PutZoneNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutZoneNewBL bl = new PutZoneNewBL(ref dbc);
                rc = bl.PutZoneNew(ref ip, ref op);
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
        /// Calling PutZoneEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutZoneEdit(ref PutZoneEditIP ip, ref PutZoneEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutZoneEditBL bl = new PutZoneEditBL(ref dbc);
                rc = bl.PutZoneEdit(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int PutTransactionCodeEdit(ref PutZoneEditIP ip, ref PutZoneEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutZoneEditBL bl = new PutZoneEditBL(ref dbc);
                rc = bl.PutTransactionCodeEdit(ref ip, ref op);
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
