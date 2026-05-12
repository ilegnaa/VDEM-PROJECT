using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.QHold;
using VDEM.Lib.Interface.QHold;
using VDEM.Lib.BusinessLogic.IQPR;
using VDEM.Lib.BusinessLogic.ProcessMaster;
using VDEM.Lib.BusinessLogic.SpecCheckItemFamily;

namespace VDEM.Lib.BusinessLogic.QHold
{
    /// <summary>
    /// Common class declared for all business logics related to Company Master
    /// </summary>
    public class QholdMainBL
    {
        private int rc;
        private DBConnection dbc;

        public QholdMainBL()
        {

        }

        /// <summary>
        /// Calling GetCompanyMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing company master data</returns>
        public int GetQholdMaster(ref GetQholdMasterIP ip, ref GetQholdMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetQholdMasterBL bl = new GetQholdMasterBL(ref dbc);
                rc = bl.GetQholdMaster(ref ip, ref op);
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
        /// Calling GetIQHoldList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing model master and plant master data</returns>
        public int GetIQHoldList(ref GetIQHoldListIP ip, ref GetIQHoldListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetQHoldListBL bl = new GetQHoldListBL(ref dbc);
                rc = bl.GetIQHoldList(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int PutReasonQholdNew(ref PutReasonQholdNewIP ip, ref PutReasonQholdNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutReasonQholdNewBL bl = new PutReasonQholdNewBL(ref dbc);
                rc = bl.PutReasonQholdNew(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int GetQHoldVin(ref GetQHoldVinIP ip, ref GetQHoldVinOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetQHoldVinBL bl = new GetQHoldVinBL(ref dbc);
                rc = bl.GetQHoldVin(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int GetVinQHold(ref GetQHoldVinIP ip, ref GetQHoldVinOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetVinQHoldBL bl = new GetVinQHoldBL(ref dbc);
                rc = bl.GetVinQHold(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;

        }

        public int GetQholdSubDetail(ref GetQholdSubDetailIP ip, ref GetQholdSubDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetQholdSubDetailBL bl = new GetQholdSubDetailBL(ref dbc);
                rc = bl.GetQholdSubDetail(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int GetQholdSubList(ref GetQholdSubListIP ip, ref GetQholdSubListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetQholdSubListBL bl = new GetQholdSubListBL(ref dbc);
                rc = bl.GetQholdSubList(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int DeleteQholdVehicle(ref DeleteQholdVehicleIP ip, ref DeleteQholdVehicleOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                DeleteQholdVehicleBL bl = new DeleteQholdVehicleBL(ref dbc);
                rc = bl.DeleteQholdVehicle(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int GetQHoldLogList(ref GetQHoldLogListIP ip, ref GetQHoldLogListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetQHoldLogListBL bl = new GetQHoldLogListBL(ref dbc);
                rc = bl.GetQHoldLogList(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }
        public int PutQholdEditStatus(ref PutQholdEditStatusIP ip, ref PutQholdEditStatusOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutQholdEditStatusBL bl = new PutQholdEditStatusBL(ref dbc);
                rc = bl.PutQholdEditStatus(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }
        public int GetQHoldDefectPhoto(ref GetQHoldDefectPhotoIP ip, ref GetQHoldDefectPhotoOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetQHoldDefectPhotoBL bl = new GetQHoldDefectPhotoBL(ref dbc);
                rc = bl.GetQHoldDefectPhoto(ref ip, ref op);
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
