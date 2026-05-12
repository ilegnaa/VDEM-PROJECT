using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.MfgProcessCategory;
using VDEM.Lib.Interface.MfgProcessCategory;

namespace VDEM.Lib.BusinessLogic.MfgProcessCategory
{
    /// <summary>
    /// Common class declared for all business logics related to Plant Master
    /// </summary>
    public class MfgProcessCatMainBL
    {
        private int rc;
        private DBConnection dbc;

        public MfgProcessCatMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetPlantMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Plant & company master data</returns>
        public int GetMfgProcessCatMaster(ref GetMfgProcessCatMasterIP ip, ref GetMfgProcessCatMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetMfgProcessCatMasterBL bl = new GetMfgProcessCatMasterBL(ref dbc);
                rc = bl.GetMfgProcessCatMaster(ref ip, ref op);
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
        /// Calling GetPlantList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Plant master data</returns>
        public int GetMfgProcessCatList(ref GetMfgProcessCatListIP ip, ref GetMfgProcessCatListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetMfgProcessCatListBL bl = new GetMfgProcessCatListBL(ref dbc);
                rc = bl.GetMfgProcessCatList(ref ip, ref op);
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
        /// <returns>Object containing Plant master data</returns>
        public int GetMfgProcessCatDetail(ref GetMfgProcessCatDetailIP ip, ref GetMfgProcessCatDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetMfgProcessCatDetailBL bl = new GetMfgProcessCatDetailBL(ref dbc);
                rc = bl.GetMfgProcessCatDetail(ref ip, ref op);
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
        /// Calling PutPlantNew method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutMfgProcessCatNew(ref PutMfgProcessCatNewIP ip, ref PutMfgProcessCatNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutMfgProcessCatNewBL bl = new PutMfgProcessCatNewBL(ref dbc);
                rc = bl.PutMfgProcessCatNew(ref ip, ref op);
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
        /// Calling PutPlantEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutMfgProcessCatEdit(ref PutMfgProcessCatEditIP ip, ref PutMfgProcessCatEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutMfgProcessCatEditBL bl = new PutMfgProcessCatEditBL(ref dbc);
                rc = bl.PutMfgProcessCatEdit(ref ip, ref op);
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
        /// Calling PutInspCheckItemEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int GetMfgProcessCatListForDownload(ref GetMfgProcessCatListIP ip, ref GetMfgProcessCatListForDownloadOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetMfgProcessCatListForDownloadBL bl = new GetMfgProcessCatListForDownloadBL(ref dbc);
                rc = bl.GetMfgProcessCatListForDownload(ref ip, ref op);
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
