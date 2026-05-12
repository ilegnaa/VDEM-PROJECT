using System;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;

using VDEM.Lib.Interface;
using VDEM.Lib.Interface.VehLocScanMaster;

namespace VDEM.Lib.BusinessLogic.VehLocScanMaster
{
    public class VehLocScanMainMasterBL
    {
        private int rc;
        private DBConnection dbc;

        public VehLocScanMainMasterBL()
        {

        }

        public int PutVehLocScan(ref PutVehLocScanIP ip, ref PutVehLocScanOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutVehLocScanBL bl = new PutVehLocScanBL(ref dbc);
                rc = bl.PutVehLocScan(ref ip, ref op);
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
