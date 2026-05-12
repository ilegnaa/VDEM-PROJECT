using global::VDEM.Lib.BusinessLogic.Helper;
using global::VDEM.Lib.Database;
using global::VDEM.Lib.Interface;
using global::VDEM.Lib.Interface.HenkatenDetails;
using System;

namespace VDEM.Lib.BusinessLogic.HenkatenDetails
{
    public class HenkatenDetailsMainBL
    {
        private int rc;
        private DBConnection dbc;

        public HenkatenDetailsMainBL()
        {
        }

        public int GetHenkatenDetails(ref GetHenkatenDetailsIP ip, ref GetHenkatenDetailsOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetHenkatenDetailsBL bl = new GetHenkatenDetailsBL(ref dbc);
                rc = bl.GetHenkatenDetails(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }
        public int GetHenkatenActionDetails(ref GetHenkatenActionDetailsIP ip, ref GetHenkatenActionDetailsOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetHenkatenActionDetailsBL bl = new GetHenkatenActionDetailsBL(ref dbc);
                rc = bl.GetHenkatenActionDetails(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }
        public int GetHenkatenVehicleDetails(ref GetHenkatenVehicleDetailsIP ip, ref GetHenkatenVehicleDetailsOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetHenkatenVehicleDetailsBL bl = new GetHenkatenVehicleDetailsBL(ref dbc);
                rc = bl.GetHenkatenVehicleDetails(ref ip, ref op);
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
