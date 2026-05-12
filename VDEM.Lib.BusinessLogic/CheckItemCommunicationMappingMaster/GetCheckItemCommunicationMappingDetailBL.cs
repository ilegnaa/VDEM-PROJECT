using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.CheckItemCommunicationMappingMaster;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Diagnostics;

namespace VDEM.Lib.BusinessLogic.CheckItemCommunicationMappingMaster
{
    public class GetCheckItemCommunicationMappingDetailBL : BusinessLogicBC
    {
        public GetCheckItemCommunicationMappingDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of ific CheckItemCommunicationMapping.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing CheckItemCommunicationMapping data</returns>
        public int GetCheckItemCommunicationMappingDetail(ref GetCheckItemCommunicationMappingDetailIP ip, ref GetCheckItemCommunicationMappingDetailOP op)
        {
            
            TB_M_PROCESS_AB_COND_MAP tmpProcess = new TB_M_PROCESS_AB_COND_MAP();
            whereCondition = " Where PK_ID_CHECK_ITEM = " + ip.pkCheckItemId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpProcess);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<TB_M_PROCESS_AB_COND_MAP> CheckItem = new List<TB_M_PROCESS_AB_COND_MAP>();
            whereCondition = " Where PK_ID_CHECK_ITEM = '" + tmpProcess.PK_ID_CHECK_ITEM +
                             "' and IS_ACTIVE = 1 ";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref CheckItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.CheckItemCommunicationMapMaster = CheckItem;

            List<TB_M_INSP_CHECKITEM> tmpChekItem = new List<TB_M_INSP_CHECKITEM>();
            whereCondition = " Where PK_ID = " + tmpProcess.PK_ID_CHECK_ITEM + " and IS_ACTIVE = 1 ";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpChekItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.CheckItemMaster = tmpChekItem;

            if (tmpChekItem.Count > 0)
            {
                string PkId = string.Join(",", tmpChekItem.Select(x => x.PK_ID).ToArray());
                decimal[] Array = tmpChekItem.Select(x => x.PK_ID).ToArray();

                List<TB_M_CHKITEM_GR_ABNORML_CON_MAP> tmpCondition = new List<TB_M_CHKITEM_GR_ABNORML_CON_MAP>();
                whereCondition = " Where PK_ID_INSP_CHEKITEM in ( " + PkId + " ) ";
                
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCondition);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                for (var i = 0; i < Array.Length; i++)
                {
                    bool IsPresent = tmpCondition.Any(cus => cus.PK_ID_INSP_CHEKITEM == Array[i]);

                    if (IsPresent == false)
                    {
                        op.CheckItemMaster.RemoveAll(x => x.PK_ID == Array[i]);
                    }
                    else
                    {
                        
                        var tmp = tmpCondition.Where(x => x.PK_ID_INSP_CHEKITEM == Array[i]).ToArray();

                        foreach (var item in tmp)
                        {
                          
                            List<TB_M_ABNORMAL_GROUP> tmpabnormalGroupData = new List<TB_M_ABNORMAL_GROUP>();
                            whereCondition = " Where PK_ID = " + item.PK_ID_ABNORMAL_GROUP + " and IS_ACTIVE = 1 ";

                            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpabnormalGroupData);
                            if (rc < 0)
                            {
                                log.Error("Error: " + errorMessage);
                                op.returnMessage = errorMessage;
                                op.returnValue = rc;
                                return rc;
                            }
                            op.AbnormalGroupMaster = tmpabnormalGroupData;


                            
                            List<TB_M_ABNORMAL_CONDITION> tmpabnormalConditionData = new List<TB_M_ABNORMAL_CONDITION>();
                           
                            whereCondition = " Where PK_ID = " + item.PK_ID_ABNORMAL_CONDITION + " and IS_ACTIVE = 1 ";

                            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpabnormalConditionData);
                            if (rc < 0)
                            {
                                log.Error("Error: " + errorMessage);
                                op.returnMessage = errorMessage;
                                op.returnValue = rc;
                                return rc;
                            }
                            op.AbnormalConditionMaster = tmpabnormalConditionData;
                        }

                        
                        op.AbnormalGrpMapMaster.AddRange(tmp);
                    }
                }

            }
            string values = string.Join(",", CheckItem.Select(x => x.PK_ID_LINE).Distinct().ToArray());

            if (!string.IsNullOrEmpty(values))
            {

                var res = op.CheckItemCommunicationMapMaster.GroupBy(x => new {
                    x.PK_ID_PLANT,
                    x.PK_ID_DIVISION,
                    x.PK_ID_DEPT,
                    x.PK_ID_LINE,
                    x.PK_ID_PROCESS,
                    x.PK_ID_CHECK_ITEM,
                    x.PK_ID_ABNORMAL_GROUP,
                    x.PK_ID_ABNORMAL_CONDITION
                }).ToList();

                op.CheckItemCommunicationMapMaster = res.Select(c => new TB_M_PROCESS_AB_COND_MAP()
                {
                    PK_ID = c.FirstOrDefault().PK_ID,
                    PK_ID_PROCESS = c.Key.PK_ID_PROCESS,
                    PK_ID_PLANT = c.Key.PK_ID_PLANT,
                    PK_ID_DIVISION = c.Key.PK_ID_DIVISION,
                    PK_ID_DEPT = c.Key.PK_ID_DEPT,
                    PK_ID_LINE = c.Key.PK_ID_LINE,
                    PK_ID_CHECK_ITEM = c.Key.PK_ID_CHECK_ITEM,
                    PK_ID_ABNORMAL_GROUP = c.Key.PK_ID_ABNORMAL_GROUP,
                    PK_ID_ABNORMAL_CONDITION = c.Key.PK_ID_ABNORMAL_CONDITION,
                    IS_MAPPED = c.FirstOrDefault().IS_MAPPED,
                    IS_PROBLEM_SOURCE = c.FirstOrDefault().IS_PROBLEM_SOURCE,
                    IS_SHOP_QG = c.FirstOrDefault().IS_SHOP_QG,
                    IS_ACTIVE = c.FirstOrDefault().IS_ACTIVE,
                    CREATED_BY = c.FirstOrDefault().CREATED_BY,
                    CREATED_DATE = c.FirstOrDefault().CREATED_DATE,
                    UPDATE_BY = c.FirstOrDefault().UPDATE_BY,
                    UPDATE_DATE = c.FirstOrDefault().UPDATE_DATE
                }).ToList();


                List<TB_M_PROCESS_MASTER> tmpItem = new List<TB_M_PROCESS_MASTER>();
                whereCondition = " Where PK_ID_LINE in ( " + values + " )";

                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpItem);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                op.processList = tmpItem;
            }

      
            DataTable oDtProcess = new DataTable();
            string strQuery = @"
                SELECT PM.PLANT_NAME, LM.LINE_NAME, LM.PK_ID 
                FROM TB_M_LINE_MASTER LM
                LEFT JOIN TB_M_PLANT_MASTER PM ON PM.PK_ID = LM.PK_ID_PLANT
                WHERE LM.PK_ID IN (
                    SELECT PK_ID_LINE 
                    FROM TB_M_PROCESS_MASTER 
                    WHERE PK_ID = " + tmpProcess.PK_ID_PROCESS + @"
                )";

            rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oDtProcess);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (oDtProcess != null && oDtProcess.Rows != null && oDtProcess.Rows.Count > 0)
            {
                op.plantName = oDtProcess.Rows[0]["PLANT_NAME"].ToString();
                op.lineName = oDtProcess.Rows[0]["LINE_NAME"].ToString();
            }

            return rc;
        }
    }
}
