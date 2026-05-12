using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.TransactionWeb;
using System.Collections.Generic;
using System;
using System.Linq;
using DocumentFormat.OpenXml.Presentation;

namespace VDEM.Lib.BusinessLogic.TransactionWeb
{
    public class PutTransactionEntryStatusBL : BusinessLogicBC
    {
        public PutTransactionEntryStatusBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Revert a TransactionWeb.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutTransactionEntryStatus(ref PutTransactionEntryStatusIP ip, ref PutTransactionEntryStatusOP op)
        {
            #region Default Decision Logic
            List<TB_R_VEH_PR_SCAN_HIST> lineEndScans = new List<TB_R_VEH_PR_SCAN_HIST>();
            whereCondition = "WHERE PK_ID_DIVISION=2 AND PK_ID_VEHICLE=" + ip.VehPkId + " AND PK_ID_PROCESS=0";
            rc = dbc.Select(ref errorMessage, whereCondition, ref lineEndScans);
            if (rc < 0)
            {
                log.Error("Error Message:" + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;   
            }

            if (lineEndScans.Any())
            {
                var lineIds = lineEndScans.Select(x => x.PK_ID_LINE).ToHashSet();
                List<TB_M_LINE_MASTER> lineMaster = new List<TB_M_LINE_MASTER>();
                whereCondition = "WHERE IS_ACTIVE=1 AND PK_ID_DIVISION=2 AND CHANGE_DEFECT_STATUS_TO IS NOT NULL " +
                                    "AND IS_DEFECT_STATUS_CHANGED=1 AND PK_ID<>'" + ip.linePkId + "' " +
                                    "AND PK_ID IN(" + string.Join(",", lineIds) + ")";
                rc = dbc.Select(ref errorMessage, whereCondition, ref lineMaster);
                if (rc < 0)
                {
                    log.Error("Error Message:" + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                if (lineMaster.Any())
                {
                    string lineIdList = string.Join(",", lineMaster.Select(x => x.PK_ID));
                    List<TB_M_PROCESS_MASTER> processMaster = new List<TB_M_PROCESS_MASTER>();
                    whereCondition = "WHERE IS_ACTIVE=1 AND PK_ID_LINE IN (" + lineIdList + ")";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref processMaster);
                    if (rc < 0)
                    {
                        log.Error("Error Message:" + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    if (processMaster.Any())
                    {
                        var processIds = processMaster.Select(x => x.PK_ID).ToHashSet();
                        var decisionDefects = ip.vehDefects
                            .Where(x => processIds.Contains(x.PK_ID_PROCESS) && x.IS_CLOSED == false && x.IS_REOCCURED ==false)
                            .ToList();

                        if (decisionDefects.Any())
                        {
                            var defectIds = decisionDefects.Select(x => x.PK_ID).ToHashSet();
                            List<TB_R_VEH_DEFECT_D> defectD = new List<TB_R_VEH_DEFECT_D>();
                            whereCondition = "WHERE PK_ID_VEH_DEFECT IN (" + string.Join(",", defectIds) + ")";
                            rc = dbc.Select(ref errorMessage, whereCondition, ref defectD);
                            if (rc < 0)
                            {
                                log.Error("Error Message:" + errorMessage);
                                op.returnMessage = errorMessage;
                                op.returnValue = rc;
                                return rc;
                            }

                            var existingDefectIds = defectD.Select(x => x.PK_ID_VEH_DEFECT).ToHashSet();
                            var requiredDefects = decisionDefects
                                .Where(x => !existingDefectIds.Contains(x.PK_ID))
                                .Select(x => new
                                {
                                    x.PK_ID,
                                    x.PK_ID_PROCESS,
                                    x.PK_ID_DEFECT_RESP_SHOP,
                                    x.PK_ID_DEFECT_RANK
                                }).ToList();

                            if (requiredDefects.Any())
                            {
                                string insertQuery = @"INSERT INTO TB_R_VEH_DEFECT_D(PK_ID_VEH_DEFECT,PK_ID_RESP_SHOP,PK_ID_RANK,PK_ID_LINE,REINSPECTION_DECISION,CREATED_BY,UPDATE_BY,CREATED_DATE,UPDATE_DATE)
                                VALUES({0},{1},{2},{3},'{4}','VDEM','VDEM',GETDATE(),GETDATE())";
                                var processMap = processMaster.ToDictionary(x => x.PK_ID, x => x.PK_ID_LINE);
                                var lineDecisionMap = lineMaster.ToDictionary(x => x.PK_ID, x => x.CHANGE_DEFECT_STATUS_TO);
                                List<string> tmpQueryListnew = new List<string>(requiredDefects.Count);
                                foreach (var item in requiredDefects)
                                {
                                    decimal pkIdLine = processMap[item.PK_ID_PROCESS];
                                    string decision = lineDecisionMap[pkIdLine];

                                    tmpQueryListnew.Add(string.Format(insertQuery,
                                        item.PK_ID,
                                        item.PK_ID_DEFECT_RESP_SHOP == 0 ? "0" : item.PK_ID_DEFECT_RESP_SHOP.ToString(),
                                        item.PK_ID_DEFECT_RANK == 0 ? "0" : item.PK_ID_DEFECT_RANK.ToString(),
                                        pkIdLine,
                                        decision
                                    ));
                                }
                                rc = dbc.ExecuteSql(ref errorMessage, tmpQueryListnew);
                                if (rc < 0)
                                {
                                    log.Error("Error: " + errorMessage);
                                    op.returnMessage = errorMessage;
                                    op.returnValue = rc;
                                    return rc;
                                }
                            }
                        }
                        
                    }
                }
            }
            #endregion
            TB_M_LINE_MASTER tmplINE = new TB_M_LINE_MASTER();
            whereCondition = " Where PK_ID = '" + ip.linePkId + "'";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmplINE);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<TB_R_VEH_ENTRY_COUNT> tmpVehCount = new List<TB_R_VEH_ENTRY_COUNT>();
            whereCondition = " Where PK_ID_LINE = '" + ip.linePkId + "' and PK_ID_VEHICLE = '" + ip.VehPkId + "'";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehCount);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<TB_M_DEFECT_RESP_MASTER> tmpDefResp = new List<TB_M_DEFECT_RESP_MASTER>();
            whereCondition = " Where PK_ID > 0 ";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefResp);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<TB_M_DEFECT_RANK_MASTER> tmpDefRank = new List<TB_M_DEFECT_RANK_MASTER>();
            whereCondition = " Where PK_ID > 0 ";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefRank);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpVehCount.Count == 0)
            {
                return rc;
            }

