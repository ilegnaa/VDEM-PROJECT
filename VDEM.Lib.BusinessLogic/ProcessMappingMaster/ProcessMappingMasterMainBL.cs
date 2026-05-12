using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.ProcessMappingMaster;
using VDEM.Lib.Interface.ProcessMappingMaster;
using VDEM.Lib.Interface.KatashikiMaster;
using VDEM.Lib.Interface.SuffixMaster;

namespace VDEM.Lib.BusinessLogic.ProcessMappingMaster
{
    /// <summary>
    /// Common class declared for all business logics related to Line Master
    /// </summary>
    public class ProcessMappingMasterMainBL
    {
        private int rc;
        private DBConnection dbc;

        public ProcessMappingMasterMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetProcessMappingMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing model color master data</returns>
        public int GetProcessMappingMaster(ref GetProcessMappingMasterIP ip, ref GetProcessMappingMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetProcessMappingMasterBL bl = new GetProcessMappingMasterBL(ref dbc);
                rc = bl.GetProcessMappingMaster(ref ip, ref op);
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
        /// Calling GetProcessMappingList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing ProcessMapping master data</returns>
        public int GetProcessMappingList(ref GetProcessMappingListIP ip, ref GetProcessMappingListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetProcessMappingListBL bl = new GetProcessMappingListBL(ref dbc);
                rc = bl.GetProcessMappingList(ref ip, ref op);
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
        /// Calling GetProcessMappingDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing ProcessMapping master data</returns>
        public int GetProcessMappingDetail(ref GetProcessMappingDetailIP ip, ref GetProcessMappingDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetProcessMappingDetailBL bl = new GetProcessMappingDetailBL(ref dbc);
                rc = bl.GetProcessMappingDetail(ref ip, ref op);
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
        /// Calling GetProcessBasedOnLine method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Processs based on Line</returns>
        public int GetProcessBasedOnLine(ref GetProcessBasedOnLineIP ip, ref GetProcessBasedOnLineOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetProcessBasedOnLineBL bl = new GetProcessBasedOnLineBL(ref dbc);
                rc = bl.GetProcessBasedOnLine(ref ip, ref op);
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
        /// Calling GetProcessMappingDelete method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int GetProcessMappingDelete(ref GetProcessMappingDeleteIP ip, ref GetProcessMappingDeleteOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetProcessMappingDeleteBL bl = new GetProcessMappingDeleteBL(ref dbc);
                rc = bl.GetProcessMappingDelete(ref ip, ref op);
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
        /// Calling PutProcessMappingNew method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutProcessMappingNew(ref PutProcessMappingNewIP ip, ref PutProcessMappingNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutProcessMappingNewBL bl = new PutProcessMappingNewBL(ref dbc);
                rc = bl.PutProcessMappingNew(ref ip, ref op);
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
        /// Calling PutProcessMappingEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutProcessMappingEdit(ref PutProcessMappingEditIP ip, ref PutProcessMappingEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutProcessMappingEditBL bl = new PutProcessMappingEditBL(ref dbc);
                rc = bl.PutProcessMappingEdit(ref ip, ref op);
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
        /// Calling GetProcessMappingCount method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int GetProcessMappingCount(ref PutProcessMappingEditIP ip, ref PutProcessMappingEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutProcessMappingEditBL bl = new PutProcessMappingEditBL(ref dbc);
                rc = bl.GetProcessMappingCount(ref ip, ref op);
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
        /// Calling GetProcessMappingExists method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int GetProcessMappingExists(ref PutProcessMappingEditIP ip, ref PutProcessMappingEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutProcessMappingEditBL bl = new PutProcessMappingEditBL(ref dbc);
                rc = bl.GetProcessMappingExists(ref ip, ref op);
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
        /// Calling GetProcessMappingInfo method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int GetProcessMappingInfo(ref GetProcessMappingInfoIP ip, ref GetProcessMappingInfoOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetProcessMappingInfoBL bl = new GetProcessMappingInfoBL(ref dbc);
                rc = bl.GetProcessMappingInfo(ref ip, ref op);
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
        /// Calling GetProcessMergeValidate method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /* public int GetProcessMergeValidate(ref PutProcessMappingEditIP ip, ref PutProcessMappingEditOP op)
         {
             InputDto _ip = ip;
             OutputDto _op = op;

             if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
             {
                 return -1;
             }
             try
             {
                 PutProcessMappingEditBL bl = new PutProcessMappingEditBL(ref dbc);
                 rc = bl.GetProcessMergeValidate(ref ip, ref op);
             }
             catch (Exception ex)
             {
                 op.returnMessage = ex.Message;
                 op.returnValue = rc;
             }

             DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
             return rc;
         }
 */
        /// <summary>
        /// Calling PutProcessMerge method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /*public int PutProcessMerge(ref PutProcessMappingEditIP ip, ref PutProcessMappingEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutProcessMappingEditBL bl = new PutProcessMappingEditBL(ref dbc);
                rc = bl.PutProcessMerge(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }*/



        /// <summary>
        /// Calling PutProcessDelete method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutProcessDelete(ref PutProcessMappingEditIP ip, ref PutProcessMappingEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutProcessMappingEditBL bl = new PutProcessMappingEditBL(ref dbc);
                rc = bl.PutProcessDelete(ref ip, ref op);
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
        /// Calling GetCheckMappingSheet method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
       /* public int GetCheckMappingSheet(ref GetProcessMappingSheetIP ip, ref GetProcessMappingSheetOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetProcessMappingSheetBL bl = new GetProcessMappingSheetBL(ref dbc);
                rc = bl.GetProcessMappingSheet(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }*/
    }
}
