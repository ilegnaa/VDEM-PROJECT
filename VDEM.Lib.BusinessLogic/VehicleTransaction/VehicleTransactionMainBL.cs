using System;
using System.Collections.Generic;
using System.Text;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.Interface.VehicleTransaction;

namespace VDEM.Lib.BusinessLogic.VehicleTransaction
{
    public class VehicleTransactionMainBL
    {
        private int rc;
        private DBConnection dbc;
        public VehicleTransactionMainBL()
        {

        }
        /// <summary>
        /// Calling PostVehicleTransactionDetails method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Vehicle Transaction details</returns>
        //public int GetAllSuffixCodes(ref PostVehicleTransactionDetailsIP ip, ref GetVehicleSuffixDetailsOP op)
        //{
        //    InputDto _ip = ip;
        //    OutputDto _op = op;

        //    if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
        //    {
        //        return -1;
        //    }
        //    try
        //    {
        //        PostVehicleTransactionDetailsBL bl = new PostVehicleTransactionDetailsBL(ref dbc);
        //        rc = bl.GetAllSuffixCodes(ref ip, ref op);
        //    }
        //    catch (Exception ex)
        //    {
        //        op.returnMessage = ex.Message;
        //        op.returnValue = rc;
        //    }

        //    DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
        //    return rc;
        //}
        public int PostVehicleTransactionDetails(ref PostVehicleTransactionDetailsIP ip, ref PostVehicleTransactionDetailsOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PostVehicleTransactionDetailsBL bl = new PostVehicleTransactionDetailsBL(ref dbc);
                rc = bl.PostVehicleTransactionDetails(ref ip, ref op);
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
        /// Calling PutVehicleEntryCountInLine method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Vehicle entry count updation details</returns>
        public int PutVehicleEntryCountInLine(ref PutVehicleEntryCountInLineIP ip, ref PutVehicleEntryCountInLineOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutVehicleEntryCountInLineBL bl = new PutVehicleEntryCountInLineBL(ref dbc);
                rc = bl.PutVehicleEntryCountInLine(ref ip, ref op);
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
        /// Calling GetVehicleDetails method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Vehicle details</returns>
        public int GetVehicleDetails(ref GetVehicleDetailsIP ip, ref GetVehicleDetailsOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetVehicleDetailsBL bl = new GetVehicleDetailsBL(ref dbc);
                rc = bl.GetVehicleDetails(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int PutVehicleDetailsFromQRCode(ref PutVehicleDetailsFromQRCodeIP ip, ref PutVehicleDetailsFromQRCodeOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutVehicleDetailsFromQRCodeBL bl = new PutVehicleDetailsFromQRCodeBL(ref dbc);
                rc = bl.PutVehicleDetailsFromQRCode(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }
        public int GetInspMissVehicleDetails(ref GetInspMissVehicleDetailsIP ip, ref GetInspMissVehicleDetailsOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetInspMissVehicleDetailsBL bl = new GetInspMissVehicleDetailsBL(ref dbc);
                rc = bl.GetInspMissVehicleDetails(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }
        public int PostInspectionMissVehicle(ref PostInspectionMissVehicleDetailsIP ip, ref PostInspectionMissVehicleDetailsOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PostInspectionMissVehicleDetailsBL bl = new PostInspectionMissVehicleDetailsBL(ref dbc);
                rc = bl.PostInspectionMissVehicleDetails(ref ip, ref op);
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