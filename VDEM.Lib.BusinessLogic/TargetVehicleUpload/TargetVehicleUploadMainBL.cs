using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.TargetVehicleUpload;
using VDEM.Lib.Interface.TargetVehicleUpload;
using VDEM.Lib.BusinessLogic.SystemMaster;

namespace VDEM.Lib.BusinessLogic.TargetVehicleUpload
{
    /// <summary>
    /// Common class declared for all business logics related to Plant Master
    /// </summary>
    public class TargetVehicleUploadMainBL
    {
        private int rc;
        private DBConnection dbc;

        public TargetVehicleUploadMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetPlantMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Plant & company master data</returns>
        public int PutTaregetVehicle(ref PutTaregetVehicleIP ip, ref PutTaregetVehicleOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutTaregetVehicleBL bl = new PutTaregetVehicleBL(ref dbc);
                rc = bl.PutTaregetVehicle(ref ip, ref op);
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
