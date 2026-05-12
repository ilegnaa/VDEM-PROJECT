using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.HenkatenManagement;
using DocumentFormat.OpenXml.Drawing.Charts;
using VDEM.Lib.Interface.ProcessPending;

namespace VDEM.Lib.BusinessLogic.ProcessPending
{
 
    public class ProcessPendingMainBL
    {
        private int rc;
        private DBConnection dbc;
        public ProcessPendingMainBL()
        {

        }
        public int PostPendingDetail(ref PostPendingDetailIP ip, ref PostPendingDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PostPendingDetailBL bl = new PostPendingDetailBL(ref dbc);
                rc = bl.PostPendingDetail(ref ip, ref op);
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
