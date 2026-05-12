using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.ScheduleMap;

namespace VDEM.Lib.BusinessLogic.ScheduleMap
{
    public class GetScheduleMapIfMappedDetailBL : BusinessLogicBC
    {
        public GetScheduleMapIfMappedDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a Detail division.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// 
        public int GetScheduleMapIfMappedDetail(ref GetScheduleMapDetailIP ip, ref GetScheduleMapDetailOP op)
        {

            TB_M_CHECK_ITEM_SFX_PR_MAP tmpSchCheck = new TB_M_CHECK_ITEM_SFX_PR_MAP();
            whereCondition = " WHERE START_SCHEDULE_PK_ID = " + ip.pkId + " OR END_SCHEDULE_PK_ID = " + ip.pkId;

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSchCheck);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            TB_M_SPEC_CHECKLIST_MAPPING tmpSchSpec = new TB_M_SPEC_CHECKLIST_MAPPING();
            whereCondition = " WHERE START_SCHEDULE_PK_ID = " + ip.pkId + " OR END_SCHEDULE_PK_ID = " + ip.pkId;


            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSchSpec);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if (tmpSchCheck.PK_ID>0)
            {
                op.isMappedtoCheck = true;
            }
            if(tmpSchSpec.PK_ID > 0)
            {
                op.isMappedtoSpec = true;
            }
            {
                op.isMapped = false;
            }
            return rc;
        }
    }
}