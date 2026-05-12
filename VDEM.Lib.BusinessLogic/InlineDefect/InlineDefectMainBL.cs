using global::VDEM.Lib.BusinessLogic.Helper;
using global::VDEM.Lib.Database;
using global::VDEM.Lib.Interface;
using global::VDEM.Lib.Interface.HenkatenDetails;
using System;
using VDEM.Lib.BusinessLogic.InlineDefect;
using VDEM.Lib.Interface.InlineDefect;

namespace VDEM.Lib.BusinessLogic.InlineDefect
{
    public class InlineDefectMinBL
    {
        private int rc;
        private DBConnection dbc;

        public InlineDefectMinBL()
        {
        }

        public int GetInlineDefect(ref GetInlineDefectIP ip, ref GetInlineDefectOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetInlineDefectBL bl = new GetInlineDefectBL(ref dbc);
                rc = bl.GetInlineDefect(ref ip, ref op);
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
