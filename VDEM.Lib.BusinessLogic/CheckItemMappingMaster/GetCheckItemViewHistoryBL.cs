using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.CheckItemMappingMaster;
using static VDEM.Lib.Interface.CheckItemMappingMaster.GetCheckItemViewHistoryOP;

namespace VDEM.Lib.BusinessLogic.CheckItemMappingMaster
{
    public class GetCheckItemViewHistoryBL : BusinessLogicBC
    {
        public GetCheckItemViewHistoryBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        public int GetCheckItemViewHistory(ref GetCheckItemViewHistoryIP ip, ref GetCheckItemViewHistoryOP op)
        {
            List<ScheduleIDs> tmpschedule = new List<ScheduleIDs>();
            string query = "";
            DataTable OData = new DataTable();
            List<decimal?> PK_IDs = new List<decimal?>();
            if (ip.IsCheckItem)
            {
                List<TB_M_CHECK_ITEM_SFX_PR_MAP> tmpcheck = new List<TB_M_CHECK_ITEM_SFX_PR_MAP>();
                whereCondition = "Where PK_ID=" + ip.PK_ID;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpcheck);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                List<TB_M_CHECK_ITEM_SFX_PR_MAP> tmpcheckItemHistory = new List<TB_M_CHECK_ITEM_SFX_PR_MAP>();
                whereCondition = " Where PK_ID_PROCESS=" + tmpcheck[0].PK_ID_PROCESS + " AND PK_ID_MODEL=" + tmpcheck[0].PK_ID_MODEL + " AND PK_ID_KATASHIKI=" + tmpcheck[0].PK_ID_KATASHIKI + " AND PK_ID_SUFFIX=" + tmpcheck[0].PK_ID_SUFFIX + " AND PK_ID_COLOR=" + tmpcheck[0].PK_ID_COLOR + " AND PK_ID_INSP_CHECK_ITEM=" + tmpcheck[0].PK_ID_INSP_CHECK_ITEM + " AND PK_ID_MANUAL=" + tmpcheck[0].PK_ID_MANUAL+" AND START_SCHEDULE_PK_ID<="+ip.PK_ID_SCHEDULE+ " AND (END_SCHEDULE_PK_ID IS NULL OR END_SCHEDULE_PK_ID>="+ip.PK_ID_SCHEDULE+") ORDER BY CREATED_DATE DESC";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpcheckItemHistory);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                PK_IDs = tmpcheckItemHistory.SelectMany(x => new decimal?[] { x.START_SCHEDULE_PK_ID, x.END_SCHEDULE_PK_ID }).Where(v => v.HasValue && v.Value != 0).ToList();
                op.CheckItemhistory = tmpcheckItemHistory;
            }
            else
            {
                List<TB_M_SPEC_CHECKLIST_MAPPING> tmpcheck = new List<TB_M_SPEC_CHECKLIST_MAPPING>();
                whereCondition = "Where PK_ID=" + ip.PK_ID;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpcheck);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                List<TB_M_SPEC_CHECKLIST_MAPPING> tmpcheckItemHistory = new List<TB_M_SPEC_CHECKLIST_MAPPING>();
                whereCondition = " Where PK_ID_PROCESS=" + tmpcheck[0].PK_ID_PROCESS + " AND PK_ID_MODEL=" + tmpcheck[0].PK_ID_MODEL + " AND PK_ID_KATASHIKI=" + tmpcheck[0].PK_ID_KATASHIKI + " AND PK_ID_SUFFIX=" + tmpcheck[0].PK_ID_SUFFIX + " AND PK_ID_COLOR=" + tmpcheck[0].PK_ID_COLOR + " AND PK_ID_SPEC_CHECK_ITEM=" + tmpcheck[0].PK_ID_SPEC_CHECK_ITEM + " AND PK_ID_MANUAL=" + tmpcheck[0].PK_ID_MANUAL + " AND START_SCHEDULE_PK_ID<="+ip.PK_ID_SCHEDULE+" AND (END_SCHEDULE_PK_ID IS NULL OR END_SCHEDULE_PK_ID>="+ip.PK_ID_SCHEDULE+") ORDER BY CREATED_DATE DESC";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpcheckItemHistory);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                PK_IDs = tmpcheckItemHistory.SelectMany(x => new decimal?[] { x.START_SCHEDULE_PK_ID, x.END_SCHEDULE_PK_ID }).Where(v => v.HasValue && v.Value != 0).ToList();
                op.SpecItemhistory = tmpcheckItemHistory;
            }
            if (PK_IDs.Count > 0)
            {
                query = @"
                        SELECT S.PK_ID,CONCAT('SM','-',DRM.DEFECT_RESP_SHOP_CD,'-',PM.PROCESS_CODE,'-',S.SCHEDULE_YEAR,'-',S.SCHEDULE_SEQUENCE) AS SCHEDULE_ID FROM TB_M_SCHEDULE S
                        JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = S.PK_ID_PROCESS 
                        JOIN TB_M_DIVISION_MASTER DM ON DM.PK_ID = S.PK_ID_DIVISION
                        JOIN TB_M_DEFECT_RESP_MASTER DRM ON DRM.PK_ID = DM.PK_ID_DEFECT_RESP_SHOP
                        where S.PK_ID in (" + string.Join(",", PK_IDs) + @")"
                   ;
            }
            rc = dbc.ExecuteSql(ref errorMessage, query, ref OData);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnValue = rc;
                op.returnMessage = errorMessage;
                return rc;
            }
            if (OData.Rows.Count > 0)
            {
                foreach (DataRow row in OData.Rows)
                {
                    ScheduleIDs data = new ScheduleIDs();
                    data.PK_ID = Convert.ToDecimal(row["PK_ID"]);
                    data.SCHEDULE_ID = row["SCHEDULE_ID"].ToString();
                    tmpschedule.Add(data);
                }
            }
            op.tmpschedule = tmpschedule;

            return rc;
        }
    }
}
