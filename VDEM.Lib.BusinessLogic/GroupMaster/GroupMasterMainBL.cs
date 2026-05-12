using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.GroupMaster;
using VDEM.Lib.Interface.GroupMaster;

namespace VDEM.Lib.BusinessLogic.GroupMaster
{
    /// <summary>
    /// Common class declared for all business logics related to Group Master
    /// </summary>
    public class GroupMasterMainBL
    {
        private int rc;
        private DBConnection dbc;

        public GroupMasterMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetGroupMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Group & company master data</returns>
        public int GetGroupMaster(ref GetGroupMasterIP ip, ref GetGroupMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetGroupMasterBL bl = new GetGroupMasterBL(ref dbc);
                rc = bl.GetGroupMaster(ref ip, ref op);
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
        /// Calling GetGroupList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Group master data</returns>
        public int GetGroupList(ref GetGroupListIP ip, ref GetGroupListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetGroupListBL bl = new GetGroupListBL(ref dbc);
                rc = bl.GetGroupList(ref ip, ref op);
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
        /// Calling GetGroupDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Group master data</returns>
        public int GetGroupDetail(ref GetGroupDetailIP ip, ref GetGroupDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetGroupDetailBL bl = new GetGroupDetailBL(ref dbc);
                rc = bl.GetGroupDetail(ref ip, ref op);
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
        /// Calling PutGroupNew method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutGroupNew(ref PutGroupNewIP ip, ref PutGroupNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutGroupNewBL bl = new PutGroupNewBL(ref dbc);
                rc = bl.PutGroupNew(ref ip, ref op);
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
        /// Calling PutGroupEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutGroupEdit(ref PutGroupEditIP ip, ref PutGroupEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutGroupEditBL bl = new PutGroupEditBL(ref dbc);
                rc = bl.PutGroupEdit(ref ip, ref op);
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
