using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.ProcessInspectionSummary;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.Interface.RepairDefectDetails;

namespace VDEM.Lib.BusinessLogic.RepairDefect
{
    public class RepairDefectSummaryMainBL
    {
        
            private int rc;
            private DBConnection dbc;
            public RepairDefectSummaryMainBL()
            {

            }
            /// <summary>
            /// Calling GetDailyProcessInspectionSummary method 
            /// </summary>
            /// <param name="ip"></param>
            /// <param name="op"></param>
            /// <returns>Process Inspection Summary details</returns>
            public int PostRepairDefectDetails(ref PostDefectDetailsIP ip, ref PostDefectDetailsOP op)
            {
                InputDto _ip = ip;
                OutputDto _op = op;

                if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
                {
                    return -1;
                }
                try
                {
                PostRepairDefectDetailBL bl = new PostRepairDefectDetailBL(ref dbc);
                    rc = bl.PostRepairDefectDetails(ref ip, ref op);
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



