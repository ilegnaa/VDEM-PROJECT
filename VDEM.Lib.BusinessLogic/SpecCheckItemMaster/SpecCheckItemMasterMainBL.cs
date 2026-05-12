using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SpecCheckItemMaster;

namespace VDEM.Lib.BusinessLogic.SpecCheckItemMaster
{
    /// <summary>
    /// Common class declared for all business logics related to Area Master
    /// </summary>
    public class SpecCheckItemMasterMainBL
    {
        private int rc;
        private DBConnection dbc;

        public SpecCheckItemMasterMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetSpecCheckItemMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Specection check item master data</returns>
        public int GetSpecCheckItemMaster(ref GetSpecCheckItemMasterIP ip, ref GetSpecCheckItemMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetSpecCheckItemMasterBL bl = new GetSpecCheckItemMasterBL(ref dbc);
                rc = bl.GetSpecCheckItemMaster(ref ip, ref op);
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
        /// Calling GetSpecCheckItemList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Specection check item master data</returns>
        public int GetSpecCheckItemList(ref GetSpecCheckItemListIP ip, ref GetSpecCheckItemListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetSpecCheckItemListBL bl = new GetSpecCheckItemListBL(ref dbc);
                rc = bl.GetSpecCheckItemList(ref ip, ref op);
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
        /// Calling GetSpecCheckItemDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Specection Check item master data</returns>
        public int GetSpecCheckItemDetail(ref GetSpecCheckItemDetailIP ip, ref GetSpecCheckItemDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetSpecCheckItemDetailBL bl = new GetSpecCheckItemDetailBL(ref dbc);
                rc = bl.GetSpecCheckItemDetail(ref ip, ref op);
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
        /// Calling PutSpecCheckItemNew method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutSpecCheckItemNew(ref PutSpecCheckItemNewIP ip, ref PutSpecCheckItemNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutSpecCheckItemNewBL bl = new PutSpecCheckItemNewBL(ref dbc);
                rc = bl.PutSpecCheckItemNew(ref ip, ref op);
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
        /// Calling PutSpecCheckItemEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutSpecCheckItemEdit(ref PutSpecCheckItemEditIP ip, ref PutSpecCheckItemEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutSpecCheckItemEditBL bl = new PutSpecCheckItemEditBL(ref dbc);
                rc = bl.PutSpecCheckItemEdit(ref ip, ref op);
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
        /// Calling PutSpecCheckItemList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutSpecCheckItemList(ref PutSpecCheckItemListIP ip, ref PutSpecCheckItemListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutSpecCheckItemListBL bl = new PutSpecCheckItemListBL(ref dbc);
                rc = bl.PutSpecCheckItemList(ref ip, ref op);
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
        /// Calling PutSpecCheckItemList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int GetSpecCheckItemListforDownload(ref GetSpecCheckItemListIP ip, ref GetSpecCheckItemListForDownloadOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetSpecCheckItemListforDownloadBL bl = new GetSpecCheckItemListforDownloadBL(ref dbc);
                rc = bl.GetSpecCheckItemListforDownload(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int GetSpecCheckItems(ref GetSpecCheckItemDetailIP ip, ref GetSpecCheckItemDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetSpecCheckItemDetailBL bl = new GetSpecCheckItemDetailBL(ref dbc);
                rc = bl.GetSpecCheckItems(ref ip, ref op);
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
