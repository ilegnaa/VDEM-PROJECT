using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.HenkathenConditionMaster;
using VDEM.Lib.Interface.HenkathenConditionMaster;

namespace VDEM.Lib.BusinessLogic.HenkathenConditionMaster
{
    /// <summary>
    /// Common class declared for all business logics related to Henkathen Condition Master
    /// </summary>
    public class HenkathenConditionMasterMainBL
    {
        private int rc;
        private DBConnection dbc;

        public HenkathenConditionMasterMainBL()
        {

        }

        /// <summary>
        /// Calling GetHenkathenConditionMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Henkathen Condition master data</returns>
        public int GetHenkathenConditionMaster(ref GetHenkathenConditionMasterIP ip, ref GetHenkathenConditionMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetHenkathenConditionMasterBL bl = new GetHenkathenConditionMasterBL(ref dbc);
                rc = bl.GetHenkathenConditionMaster(ref ip, ref op);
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
        /// Calling GetHenkathenConditionList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Henkathen Main master data</returns>
        public int GetHenkathenConditionList(ref GetHenkathenConditionListIP ip, ref GetHenkathenConditionListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetHenkathenConditionListBL bl = new GetHenkathenConditionListBL(ref dbc);
                rc = bl.GetHenkathenConditionList(ref ip, ref op);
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
        /// Calling GetHenkathenConditionDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Henkathen Condition master data</returns>
        public int GetHenkathenConditionDetail(ref GetHenkathenConditionDetailIP ip, ref GetHenkathenConditionDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetHenkathenConditionDetailBL bl = new GetHenkathenConditionDetailBL(ref dbc);
                rc = bl.GetHenkathenCOnditionDetail(ref ip, ref op);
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
        /// Calling PutHenkathenConditionNew method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutHenkathenConditionNew(ref PutHenkathenConditionNewIP ip, ref PutHenkathenConditionNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutHenkathenConditionNewBL bl = new PutHenkathenConditionNewBL(ref dbc);
                rc = bl.PutHenkathenConditionNew(ref ip, ref op);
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
        /// Calling PutHenkathenConditionEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutHenkathenConditionEdit(ref PutHenkathenConditionEditIP ip, ref PutHenkathenConditionEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutHenkathenConditionEditBL bl = new PutHenkathenConditionEditBL(ref dbc);
                rc = bl.PutHenkathenConditionEdit(ref ip, ref op);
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
