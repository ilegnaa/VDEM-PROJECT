using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.PlantMaster;
using VDEM.Lib.Interface.KatashikiMaster;

namespace VDEM.Lib.BusinessLogic.KatashikiMaster
{
    /// <summary>
    /// Common class declared for all business logics related to Plant Master
    /// </summary>
    public class KatashikiMasterMainBL
    {
        private int rc;
        private DBConnection dbc;

        public KatashikiMasterMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetPlantMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Plant & company master data</returns>
        public int GetKatashikiMaster(ref GetKatashikiMasterIP ip, ref GetKatashikiMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetKatashikiMasterBL bl = new GetKatashikiMasterBL(ref dbc);
                rc = bl.GetKatashikiMaster(ref ip, ref op);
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
        /// Calling GetKatashikiList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing GetKatashiki master data</returns>
        public int GetKatashikiList(ref GetKatashikiListIP ip, ref GetKatashikiListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetKatashikiListBL bl = new GetKatashikiListBL(ref dbc);
                rc = bl.GetKatashikiList(ref ip, ref op);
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
        /// Calling GetKatashikiDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Katashiki master data</returns>
        public int GetKatashikiDetail(ref GetKatashikiDetailIP ip, ref GetKatashikiDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetKatashikiDetailBL bl = new GetKatashikiDetailBL(ref dbc);
                rc = bl.GetKatashikiDetail(ref ip, ref op);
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
        /// Calling PutKatashikiNew method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutKatashikiNew(ref PutKatashikiNewIP ip, ref PutKatashikiNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutKatashikiNewBL bl = new PutKatashikiNewBL(ref dbc);
                rc = bl.PutKatashikiNew(ref ip, ref op);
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
        /// Calling PutKatashikiEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutKatashikiEdit(ref PutKatashikiEditIP ip, ref PutKatashikiEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutKatashikiEditBL bl = new PutKatashikiEditBL(ref dbc);
                rc = bl.PutKatashikiEdit(ref ip, ref op);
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
        /// Calling PutKatashikiList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutKatashikiList(ref PutKatashikiListIP ip, ref PutKatashikiListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutKatashikiListBL bl = new PutKatashikiListBL(ref dbc);
                rc = bl.PutKatashikiList(ref ip, ref op);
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