            int entryCount = Convert.ToInt32(tmpVehCount[0].ENTRY_COUNT);
            int isReentryConfirmed = Convert.ToInt32(tmpVehCount[0].IS_RE_ENTRY_CONFIRMED);

            var defectslist = ip.vehDefects.Where(x => x.VEHICLE_ENTRY > 0).ToList();
            List<TB_R_VEH_DEFECT_D> tmp = new List<TB_R_VEH_DEFECT_D>();
            if (defectslist != null && defectslist.Count > 0)
            {
                string DefectSummaryPKid = string.Join(",", defectslist.Select(x => x.PK_ID).ToList());

                var tmpCondition = "where PK_ID_VEH_DEFECT in (" + DefectSummaryPKid + ") order by PK_ID ASC";
                rc = dbc.Select(ref errorMessage, tmpCondition, ref tmp);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
            }

            List<SelectedDefects> tmpAdvanceOrBlankForAll = new List<SelectedDefects>();
            List<SelectedDefects> tmpAdvanceOrBlankForPrev = new List<SelectedDefects>();

            foreach (var item in defectslist)
            {
                if (item.IS_CLOSED != true)
                {
                    TB_R_VEH_DEFECT_D lastitem = new TB_R_VEH_DEFECT_D();
                    lastitem = tmp.LastOrDefault(x => x.PK_ID_VEH_DEFECT == item.PK_ID);

                    if (lastitem != null)
                    {
                        if (lastitem.REINSPECTION_DECISION == "Advance Ok" && tmplINE.CHANGE_DEFECT_STATUS_TO != lastitem.REINSPECTION_DECISION) 
                        {
                            SelectedDefects def = new SelectedDefects();
                            def.PkId = item.PK_ID;
                            def.respId = lastitem.PK_ID_RESP_SHOP;
                            def.rankId = lastitem.PK_ID_RANK;
                            tmpAdvanceOrBlankForAll.Add(def);

                            if (item.VEHICLE_ENTRY <= entryCount)
                            {
                                tmpAdvanceOrBlankForPrev.Add(def);
                            }
                        }
                    }
                    else
                    {
                        SelectedDefects def = new SelectedDefects();
                        def.PkId = item.PK_ID;
                        def.respId = string.IsNullOrEmpty(item.DEFECT_RESP_SHOP) ? (decimal?)null : tmpDefResp.Find(x => x.DEFECT_RESP_SHOP_NAME == item.DEFECT_RESP_SHOP).PK_ID;
                        def.rankId = string.IsNullOrEmpty(item.DEFECT_RANK) ? (decimal?)null : tmpDefRank.Find(x => x.DEFECT_RANK_NAME == item.DEFECT_RANK).PK_ID;
                        tmpAdvanceOrBlankForAll.Add(def);
                        if (item.VEHICLE_ENTRY <= entryCount)
                        {
                            tmpAdvanceOrBlankForPrev.Add(def);
                        }
                    }
                }
            }

