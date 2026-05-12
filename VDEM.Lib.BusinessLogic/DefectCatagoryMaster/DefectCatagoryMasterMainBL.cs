using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.DefectCatagoryMaster;
using VDEM.Lib.Interface.DefectCatagoryMaster;

namespace VDEM.Lib.BusinessLogic.DefectCatagoryMaster
{
    /// <summary>
    /// Common class declared for all business logics related to DefectCatagory Master
    /// </summary>
    public class DefectCatagoryMasterMainBL
    {
        private int rc;
        private DBConnection dbc;

        public DefectCatagoryMasterMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetDefectCatagoryMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing DefectCatagory & company master data</returns>
        public int GetDefectCatagoryMaster(ref GetDefectCatagoryMasterIP ip, ref GetDefectCatagoryMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetDefectCatagoryMasterBL bl = new GetDefectCatagoryMasterBL(ref dbc);
                rc = bl.GetDefectCatagoryMaster(ref ip, ref op);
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
        /// Calling GetDefectCatagoryList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing DefectCatagory master data</returns>
        public int GetDefectCatagoryList(ref GetDefectCatagoryListIP ip, ref GetDefectCatagoryListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetDefectCatagoryListBL bl = new GetDefectCatagoryListBL(ref dbc);
                rc = bl.GetDefectCatagoryList(ref ip, ref op);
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
        /// Calling GetDefectCatagoryDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing DefectCatagory master data</returns>
        public int GetDefectCatagoryDetail(ref GetDefectCatagoryDetailIP ip, ref GetDefectCatagoryDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetDefectCatagoryDetailBL bl = new GetDefectCatagoryDetailBL(ref dbc);
                rc = bl.GetDefectCatagoryDetail(ref ip, ref op);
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
        /// Calling PutDefectCatagoryNew method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutDefectCatagoryNew(ref PutDefectCatagoryNewIP ip, ref PutDefectCatagoryNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutDefectCatagoryNewBL bl = new PutDefectCatagoryNewBL(ref dbc);
                rc = bl.PutDefectCatagoryNew(ref ip, ref op);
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
        /// Calling PutDefectCatagoryEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutDefectCatagoryEdit(ref PutDefectCatagoryEditIP ip, ref PutDefectCatagoryEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutDefectCatagoryEditBL bl = new PutDefectCatagoryEditBL(ref dbc);
                rc = bl.PutDefectCatagoryEdit(ref ip, ref op);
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
