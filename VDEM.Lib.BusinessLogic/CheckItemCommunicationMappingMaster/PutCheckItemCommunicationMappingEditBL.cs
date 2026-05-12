using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.CheckItemCommunicationMappingMaster;
using System.Collections.Generic;
using System.Linq;
using System;
using System.Data;
using System.Data.SqlClient;
using VDEM.Lib.BusinessLogic.CheckItemCommunicationMappingMaster;

namespace VDEM.Lib.BusinessLogic.CheckItemCommunicationMappingMaster
{
    public class PutCheckItemCommunicationMappingEditBL : BusinessLogicBC
    {
        public PutCheckItemCommunicationMappingEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a  CheckItem Mapping master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutCheckItemCommunicationMappingEdit(ref PutCheckItemCommunicationMappingEditIP ip, ref PutCheckItemCommunicationMappingEditOP op)
        {

            List<TB_M_PROCESS_AB_COND_MAP> tmpAddList = new List<TB_M_PROCESS_AB_COND_MAP>();
            List<TB_M_PROCESS_AB_COND_MAP> tmpEditList = new List<TB_M_PROCESS_AB_COND_MAP>();
         
            tmpAddList = ip.checkItemCommunicationMapMaster.Where(a => a.PK_ID == 0).ToList();
            tmpEditList = ip.checkItemCommunicationMapMaster.Where(a => (a.PK_ID > 0 && a.IS_ACTIVE == true)).ToList();
            
            if (tmpAddList.Count > 0)
            {
                PutCheckItemCommunicationMappingNewIP newIp = new PutCheckItemCommunicationMappingNewIP();
                PutCheckItemCommunicationMappingNewOP newOp = new PutCheckItemCommunicationMappingNewOP();
                PutCheckItemCommunicationMappingNewBL BL = new PutCheckItemCommunicationMappingNewBL(ref dbc);
                newIp.checkItemCommunicationMapMaster = tmpAddList;
                newIp.databaseCon = ip.databaseCon;
                int rc = BL.PutCheckItemCommunicationMappingNew(ref newIp, ref newOp);
                if (newOp.checkItemCommunicationMapMaster.Count > 0)
                {
                    op.checkItemCommunicationMapMaster = newOp.checkItemCommunicationMapMaster[0];
                }
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = newOp.returnMessage;
                    op.returnValue = newOp.returnValue;
                    return rc;
                }
            }

