using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.TransactionWeb;
using VDEM.Lib.Interface.TransactionWeb;
using VDEM.Lib.Interface.PlantMaster;

namespace VDEM.Lib.BusinessLogic.TransactionWeb
{
    /// <summary>
    /// Common class declared for all business logics related to TransactionWeb
    /// </summary>
    public class TransactionWebMainBL
    {
        private int rc;
        private DBConnection dbc;

        public TransactionWebMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetTransactionWebMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing TransactionWeb master data</returns>
        public int GetTransactionWebMaster(ref GetTransactionWebMasterIP ip, ref GetTransactionWebMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetTransactionWebMasterBL bl = new GetTransactionWebMasterBL(ref dbc);
                rc = bl.GetTransactionWebMaster(ref ip, ref op);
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
        /// Calling GetCheckandSpecItemsList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing GetCheckandSpecItem master data</returns>
        public int GetCheckandSpecItemsList(ref GetCheckandSpecItemsListIP ip, ref GetCheckandSpecItemsListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetCheckandSpecItemsListBL bl = new GetCheckandSpecItemsListBL(ref dbc);
                rc = bl.GetCheckandSpecItemsList(ref ip, ref op);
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
        /// Calling GetTransactionWebsList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing TransactionWeb master data</returns>
        public int GetTransactionWebList(ref GetTransactionWebListIP ip, ref GetTransactionWebListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetTransactionWebListBL bl = new GetTransactionWebListBL(ref dbc);
                rc = bl.GetTransactionWebList(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int GetCheckLineEnd(ref GetTransactionWebListIP ip, ref GetTransactionWebListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetTransactionWebListBL bl = new GetTransactionWebListBL(ref dbc);
                rc = bl.GetCheckLineEnd(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int PutTransactionWebNew(ref PutTransactionWebNewIP ip, ref PutTransactionWebNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutTransactionWebNewBL bl = new PutTransactionWebNewBL(ref dbc);
                rc = bl.PutTransactionWebNew(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }


        public int PutTransactionWebEdit(ref PutTransactionWebEditIP ip, ref PutTransactionWebEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutTransactionWebEditBL bl = new PutTransactionWebEditBL(ref dbc);
                rc = bl.PutTransactionWebEdit(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int GetTransactionWebDetail(ref GetTransactionWebDetailIP ip, ref GetTransactionWebDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetTransactionWebDetailBL bl = new GetTransactionWebDetailBL(ref dbc);
                rc = bl.GetTransactionWebDetail(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int GetTransactionDefectPhoto(ref GetTransactionDefectPhotoIP ip, ref GetTransactionDefectPhotoOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetTransactionDefectPhotoBL bl = new GetTransactionDefectPhotoBL(ref dbc);
                rc = bl.GetTransactionDefectPhoto(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int GetCheckAbnormalConList(ref GetCheckAbnormalConListIP ip, ref GetCheckAbnormalConListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetCheckAbnormalConListBL bl = new GetCheckAbnormalConListBL(ref dbc);
                rc = bl.GetCheckAbnormalConList(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int GetSpecConditionItemsList(ref GetSpecConditionItemsListIP ip, ref GetSpecConditionItemsListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetSpecConditionItemsListBL bl = new GetSpecConditionItemsListBL(ref dbc);
                rc = bl.GetSpecConditionItemsList(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int PutSpecPendingInsp(ref PutSpecPendingInspIP ip, ref PutSpecPendingInspOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutSpecPendingInspBL bl = new PutSpecPendingInspBL(ref dbc);
                rc = bl.PutSpecPendingInsp(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int GetTransactionWebVehicleDetail(ref GetTransactionWebVehicleDetailIP ip, ref GetTransactionWebVehicleDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetTransactionWebVehicleDetailBL bl = new GetTransactionWebVehicleDetailBL(ref dbc);
                rc = bl.GetTransactionWebVehicleDetail(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int PutTransactionWebMultiple(ref PutTransactionWebMultipleIP ip, ref PutTransactionWebMultipleOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutTransactionWebMultipleBL bl = new PutTransactionWebMultipleBL(ref dbc);
                rc = bl.PutTransactionWebMultiple(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int GetTransactionWebListPending(ref GetTransactionWebListPendingIP ip, ref GetTransactionWebListPendingOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetTransactionWebListPendingBL bl = new GetTransactionWebListPendingBL(ref dbc);
                rc = bl.GetTransactionWebListPending(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int PutTransactionWebRevert(ref PutTransactionWebRevertIP ip, ref PutTransactionWebRevertOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutTransactionWebRevertBL bl = new PutTransactionWebRevertBL(ref dbc);
                rc = bl.PutTransactionWebRevert(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int PutTransactionValidateKaku(ref PutTransactionValidateKakuIP ip, ref PutTransactionValidateKakuOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutTransactionValidateKakuBL bl = new PutTransactionValidateKakuBL(ref dbc);
                rc = bl.PutTransactionValidateKaku(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int GetTransactionPendingProcess(ref GetTransactionWebVehicleDetailIP ip, ref GetTransactionWebVehicleDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetTransactionPendingProcessBL bl = new GetTransactionPendingProcessBL(ref dbc);
                rc = bl.GetTransactionPendingProcess(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int PutTransactionWebUpdate(ref PutTransactionWebNewIP ip, ref PutTransactionWebNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutTransactionWebNewBL bl = new PutTransactionWebNewBL(ref dbc);
                rc = bl.PutTransactionWebUpdate(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int PutTransactionWebExportUpdate(ref PutTransactionWebEditIP ip, ref PutTransactionWebEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutTransactionWebEditBL bl = new PutTransactionWebEditBL(ref dbc);
                rc = bl.PutTransactionWebExportUpdate(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int GetVehicleExportValidation(ref GetTransactionWebDetailIP ip, ref GetTransactionWebDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetVehicleExportValidationBL bl = new GetVehicleExportValidationBL(ref dbc);
                rc = bl.GetVehicleExportValidation(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int PutTransactionWebFeedToLine(ref PutTransactionWebEditIP ip, ref PutTransactionWebEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutTransactionWebEditBL bl = new PutTransactionWebEditBL(ref dbc);
                rc = bl.PutTransactionWebFeedToLine(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int GetLineEndScanDetails(ref GetLineEndScanDetailsIP ip, ref GetLineEndScanDetailsOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetLineEndScanDetailsBL bl = new GetLineEndScanDetailsBL(ref dbc);
                rc = bl.GetLineEndScanDetails(ref ip, ref op);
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
        /// Calling GetInlineRepairMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing TransactionWeb master data</returns>
        public int GetInlineRepairMaster(ref GetInlineRepairMasterIP ip, ref GetInlineRepairMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetInlineRepairMasterBL bl = new GetInlineRepairMasterBL(ref dbc);
                rc = bl.GetInlineRepairMaster(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }
        public int GetInlineRepairList(ref GetInlineRepairListIP ip, ref GetInlineRepairListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetInlineRepairListBL bl = new GetInlineRepairListBL(ref dbc);
                rc = bl.GetInlineRepairList(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int PostInlineRepairDefectData(ref PostInlineRepairDefectIP ip, ref PostInlineRepairDefectOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PostInlineRepairDefectDetailsBL bl = new PostInlineRepairDefectDetailsBL(ref dbc);
                rc = bl.InlineRepairDefectDetails(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }
        public int PutSubAssyMarriage(ref PutSubAssyMarriageNewIP ip, ref PutSubAssyMarriageNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutSubAssyMarriageBL bl = new PutSubAssyMarriageBL(ref dbc);
                rc = bl.PutSubAssyMarriage(ref ip, ref op);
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
