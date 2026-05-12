using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ExportSpecCheckItemMaster;
using VDEM.Lib.BusinessLogic.ExportSpecCheckItemMaster;

namespace VDEM.Lib.BusinessLogic.ExportSpecCheckItemMaster
{
    /// <summary>
    /// Common class declared for all business logics related to Area Master
    /// </summary>
    public class ExportSpecCheckItemMasterMainBL
    {
        private int rc;
        private DBConnection dbc;

        public ExportSpecCheckItemMasterMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetSpecCheckItemMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Specection check item master data</returns>
        public int ExportGetSpecCheckItemMaster(ref GetExportSpecCheckItemMasterIP ip, ref GetExportSpecCheckItemMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetExportSpecCheckItemMasterBL bl = new GetExportSpecCheckItemMasterBL(ref dbc);
                rc = bl.ExportGetSpecCheckItemMaster(ref ip, ref op);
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
        public int ExportGetSpecCheckItemList(ref GetExportSpecCheckItemListIP ip, ref GetExportSpecCheckItemListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                ExportGetSpecCheckItemListBL bl = new ExportGetSpecCheckItemListBL(ref dbc);
                rc = bl.ExportGetSpecCheckItemList(ref ip, ref op);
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
        public int ExportGetSpecCheckItemDetail(ref GetExportSpecCheckItemDetailIP ip, ref GetExportSpecCheckItemDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                ExportGetSpecCheckItemDetailBL bl = new ExportGetSpecCheckItemDetailBL(ref dbc);
                rc = bl.ExportGetSpecCheckItemDetail(ref ip, ref op);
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

        public int PutCopyDataSpecitem(ref PutSpecCopyDataIP ip, ref PutSpecCopyDataOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutCopyDataSpecitemBL bl = new PutCopyDataSpecitemBL(ref dbc);
                rc = bl.PutCopyDataSpecitem(ref ip, ref op);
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

        public int PutDuplicateCopyData(ref PutSpecCopyDataIP ip, ref PutSpecCopyDataOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutCopyDataSpecitemBL bl = new PutCopyDataSpecitemBL(ref dbc);
                rc = bl.PutDuplicateCopyData(ref ip, ref op);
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
