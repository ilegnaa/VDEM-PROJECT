using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.CheckItemCommunicationMappingMaster;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System;
using VDEM.Lib.BusinessLogic.CheckItemCommunicationMappingMaster;

namespace VDEM.Lib.BusinessLogic.CheckItemCommunicationMappingMaster
{
    public class GetCheckItemCommunicationMappingListBL : BusinessLogicBC
    {
        public GetCheckItemCommunicationMappingListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch CheckItem Mapping master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing CheckItem Mapping master data</returns>
        public int GetCheckItemCommunicationMappingList(ref GetCheckItemCommunicationMappingListIP ip, ref GetCheckItemCommunicationMappingListOP op)
        {
            
            string tempQuery = string.Empty;
            List<TB_M_PROCESS_AB_COND_MAP> tmpCheckItem = new List<TB_M_PROCESS_AB_COND_MAP>();

            string whereCondition = "WHERE 1=1";

            if (!string.IsNullOrEmpty(ip.linePkId) && ip.linePkId != "ALL")
            {
                whereCondition += " and PK_ID_LINE = " + ip.linePkId;
            }

            if (!string.IsNullOrEmpty(ip.processPkId) && ip.processPkId != "ALL")
            {
                whereCondition += " and PK_ID_PROCESS = " + ip.processPkId;
            }


            if (!string.IsNullOrEmpty(ip.AbnormalGroupPkId) && ip.AbnormalGroupPkId != "ALL")
            {
                whereCondition += " and PK_ID_ABNORMAL_GROUP = " + ip.AbnormalGroupPkId;
            }

            if (!string.IsNullOrEmpty(ip.AbnormalConditionPkId) && ip.AbnormalConditionPkId != "ALL")
            {
                whereCondition += " and PK_ID_ABNORMAL_CONDITION = " + ip.AbnormalConditionPkId;
            }

            if (!string.IsNullOrEmpty(ip.CheckItemPkId) && ip.CheckItemPkId != "ALL")
            {
                whereCondition += " and PK_ID_CHECK_ITEM = " + ip.CheckItemPkId;
            }
            

            whereCondition += " and IS_ACTIVE = 1";

            tempQuery = whereCondition;
            if (ip.pageIndex <= 0 || ip.pageSize <= 0)
            {
                throw new ArgumentException("Invalid page index or size");
            }

            whereCondition += " order by PK_ID ASC offset " + ip.pageSize * (ip.pageIndex - 1) + " Rows fetch next " + ip.pageSize + " rows only";

            

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCheckItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.checkItemCommunicationMapMaster = tmpCheckItem;
            
            if (op.checkItemCommunicationMapMaster.Count > 0)
            {
                op.checkItemCommunicationMapMaster = op.checkItemCommunicationMapMaster.GroupBy(x => new {
                    x.PK_ID_PROCESS,
                    x.PK_ID_PLANT,
                    x.PK_ID_LINE,
                    x.PK_ID_DIVISION,
                    x.PK_ID_DEPT,
                    x.PK_ID_CHECK_ITEM,
                    x.PK_ID_ABNORMAL_GROUP,
                    x.PK_ID_ABNORMAL_CONDITION
                }).ToList().Select(c => new TB_M_PROCESS_AB_COND_MAP()
                {
                    PK_ID = c.FirstOrDefault().PK_ID,
                    PK_ID_PROCESS = c.Key.PK_ID_PROCESS,
                    PK_ID_PLANT = c.Key.PK_ID_PLANT,
                    PK_ID_DIVISION = c.Key.PK_ID_DIVISION,
                    PK_ID_DEPT = c.Key.PK_ID_DEPT,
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
            }
            DataTable oData = new DataTable();
            string strQuery = "select Count(*) as tmpRow from TB_M_PROCESS_AB_COND_MAP " + tempQuery;
            rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oData);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnValue = rc;
                op.returnMessage = errorMessage;
                return rc;
            }

            op.RowCount = Convert.ToInt32(oData.Rows[0]["tmpRow"]);

            return rc;
        }
    }
}
