using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.InspCheckItemMaster;
using System.Collections.Generic;
using System.Data;
using System;
using System.Linq;

namespace VDEM.Lib.BusinessLogic.InspCheckItemMaster
{
    public class GetInspCheckItemListBL : BusinessLogicBC
    {
        public GetInspCheckItemListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch area master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing area master data</returns>
        public int GetInspCheckItemList(ref GetInspCheckItemListIP ip, ref GetInspCheckItemListOP op)
        {
            string tempQuery = string.Empty;
            List<TB_M_INSP_CHECKITEM> tmpInspCheckItem = new List<TB_M_INSP_CHECKITEM>();

            if (ip.isActive == "Deactivated")
            {
                ip.isActive = "0";
            }
            if (ip.isActive == "Active")
            {
                ip.isActive = "1";
            }

            whereCondition = "where PK_ID > 0";

            if (ip.plantPkId != "ALL" && ip.plantPkId != "")
            {
                whereCondition += " and PK_ID_PLANT = " + ip.plantPkId;
            }

            if (ip.divisionPkId != "ALL" && ip.divisionPkId != "")
            {
                whereCondition += " and PK_ID_DIVISION = " + ip.divisionPkId;
            }

            if (ip.departmentPkId != "ALL")
            {
                whereCondition += " and PK_ID_DEPARTMENT = " + ip.departmentPkId;
            }
            if (ip.inspectionLinePkId != "ALL")
            {
                whereCondition += " and PK_ID_INSPECTION_LINE = " + ip.inspectionLinePkId;
            }
            if (ip.modelPkId != "ALL")
            {
                whereCondition += " and PK_ID_MODEL_CODE = " + ip.modelPkId;
            }
            if (ip.areaMainPkId != "ALL")
            {
                whereCondition += " and PK_ID_AREA_MAIN = " + ip.areaMainPkId;
            }
            if (ip.vehicleAreaPkId != "ALL")
            {
                whereCondition += " and PK_ID_VEHICLE_AREA = " + ip.vehicleAreaPkId;
            }
            if (ip.priorityPkId != "ALL")
            {
                whereCondition += " and PK_ID_DEFECT_PRIORITY = " + ip.priorityPkId;
            }
            if (ip.zonePkId != "ALL")
            {
                whereCondition += " and PK_ID_VEHICLE_ZONE = " + ip.zonePkId;
            }
            if (ip.systemPkId != "ALL")
            {
                whereCondition += " and PK_ID_VEHICLE_SYSTEM = " + ip.systemPkId;
            }
            if (ip.fucntionPkId != "ALL")
            {
                whereCondition += " and PK_ID_VEHICLE_FUNCTION = " + ip.fucntionPkId;
            }
            if (ip.renInspPkId != "ALL")
            {
                whereCondition += " and PK_ID_RE_INSPECTION_LOCATION = " + ip.renInspPkId;
            }
            if (ip.mfgCatPkId != "ALL")
            {
                whereCondition += " and PK_ID_MANUFACTURING_PROCESS_CATEGORY = " + ip.mfgCatPkId;
            }
            if (ip.CheckItemPkId != "")
            {
                whereCondition += " and VEHICLE_INSPECTION_CHECK_ITEM = '" + ip.CheckItemPkId.Replace("'", "''") + "' ";
            }
            if (ip.isActive != "ALL")
            {
                if (ip.isActive == "Not Mapped")
                {
                    DataTable tmpCheckItem = new DataTable();
                    DataTable mapCheckItem = new DataTable();
                    DataTable traCheckItem = new DataTable();

                    List<decimal> mappedCheckItem = new List<decimal>();
                    List<decimal> transCheckItem = new List<decimal>();
                    List<decimal> Items = new List<decimal>();

                    string SqlQuery = @"select distinct PK_ID_INSP_CHECK_ITEM FROM TB_M_CHECK_ITEM_SFX_PR_MAP WHERE IS_ACTIVE = 1";
                    rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref mapCheckItem);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    if (mapCheckItem.Rows != null && mapCheckItem.Rows.Count > 0)
                    {
                        foreach (DataRow row in mapCheckItem.Rows)
                        {
                            mappedCheckItem.Add((decimal)row["PK_ID_INSP_CHECK_ITEM"]);
                        }
                    }

                    SqlQuery = @"Select PK_ID from TB_M_INSP_CHECKITEM ";
                    rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpCheckItem);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    if (tmpCheckItem.Rows != null && tmpCheckItem.Rows.Count > 0)
                    {
                        foreach (DataRow row in tmpCheckItem.Rows)
                        {
                            Items.Add((decimal)row["PK_ID"]);
                        }
                    }

                    SqlQuery = @"SELECT distinct PK_ID_CHECKITEM FROM VW_R_VEH_DEFECT_H
                                WHERE PK_ID_CHECKITEM != 0 AND PK_ID_CHECKITEM IS NOT NULL
                                AND DECLARATION_TYPE IN (1,5)";
                    rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref traCheckItem);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    if (traCheckItem.Rows != null && traCheckItem.Rows.Count > 0)
                    {
                        foreach (DataRow row in traCheckItem.Rows)
                        {
                            transCheckItem.Add((decimal)row["PK_ID_CHECKITEM"]);
                        }
                    }

