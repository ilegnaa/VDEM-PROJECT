using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.Interface.DefectDetailsInlineRepair;

namespace VDEM.Lib.BusinessLogic.DefectDetailsInlineRepair
{
    public class DefectDetailsInlineRepairMainBL
    {
        private int rc;
        private DBConnection dbc;

        public DefectDetailsInlineRepairMainBL()
        { 
        }

        public int PostDefectDetailsInlineRepair(ref PostDefectDetailsInlineRepairIP ip, ref PostDefectDetailsInlineRepairOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try 
            {
                PostDefectDetailsInlineRepairBL bl = new PostDefectDetailsInlineRepairBL(ref dbc);
                rc = bl.PostDefectDetailsInlineRepair(ref ip, ref op);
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
