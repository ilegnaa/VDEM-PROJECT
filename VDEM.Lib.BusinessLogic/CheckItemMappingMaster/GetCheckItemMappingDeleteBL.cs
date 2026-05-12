using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.CheckItemMappingMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.CheckItemMappingMaster
{
    public class GetCheckItemMappingDeleteBL : BusinessLogicBC
    {
        public GetCheckItemMappingDeleteBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch delete of specific CheckItemMapping.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int GetCheckItemMappingDelete(ref GetCheckItemMappingDeleteIP ip, ref GetCheckItemMappingDeleteOP op)
        {
            List<TB_M_CHECK_ITEM_SFX_PR_MAP> tmpConmap = new List<TB_M_CHECK_ITEM_SFX_PR_MAP>();
            whereCondition = " Where PK_ID = " + ip.pkId;

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpConmap);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpConmap.Count != 1)
            {
                op.returnValue = -2;
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + tmpConmap[0].PK_ID.ToString();
                return -2;
            }

            //tmpConmap[0].IS_ACTIVE = false;
            //tmpConmap[0].UPDATE_BY = ip.UserId;
            //tmpConmap[0].UPDATE_DATE = DateTime.Now;

            //rc = dbc.Save(ref errorMessage, ref tmpConmap);
            //if (rc < 0)
            //{
            //    log.Error("Error: " + errorMessage);
            //    op.returnMessage = errorMessage;
            //    op.returnValue = rc;
            //    return rc;
            //}
            var deletedRecord = new
            {
                PK_ID = tmpConmap[0].PK_ID,
                IS_ACTIVE = false,
                UPDATE_BY = ip.UserId,
                UPDATE_DATE = DateTime.Now,
                PK_ID_DIVISION = tmpConmap[0].PK_ID_DIVISION,
                PK_ID_PROCESS = tmpConmap[0].PK_ID_PROCESS,
                START_SCHEDULE_PK_ID = tmpConmap[0].START_SCHEDULE_PK_ID,
                END_SCHEDULE_PK_ID = tmpConmap[0].END_SCHEDULE_PK_ID
            };
            op.deletedRecord = deletedRecord;
            return rc;
        }
    }
}
