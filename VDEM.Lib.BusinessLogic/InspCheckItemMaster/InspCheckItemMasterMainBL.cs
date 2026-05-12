using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.InspCheckItemMaster;
using VDEM.Lib.Interface.InspCheckItemMaster;

namespace VDEM.Lib.BusinessLogic.InspCheckItemMaster
{
    /// <summary>
    /// Common class declared for all business logics related to Area Master
    /// </summary>
    public class InspCheckItemMasterMainBL
    {
        private int rc;
        private DBConnection dbc;

        public InspCheckItemMasterMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetInspCheckItemMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Inspection check item master data</returns>
        public int GetInspCheckItemMaster(ref GetInspCheckItemMasterIP ip, ref GetInspCheckItemMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetInspCheckItemMasterBL bl = new GetInspCheckItemMasterBL(ref dbc);
                rc = bl.GetInspCheckItemMaster(ref ip, ref op);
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
        /// Calling GetInspCheckItemMasterForAddEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Inspection check item master data</returns>
        public int GetInspCheckItemMasterForAddEdit(ref GetInspCheckItemMasterForAddEditIP ip, ref GetInspCheckItemMasterForAddEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetInspCheckItemMasterForAddEditBL bl = new GetInspCheckItemMasterForAddEditBL(ref dbc);
                rc = bl.GetInspCheckItemMasterForAddEdit(ref ip, ref op);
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
        /// Calling GetInspCheckItemList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Inspection check item master data</returns>
        public int GetInspCheckItemList(ref GetInspCheckItemListIP ip, ref GetInspCheckItemListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetInspCheckItemListBL bl = new GetInspCheckItemListBL(ref dbc);
                rc = bl.GetInspCheckItemList(ref ip, ref op);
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
        /// Calling GetInspCheckItemDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Inspection Check item master data</returns>
        public int GetInspCheckItemDetail(ref GetInspCheckItemDetailIP ip, ref GetInspCheckItemDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetInspCheckItemDetailBL bl = new GetInspCheckItemDetailBL(ref dbc);
                rc = bl.GetInspCheckItemDetail(ref ip, ref op);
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
        /// Calling PutInspCheckItemNew method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutInspCheckItemNew(ref PutInspCheckItemNewIP ip, ref PutInspCheckItemNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutInspCheckItemNewBL bl = new PutInspCheckItemNewBL(ref dbc);
                rc = bl.PutInspCheckItemNew(ref ip, ref op);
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
        /// Calling PutInspCheckItemEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutInspCheckItemEdit(ref PutInspCheckItemEditIP ip, ref PutInspCheckItemEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;
            
            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutInspCheckItemEditBL bl = new PutInspCheckItemEditBL(ref dbc);
                rc = bl.PutInspCheckItemEdit(ref ip, ref op);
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
        /// Calling PutInspCheckItemEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutInspCheckItemList(ref PutInspCheckItemListIP ip, ref PutInspCheckItemListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutInspCheckItemListBL bl = new PutInspCheckItemListBL(ref dbc);
                rc = bl.PutInspCheckItemList(ref ip, ref op);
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
        /// Calling PutInspCheckItemEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int GetInspCheckItemListForDownload(ref GetInspCheckItemListIP ip, ref GetInspCheckItemListForDownloadOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetInspCheckItemListForDownloadBL bl = new GetInspCheckItemListForDownloadBL(ref dbc);
                rc = bl.GetInspCheckItemListForDownload(ref ip, ref op);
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
        /// Calling GetInspCheckItemAutoCom method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int GetInspCheckItemAutoCom(ref GetInspCheckItemListIP ip, ref GetInspCheckItemListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetInspCheckItemListBL bl = new GetInspCheckItemListBL(ref dbc);
                rc = bl.GetInspCheckItemAutoCom(ref ip, ref op);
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
