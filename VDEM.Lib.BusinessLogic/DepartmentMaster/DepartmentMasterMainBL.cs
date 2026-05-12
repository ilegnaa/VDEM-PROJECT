using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.DepartmentMaster;
using VDEM.Lib.Interface.DepartmentMaster;

namespace VDEM.Lib.BusinessLogic.DepartmentMaster
{
    /// <summary>
    /// Common class declared for all business logics related to Department Master
    /// </summary>
    public class DepartmentMasterMainBL
    {
        private int rc;
        private DBConnection dbc;

        public DepartmentMasterMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetDepartmentMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Department & company master data</returns>
        public int GetDepartmentMaster(ref GetDepartmentMasterIP ip, ref GetDepartmentMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetDepartmentMasterBL bl = new GetDepartmentMasterBL(ref dbc);
                rc = bl.GetDepartmentMaster(ref ip, ref op);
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
        /// Calling GetDepartmentList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Department master data</returns>
        public int GetDepartmentList(ref GetDepartmentListIP ip, ref GetDepartmentListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetDepartmentListBL bl = new GetDepartmentListBL(ref dbc);
                rc = bl.GetDepartmentList(ref ip, ref op);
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
        /// Calling GetDepartmentDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Department master data</returns>
        public int GetDepartmentDetail(ref GetDepartmentDetailIP ip, ref GetDepartmentDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetDepartmentDetailBL bl = new GetDepartmentDetailBL(ref dbc);
                rc = bl.GetDepartmentDetail(ref ip, ref op);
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
        /// Calling PutDepartmentNew method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutDepartmentNew(ref PutDepartmentNewIP ip, ref PutDepartmentNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutDepartmentNewBL bl = new PutDepartmentNewBL(ref dbc);
                rc = bl.PutDepartmentNew(ref ip, ref op);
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
        /// Calling PutDepartmentEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutDepartmentEdit(ref PutDepartmentEditIP ip, ref PutDepartmentEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutDepartmentEditBL bl = new PutDepartmentEditBL(ref dbc);
                rc = bl.PutDepartmentEdit(ref ip, ref op);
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
