using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.LinePitchMaster;
using VDEM.Lib.Interface.LinePitchMaster;

namespace VDEM.Lib.BusinessLogic.LinePitchMaster
{
    /// <summary>
    /// Common class declared for all business logics related to LinePitch Master
    /// </summary>
    public class LinePitchMasterMainBL
    {
        private int rc;
        private DBConnection dbc;

        public LinePitchMasterMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetLinePitchMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing LinePitch & company master data</returns>
        public int GetLinePitchMaster(ref GetLinePitchMasterIP ip, ref GetLinePitchMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetLinePitchMasterBL bl = new GetLinePitchMasterBL(ref dbc);
                rc = bl.GetLinePitchMaster(ref ip, ref op);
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
        /// Calling GetLinePitchList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing LinePitch master data</returns>
        public int GetLinePitchList(ref GetLinePitchListIP ip, ref GetLinePitchListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetLinePitchListBL bl = new GetLinePitchListBL(ref dbc);
                rc = bl.GetLinePitchList(ref ip, ref op);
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
        /// Calling GetLinePitchDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing LinePitch master data</returns>
        public int GetLinePitchDetail(ref GetLinePitchDetailIP ip, ref GetLinePitchDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetLinePitchDetailBL bl = new GetLinePitchDetailBL(ref dbc);
                rc = bl.GetLinePitchDetail(ref ip, ref op);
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
        /// Calling PutLinePitchNew method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutLinePitchNew(ref PutLinePitchNewIP ip, ref PutLinePitchNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutLinePitchNewBL bl = new PutLinePitchNewBL(ref dbc);
                rc = bl.PutLinePitchNew(ref ip, ref op);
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
        /// Calling PutLinePitchEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutLinePitchEdit(ref PutLinePitchEditIP ip, ref PutLinePitchEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutLinePitchEditBL bl = new PutLinePitchEditBL(ref dbc);
                rc = bl.PutLinePitchEdit(ref ip, ref op);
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
