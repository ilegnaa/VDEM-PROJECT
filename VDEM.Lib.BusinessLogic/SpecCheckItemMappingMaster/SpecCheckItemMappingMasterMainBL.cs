using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.SpecCheckItemMappingMaster;
using VDEM.Lib.Interface.SpecCheckItemMappingMaster;

namespace VDEM.Lib.BusinessLogic.SpecCheckItemMappingMaster
{
    /// <summary>
    /// Common class declared for all business logics related to Area Master
    /// </summary>
    public class SpecCheckItemMappingMasterMainBL
    {
        private int rc;
        private DBConnection dbc;

        public SpecCheckItemMappingMasterMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetSpecCheckItemMappingMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing model color master data</returns>
        public int GetSpecCheckItemMappingMaster(ref GetSpecCheckItemMappingMasterIP ip, ref GetSpecCheckItemMappingMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetSpecCheckItemMappingMasterBL bl = new GetSpecCheckItemMappingMasterBL(ref dbc);
                rc = bl.GetSpecCheckItemMappingMaster(ref ip, ref op);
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
        /// Calling GetSpecCheckItemMappingList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing model color master data</returns>
        public int GetSpecCheckItemMappingList(ref GetSpecCheckItemMappingListIP ip, ref GetSpecCheckItemMappingListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetSpecCheckItemMappingListBL bl = new GetSpecCheckItemMappingListBL(ref dbc);
                rc = bl.GetSpecCheckItemMappingList(ref ip, ref op);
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
        /// Calling GetSpecCheckItemMappingDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing SpecCheckItemMapping master data</returns>
        public int GetSpecCheckItemMappingDetail(ref GetSpecCheckItemMappingDetailIP ip, ref GetSpecCheckItemMappingDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetSpecCheckItemMappingDetailBL bl = new GetSpecCheckItemMappingDetailBL(ref dbc);
                rc = bl.GetSpecCheckItemMappingDetail(ref ip, ref op);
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
        /// Calling PutSpecCheckItemMappingNew method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutSpecCheckItemMappingNew(ref PutSpecCheckItemMappingNewIP ip, ref PutSpecCheckItemMappingNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutSpecCheckItemMappingNewBL bl = new PutSpecCheckItemMappingNewBL(ref dbc);
                rc = bl.PutSpecCheckItemMappingNew(ref ip, ref op);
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
        /// Calling PutSpecCheckItemMappingEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutSpecCheckItemMappingEdit(ref PutSpecCheckItemMappingEditIP ip, ref PutSpecCheckItemMappingEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutSpecCheckItemMappingEditBL bl = new PutSpecCheckItemMappingEditBL(ref dbc);
                rc = bl.PutSpecCheckItemMappingEdit(ref ip, ref op);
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
        /// Calling GetSpecCheckItemListOnModel method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int GetSpecCheckItemListOnModel(ref GetSpecCheckItemListOnModelIP ip, ref GetSpecCheckItemListOnModelOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetSpecCheckItemListOnModelBL bl = new GetSpecCheckItemListOnModelBL(ref dbc);
                rc = bl.GetSpecCheckItemListOnModel(ref ip, ref op);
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
        /// Calling PutSpecCheckItemMappingEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int GetSpecItemMappingCount(ref PutSpecCheckItemMappingEditIP ip, ref PutSpecCheckItemMappingEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutSpecCheckItemMappingEditBL bl = new PutSpecCheckItemMappingEditBL(ref dbc);
                rc = bl.GetSpecItemMappingCount(ref ip, ref op);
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
        /// Calling GetSpecItemMergeValidate method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int GetSpecItemMergeValidate(ref PutSpecCheckItemMappingEditIP ip, ref PutSpecCheckItemMappingEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutSpecCheckItemMappingEditBL bl = new PutSpecCheckItemMappingEditBL(ref dbc);
                rc = bl.GetSpecItemMergeValidate(ref ip, ref op);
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
        /// Calling PutCheckItemMerge method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutSpecItemMerge(ref PutSpecCheckItemMappingEditIP ip, ref PutSpecCheckItemMappingEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutSpecCheckItemMappingEditBL bl = new PutSpecCheckItemMappingEditBL(ref dbc);
                rc = bl.PutSpecItemMerge(ref ip, ref op);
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
        /// Calling PutSpecItemDelete method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutSpecItemDelete(ref PutSpecCheckItemMappingEditIP ip, ref PutSpecCheckItemMappingEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutSpecCheckItemMappingEditBL bl = new PutSpecCheckItemMappingEditBL(ref dbc);
                rc = bl.PutSpecItemDelete(ref ip, ref op);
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
        /// Calling GetSpecMappingSheet method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int GetSpecMappingSheet(ref GetSpecMappingSheetIP ip, ref GetSpecMappingSheetOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetSpecMappingSheetBL bl = new GetSpecMappingSheetBL(ref dbc);
                rc = bl.GetSpecMappingSheet(ref ip, ref op);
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
        /// Calling GetSpecItemMappingList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing SpecItemMapping master data</returns>
        public int GetSpecItemIfMapped(ref GetSpecCheckItemListOnModelIP ip, ref GetSpecCheckItemListOnModelOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetSpecItemIfMappedBL bl = new GetSpecItemIfMappedBL(ref dbc);
                rc = bl.GetSpecItemIfMapped(ref ip, ref op);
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
