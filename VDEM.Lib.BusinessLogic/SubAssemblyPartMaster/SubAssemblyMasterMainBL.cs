using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.SubAssemblyMaster;
using VDEM.Lib.Interface.SubAssemblyMaster;
namespace VDEM.Lib.BusinessLogic.SubAssemblyMaster
{
    /// <summary>
    /// Common class declared for all business logics related to Line Master
    /// </summary>
    public class SubAssemblyMasterMainBL
    {
        private int rc;
        private DBConnection dbc;

        public SubAssemblyMasterMainBL()
        {

        }

        /// <summary>
        /// Calling GetSubAssemblyMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Line & company master data</returns>
        public int GetSubAssemblyMaster(ref GetSubAssemblyMasterIP ip, ref GetSubAssemblyMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetSubAssemblyMasterBL bl = new GetSubAssemblyMasterBL(ref dbc);
                rc = bl.GetSubAssemblyMaster(ref ip, ref op);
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
        /// Calling GetSubAssemblyList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Line master data</returns>
        public int GetSubAssemblyList(ref GetSubAssemblyListIP ip, ref GetSubAssemblyListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetSubAssemblyListBL bl = new GetSubAssemblyListBL(ref dbc);
                rc = bl.GetSubAssemblyList(ref ip, ref op);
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
        /// Calling GetSubAssemblyDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Line master data</returns>
        public int GetSubAssemblyDetail(ref GetSubAssemblyDetailIP ip, ref GetSubAssemblyDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetSubAssemblyDetailBL bl = new GetSubAssemblyDetailBL(ref dbc);
                rc = bl.GetSubAssemblyDetail(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int PutSubAssemblyNew(ref PutSubAssemblyNewIP ip, ref PutSubAssemblyNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutSubAssemblyNewBL bl = new PutSubAssemblyNewBL(ref dbc);
                rc = bl.PutSubAssemblyNew(ref ip, ref op);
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
        /// Calling PutSubAssemblyEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutSubAssemblyEdit(ref PutSubAssemblyEditIP ip, ref PutSubAssemblyEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutSubAssemblyEditBL bl = new PutSubAssemblyEditBL(ref dbc);
                rc = bl.PutSubAssemblyEdit(ref ip, ref op);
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
        /// Calling GetDisplayOrderMapDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int GetDisplayOrderMapDetail(ref GetDisplayOrderMapDetailIP ip, ref GetDisplayOrderMapDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetDisplayOrderMapDetailBL bl = new GetDisplayOrderMapDetailBL(ref dbc);
                rc = bl.GetDisplayOrderMapDetail(ref ip, ref op);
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
        /// Calling PutDislayOrderMapNew method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutDislayOrderMapNew(ref PutDislayOrderMapNewIP ip, ref PutDislayOrderMapNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutDislayOrderMapNewBL bl = new PutDislayOrderMapNewBL(ref dbc);
                rc = bl.PutDislayOrderMapNew(ref ip, ref op);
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