using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.Interface.HenkatenAffectedDetails;


namespace VDEM.Lib.BusinessLogic.HenkatenAffectedItems
{
    public class HenkatenAffectedItemsMainBL
    {
        private int rc;
        private DBConnection dbc;

        public HenkatenAffectedItemsMainBL()
        {
        }

        public int GetHenkatenAffectedItems(ref GetHenkatenAffectedItemsIP ip, ref GetHenkatenAffectedItemsOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetHenkatenAffectedItemsBL bl = new GetHenkatenAffectedItemsBL(ref dbc);
                rc = bl.GetHenkatenAffectedItems(ref ip, ref op);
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
