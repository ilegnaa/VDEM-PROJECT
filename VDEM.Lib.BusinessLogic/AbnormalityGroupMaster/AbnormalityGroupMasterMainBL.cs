using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.AbnormalityGroupMaster;
using VDEM.Lib.Interface.AbnormalityGroupMaster;

namespace VDEM.Lib.BusinessLogic.AbnormalityGroupMaster
{
    /// <summary>
    /// Common class declared for all business logics related to Abnormality Group Master
    /// </summary>
    public class AbnormalityGroupMasterMainBL
    {
        private int rc;
        private DBConnection dbc;

        public AbnormalityGroupMasterMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetAbnormalityGroupMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Abnormality Group master data</returns>
        public int GetAbnormalityGroupMaster(ref GetAbnormalityGroupMasterIP ip, ref GetAbnormalityGroupMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetAbnormalityGroupMasterBL bl = new GetAbnormalityGroupMasterBL(ref dbc);
                rc = bl.GetAbnormalityGroupMaster(ref ip, ref op);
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
        /// Calling GetAbnormalityGroupList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Abnormality Group master data</returns>
        public int GetAbnormalityGroupList(ref GetAbnormalityGroupListIP ip, ref GetAbnormalityGroupListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetAbnormalityGroupListBL bl = new GetAbnormalityGroupListBL(ref dbc);
                rc = bl.GetAbnormalityGroupList(ref ip, ref op);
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
        /// Calling GetAbnormalityGroupDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Abnormal group master data</returns>
        public int GetAbnormalityGroupDetail(ref GetAbnormalityGroupDetailIP ip, ref GetAbnormalityGroupDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetAbnormalityGroupDetailBL bl = new GetAbnormalityGroupDetailBL(ref dbc);
                rc = bl.GetAbnormalityGroupDetail(ref ip, ref op);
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
        /// Calling PutAbnormalityGroupNew method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutAbnormalityGroupNew(ref PutAbnormalityGroupNewIP ip, ref PutAbnormalityGroupNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutAbnormalityGroupNewBL bl = new PutAbnormalityGroupNewBL(ref dbc);
                rc = bl.PutAbnormalityGroupNew(ref ip, ref op);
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
        /// Calling PutAbnormalityGroupEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutAbnormalityGroupEdit(ref PutAbnormalityGroupEditIP ip, ref PutAbnormalityGroupEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutAbnormalityGroupEditBL bl = new PutAbnormalityGroupEditBL(ref dbc);
                rc = bl.PutAbnormalityGroupEdit(ref ip, ref op);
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
