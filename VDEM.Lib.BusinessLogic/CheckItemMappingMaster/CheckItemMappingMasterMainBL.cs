using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.CheckItemMappingMaster;
using VDEM.Lib.Interface.CheckItemMappingMaster;
using VDEM.Lib.Interface.KatashikiMaster;
using VDEM.Lib.Interface.SuffixMaster;

namespace VDEM.Lib.BusinessLogic.CheckItemMappingMaster
{
    /// <summary>
    /// Common class declared for all business logics related to Area Master
    /// </summary>
    public class CheckItemMappingMasterMainBL
    {
        private int rc;
        private DBConnection dbc;

        public CheckItemMappingMasterMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetCheckItemMappingMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing model color master data</returns>
        public int GetCheckItemMappingMaster(ref GetCheckItemMappingMasterIP ip, ref GetCheckItemMappingMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetCheckItemMappingMasterBL bl = new GetCheckItemMappingMasterBL(ref dbc);
                rc = bl.GetCheckItemMappingMaster(ref ip, ref op);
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
        /// Calling GetCheckItemMappingList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing CheckItemMapping master data</returns>
        public int GetCheckItemMappingList(ref GetCheckItemMappingListIP ip, ref GetCheckItemMappingListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetCheckItemMappingListBL bl = new GetCheckItemMappingListBL(ref dbc);
                rc = bl.GetCheckItemMappingList(ref ip, ref op);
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
        /// Calling GetCheckItemMappingList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing CheckItemMapping master data</returns>
        public int GetCheckItemListBasedOnCon(ref GetCheckItemListBasedOnConIP ip, ref GetCheckItemListBasedOnConOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetCheckItemListBasedOnConBL bl = new GetCheckItemListBasedOnConBL(ref dbc);
                rc = bl.GetCheckItemListBasedOnCon(ref ip, ref op);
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
        /// Calling GetCheckItemMappingList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing CheckItemMapping master data</returns>
        public int GetCheckItemIfMapped(ref GetCheckItemListBasedOnConIP ip, ref GetCheckItemListBasedOnConOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetCheckItemIfMappedBL bl = new GetCheckItemIfMappedBL(ref dbc);
                rc = bl.GetCheckItemIfMapped(ref ip, ref op);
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
        /// Calling GetCheckItemMappingDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing CheckItemMapping master data</returns>
        public int GetCheckItemMappingDetail(ref GetCheckItemMappingDetailIP ip, ref GetCheckItemMappingDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetCheckItemMappingDetailBL bl = new GetCheckItemMappingDetailBL(ref dbc);
                rc = bl.GetCheckItemMappingDetail(ref ip, ref op);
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
        /// Calling GetCheckItemMappingDelete method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int GetCheckItemMappingDelete(ref GetCheckItemMappingDeleteIP ip, ref GetCheckItemMappingDeleteOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetCheckItemMappingDeleteBL bl = new GetCheckItemMappingDeleteBL(ref dbc);
                rc = bl.GetCheckItemMappingDelete(ref ip, ref op);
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
        /// Calling GetCheckItemBasedOnArea method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing CheckItems based on Area</returns>
        public int GetCheckItemBasedOnArea(ref GetCheckItemBasedOnAreaIP ip, ref GetCheckItemBasedOnAreaOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetCheckItemBasedOnAreaBL bl = new GetCheckItemBasedOnAreaBL(ref dbc);
                rc = bl.GetCheckItemBasedOnArea(ref ip, ref op);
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
        /// Calling PutCheckItemMappingNew method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutCheckItemMappingNew(ref PutCheckItemMappingNewIP ip, ref PutCheckItemMappingNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutCheckItemMappingNewBL bl = new PutCheckItemMappingNewBL(ref dbc);
                rc = bl.PutCheckItemMappingNew(ref ip, ref op);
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
        /// Calling PutCheckItemMappingEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutCheckItemMappingEdit(ref PutCheckItemMappingEditIP ip, ref PutCheckItemMappingEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutCheckItemMappingEditBL bl = new PutCheckItemMappingEditBL(ref dbc);
                rc = bl.PutCheckItemMappingEdit(ref ip, ref op);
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
        /// Calling GetCheckItemMappingCount method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int GetCheckItemMappingCount(ref PutCheckItemMappingEditIP ip, ref PutCheckItemMappingEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutCheckItemMappingEditBL bl = new PutCheckItemMappingEditBL(ref dbc);
                rc = bl.GetCheckItemMappingCount(ref ip, ref op);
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
        /// Calling GetCheckItemMappingInfo method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int GetCheckItemMappingInfo(ref GetCheckItemMappingInfoIP ip, ref GetCheckItemMappingInfoOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetCheckItemMappingInfoBL bl = new GetCheckItemMappingInfoBL(ref dbc);
                rc = bl.GetCheckItemMappingInfo(ref ip, ref op);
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
        /// Calling GetCheckItemMergeValidate method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int GetCheckItemMergeValidate(ref PutCheckItemMappingEditIP ip, ref PutCheckItemMappingEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutCheckItemMappingEditBL bl = new PutCheckItemMappingEditBL(ref dbc);
                rc = bl.GetCheckItemMergeValidate(ref ip, ref op);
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
        public int PutCheckItemMerge(ref PutCheckItemMappingEditIP ip, ref PutCheckItemMappingEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutCheckItemMappingEditBL bl = new PutCheckItemMappingEditBL(ref dbc);
                rc = bl.PutCheckItemMerge(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int GetTypeMasterData(ref GetCheckItemMappingDetailIP ip, ref GetSuffixMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetCheckItemMappingDetailBL bl = new GetCheckItemMappingDetailBL(ref dbc);
                rc = bl.GetTypeMasterData(ref ip, ref op);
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
        /// Calling PutCheckItemDelete method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutCheckItemDelete(ref PutCheckItemMappingEditIP ip, ref PutCheckItemMappingEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutCheckItemMappingEditBL bl = new PutCheckItemMappingEditBL(ref dbc);
                rc = bl.PutCheckItemDelete(ref ip, ref op);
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
        /// Calling GetCheckMappingSheet method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int GetCheckMappingSheet(ref GetCheckMappingSheetIP ip, ref GetCheckMappingSheetOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetCheckMappingSheetBL bl = new GetCheckMappingSheetBL(ref dbc);
                rc = bl.GetCheckMappingSheet(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int GetCheckItemViewHistory(ref GetCheckItemViewHistoryIP ip, ref GetCheckItemViewHistoryOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetCheckItemViewHistoryBL bl = new GetCheckItemViewHistoryBL(ref dbc);
                rc = bl.GetCheckItemViewHistory(ref ip, ref op);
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
