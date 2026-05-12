using System;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.VehicleSequence;

namespace VDEM.Lib.BusinessLogic.VehicleSequence
{
    public class VehicleSequenceMainBL
    {
        private int rc;
        private DBConnection dbc;

        public VehicleSequenceMainBL()
        {

        }

        public int GetVehicleSequenceMaster(ref GetVehicleSequenceMasterIP ip, ref GetVehicleSequenceMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetVehicleSequenceMasterBL bl = new GetVehicleSequenceMasterBL(ref dbc);
                rc = bl.GetVehicleSequenceMaster(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int GetVehicleSequence(ref GetVehicleSequenceIP ip, ref GetVehicleSequenceOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetVehicleSequenceListBL bl = new GetVehicleSequenceListBL(ref dbc);
                rc = bl.GetVehicleSequence(ref ip, ref op);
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
