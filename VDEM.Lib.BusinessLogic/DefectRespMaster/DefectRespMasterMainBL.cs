using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.DefectRespMaster;
using VDEM.Lib.Interface.DefectRespMaster;

namespace VDEM.Lib.BusinessLogic.DefectRespMaster
{
    /// <summary>
    /// Common class declared for all business logics related to DefectResp Master
    /// </summary>
    public class DefectRespMasterMainBL
    {
        private int rc;
        private DBConnection dbc;

        public DefectRespMasterMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetDefectRespMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing DefectResp & company master data</returns>
        public int GetDefectRespMaster(ref GetDefectRespMasterIP ip, ref GetDefectRespMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetDefectRespMasterBL bl = new GetDefectRespMasterBL(ref dbc);
                rc = bl.GetDefectRespMaster(ref ip, ref op);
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
        /// Calling GetDefectRespList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing DefectResp master data</returns>
        public int GetDefectRespList(ref GetDefectRespListIP ip, ref GetDefectRespListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetDefectRespListBL bl = new GetDefectRespListBL(ref dbc);
                rc = bl.GetDefectRespList(ref ip, ref op);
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
        /// Calling GetDefectRespDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing DefectResp master data</returns>
        public int GetDefectRespDetail(ref GetDefectRespDetailIP ip, ref GetDefectRespDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetDefectRespDetailBL bl = new GetDefectRespDetailBL(ref dbc);
                rc = bl.GetDefectRespDetail(ref ip, ref op);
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
        /// Calling PutDefectRespNew method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutDefectRespNew(ref PutDefectRespNewIP ip, ref PutDefectRespNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutDefectRespNewBL bl = new PutDefectRespNewBL(ref dbc);
                rc = bl.PutDefectRespNew(ref ip, ref op);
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
        /// Calling PutDefectRespEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutDefectRespEdit(ref PutDefectRespEditIP ip, ref PutDefectRespEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutDefectRespEditBL bl = new PutDefectRespEditBL(ref dbc);
                rc = bl.PutDefectRespEdit(ref ip, ref op);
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
