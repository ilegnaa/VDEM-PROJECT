using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.DefectRankMaster;
using VDEM.Lib.Interface.DefectRankMaster;

namespace VDEM.Lib.BusinessLogic.DefectRankMaster
{
    /// <summary>
    /// Common class declared for all business logics related to DefectRank Master
    /// </summary>
    public class DefectRankMasterMainBL
    {
        private int rc;
        private DBConnection dbc;

        public DefectRankMasterMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetDefectRankMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing DefectRank & company master data</returns>
        public int GetDefectRankMaster(ref GetDefectRankMasterIP ip, ref GetDefectRankMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetDefectRankMasterBL bl = new GetDefectRankMasterBL(ref dbc);
                rc = bl.GetDefectRankMaster(ref ip, ref op);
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
        /// Calling GetDefectRankList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing DefectRank master data</returns>
        public int GetDefectRankList(ref GetDefectRankListIP ip, ref GetDefectRankListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetDefectRankListBL bl = new GetDefectRankListBL(ref dbc);
                rc = bl.GetDefectRankList(ref ip, ref op);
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
        /// Calling GetDefectRankDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing DefectRank master data</returns>
        public int GetDefectRankDetail(ref GetDefectRankDetailIP ip, ref GetDefectRankDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetDefectRankDetailBL bl = new GetDefectRankDetailBL(ref dbc);
                rc = bl.GetDefectRankDetail(ref ip, ref op);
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
        /// Calling PutDefectRankNew method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutDefectRankNew(ref PutDefectRankNewIP ip, ref PutDefectRankNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutDefectRankNewBL bl = new PutDefectRankNewBL(ref dbc);
                rc = bl.PutDefectRankNew(ref ip, ref op);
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
        /// Calling PutDefectRankEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutDefectRankEdit(ref PutDefectRankEditIP ip, ref PutDefectRankEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutDefectRankEditBL bl = new PutDefectRankEditBL(ref dbc);
                rc = bl.PutDefectRankEdit(ref ip, ref op);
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
