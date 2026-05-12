using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.InspectionFrequencyMaster;
using VDEM.Lib.Interface.InspectionFrequencyMaster;

namespace VDEM.Lib.BusinessLogic.InspectionFrequencyMaster
{
    /// <summary>
    /// Common class declared for all business logics related to Plant Master
    /// </summary>
    public class InspectionFreqMasterMainBL
    {
        private int rc;
        private DBConnection dbc;

        public InspectionFreqMasterMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetPlantMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Plant & company master data</returns>
        public int GetInspectionFreqMaster(ref GetInspectionFreqMasterIP ip, ref GetInspectionFreqMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetInspectionFreqMasterBL bl = new GetInspectionFreqMasterBL(ref dbc);
                rc = bl.GetInspectionFreqMaster(ref ip, ref op);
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
        public int GetInspectionFreqList(ref GetInspectionFreqListIP ip, ref GetInspectionFreqListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetInspectionFreqListBL bl = new GetInspectionFreqListBL(ref dbc);
                rc = bl.GetInspectionFreqList(ref ip, ref op);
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
        public int GetInspectionFreqDetail(ref GetInspectionFreqDetailIP ip, ref GetInspectionFreqDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetInspectionFreqDetailBL bl = new GetInspectionFreqDetailBL(ref dbc);
                rc = bl.GetInspectionFreqDetail(ref ip, ref op);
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
        public int PutInspectionFreqNew(ref PutInspectionFreqNewIP ip, ref PutInspectionFreqNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutInspectionFreqNewBL bl = new PutInspectionFreqNewBL(ref dbc);
                rc = bl.PutInspectionFreqNew(ref ip, ref op);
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
        public int PutInspectionFreqEdit(ref PutInspectionFreqEditIP ip, ref PutInspectionFreqEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutInspectionFreqEditBL bl = new PutInspectionFreqEditBL(ref dbc);
                rc = bl.PutInspectionFreqEdit(ref ip, ref op);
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
