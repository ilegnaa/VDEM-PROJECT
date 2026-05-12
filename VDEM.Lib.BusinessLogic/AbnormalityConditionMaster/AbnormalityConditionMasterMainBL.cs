using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.AbnormalityConditionMaster;
using VDEM.Lib.Interface.AbnormalityConditionMaster;

namespace VDEM.Lib.BusinessLogic.AbnormalityConditionMaster
{
    /// <summary>
    /// Common class declared for all business logics related to Abnormality Group Master
    /// </summary>
    public class AbnormalityConditionMasterMainBL
    {
        private int rc;
        private DBConnection dbc;

        public AbnormalityConditionMasterMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetAbnormalityConditionMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Abnormality condition master data</returns>
        public int GetAbnormalityConditionMaster(ref GetAbnormalityConditionMasterIP ip, ref GetAbnormalityConditionMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetAbnormalityConditionMasterBL bl = new GetAbnormalityConditionMasterBL(ref dbc);
                rc = bl.GetAbnormalityConditionMaster(ref ip, ref op);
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
        /// Calling GetAbnormalityConditionList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Abnormality condition master data</returns>
        public int GetAbnormalityConditionList(ref GetAbnormalityConditionListIP ip, ref GetAbnormalityConditionListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetAbnormalityConditionListBL bl = new GetAbnormalityConditionListBL(ref dbc);
                rc = bl.GetAbnormalityConditionList(ref ip, ref op);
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
        /// Calling GetAbnormalityConditionDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Abnormal condition master data</returns>
        public int GetAbnormalityConditionDetail(ref GetAbnormalityConditionDetailIP ip, ref GetAbnormalityConditionDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetAbnormalityConditionDetailBL bl = new GetAbnormalityConditionDetailBL(ref dbc);
                rc = bl.GetAbnormalityConditionDetail(ref ip, ref op);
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
        /// Calling PutAbnormalityConditionNew method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutAbnormalityConditionNew(ref PutAbnormalityConditionNewIP ip, ref PutAbnormalityConditionNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutAbnormalityConditionNewBL bl = new PutAbnormalityConditionNewBL(ref dbc);
                rc = bl.PutAbnormalityConditionNew(ref ip, ref op);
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
        /// Calling PutAbnormalityConditionEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutAbnormalityConditionEdit(ref PutAbnormalityConditionEditIP ip, ref PutAbnormalityConditionEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutAbnormalityConditionEditBL bl = new PutAbnormalityConditionEditBL(ref dbc);
                rc = bl.PutAbnormalityConditionEdit(ref ip, ref op);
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
