using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SpecCheckItemMappingMaster;
using System.Collections.Generic;
using System.Linq;
using System.Data;

namespace VDEM.Lib.BusinessLogic.SpecCheckItemMappingMaster
{
    public class GetSpecCheckItemMappingDetailBL : BusinessLogicBC
    {
        public GetSpecCheckItemMappingDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific SpecCheckItemMapping.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing SpecCheckItemMapping data</returns>
        public int GetSpecCheckItemMappingDetail(ref GetSpecCheckItemMappingDetailIP ip, ref GetSpecCheckItemMappingDetailOP op)
        {
            
            TB_M_SPEC_CHECKLIST_MAPPING tmpCheckItem = new TB_M_SPEC_CHECKLIST_MAPPING();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCheckItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<TB_M_SPEC_CHECKLIST_MAPPING> CheckItem = new List<TB_M_SPEC_CHECKLIST_MAPPING>();
            whereCondition = " Where PK_ID_PROCESS = '" + tmpCheckItem.PK_ID_PROCESS +
                             "' and PK_ID_PLANT = '" + tmpCheckItem.PK_ID_PLANT +
                              "' and PK_ID_DIVISION = '" + tmpCheckItem.PK_ID_DIVISION +
                              "' and PK_ID_MODEL = '" + tmpCheckItem.PK_ID_MODEL +
                             "' and PK_ID_SUFFIX = '" + tmpCheckItem.PK_ID_SUFFIX +
                             "' and PK_ID_COLOR = '" + tmpCheckItem.PK_ID_COLOR +
                             "' and PK_ID_KATASHIKI = '" + tmpCheckItem.PK_ID_KATASHIKI +
                             "' and PK_ID_MANUAL = '" + tmpCheckItem.PK_ID_MANUAL +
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

            List<TB_M_SPEC_CHECKLIST_MASTER> tmpSpecChekItem = new List<TB_M_SPEC_CHECKLIST_MASTER>();
            whereCondition = " Where PK_ID_MODEL_CODE = " + tmpCheckItem.PK_ID_MODEL + " and IS_ACTIVE = 1 AND PK_ID_DIVISION="+tmpCheckItem.PK_ID_DIVISION+" order by SPEC_CHECK_ITEM_NAME ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecChekItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.specCheckItemMaster = tmpSpecChekItem;

            if (tmpSpecChekItem.Count > 0)
            {
                string SpecPkId = string.Join(",", tmpSpecChekItem.Select(x => x.PK_ID).ToArray());
                decimal[] SpecArray = tmpSpecChekItem.Select(x => x.PK_ID).ToArray();

                List<TB_M_SPEC_CONDITION> tmpSpecCondition = new List<TB_M_SPEC_CONDITION>();
                whereCondition = " Where PK_ID_SPEC_CHECKITEM in ( " + SpecPkId + " ) ORDER BY SPEC_CONDITION ASC";
                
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
                        op.specCheckItemMaster.RemoveAll(x => x.PK_ID == SpecArray[i]);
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
                                op.specCheckItemMaster.RemoveAll(x => x.PK_ID == SpecArray[i]);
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

            DataTable oDtSpecItem = new DataTable();
            string strQuery = @"SELECT MM.MODEL_NAME, PM.PLANT_NAME ,LM.LINE_NAME , LM.PK_ID  FROM TB_M_LINE_MASTER LM
	                            LEFT JOIN TB_M_PLANT_MASTER PM ON PM.PK_ID = LM.PK_ID_PLANT
	                            LEFT JOIN TB_M_MODEL_MASTER MM ON  MM.PK_ID = " + tmpCheckItem.PK_ID_MODEL +
	                            "WHERE LM.PK_ID in (SELECT PK_ID_LINE FROM TB_M_PROCESS_MASTER WHERE PK_ID = "+ tmpCheckItem.PK_ID_PROCESS + ")";
            rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oDtSpecItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (oDtSpecItem != null && oDtSpecItem.Rows != null && oDtSpecItem.Rows.Count > 0)
            {
                op.modelName = oDtSpecItem.Rows[0]["MODEL_NAME"].ToString();
                op.plantName = oDtSpecItem.Rows[0]["PLANT_NAME"].ToString();
                op.lineName = oDtSpecItem.Rows[0]["LINE_NAME"].ToString();
                op.linePkId = oDtSpecItem.Rows[0]["PK_ID"].ToString();
            }

            return rc;
        }
    }
}
