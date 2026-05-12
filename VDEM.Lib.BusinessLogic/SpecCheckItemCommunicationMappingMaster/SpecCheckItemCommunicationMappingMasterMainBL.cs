using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.SpecCheckItemCommunicationMappingMaster;
using VDEM.Lib.Interface.SpecCheckItemCommunicationMappingMaster;

namespace VDEM.Lib.BusinessLogic.SpecCheckItemCommunicationMappingMaster
{
    /// <summary>
    /// Common class declared for all business logics related to Area Master
    /// </summary>
    public class SpecCheckItemCommunicationMappingMasterMainBL
    {
        private int rc;
        private DBConnection dbc;

        public SpecCheckItemCommunicationMappingMasterMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetSpecCheckItemCommunicationMappingMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing model color master data</returns>
        public int GetSpecCheckItemCommunicationMappingMaster(ref GetSpecCheckItemCommunicationMappingMasterIP ip, ref GetSpecCheckItemCommunicationMappingMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetSpecCheckItemCommunicationMappingMasterBL bl = new GetSpecCheckItemCommunicationMappingMasterBL(ref dbc);
                rc = bl.GetSpecCheckItemCommunicationMappingMaster(ref ip, ref op);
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
        /// Calling GetSpecCheckItemCommunicationMappingList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing model color master data</returns>
        public int GetSpecCheckItemCommunicationMappingList(ref GetSpecCheckItemCommunicationMappingListIP ip, ref GetSpecCheckItemCommunicationMappingListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetSpecCheckItemCommunicationMappingListBL bl = new GetSpecCheckItemCommunicationMappingListBL(ref dbc);
                rc = bl.GetSpecCheckItemCommunicationMappingList(ref ip, ref op);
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
        /// Calling GetSpecCheckItemCommunicationMappingDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing SpecCheckItemCommunicationMapping master data</returns>
        public int GetSpecCheckItemCommunicationMappingDetail(ref GetSpecCheckItemCommunicationMappingDetailIP ip, ref GetSpecCheckItemCommunicationMappingDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetSpecCheckItemCommunicationMappingDetailBL bl = new GetSpecCheckItemCommunicationMappingDetailBL(ref dbc);
                rc = bl.GetSpecCheckItemCommunicationMappingDetail(ref ip, ref op);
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
        /// Calling GetSpecCheckItemCommunicationMappingDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing SpecCheckItemCommunicationMapping master data</returns>
        public int GetSpecCheckItemCommunicationMappingInfo(ref GetSpecCheckItemCommunicationMappingInfoIP ip, ref GetSpecCheckItemCommunicationMappingInfoOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetSpecCheckItemCommunicationMappingInfoBL bl = new GetSpecCheckItemCommunicationMappingInfoBL(ref dbc);
                rc = bl.GetSpecCheckItemCommunicationMappingInfo(ref ip, ref op);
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
        /// Calling GetSpecCheckItemCommunicationMappingDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing SpecCheckItemCommunicationMapping master data</returns>
        public int GetSpecCheckItemCommunicationMappingInfoId(ref GetSpecCheckItemCommunicationMappingInfoIP ip, ref GetSpecCheckItemCommunicationMappingInfoOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetSpecCheckItemCommunicationMappingInfoIdBL bl = new GetSpecCheckItemCommunicationMappingInfoIdBL(ref dbc);
                rc = bl.GetSpecCheckItemCommunicationMappingInfoId(ref ip, ref op);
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
        /// Calling PutSpecCheckItemCommunicationMappingNew method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutSpecCheckItemCommunicationMappingNew(ref PutSpecCheckItemCommunicationMappingNewIP ip, ref PutSpecCheckItemCommunicationMappingNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutSpecCheckItemCommunicationMappingNewBL bl = new PutSpecCheckItemCommunicationMappingNewBL(ref dbc);
                rc = bl.PutSpecCheckItemCommunicationMappingNew(ref ip, ref op);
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
        /// Calling PutSpecCheckItemCommunicationMappingEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutSpecCheckItemCommunicationMappingEdit(ref PutSpecCheckItemCommunicationMappingEditIP ip, ref PutSpecCheckItemCommunicationMappingEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutSpecCheckItemCommunicationMappingEditBL bl = new PutSpecCheckItemCommunicationMappingEditBL(ref dbc);
                rc = bl.PutSpecCheckItemCommunicationMappingEdit(ref ip, ref op);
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
        /// Calling PutSpecCheckItemCommunicationMappingEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int GetSpecItemCommunicationMappingCount(ref PutSpecCheckItemCommunicationMappingEditIP ip, ref PutSpecCheckItemCommunicationMappingEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutSpecCheckItemCommunicationMappingEditBL bl = new PutSpecCheckItemCommunicationMappingEditBL(ref dbc);
                rc = bl.GetSpecItemCommunicationMappingCount(ref ip, ref op);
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
        /// Calling PutSpecItemDelete method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutSpecItemCommunicationDelete(ref PutSpecCheckItemCommunicationMappingEditIP ip, ref PutSpecCheckItemCommunicationMappingEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutSpecCheckItemCommunicationMappingEditBL bl = new PutSpecCheckItemCommunicationMappingEditBL(ref dbc);
                rc = bl.PutSpecItemCommunicationDelete(ref ip, ref op);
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
        /// Calling GetSpecCheckItemCommunicationMappingList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing model color master data</returns>
        public int GetSpecCheckItemCommunicationMappingListforDownload(ref GetSpecCheckItemCommunicationMappingListIP ip, ref GetSpecCheckItemCommunicationMappingListForDownloadOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetSpecCheckItemCommunicationMappingListforDownloadBL bl = new GetSpecCheckItemCommunicationMappingListforDownloadBL(ref dbc);
                rc = bl.GetSpecCheckItemCommunicationMappingListforDownload(ref ip, ref op);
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
