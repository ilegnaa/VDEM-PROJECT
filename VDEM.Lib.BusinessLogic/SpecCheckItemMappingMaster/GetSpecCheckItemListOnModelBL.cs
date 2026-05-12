using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SpecCheckItemMappingMaster;
using System.Collections.Generic;
using System.Linq;
using DocumentFormat.OpenXml.Office.CustomUI;
using System.Data;
using System;

namespace VDEM.Lib.BusinessLogic.SpecCheckItemMappingMaster
{
    public class GetSpecCheckItemListOnModelBL : BusinessLogicBC
    {
        public GetSpecCheckItemListOnModelBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch a list of CheckItems based on model and line.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing CheckItems based on model and line</returns>
        public int GetSpecCheckItemListOnModel(ref GetSpecCheckItemListOnModelIP ip, ref GetSpecCheckItemListOnModelOP op)
        {
            if (!ip.IsScheduleProcess)
            {
                DataTable oData = new DataTable();
                string query = "SELECT Top 1 PK_ID FROM TB_M_SCHEDULE WHERE PK_ID_MODEL=" + ip.modelPkId + @" AND PK_ID_PROCESS=" + ip.ProcessPkId + @" AND IS_ACTIVE=1 AND MOBILE_SYNCH_DATETIME IS NOT NULL ORDER BY PK_ID DESC";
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
            List<TB_M_SPEC_CHECKLIST_MAPPING> CheckItem = new List<TB_M_SPEC_CHECKLIST_MAPPING>();
            whereCondition = " Where PK_ID_PROCESS = '" + ip.ProcessPkId +
                             "' and PK_ID_MODEL = '" + ip.modelPkId +
                             "' and PK_ID_SUFFIX = '" + ip.suffixPkId +
                             "' and PK_ID_COLOR = '" + ip.colorPkId +
                             "' and PK_ID_KATASHIKI = '" + ip.katashikiPkId +
                             "' and PK_ID_MANUAL = '" + ip.manualPkId +
                             "' and PK_ID_DIVISION = '"+ip.UserDivisionID +
                             "' and IS_ACTIVE = 1 and START_SCHEDULE_PK_ID<='" +ip.PK_ID_SCHEDULE + "' and (END_SCHEDULE_PK_ID is null or END_SCHEDULE_PK_ID>'"+ip.PK_ID_SCHEDULE+"') order by SPEC_CHECK_ITEM_SEQUENCE ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref CheckItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.specCheckItemMapMaster = CheckItem;

            List<TB_M_SPEC_CHECKLIST_MASTER> tmpCheckItem = new List<TB_M_SPEC_CHECKLIST_MASTER>();
            whereCondition = " Where PK_ID_MODEL_CODE = " + ip.modelPkId + " and IS_ACTIVE = 1 and PK_ID_DIVISION="+ip.UserDivisionID+" order by SPEC_CHECK_ITEM_NAME ASC";
            log.Info("whereCondition :  " + whereCondition);
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCheckItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.specCheckItemList = tmpCheckItem;

            if (tmpCheckItem.Count > 0)
            {
                string SpecPkId = string.Join(",", tmpCheckItem.Select(x => x.PK_ID).ToArray());
                decimal[] SpecArray = tmpCheckItem.Select(x => x.PK_ID).ToArray();

                List<TB_M_SPEC_CONDITION> tmpSpecCondition = new List<TB_M_SPEC_CONDITION>();
                whereCondition = " Where PK_ID_SPEC_CHECKITEM in ( " + SpecPkId + " ) ORDER BY SPEC_CONDITION ASC";
                log.Info("whereCondition :  " + whereCondition);
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecCondition);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                /*
                    * For Inspection process mapping 
                    * 1. VHMS - Null/0 Spec conditions is available but problem source is not mapped -- Need to include
                    * 2. Spec conditions is available (exclude out of spec) but problem source is not mapped & Already mapped with inspection process -- Need to include
                    * 3. Spec conditions is available (exclude out of spec) but problem source is not mapped & VHMS yes spec item
                    *       & not mapped with inspection process -- Need to exclude
                */

                List<TB_M_PROCESS_SPEC_CONDITION_MAP> tmpFeedbackMap = new List<TB_M_PROCESS_SPEC_CONDITION_MAP>();
                whereCondition = " Where IS_ACTIVE = 1 and PK_ID_SPEC_CHECK_ITEM in ( " + SpecPkId + " )";
                log.Info("whereCondition :  " + whereCondition);
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpFeedbackMap);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                for (var i = 0; i < SpecArray.Length; i++)
                {
                    bool IsPresent = tmpSpecCondition.Any(cus => cus.PK_ID_SPEC_CHECKITEM == SpecArray[i]);

                    if (IsPresent == false)
                    {
                        op.specCheckItemList.RemoveAll(x => x.PK_ID == SpecArray[i]);
                    }
                    else
                    {
                        bool isMapped = CheckItem.Any(x => x.PK_ID_SPEC_CHECK_ITEM == SpecArray[i]);

                        if (isMapped)
                        {
                            var tmpspec = tmpSpecCondition.Where(x => x.PK_ID_SPEC_CHECKITEM == SpecArray[i]).ToArray();
                            op.specCheckItemCon.AddRange(tmpspec);
                        }
                        else
                        {
                            bool isSrcNotMapped = tmpSpecCondition.Where(x =>
                                                                   x.SPEC_CONDITION != "Out Of Spec" &&
                                                                   x.PK_ID_SPEC_CHECKITEM == SpecArray[i] &&
                                                                   x.IS_VHMS == true &&
                                                                   x.IS_ACTIVE == true &&
                                                                   x.PK_ID_PROBLEM_SRC == 0
                                                                    ).Any();
                            if (isSrcNotMapped)
                            {
                                op.specCheckItemList.RemoveAll(x => x.PK_ID == SpecArray[i]);
                                op.specCheckItemCon.RemoveAll(x => x.PK_ID_SPEC_CHECKITEM == SpecArray[i]);
                            }
                            else
                            {
                                var tmpspec = tmpSpecCondition.Where(x => x.PK_ID_SPEC_CHECKITEM == SpecArray[i]).ToArray();
                                op.specCheckItemCon.AddRange(tmpspec);
                            }

                        }

                    }
                }
            }

            return rc;
        }
    }
}
