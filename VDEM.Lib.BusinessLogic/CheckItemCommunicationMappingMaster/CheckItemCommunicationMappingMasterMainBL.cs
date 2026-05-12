using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.CheckItemCommunicationMappingMaster;
using VDEM.Lib.Interface.CheckItemCommunicationMappingMaster;

namespace VDEM.Lib.BusinessLogic.CheckItemCommunicationMappingMaster
{
    /// <summary>
    /// Common class declared for all business logics related to Area Master
    /// </summary>
    public class CheckItemCommunicationMappingMasterMainBL
    {
        private int rc;
        private DBConnection dbc;

        public CheckItemCommunicationMappingMasterMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetCheckItemCommunicationMappingMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing model color master data</returns>
        public int GetCheckItemCommunicationMappingMaster(ref GetCheckItemCommunicationMappingMasterIP ip, ref GetCheckItemCommunicationMappingMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetCheckItemCommunicationMappingMasterBL bl = new GetCheckItemCommunicationMappingMasterBL(ref dbc);
                rc = bl.GetCheckItemCommunicationMappingMaster(ref ip, ref op);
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
        /// Calling GetCheckItemCommunicationMappingList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing model color master data</returns>
        public int GetCheckItemCommunicationMappingList(ref GetCheckItemCommunicationMappingListIP ip, ref GetCheckItemCommunicationMappingListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetCheckItemCommunicationMappingListBL bl = new GetCheckItemCommunicationMappingListBL(ref dbc);
                rc = bl.GetCheckItemCommunicationMappingList(ref ip, ref op);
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
        /// Calling GetCheckItemCommunicationMappingDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing CheckItemCommunicationMapping master data</returns>
        public int GetCheckItemCommunicationMappingDetail(ref GetCheckItemCommunicationMappingDetailIP ip, ref GetCheckItemCommunicationMappingDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetCheckItemCommunicationMappingDetailBL bl = new GetCheckItemCommunicationMappingDetailBL(ref dbc);
                rc = bl.GetCheckItemCommunicationMappingDetail(ref ip, ref op);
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
        /// Calling GetCheckItemCommunicationMappingDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing CheckItemCommunicationMapping master data</returns>
        public int GetCheckItemCommunicationMappingInfo(ref GetCheckItemCommunicationMappingInfoIP ip, ref GetCheckItemCommunicationMappingInfoOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetCheckItemCommunicationMappingInfoBL bl = new GetCheckItemCommunicationMappingInfoBL(ref dbc);
                rc = bl.GetCheckItemCommunicationMappingInfo(ref ip, ref op);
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
        /// Calling GetCheckItemCommunicationMappingDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing CheckItemCommunicationMapping master data</returns>
        public int GetCheckItemCommunicationMappingInfoId(ref GetCheckItemCommunicationMappingInfoIP ip, ref GetCheckItemCommunicationMappingInfoOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetCheckItemCommunicationMappingInfoIdBL bl = new GetCheckItemCommunicationMappingInfoIdBL(ref dbc);
                rc = bl.GetCheckItemCommunicationMappingInfoId(ref ip, ref op);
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
        /// Calling PutCheckItemCommunicationMappingNew method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutCheckItemCommunicationMappingNew(ref PutCheckItemCommunicationMappingNewIP ip, ref PutCheckItemCommunicationMappingNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutCheckItemCommunicationMappingNewBL bl = new PutCheckItemCommunicationMappingNewBL(ref dbc);
                rc = bl.PutCheckItemCommunicationMappingNew(ref ip, ref op);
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
        /// Calling PutCheckItemCommunicationMappingEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutCheckItemCommunicationMappingEdit(ref PutCheckItemCommunicationMappingEditIP ip, ref PutCheckItemCommunicationMappingEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutCheckItemCommunicationMappingEditBL bl = new PutCheckItemCommunicationMappingEditBL(ref dbc);
                rc = bl.PutCheckItemCommunicationMappingEdit(ref ip, ref op);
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
        /// Calling PutCheckItemCommunicationMappingEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int GetCheckItemCommunicationMappingCount(ref PutCheckItemCommunicationMappingEditIP ip, ref PutCheckItemCommunicationMappingEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutCheckItemCommunicationMappingEditBL bl = new PutCheckItemCommunicationMappingEditBL(ref dbc);
                rc = bl.GetCheckItemCommunicationMappingCount(ref ip, ref op);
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
        /// Calling PutItemDelete method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutCheckItemCommunicationDelete(ref PutCheckItemCommunicationMappingEditIP ip, ref PutCheckItemCommunicationMappingEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutCheckItemCommunicationMappingEditBL bl = new PutCheckItemCommunicationMappingEditBL(ref dbc);
                rc = bl.PutCheckItemCommunicationDelete(ref ip, ref op);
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
        /// Calling GetCheckItemCommunicationMappingList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing model color master data</returns>
        public int GetCheckItemCommunicationMappingListforDownload(ref GetCheckItemCommunicationMappingListIP ip, ref GetCheckItemCommunicationMappingListForDownloadOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetCheckItemCommunicationMappingListForDownloadBL bl = new GetCheckItemCommunicationMappingListForDownloadBL(ref dbc);
                rc = bl.GetCheckItemCommunicationMappingListforDownload(ref ip, ref op);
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
