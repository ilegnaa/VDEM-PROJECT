using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.SpecElementMaster;
using VDEM.Lib.Interface.SpecElementMaster;

namespace VDEM.Lib.BusinessLogic.SpecElementMaster
{
    /// <summary>
    /// Common class declared for all business logics related to Spec Element Master
    /// </summary>
    public class SpecElementMasterMainBL
    {
        private int rc;
        private DBConnection dbc;

        public SpecElementMasterMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetSpecElementMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Spec Element master data</returns>
        public int GetSpecElementMaster(ref GetSpecElementMasterIP ip, ref GetSpecElementMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetSpecElementMasterBL bl = new GetSpecElementMasterBL(ref dbc);
                rc = bl.GetSpecElementMaster(ref ip, ref op);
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
        /// Calling GetSpecElementList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Spec Element master data</returns>
        public int GetSpecElementList(ref GetSpecElementListIP ip, ref GetSpecElementListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetSpecElementListBL bl = new GetSpecElementListBL(ref dbc);
                rc = bl.GetSpecElementList(ref ip, ref op);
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
        /// Calling GetSpecElementDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Spec Element master data</returns>
        public int GetSpecElementDetail(ref GetSpecElementDetailIP ip, ref GetSpecElementDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetSpecElementDetailBL bl = new GetSpecElementDetailBL(ref dbc);
                rc = bl.GetSpecElementDetail(ref ip, ref op);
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
        /// Calling PutSpecElementNew method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutSpecElementNew(ref PutSpecElementNewIP ip, ref PutSpecElementNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutSpecElementNewBL bl = new PutSpecElementNewBL(ref dbc);
                rc = bl.PutSpecElementNew(ref ip, ref op);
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
        /// Calling PutSpecElementEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutSpecElementEdit(ref PutSpecElementEditIP ip, ref PutSpecElementEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutSpecElementEditBL bl = new PutSpecElementEditBL(ref dbc);
                rc = bl.PutSpecElementEdit(ref ip, ref op);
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
