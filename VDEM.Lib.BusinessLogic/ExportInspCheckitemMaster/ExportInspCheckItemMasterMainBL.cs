using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.ExportInspCheckItemMaster;
using VDEM.Lib.Interface.ExportInspCheckItemMaster;
using VDEM.Lib.Interface.InspCheckItemMaster;
using VDEM.Lib.BusinessLogic.InspCheckItemMaster;
using VDEM.Lib.BusinessLogic.ExportSpecCheckItemMaster;

namespace VDEM.Lib.BusinessLogic.ExportInspCheckItemMaster
{
    /// <summary>
    /// Common class declared for all business logics related to Area Master
    /// </summary>
    public class ExportInspCheckItemMasterMainBL
    {
        private int rc;
        private DBConnection dbc;

        public ExportInspCheckItemMasterMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetInspCheckItemMasterForAddEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Inspection check item master data</returns>
        public int GetExportInspCheckItemMasterForAddEdit(ref GetExportInspCheckItemMasterForAddEditIP ip, ref GetExportInspCheckItemMasterForAddEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetExportInspCheckItemMasterForAddEditBL bl = new GetExportInspCheckItemMasterForAddEditBL(ref dbc);
                rc = bl.GetExportInspCheckItemMasterForAddEdit(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }


        // <summary>
        // Calling GetInspCheckItemList method 
        // </summary>
        // <param name = "ip" ></ param >
        // < param name="op"></param>
        // <returns>Object containing Inspection check item master data</returns>
        public int GetExportInspCheckItemList(ref  GetexportInspCheckItemListIP ip, ref GetExportInspCheckItemListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetExportInspCheckItemListBL bl = new GetExportInspCheckItemListBL(ref dbc);
                rc = bl.GetExportInspCheckItemList(ref ip, ref op);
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
        public int GetExportInspCheckItemDetail(ref GetExportInspCheckItemDetailIP ip, ref GetExportInspCheckItemDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetExportInspCheckItemDetailBL bl = new GetExportInspCheckItemDetailBL(ref dbc);
                rc = bl.GetExportInspCheckItemDetail(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int PutCopyDataCheckitem(ref PutCopyDataIP ip, ref PutCopyDataOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutCopyDataCheckitemBL bl = new PutCopyDataCheckitemBL(ref dbc);
                rc = bl.PutCopyDataCheckitem(ref ip, ref op);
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

        public int PutDuplicateCopyData(ref PutCopyDataIP ip, ref PutCopyDataOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutCopyDataCheckitemBL bl = new PutCopyDataCheckitemBL(ref dbc);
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
