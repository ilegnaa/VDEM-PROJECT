using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.CheckItemGroupAndAbnormalCondition;
using VDEM.Lib.Interface.CheckItemGroupAndAbnormalCondition;

namespace VDEM.Lib.BusinessLogic.CheckItemGroupAndAbnormalCondition
{
    /// <summary>
    /// Common class declared for all business logics related to Company Master
    /// </summary>
    public class CheckItemGroupAndAbnormalConMainBL
    {
        private int rc;
        private DBConnection dbc;

        public CheckItemGroupAndAbnormalConMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetCheckItemGroupAndAbnormalMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int GetCheckItemGroupAndAbnormalMaster(ref GetCheckItemGroupAndAbnormalMasterIP ip, ref GetCheckItemGroupAndAbnormalMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetCheckItemGroupAndAbnormalConMasterBL bl = new GetCheckItemGroupAndAbnormalConMasterBL(ref dbc);
                rc = bl.GetCheckItemGroupAndAbnormalConMaster(ref ip, ref op);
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
        /// Calling GetCheckItemGroupAndAbnormalConDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int GetCheckItemGroupAndAbnormalConDetail(ref GetCheckItemGroupAndAbnormalConDetailIP ip, ref GetCheckItemGroupAndAbnormalConDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetCheckItemGroupAndAbnormalConDetailBL bl = new GetCheckItemGroupAndAbnormalConDetailBL(ref dbc);
                rc = bl.GetCheckItemGroupAndAbnormalConDetail(ref ip, ref op);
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
        /// Calling PutCheckItemGroupAndAbnormalConNew method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutCheckItemGroupAndAbnormalConNew(ref PutCheckItemGroupAndAbnormalConNewIP ip, ref PutCheckItemGroupAndAbnormalConNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutCheckItemGroupAndAbnormalConNewBL bl = new PutCheckItemGroupAndAbnormalConNewBL(ref dbc);
                rc = bl.PutCheckItemGroupAndAbnormalConNew(ref ip, ref op);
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
        /// Calling PutCheckItemGroupAndAbnormalConNew method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutCheckItemGroupAndAbnormalConEdit(ref PutCheckItemGroupAndAbnormalConEditIP ip, ref PutCheckItemGroupAndAbnormalConEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutCheckItemGroupAndAbnormalConEditBL bl = new PutCheckItemGroupAndAbnormalConEditBL(ref dbc);
                rc = bl.PutCheckItemGroupAndAbnormalConEdit(ref ip, ref op);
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
