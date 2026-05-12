using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SpecCheckItemCommunicationMappingMaster;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Diagnostics;

namespace VDEM.Lib.BusinessLogic.SpecCheckItemCommunicationMappingMaster
{
    public class GetSpecCheckItemCommunicationMappingDetailBL : BusinessLogicBC
    {
        public GetSpecCheckItemCommunicationMappingDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific SpecCheckItemCommunicationMapping.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing SpecCheckItemCommunicationMapping data</returns>
        public int GetSpecCheckItemCommunicationMappingDetail(ref GetSpecCheckItemCommunicationMappingDetailIP ip, ref GetSpecCheckItemCommunicationMappingDetailOP op)
        {
            
            TB_M_PROCESS_SPEC_CONDITION_MAP tmpProcess = new TB_M_PROCESS_SPEC_CONDITION_MAP();
            whereCondition = " Where PK_ID_SPEC_CHECK_ITEM = " + ip.pkSpecItemId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpProcess);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<TB_M_PROCESS_SPEC_CONDITION_MAP> CheckItem = new List<TB_M_PROCESS_SPEC_CONDITION_MAP>();
            whereCondition = " Where PK_ID_SPEC_CHECK_ITEM = '" + tmpProcess.PK_ID_SPEC_CHECK_ITEM +
                             "' and IS_ACTIVE = 1 ";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref CheckItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.specCheckItemCommunicationMapMaster = CheckItem;

            List<TB_M_SPEC_CHECKLIST_MASTER> tmpSpecChekItem = new List<TB_M_SPEC_CHECKLIST_MASTER>();
            whereCondition = " Where PK_ID = " + tmpProcess.PK_ID_SPEC_CHECK_ITEM + " and IS_ACTIVE = 1 ";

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
                whereCondition = " Where PK_ID_SPEC_CHECKITEM in ( " + SpecPkId + " ) ";
                
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecCondition);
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
                        var tmpspec = tmpSpecCondition.Where(x => x.PK_ID_SPEC_CHECKITEM == SpecArray[i]).ToArray();
                        op.specCheckItemCon.AddRange(tmpspec);
                    }
                }
            }
            string values = string.Join(",", CheckItem.Select(x => x.PK_ID_LINE).Distinct().ToArray());

            if (!string.IsNullOrEmpty(values))
            {

                var res = op.specCheckItemCommunicationMapMaster.GroupBy(x => new {
                    x.PK_ID_PLANT,
                    x.PK_ID_DIVISION,
                    x.PK_ID_DEPT,
                    x.PK_ID_LINE,
                    x.PK_ID_PROCESS,
                    x.PK_ID_SPEC_CHECK_ITEM,
                    x.PK_ID_SPEC_CONDITION,
                }).ToList();

                op.specCheckItemCommunicationMapMaster = res.Select(c => new TB_M_PROCESS_SPEC_CONDITION_MAP()
                {
                    PK_ID = c.FirstOrDefault().PK_ID,
                    PK_ID_PROCESS = c.Key.PK_ID_PROCESS,
                    PK_ID_PLANT = c.Key.PK_ID_PLANT,
                    PK_ID_DIVISION = c.Key.PK_ID_DIVISION,
                    PK_ID_DEPT = c.Key.PK_ID_DEPT,
                    PK_ID_LINE = c.Key.PK_ID_LINE,
                    PK_ID_SPEC_CHECK_ITEM = c.Key.PK_ID_SPEC_CHECK_ITEM,
                    PK_ID_SPEC_CONDITION = c.Key.PK_ID_SPEC_CONDITION,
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
