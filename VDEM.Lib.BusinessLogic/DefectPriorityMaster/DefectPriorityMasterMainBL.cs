using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.DefectPriorityMaster;
using VDEM.Lib.Interface.DefectPriorityMaster;

namespace VDEM.Lib.BusinessLogic.DefectPriorityMaster
{
    /// <summary>
    /// Common class declared for all business logics related to Plant Master
    /// </summary>
    public class DefectPriorityMasterMainBL
    {
        private int rc;
        private DBConnection dbc;

        public DefectPriorityMasterMainBL()
        {

        }

        /// <summary>
        /// Calling DefectPriorityMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing DefectPriority master data</returns>
        public int GetDefectPriorityMaster(ref GetDefectPriorityMasterIP ip, ref GetDefectPriorityMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetDefectPriorityMasterBL bl = new GetDefectPriorityMasterBL(ref dbc);
                rc = bl.GetDefectPriorityMaster(ref ip, ref op);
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
        /// Calling GetDefectPriorityList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing GetDefectPriorityList master data</returns>
        public int GetDefectPriorityList(ref GetDefectPriorityListIP ip, ref GetDefectPriorityListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetDefectPriorityListBL bl = new GetDefectPriorityListBL(ref dbc);
                rc = bl.GetDefectPriorityList(ref ip, ref op);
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
        /// Calling GetPlantDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing DefectPriority master data</returns>
        public int GetDefectPriorityDetail(ref GetDefectPriorityDetailIP ip, ref GetDefectPriorityDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetDefectPriorityDetailBL bl = new GetDefectPriorityDetailBL(ref dbc);
                rc = bl.GetDefectPriorityDetail(ref ip, ref op);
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
        /// Calling PutDefectPriorityNew method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutDefectPriorityNew(ref PutDefectPriorityNewIP ip, ref PutDefectPriorityNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutDefectPriorityNewBL bl = new PutDefectPriorityNewBL(ref dbc);
                rc = bl.PutDefectPriorityNew(ref ip, ref op);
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
        /// Calling PutDefectPriorityEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutDefectPriorityEdit(ref PutDefectPriorityEditIP ip, ref PutDefectPriorityEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutDefectPriorityEditBL bl = new PutDefectPriorityEditBL(ref dbc);
                rc = bl.PutDefectPriorityEdit(ref ip, ref op);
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