            if (tmpEditList.Count > 0)
            {


                List<TB_M_PROCESS_AB_COND_MAP> tmpCheckItemCommunicationMap = new List<TB_M_PROCESS_AB_COND_MAP>();
                for (int i = 0; i < ip.checkItemCommunicationMapMaster.Count; i++)
                {
                    if (ip.checkItemCommunicationMapMaster[i].PK_ID == 0)
                    {
                        op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.checkItemCommunicationMapMaster[i].PK_ID.ToString();
                        op.returnValue = -1;
                        return -1;
                    }
                    whereCondition = "WHERE PK_ID = " + ip.checkItemCommunicationMapMaster[i].PK_ID.ToString();

                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCheckItemCommunicationMap);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    tmpCheckItemCommunicationMap[i].PK_ID_PLANT = ip.checkItemCommunicationMapMaster[i].PK_ID_PLANT;
                    tmpCheckItemCommunicationMap[i].PK_ID_DIVISION = ip.checkItemCommunicationMapMaster[i].PK_ID_DIVISION;
                    tmpCheckItemCommunicationMap[i].PK_ID_DEPT = ip.checkItemCommunicationMapMaster[i].PK_ID_DEPT;
                    tmpCheckItemCommunicationMap[i].PK_ID_CHECK_ITEM = ip.checkItemCommunicationMapMaster[i].PK_ID_CHECK_ITEM;
                    tmpCheckItemCommunicationMap[i].PK_ID_PROCESS = ip.checkItemCommunicationMapMaster[i].PK_ID_PROCESS;
                    tmpCheckItemCommunicationMap[i].PK_ID_ABNORMAL_GROUP = ip.checkItemCommunicationMapMaster[i].PK_ID_ABNORMAL_GROUP;
                    tmpCheckItemCommunicationMap[i].PK_ID_ABNORMAL_CONDITION = ip.checkItemCommunicationMapMaster[i].PK_ID_ABNORMAL_CONDITION;
                    tmpCheckItemCommunicationMap[i].IS_ACTIVE = ip.checkItemCommunicationMapMaster[i].IS_ACTIVE;
                    tmpCheckItemCommunicationMap[i].IS_MAPPED = ip.checkItemCommunicationMapMaster[i].IS_MAPPED;
                    tmpCheckItemCommunicationMap[i].IS_PROBLEM_SOURCE = ip.checkItemCommunicationMapMaster[i].IS_PROBLEM_SOURCE;
                    tmpCheckItemCommunicationMap[i].IS_SHOP_QG = ip.checkItemCommunicationMapMaster[i].IS_SHOP_QG;
                    tmpCheckItemCommunicationMap[i].UPDATE_BY = ip.checkItemCommunicationMapMaster[i].UPDATE_BY;
                    tmpCheckItemCommunicationMap[i].UPDATE_DATE = DateTime.Now;

                    rc = dbc.Save(ref errorMessage, ref tmpCheckItemCommunicationMap);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                }
                if (tmpCheckItemCommunicationMap.Count > 0)
                {
                    op.checkItemCommunicationMapMaster = tmpCheckItemCommunicationMap[0]; ;
                }

            }

            op.returnValue = 2;

            return rc;
        }

        public int GetCheckItemCommunicationMappingCount(ref PutCheckItemCommunicationMappingEditIP ip, ref PutCheckItemCommunicationMappingEditOP op)
        {
            for (int i = 0; i < ip.delValues.Count; i++)
            {
                DataTable oData = new DataTable();
                string tempQuery = "Where PK_ID_CHECK_ITEM = '" + ip.delValues[i].CheckItemPkid +
                                         "' and PK_ID_ABNORMAL_GROUP = '" + ip.delValues[i].AbnormalGroupPkid +
                                          "' and PK_ID_ABNORMAL_CONDITION = '" + ip.delValues[i].AbnormalConditionPkid +
                                         "' and IS_ACTIVE = 1 ";

                string strQuery = "select Count(*) as tmpRow from TB_M_PROCESS_AB_COND_MAP " + tempQuery;
                rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oData);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnValue = rc;
                    op.returnMessage = errorMessage;
                    return rc;
                }

                int rowCount = Convert.ToInt32(oData.Rows[0]["tmpRow"]);

            }

            op.returnValue = 2;

            return rc;
        }
        public int PutCheckItemCommunicationDelete(ref PutCheckItemCommunicationMappingEditIP ip, ref PutCheckItemCommunicationMappingEditOP op)
        {
           
            if (ip.pkIds == null || ip.pkIds.Count == 0)
            {
                op.returnMessage = "No pkIds provided.";
                op.returnValue = -1;
                return -1;
            }

            string whereCondition = "WHERE PK_ID IN (" + string.Join(",", ip.pkIds) + ")";

            List<TB_M_PROCESS_AB_COND_MAP> tmpConmap = new List<TB_M_PROCESS_AB_COND_MAP>();
            int rc = dbc.Select(ref errorMessage, whereCondition, ref tmpConmap);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpConmap.Count != ip.pkIds.Count)
            {
                op.returnValue = -2;
                op.returnMessage = "Mismatch in Data Count for provided pkIds.";
                return -2;
            }
            foreach (var record in tmpConmap)
            {
                record.IS_ACTIVE = false;
            }

            rc = dbc.Save(ref errorMessage, ref tmpConmap);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            return rc;
        }

    }

}
