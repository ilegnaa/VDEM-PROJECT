using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.DefinedHenkathenMaster;
using VDEM.Lib.Interface.DefinedHenkathenMaster;

namespace VDEM.Lib.BusinessLogic.DefinedHenkathenMaster
{
    /// <summary>
    /// Common class declared for all business logics related to Defined Henkathen Master
    /// </summary>
    public class DefinedHenkathenMasterMainBL
    {
        private int rc;
        private DBConnection dbc;

        public DefinedHenkathenMasterMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetDefinedHenkathenMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Defined Henkathen master data</returns>
        public int GetDefinedHenkathenMaster(ref GetDefinedHenkathenMasterIP ip, ref GetDefinedHenkathenMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetDefinedHenkathenMasterBL bl = new GetDefinedHenkathenMasterBL(ref dbc);
                rc = bl.GetDefinedHenkathenMaster(ref ip, ref op);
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
        /// Calling GetDefinedHenkathenList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Defined Henkathen master data</returns>
        public int GetDefinedHenkathenList(ref GetDefinedHenkathenListIP ip, ref GetDefinedHenkathenListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetDefinedHenkathenListBL bl = new GetDefinedHenkathenListBL(ref dbc);
                rc = bl.GetDefinedHenkathenList(ref ip, ref op);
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
        /// Calling GetDefinedHenkathenDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Defined Henkathen master data</returns>
        public int GetDefinedHenkathenDetail(ref GetDefinedHenkathenDetailIP ip, ref GetDefinedHenkathenDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetDefinedHenkathenDetailBL bl = new GetDefinedHenkathenDetailBL(ref dbc);
                rc = bl.GetDefinedHenkathenDetail(ref ip, ref op);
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
        /// Calling PutDefinedHenkathenNew method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutDefinedHenkathenNew(ref PutDefinedHenkathenNewIP ip, ref PutDefinedHenkathenNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutDefinedHenkathenNewBL bl = new PutDefinedHenkathenNewBL(ref dbc);
                rc = bl.PutDefinedHenkathenNew(ref ip, ref op);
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
        /// Calling PutDefinedHenkathenEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutDefinedHenkathenEdit(ref PutDefinedHenkathenEditIP ip, ref PutDefinedHenkathenEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutDefinedHenkathenEditBL bl = new PutDefinedHenkathenEditBL(ref dbc);
                rc = bl.PutDefinedHenkathenEdit(ref ip, ref op);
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
