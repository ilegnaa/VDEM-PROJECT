using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.ModelColorMaster;
using VDEM.Lib.Interface.ModelColorMaster;

namespace VDEM.Lib.BusinessLogic.ModelColorMaster
{
    /// <summary>
    /// Common class declared for all business logics related to Area Master
    /// </summary>
    public class ModelColorMasterMainBL
    {
        private int rc;
        private DBConnection dbc;

        public ModelColorMasterMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetModelColorMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing model color master data</returns>
        public int GetModelColorMaster(ref GetModelColorMasterIP ip, ref GetModelColorMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetModelColorMasterBL bl = new GetModelColorMasterBL(ref dbc);
                rc = bl.GetModelColorMaster(ref ip, ref op);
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
        /// Calling GetModelColorList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing model color master data</returns>
        public int GetModelColorList(ref GetModelColorListIP ip, ref GetModelColorListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetModelColorListBL bl = new GetModelColorListBL(ref dbc);
                rc = bl.GetModelColorList(ref ip, ref op);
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
        /// Calling GetModelColorDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing model color master data</returns>
        public int GetModelColorDetail(ref GetModelColorDetailIP ip, ref GetModelColorDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetModelColorDetailBL bl = new GetModelColorDetailBL(ref dbc);
                rc = bl.GetModelColorDetail(ref ip, ref op);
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
        /// Calling PutModelColorNew method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutModelColorNew(ref PutModelColorNewIP ip, ref PutModelColorNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutModelColorNewBL bl = new PutModelColorNewBL(ref dbc);
                rc = bl.PutModelColorNew(ref ip, ref op);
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
        /// Calling PutModelColorEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutModelColorEdit(ref PutModelColorEditIP ip, ref PutModelColorEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutModelColorEditBL bl = new PutModelColorEditBL(ref dbc);
                rc = bl.PutModelColorEdit(ref ip, ref op);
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
        /// Calling PutModelColorList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutModelColorList(ref PutModelColorListIP ip, ref PutModelColorListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutModelColorListBL bl = new PutModelColorListBL(ref dbc);
                rc = bl.PutModelColorList(ref ip, ref op);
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
        /// Calling PutModelColorAddEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutModelColorAddEdit(ref PutModelColorAddEditIP ip, ref PutModelColorAddEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutModelColorAddEditBL bl = new PutModelColorAddEditBL(ref dbc);
                rc = bl.PutModelColorAddEdit(ref ip, ref op);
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
        /// Calling GetModalColorBasedonCon method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int GetModalColorBasedonCon(ref GetModalColorBasedonConIP ip, ref GetModalColorBasedonConOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetModalColorBasedonConBL bl = new GetModalColorBasedonConBL(ref dbc);
                rc = bl.GetModalColorBasedonCon(ref ip, ref op);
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
        /// Calling GetModalColorDelete method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int GetModalColorDelete(ref GetModalColorDeleteIP ip, ref GetModalColorDeleteOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetModalColorDeleteBL bl = new GetModalColorDeleteBL(ref dbc);
                rc = bl.GetModalColorDelete(ref ip, ref op);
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
