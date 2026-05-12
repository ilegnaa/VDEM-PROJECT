using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.SuffixMaster;
using VDEM.Lib.Interface.SuffixMaster;

namespace VDEM.Lib.BusinessLogic.SuffixMaster
{
    /// <summary>
    /// Common class declared for all business logics related to Suffix Master
    /// </summary>
    public class SuffixMasterMainBL
    {
        private int rc;
        private DBConnection dbc;

        public SuffixMasterMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetSuffixMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Suffix & company master data</returns>
        public int GetSuffixMaster(ref GetSuffixMasterIP ip, ref GetSuffixMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetSuffixMasterBL bl = new GetSuffixMasterBL(ref dbc);
                rc = bl.GetSuffixMaster(ref ip, ref op);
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
        /// Calling GetSuffixList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Suffix master data</returns>
        public int GetSuffixList(ref GetSuffixListIP ip, ref GetSuffixListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetSuffixListBL bl = new GetSuffixListBL(ref dbc);
                rc = bl.GetSuffixList(ref ip, ref op);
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
        /// Calling GetSuffixDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Suffix master data</returns>
        public int GetSuffixDetail(ref GetSuffixDetailIP ip, ref GetSuffixDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetSuffixDetailBL bl = new GetSuffixDetailBL(ref dbc);
                rc = bl.GetSuffixDetail(ref ip, ref op);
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
        /// Calling PutSuffixNew method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutSuffixNew(ref PutSuffixNewIP ip, ref PutSuffixNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutSuffixNewBL bl = new PutSuffixNewBL(ref dbc);
                rc = bl.PutSuffixNew(ref ip, ref op);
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
        /// Calling PutSuffixEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutSuffixEdit(ref PutSuffixEditIP ip, ref PutSuffixEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutSuffixEditBL bl = new PutSuffixEditBL(ref dbc);
                rc = bl.PutSuffixEdit(ref ip, ref op);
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
        /// Calling PutSuffixList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutSuffixList(ref PutSuffixListIP ip, ref PutSuffixListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutSuffixListBL bl = new PutSuffixListBL(ref dbc);
                rc = bl.PutSuffixList(ref ip, ref op);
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
