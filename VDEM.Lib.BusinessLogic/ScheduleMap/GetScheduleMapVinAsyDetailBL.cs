using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.ScheduleMap;
using WinRT;

namespace VDEM.Lib.BusinessLogic.ScheduleMap
{
    public class GetScheduleMapVinAsyDetailBL : BusinessLogicBC
    {
        public GetScheduleMapVinAsyDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a Detail division.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// 
        public int GetScheduleMapVinAsyDetail(ref GetScheduleMapDetailIP ip, ref GetScheduleMapDetailOP op)
        {


          
            if (ip.vin!=null)
            {
                TB_R_VEHICLE tmpVeh = new TB_R_VEHICLE();
                string whereCondition = " Where VIN = '" + ip.vin.Replace("'", "''") + "'";


                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVeh);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                op.vehicle = tmpVeh;
                
            }
            else
            {
                TB_R_SUBASSEMBLY tmpAsy = new TB_R_SUBASSEMBLY();

                string whereCondition1 = " Where SUB_ASSEMBLY_PART_NUMBER = '" + ip.asy.Replace("'", "''") + "'";

                rc = dbc.Select(ref errorMessage, whereCondition1, ref tmpAsy);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                op.assembly = tmpAsy;
            }
            return rc;
        }
    }
}