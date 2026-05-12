using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.CheckItemMappingMaster;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System;

namespace VDEM.Lib.BusinessLogic.CheckItemMappingMaster
{
    public class GetCheckItemListBasedOnConBL : BusinessLogicBC
    {
        public GetCheckItemListBasedOnConBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch CheckItem Mapping master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing CheckItem Mapping master data</returns>
        public int GetCheckItemListBasedOnCon(ref GetCheckItemListBasedOnConIP ip, ref GetCheckItemListBasedOnConOP op)
        {
            List<TB_M_CHECK_ITEM_SFX_PR_MAP> tmpCheckItem = new List<TB_M_CHECK_ITEM_SFX_PR_MAP>();

            whereCondition += "where PK_ID_PROCESS = " + ip.processPKId;

            whereCondition += " and PK_ID_KATASHIKI = " + ip.katashikiPkId;

            whereCondition += " and PK_ID_SUFFIX = " + ip.suffixPkId;

            whereCondition += " and PK_ID_MANUAL = " + ip.manualPkId;

            if (ip.colorCode == "ALL")
            {
                List<TB_M_LINE_MASTER> tmp = new List<TB_M_LINE_MASTER>();
                string Condtn = " Where PK_ID > 0 ";
                log.Info("whereCondition :  " + Condtn);
                rc = dbc.Select(ref errorMessage, Condtn, ref tmp);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                string processValues = string.Join(",", tmp.Select(b => b.PK_ID).ToArray());

                whereCondition += " and PK_ID_COLOR in ( " + processValues + " )";
            }
            else
            {
                whereCondition += " and PK_ID_COLOR = " + ip.colorCode;
            }
            if (!ip.IsScheduleProcess)
            {
                DataTable oData = new DataTable();
                string query = "SELECT Top 1 PK_ID FROM TB_M_SCHEDULE WHERE PK_ID_MODEL=" + ip.modelPKId + @" AND PK_ID_PROCESS=" + ip.processPKId + @" AND IS_ACTIVE=1 AND MOBILE_SYNCH_DATETIME IS NOT NULL ORDER BY PK_ID DESC";
                rc = dbc.SelectQuery(ref errorMessage, query, ref oData);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                ip.PK_ID_SCHEDULE = Convert.ToDecimal(oData.Rows[0]["PK_ID"]);
            }
            whereCondition += " and IS_ACTIVE = 1 and START_SCHEDULE_PK_ID<='" +ip.PK_ID_SCHEDULE + "' and (END_SCHEDULE_PK_ID is null or END_SCHEDULE_PK_ID>'"+ip.PK_ID_SCHEDULE+"')  order by AREA_SEQUENCE ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCheckItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.checkItemMapMaster = tmpCheckItem;

            if (tmpCheckItem.Count > 0)
            {
                var res = op.checkItemMapMaster.GroupBy(x => new {
                    x.PK_ID_PLANT,
                    x.PK_ID_DIVISION,
                    x.PK_ID_PROCESS,
                    x.PK_ID_MODEL,
                    x.PK_ID_SUFFIX,
                    x.PK_ID_KATASHIKI,
                    x.PK_ID_MANUAL,
                    x.PK_ID_COLOR,
                    x.PK_ID_AREA,
                    x.AREA_SEQUENCE,
                    x.PK_ID_INSP_CHECK_ITEM,
                    x.INSP_CHECK_ITEM_SEQUENCE
                }).ToList();

                op.checkItemMapMaster = res.Select(c => new TB_M_CHECK_ITEM_SFX_PR_MAP()
                {
                    PK_ID = c.FirstOrDefault().PK_ID,
                    PK_ID_PLANT = c.Key.PK_ID_PLANT,
                    PK_ID_DIVISION = c.Key.PK_ID_DIVISION,
                    PK_ID_PROCESS = c.Key.PK_ID_PROCESS,
                    PK_ID_MODEL = c.Key.PK_ID_MODEL,
                    PK_ID_KATASHIKI = c.Key.PK_ID_KATASHIKI,
                    PK_ID_SUFFIX = c.Key.PK_ID_SUFFIX,
                    PK_ID_MANUAL = c.Key.PK_ID_MANUAL,
                    PK_ID_COLOR = c.Key.PK_ID_COLOR,
                    PK_ID_AREA = c.Key.PK_ID_AREA,
                    AREA_SEQUENCE = c.Key.AREA_SEQUENCE,
                    PK_ID_INSP_CHECK_ITEM = c.Key.PK_ID_INSP_CHECK_ITEM,
                    INSP_CHECK_ITEM_SEQUENCE = c.Key.INSP_CHECK_ITEM_SEQUENCE,
                    IS_ACTIVE = c.FirstOrDefault().IS_ACTIVE,
                    CREATED_BY = c.FirstOrDefault().CREATED_BY,
                    CREATED_DATE = c.FirstOrDefault().CREATED_DATE,
                    UPDATE_BY = c.FirstOrDefault().UPDATE_BY,
                    UPDATE_DATE = c.FirstOrDefault().UPDATE_DATE,
                    START_SCHEDULE_PK_ID = c.FirstOrDefault().START_SCHEDULE_PK_ID,
                    END_SCHEDULE_PK_ID = c.FirstOrDefault().END_SCHEDULE_PK_ID
                }).ToList();

                string checkValues = string.Join(",", tmpCheckItem.Select(b => b.PK_ID_INSP_CHECK_ITEM).ToArray());

                List<TB_M_INSP_CHECKITEM> tmpItems = new List<TB_M_INSP_CHECKITEM>();
                whereCondition = " Where PK_ID in ( " + checkValues + " )";
                
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpItems);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                op.checkItemList = tmpItems;

                if (tmpItems.Count > 0)
                {
                    string CheckPkId = string.Join(",", tmpItems.Select(x => x.PK_ID).ToArray());
                    decimal[] CheckArray = tmpItems.Select(x => x.PK_ID).ToArray();

                    List<TB_M_CHKITEM_GR_ABNORML_CON_MAP> tmCheckItemGrOpAbnormal = new List<TB_M_CHKITEM_GR_ABNORML_CON_MAP>();
                    whereCondition = " Where PK_ID_INSP_CHEKITEM  in ( " + CheckPkId + " )";
                    
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmCheckItemGrOpAbnormal);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    for (var i = 0; i < CheckArray.Length; i++)
                    {
                        bool IsPresent = tmCheckItemGrOpAbnormal.Any(cus => cus.PK_ID_INSP_CHEKITEM == CheckArray[i]);

                        if (IsPresent == false)
                        {
                            op.checkItemList.RemoveAll(x => x.PK_ID == CheckArray[i]);
                        }
                    }
                }
            }

            return rc;
        }
    }
}
