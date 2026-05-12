using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SpecCheckItemMaster;
using System.Collections.Generic;
using System.Data;
using System;
using System.Linq;
using VDEM.Lib.Interface.InspCheckItemMaster;

namespace VDEM.Lib.BusinessLogic.SpecCheckItemMaster
{
    public class GetSpecCheckItemListBL : BusinessLogicBC
    {
        public GetSpecCheckItemListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch SpecCheckItemList data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing SpecCheckItemList master data</returns>
        public int GetSpecCheckItemList(ref GetSpecCheckItemListIP ip, ref GetSpecCheckItemListOP op)
        {
            
            string tempQuery = string.Empty;
            List<TB_M_SPEC_CHECKLIST_MASTER> tmpSpecCheckItem = new List<TB_M_SPEC_CHECKLIST_MASTER>();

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
            if (ip.specElementPkId != "ALL")
            {
                whereCondition += " and PK_ID_SPEC_ELEMENT = " + ip.specElementPkId;
            }
            if (ip.rankPkId != "ALL")
            {
                whereCondition += " and PK_ID_DEFECT_RANK = " + ip.rankPkId;
            }
            if (ip.priorityPkId != "ALL")
            {
                whereCondition += " and PK_ID_DEFECT_PRIORITY = " + ip.priorityPkId;
            }
            if (ip.respoPkId != "ALL")
            {
                whereCondition += " and PK_ID_DEFECT_RESPONSIBILITY = " + ip.respoPkId;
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
            if (ip.inspMethPkId != "ALL")
            {
                whereCondition += " and PK_ID_INSPECTION_METHOD = " + ip.inspMethPkId;
            }
            if (ip.renInspPkId != "ALL")
            {
                whereCondition += " and PK_ID_RE_INSPECTION_LOCATION = " + ip.renInspPkId;
            }
            if (ip.mfgCatPkId != "ALL")
            {
                whereCondition += " and PK_ID_MANUFACTURING_PROCESS_CATEGORY = " + ip.mfgCatPkId;
            }
            if (ip.SpecItemPkId != "")
            {
                whereCondition += " and SPEC_CHECK_ITEM_NAME = '" + ip.SpecItemPkId.Replace("'", "''") + "' ";
            }
            if (ip.isActive != "ALL")
            {
                if (ip.isActive != "ALL")
                {
                    if (ip.isActive == "Not Mapped")
                    {
                        DataTable tmpSpecItem = new DataTable();
                        DataTable mapSpecItem = new DataTable();
                        DataTable traSpecItem = new DataTable();

                        List<decimal> mappedSpecItem = new List<decimal>();
                        List<decimal> transSpecItem = new List<decimal>();
                        List<decimal> Items = new List<decimal>();

                        string SqlQuery = @"select distinct PK_ID_SPEC_CHECK_ITEM FROM TB_M_SPEC_CHECKLIST_MAPPING WHERE IS_ACTIVE = 1";
                        rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref mapSpecItem);
                        if (rc < 0)
                        {
                            log.Error("Error: " + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }

                        if (mapSpecItem.Rows != null && mapSpecItem.Rows.Count > 0)
                        {
                            foreach (DataRow row in mapSpecItem.Rows)
                            {
                                mappedSpecItem.Add((decimal)row["PK_ID_SPEC_CHECK_ITEM"]);
                            }
                        }

                        SqlQuery = @"Select PK_ID from TB_M_SPEC_CHECKLIST_MASTER";
                        rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpSpecItem);
                        if (rc < 0)
                        {
                            log.Error("Error: " + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }

                        if (tmpSpecItem.Rows != null && tmpSpecItem.Rows.Count > 0)
                        {
                            foreach (DataRow row in tmpSpecItem.Rows)
                            {
                                Items.Add((decimal)row["PK_ID"]);
                            }
                        }

                        SqlQuery = @"SELECT distinct PK_ID_CHECKITEM FROM VW_R_VEH_DEFECT_H
                                WHERE PK_ID_CHECKITEM != 0 AND PK_ID_CHECKITEM IS NOT NULL
                                AND DECLARATION_TYPE IN (2,6)";
                        rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref traSpecItem);
                        if (rc < 0)
                        {
                            log.Error("Error: " + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }

                        if (traSpecItem.Rows != null && traSpecItem.Rows.Count > 0)
                        {
                            foreach (DataRow row in traSpecItem.Rows)
                            {
                                transSpecItem.Add((decimal)row["PK_ID_CHECKITEM"]);
                            }
                        }

                        var unioun = transSpecItem.Union(mappedSpecItem).ToList();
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
            }

            tempQuery = whereCondition;

            if (ip.pageSize > 0 && ip.pageIndex > 0)
            {
                whereCondition += " order by SPEC_CHECK_ITEM_NAME ASC offset " + ip.pageSize * (ip.pageIndex - 1) + " Rows fetch next " + ip.pageSize + " rows only";
            }
            else
            {
                whereCondition += " order by SPEC_CHECK_ITEM_NAME ASC  " ;
            }
            

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecCheckItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.specCheckItemMaster = tmpSpecCheckItem;

            for (int i = 0; i < op.specCheckItemMaster.Count; i++)
            {

                List<TB_M_SPEC_CONDITION> tmCheckItemGrOpAbnormal = new List<TB_M_SPEC_CONDITION>();
                whereCondition = "WHERE PK_ID_SPEC_CHECKITEM = " + op.specCheckItemMaster[i].PK_ID +
                  " AND PK_ID_ABNORMAL_CONDITION IS NOT NULL AND SPEC_CONDITION!= 'Out Of Spec'";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmCheckItemGrOpAbnormal);

                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }


                List<TB_M_PROCESS_SPEC_CONDITION_MAP> tmpCommunicationA = new List<TB_M_PROCESS_SPEC_CONDITION_MAP>();
                List<TB_M_PROCESS_SPEC_CONDITION_MAP> TotalSpecCondition = new List<TB_M_PROCESS_SPEC_CONDITION_MAP>();
                List<TB_M_PROCESS_SPEC_CONDITION_MAP> tmpCommunicationB = new List<TB_M_PROCESS_SPEC_CONDITION_MAP>();
                List<TB_M_PROCESS_SPEC_CONDITION_MAP> tmpCommunicationBVHMS = new List<TB_M_PROCESS_SPEC_CONDITION_MAP>();

                bool hasRankA = false;
                bool hasRankB = false;
                bool hasRankBVHMS = false;

                whereCondition = "WHERE PK_ID_SPEC_CHECK_ITEM = " + op.specCheckItemMaster[i].PK_ID +
                                        " AND  IS_ACTIVE = 1";

                rc = dbc.Select(ref errorMessage, whereCondition, ref TotalSpecCondition);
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
                        CheckConditionPresnt ispresent = new CheckConditionPresnt();
                        ispresent.pkId = op.specCheckItemMaster[i].PK_ID;
                        ispresent.isPresent = true;
                        op.isGroupPresent.Add(ispresent);
                    }
                }
                foreach (var abnormalCondition in tmCheckItemGrOpAbnormal
                 .Concat(tmCheckItemGrOpAbnormal)
                 .Where(ac => ac.IS_ACTIVE == true)) 
                {
                    tmpCommunicationA.Clear();
                    tmpCommunicationB.Clear();
                    tmpCommunicationBVHMS.Clear();
                  
                    if (tmpSpecCheckItem[i].PK_ID_DEFECT_RANK != 2 && tmpSpecCheckItem[i].PK_ID_DEFECT_RANK != 1 && abnormalCondition.IS_VHMS == false)
                    {
                        hasRankB = true;
                        tmpCommunicationB = TotalSpecCondition
                        .Where(x => x.PK_ID_SPEC_CONDITION == abnormalCondition.PK_ID)
                        .ToList();
                    }

                    if ((tmpSpecCheckItem[i].PK_ID_DEFECT_RANK == 2 || tmpSpecCheckItem[i].PK_ID_DEFECT_RANK == 1) && abnormalCondition.IS_VHMS == true)
                    {
                        hasRankA = true;

                        tmpCommunicationA = TotalSpecCondition
                       .Where(x => x.PK_ID_SPEC_CONDITION == abnormalCondition.PK_ID)
                       .ToList();
                        
                    }
                   
                    if (tmpCommunicationA.Count() > 0)
                    {
                        hasRankA = false;
                    }
                    if (tmpCommunicationB.Count() > 0)
                    {
                        hasRankB = false;
                    }
                    if (tmpSpecCheckItem[i].PK_ID_DEFECT_RANK != 2 && tmpSpecCheckItem[i].PK_ID_DEFECT_RANK != 1 && abnormalCondition.IS_VHMS == true)
                    {
                        hasRankBVHMS = true;
                        tmpCommunicationBVHMS = TotalSpecCondition
                     .Where(x => x.PK_ID_SPEC_CONDITION == abnormalCondition.PK_ID)
                     .ToList();

                    }
                    if (tmpCommunicationBVHMS.Count() > 0)
                    {
                        hasRankBVHMS = false;
                    }



                    if (tmpCommunicationB.Count() > 0)
                    {
                        if (tmpCommunicationB.All(item => item.IS_PROBLEM_SOURCE == false))
                        {
                            CheckSpecCommunicationPresnt ispresent = new CheckSpecCommunicationPresnt();
                            ispresent.pkId = op.specCheckItemMaster[i].PK_ID;
                            ispresent.isPresent = true;
                            op.isCommunication1.Add(ispresent);
                        }
                    }
                    if (hasRankB == true)
                    {
                        CheckSpecCommunicationPresnt ispresent = new CheckSpecCommunicationPresnt();
                        ispresent.pkId = op.specCheckItemMaster[i].PK_ID;
                        ispresent.isPresent = true;
                        op.isCommunication1.Add(ispresent);
                    }
                    if (tmpCommunicationA.Count() > 0)
                    {
                        if (tmpCommunicationA.All(item => item.IS_PROBLEM_SOURCE == false))
                        {
                            CheckSpecCommunicationPresnt ispresent = new CheckSpecCommunicationPresnt();
                            ispresent.pkId = op.specCheckItemMaster[i].PK_ID;
                            ispresent.isPresent = true;
                            op.isCommunication2.Add(ispresent);
                        }
                    }
                    if (hasRankA == true)
                    {
                        CheckSpecCommunicationPresnt ispresent = new CheckSpecCommunicationPresnt();
                        ispresent.pkId = op.specCheckItemMaster[i].PK_ID;
                        ispresent.isPresent = true;
                        op.isCommunication2.Add(ispresent);
                    }
                    if (tmpCommunicationBVHMS.Count() > 0)
                    {
                        if (tmpCommunicationBVHMS.All(item => item.IS_PROBLEM_SOURCE == false))
                        {
                            CheckSpecCommunicationPresnt ispresent = new CheckSpecCommunicationPresnt();
                            ispresent.pkId = op.specCheckItemMaster[i].PK_ID;
                            ispresent.isPresent = true;
                            op.isCommunication2.Add(ispresent);
                        }

                    }
                    if (hasRankBVHMS == true)
                    {
                        CheckSpecCommunicationPresnt ispresent = new CheckSpecCommunicationPresnt();
                        ispresent.pkId = op.specCheckItemMaster[i].PK_ID;
                        ispresent.isPresent = true;
                        op.isCommunication2.Add(ispresent);
                    }
                }
               
                

            }

            DataTable oData = new DataTable();
            string strQuery = "select Count(*) as tmpRow from TB_M_SPEC_CHECKLIST_MASTER " + tempQuery;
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