                    var unioun = transCheckItem.Union(mappedCheckItem).ToList();
                    var result = Items.Except(unioun).ToList();

                    if (result.Count > 0)
                    {
                        string PkIds = string.Join(",", result.ToArray());
                        whereCondition += " and PK_ID in ( " + PkIds + " ) ";
                    }
                }
                else
                {
                    whereCondition += " and IS_ACTIVE = " + ip.isActive;
                }
            }

            tempQuery = whereCondition;

            if (ip.pageSize > 0 && ip.pageIndex > 0)
            {
                whereCondition += " order by VEHICLE_INSPECTION_CHECK_ITEM ASC offset " + ip.pageSize * (ip.pageIndex - 1) + " Rows fetch next " + ip.pageSize + " rows only";
            }
            else
            {
                whereCondition += " order by VEHICLE_INSPECTION_CHECK_ITEM ASC  ";
            }


            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpInspCheckItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.inspCheckItemMaster = tmpInspCheckItem;

            for (int i = 0; i < op.inspCheckItemMaster.Count; i++)
            {
                List<TB_M_CHKITEM_GR_ABNORML_CON_MAP> tmCheckItemGrOpAbnormal = new List<TB_M_CHKITEM_GR_ABNORML_CON_MAP>();
                whereCondition = " Where PK_ID_INSP_CHEKITEM = " + op.inspCheckItemMaster[i].PK_ID;

                rc = dbc.Select(ref errorMessage, whereCondition, ref tmCheckItemGrOpAbnormal);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                
                if (tmCheckItemGrOpAbnormal.Count == 0)
                {

                    for (int j = 0; j < 1; j++)
                    {
                        CheckGroupPresnt ispresent = new CheckGroupPresnt();
                        ispresent.pkId = op.inspCheckItemMaster[i].PK_ID;
                        ispresent.isPresent = true;
                        op.isGroupPresent.Add(ispresent);
                    }
                }
                List<TB_M_PROCESS_AB_COND_MAP> TotalAbhnormalCond = new List<TB_M_PROCESS_AB_COND_MAP>();
                List<TB_M_PROCESS_AB_COND_MAP> tmpCommunicationA = new List<TB_M_PROCESS_AB_COND_MAP>();
                List<TB_M_PROCESS_AB_COND_MAP> tmpCommunicationB = new List<TB_M_PROCESS_AB_COND_MAP>();
                List<TB_M_PROCESS_AB_COND_MAP> tmpCommunicationBVHMS = new List<TB_M_PROCESS_AB_COND_MAP>();
                List<TB_M_PROCESS_AB_COND_MAP> tmp3 = new List<TB_M_PROCESS_AB_COND_MAP>();
                List<TB_M_PROCESS_AB_COND_MAP> tmp4 = new List<TB_M_PROCESS_AB_COND_MAP>();
                List<TB_M_PROCESS_AB_COND_MAP> tmp5 = new List<TB_M_PROCESS_AB_COND_MAP>();
                bool hasRankA = false;
                bool hasRankB = false;
                bool hasRankBVHMS = false;

                whereCondition = "WHERE PK_ID_CHECK_ITEM = " + op.inspCheckItemMaster[i].PK_ID
                                        + "AND  IS_ACTIVE = 1";

                rc = dbc.Select(ref errorMessage, whereCondition, ref TotalAbhnormalCond);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                foreach (var abnormalCondition in tmCheckItemGrOpAbnormal
                .Concat(tmCheckItemGrOpAbnormal)
                .Where(ac => ac.IS_ACTIVE == true)) 
                            {
                    tmpCommunicationA.Clear();
                    tmpCommunicationB.Clear();
                    tmp3.Clear();
                    tmp4.Clear();
                    tmp5.Clear();

                    

                    if (abnormalCondition.PK_ID_DEFECT_RANK != 2 && abnormalCondition.PK_ID_DEFECT_RANK != 1 && abnormalCondition.IS_VHMS == false)
                    {
                        hasRankB = true;
                        tmpCommunicationB = TotalAbhnormalCond
                        .Where(x => x.PK_ID_ABNORMAL_CONDITION == abnormalCondition.PK_ID_ABNORMAL_CONDITION)
                        .ToList();
                    }


                    if (abnormalCondition.PK_ID_DEFECT_RANK != 2 && abnormalCondition.PK_ID_DEFECT_RANK != 1 && abnormalCondition.IS_VHMS == true)
                    {
                        hasRankBVHMS = true;
                        tmpCommunicationBVHMS = TotalAbhnormalCond
                            .Where(x => x.PK_ID_ABNORMAL_CONDITION == abnormalCondition.PK_ID_ABNORMAL_CONDITION)
                            .ToList();
                    }


                    if (abnormalCondition.PK_ID_DEFECT_RANK == 2 || abnormalCondition.PK_ID_DEFECT_RANK == 1)
                    {
                        hasRankA = true;
                        tmpCommunicationA = TotalAbhnormalCond
                        .Where(x => x.PK_ID_ABNORMAL_CONDITION == abnormalCondition.PK_ID_ABNORMAL_CONDITION)
                        .ToList();
                    }
                    if(tmpCommunicationA.Count() > 0)
                    {
                        hasRankA = false;
                    }
                    if(tmpCommunicationB.Count() > 0)
                    {
                        hasRankB = false;
                    }
                    if (tmpCommunicationBVHMS.Count() > 0)
                    {
                        hasRankBVHMS = false;
                    }

 

                    if (tmpCommunicationB.Count() > 0)
                    {
                        if (tmpCommunicationB.All(item => item.IS_PROBLEM_SOURCE == false))
                        {
                            CheckCommunicationPresnt ispresent = new CheckCommunicationPresnt();
                            ispresent.pkId = op.inspCheckItemMaster[i].PK_ID;
                            ispresent.isPresent = true;
                            op.isCommunication1.Add(ispresent);
                        }
                    }
                    if (hasRankB == true)
                    {
                        CheckCommunicationPresnt ispresent = new CheckCommunicationPresnt();
                        ispresent.pkId = op.inspCheckItemMaster[i].PK_ID;
                        ispresent.isPresent = true;
                        op.isCommunication1.Add(ispresent);
                    }
                    if (tmpCommunicationBVHMS.Count() > 0)
                    {
                        if (tmpCommunicationBVHMS.All(item => item.IS_PROBLEM_SOURCE == false))
                        {
                            CheckCommunicationPresnt ispresent = new CheckCommunicationPresnt();
                            ispresent.pkId = op.inspCheckItemMaster[i].PK_ID;
                            ispresent.isPresent = true;
                            op.isCommunication2.Add(ispresent);
                        }
                    }
                    if (hasRankBVHMS == true)
                    {
                        CheckCommunicationPresnt ispresent = new CheckCommunicationPresnt();
                        ispresent.pkId = op.inspCheckItemMaster[i].PK_ID;
                        ispresent.isPresent = true;
                        op.isCommunication2.Add(ispresent);
                    }

                    if (tmpCommunicationA.Count() > 0)
                    {
                        if (tmpCommunicationA.All(item => item.IS_PROBLEM_SOURCE == false))
                        {
                            CheckCommunicationPresnt ispresent = new CheckCommunicationPresnt();
                            ispresent.pkId = op.inspCheckItemMaster[i].PK_ID;
                            ispresent.isPresent = true;
                            op.isCommunication2.Add(ispresent);
                        }
                    }
                    if (hasRankA == true)
                    {
                        CheckCommunicationPresnt ispresent = new CheckCommunicationPresnt();
                        ispresent.pkId = op.inspCheckItemMaster[i].PK_ID;
                        ispresent.isPresent = true;
                        op.isCommunication2.Add(ispresent);
                    }
                }

                

            }

            DataTable oData = new DataTable();
            string strQuery = "select Count(*) as tmpRow from TB_M_INSP_CHECKITEM " + tempQuery;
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

        public int GetInspCheckItemAutoCom(ref GetInspCheckItemListIP ip, ref GetInspCheckItemListOP op)
        {
            DataTable tmpCheckItem = new DataTable();
            string SqlQuery = @"SELECT VEHICLE_INSPECTION_CHECK_ITEM FROM TB_M_INSP_CHECKITEM WHERE PK_ID_DIVISION="+ip.divisionPkId + " order by VEHICLE_INSPECTION_CHECK_ITEM";
            log.Info("whereCondition :  " + SqlQuery);
            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpCheckItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpCheckItem.Rows != null && tmpCheckItem.Rows.Count > 0)
            {
                foreach (DataRow row in tmpCheckItem.Rows)
                {
                    op.checkItems.Add(row["VEHICLE_INSPECTION_CHECK_ITEM"].ToString());
                }
            }

            return rc;
        }
    }
}