            if (tmplINE.IS_DEFECT_STATUS_CHANGED == true && tmpAdvanceOrBlankForAll.Count > 0)
            {
                string Query = @"INSERT INTO TB_R_VEH_DEFECT_D(
                                    PK_ID_VEH_DEFECT,PK_ID_RESP_SHOP,PK_ID_RANK,PK_ID_LINE,REINSPECTION_DECISION,CREATED_BY,UPDATE_BY,CREATED_DATE,UPDATE_DATE)
                                    values({0},{1},{2},{3},'{4}','VDEM','VDEM',GETDATE(),GETDATE())";

                List<string> tmpQueryList = new List<string>();

                foreach (var item in tmpAdvanceOrBlankForAll)
                {
                    List<string> tmpParams = new List<string>();
                    tmpParams.Add(item.PkId.ToString());
                    tmpParams.Add(item.respId == null ? "0" : item.respId.ToString());
                    tmpParams.Add(item.rankId == null ? "0" : item.rankId.ToString());
                    tmpParams.Add(ip.linePkId.ToString());
                    tmpParams.Add(tmplINE.CHANGE_DEFECT_STATUS_TO);

                    string Sql = string.Format(Query, tmpParams.ToArray());
                    tmpQueryList.Add(Sql);
                }

                rc = dbc.ExecuteSql(ref errorMessage, tmpQueryList);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
            }
            else if (entryCount > 1 && tmpAdvanceOrBlankForPrev.Count > 0 && isReentryConfirmed == 1)
            {
                string Query = @"INSERT INTO TB_R_VEH_DEFECT_D(
                                    PK_ID_VEH_DEFECT,PK_ID_RESP_SHOP,PK_ID_RANK,PK_ID_LINE,REINSPECTION_DECISION,CREATED_BY,UPDATE_BY,CREATED_DATE,UPDATE_DATE)
                                    values({0},{1},{2},{3},'{4}','VDEM','VDEM',GETDATE(),GETDATE())";

                List<string> tmpQueryList = new List<string>();

                foreach (var item in tmpAdvanceOrBlankForPrev)
                {
                    List<string> tmpParams = new List<string>();
                    tmpParams.Add(item.PkId.ToString());
                    tmpParams.Add(item.respId == null ? "0" : item.respId.ToString());
                    tmpParams.Add(item.rankId == null ? "0" : item.rankId.ToString());
                    tmpParams.Add(ip.linePkId.ToString());
                    tmpParams.Add(ip.DefectStatusChangeTo);

                    string Sql = string.Format(Query, tmpParams.ToArray());
                    tmpQueryList.Add(Sql);
                }

                rc = dbc.ExecuteSql(ref errorMessage, tmpQueryList);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
            }

            return rc;
        }
    }
}
