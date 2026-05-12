using global::VDEM.Lib.BusinessLogic.Helper;
using global::VDEM.Lib.Database;
using global::VDEM.Lib.Interface;
using global::VDEM.Lib.Interface.HenkatenDetails;
using System;
using VDEM.Lib.Interface.HenkatenCheckitem;

namespace VDEM.Lib.BusinessLogic.HenkatenDetails
{
    public class HenkatenCheckitemMainBL
    {
        private int rc;
        private DBConnection dbc;

        public HenkatenCheckitemMainBL()
        {
        }

        public int GetHenkatenCheckitem(ref GetHenkatenCheckitemIP ip, ref GetHenkatenCheckitemOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetHenkatenCheckitemBL bl = new GetHenkatenCheckitemBL(ref dbc);
                rc = bl.GetHenkatenCheckitem(ref ip, ref op);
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
