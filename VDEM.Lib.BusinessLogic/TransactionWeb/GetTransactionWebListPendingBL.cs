using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.TransactionWeb;
using System.Collections.Generic;
using System.Linq;
using VDEM.Lib.Database.Enumerators;
using System.Data;
using System;
using Newtonsoft.Json;
using DocumentFormat.OpenXml.Presentation;

namespace VDEM.Lib.BusinessLogic.TransactionWeb
{
    public class GetTransactionWebListPendingBL : BusinessLogicBC
    {
        public GetTransactionWebListPendingBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch TransactionWeb master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing TransactionWeb Pending master data</returns>
        public int GetTransactionWebListPending(ref GetTransactionWebListPendingIP ip, ref GetTransactionWebListPendingOP op)
        {
            if (ip.isVehiclePendingR0)
            {
                int rc = GetTransactionWebListPendingR0(ref ip, ref op);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                return rc;
            }

            whereCondition = "where PK_ID_VEHICLE = " + ip.vehiclePkId;

            if (ip.linePkId == "ALL")
            {
                if (ip.process == "ALL")
                {
                    List<TB_M_LINE_MASTER> tmpLine = new List<TB_M_LINE_MASTER>();
                    var Condition = " WHere PK_ID>0 AND IS_MANDATORY =1 AND IS_ACTIVE=1 AND PK_ID_DIVISION=" + ip.DivisionId;
                    rc = dbc.Select(ref errorMessage, Condition, ref tmpLine);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    string lineValues = string.Join(",", tmpLine.Select(b => b.PK_ID).ToArray());

                    if (lineValues != "")
                    {
                        Condition = "where PK_ID_LINE in ( " + lineValues + " ) and IS_ACTIVE = 1 and PROCESS_CATEGORY<>'Manufacturing Process'";
                    }

                    List<TB_M_PROCESS_MASTER> tmpProcess = new List<TB_M_PROCESS_MASTER>();
                    rc = dbc.Select(ref errorMessage, Condition, ref tmpProcess);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    string processValues = string.Join(",", tmpProcess.Select(b => b.PK_ID).ToArray());

                    if (processValues != "")
                    {
                        whereCondition += " and PK_ID_PROCESS in ( " + processValues + " )";
                    }
                    else
                    {
                        whereCondition += " and PK_ID_PROCESS = 0";
                    }
                }
                else
                {
                    whereCondition += " and PK_ID_PROCESS = " + ip.process;
                }
            }
            else
            {
                if (ip.process == "ALL")
                {
                    List<TB_M_PROCESS_MASTER> tmpProcess = new List<TB_M_PROCESS_MASTER>();
                    var Condition = " Where PK_ID_LINE = '" + ip.linePkId + "'" + "and IS_ACTIVE = 1  and  PROCESS_CATEGORY<>'Manufacturing Process'";
                    rc = dbc.Select(ref errorMessage, Condition, ref tmpProcess);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    string values = string.Join(",", tmpProcess.Select(x => x.PK_ID).ToArray());

                    if (values != "")
                    {
                        whereCondition += " and PK_ID_PROCESS in ( " + values + " )";
                    }
                    else
                    {
                        whereCondition += " and PK_ID_PROCESS = 0";
                    }
                }
                else
                {
                    whereCondition += " and PK_ID_PROCESS = " + ip.process;
                }
                if (!(ip.IS_VEHICLE_IN_QI && ip.isQIshopclicked))
                {
                    whereCondition += " AND PK_ID_DIVISION=" + ip.DivisionId;
                }
            }

            if (ip.declareType != "ALL")
            {
                whereCondition += " and DECLARATION_TYPE = " + ip.declareType;
            }
            else
            {
                whereCondition += " and DECLARATION_TYPE in(5, 6, 8,11) ";
            }

            if (ip.declareType != "ALL" || ip.process != "ALL" || ip.status != "ALL")
            {
                whereCondition += " and IS_REOCCURED = 0 ";
            }

            whereCondition += " order by PK_ID ASC";

            List<TB_R_VEH_DEFECT_H> tmpDefectPending = new List<TB_R_VEH_DEFECT_H>();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectPending);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.pendingDefects = tmpDefectPending;

            string DefectSummaryPKid = string.Join(",", op.pendingDefects.Select(x => x.PK_ID).ToList());
            List<decimal> SummaryPKid = op.pendingDefects.Select(x => x.PK_ID).ToList();

            if (DefectSummaryPKid != "")
            {
                List<TB_R_VEH_DEFECT_D> tmp = new List<TB_R_VEH_DEFECT_D>();
                var tmpCondition = "where PK_ID_VEH_DEFECT in (" + DefectSummaryPKid + ")";
                rc = dbc.Select(ref errorMessage, tmpCondition, ref tmp);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                if (ip.status != "ALL")
                {
                    if (ip.status == "Pending")
                    {
                        op.pendingDefects.RemoveAll(x => x.IS_CLOSED == true);
                        op.DefectsDetails = tmp;
                    }
                    else
                    {
                        foreach (decimal item in SummaryPKid)
                        {
                            var sortedarr = tmp.Where(x => x.PK_ID_VEH_DEFECT == item).ToList();
                            var lastItem = sortedarr.LastOrDefault(x => x.PK_ID_VEH_DEFECT == item);
                            if (lastItem != null)
                            {
                                op.DefectsDetails.AddRange(sortedarr);
                            }
                            else
                            {
                                op.pendingDefects.RemoveAll(x => x.PK_ID == item);
                            }
                        }
                    }
                }
                else
                {
                    op.DefectsDetails = tmp;
                }
            }

            var areaAllList = op.pendingDefects.Where(x => x.DECLARATION_TYPE == 5).ToList();

            if (areaAllList.Count > 0)
            {
                foreach (TB_R_VEH_DEFECT_H defect in areaAllList)
                {
                    var result = op.ReinspectionValues.Where(x => x.processPkId == defect.PK_ID_PROCESS).ToList();

                    if (result.Count > 0)
                    {
                        ReinspectionValues tmpPhoto = new ReinspectionValues();
                        tmpPhoto.pkId = defect.PK_ID;
                        tmpPhoto.processPkId = defect.PK_ID_PROCESS;
                        tmpPhoto.ReinspectionName = result[0].ReinspectionName;
                        op.ReinspectionValues.Add(tmpPhoto);
                    }
                    else
                    {
                        DataTable oData = new DataTable();
                        string strQuery = @"select COUNT(*) as tmpRow from TB_M_INSP_CHECKITEM IC
                                    JOIN TB_M_RE_INSPECTION_LOC_MASTER RILC ON RILC.PK_ID = IC.PK_ID_RE_INSPECTION_LOCATION 
                                    WHERE RE_INSPECTION_LOC_NAME = 'Online insp.'
                                    and IC.PK_ID in (select DISTINCT PK_ID_INSP_CHECK_ITEM from TB_M_CHECK_ITEM_SFX_PR_MAP
                                    where PK_ID_PROCESS = " + defect.PK_ID_PROCESS + " and IS_ACTIVE = 1)";
                        rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oData);
                        if (rc < 0)
                        {
                            log.Error("Error: " + errorMessage);
                            op.returnValue = rc;
                            op.returnMessage = errorMessage;
                            return rc;
                        }

                        int Count = Convert.ToInt32(oData.Rows[0]["tmpRow"]);

                        ReinspectionValues tmpPhoto = new ReinspectionValues();
                        tmpPhoto.pkId = defect.PK_ID;
                        tmpPhoto.processPkId = defect.PK_ID_PROCESS;
                        tmpPhoto.ReinspectionName = "Offline insp.";
                        if (Count > 0)
                        {
                            tmpPhoto.ReinspectionName = "Online insp.";
                        }
                        op.ReinspectionValues.Add(tmpPhoto);
                    }
                }
            }

            List<decimal> specIds = op.pendingDefects.Select(x => x.PK_ID_SPEC_CHECK_ITEM_MAP).Distinct().ToList();

            List<TB_R_FAMILY_VEH_DEFECT_H> tmpDefectFamily = new List<TB_R_FAMILY_VEH_DEFECT_H>();
            whereCondition = "where PK_ID_VEHICLE = " + ip.vehiclePkId;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectFamily);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.familyList = tmpDefectFamily;

            List<TB_M_SPECITEM_FAMILY> tmpSpecFamily = new List<TB_M_SPECITEM_FAMILY>();
            whereCondition = "where SUFFIX_NAME = '" + ip.vehicleSuffix + "' AND IS_ACTIVE = 1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecFamily);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.specFamilyList = tmpSpecFamily;

            return rc;
        }

        public int GetTransactionWebListPendingR0(ref GetTransactionWebListPendingIP ip, ref GetTransactionWebListPendingOP op)
        {
            whereCondition = "where PK_ID_VEHICLE = " + ip.vehiclePkId;

            if (ip.linePkId == "ALL")
            {
                if (ip.process == "ALL")
                {
                    List<TB_M_LINE_MASTER> tmpLine = new List<TB_M_LINE_MASTER>();
                    var Condition = " WHere PK_ID>0 AND IS_MANDATORY =1 AND IS_ACTIVE=1 AND PK_ID_DIVISION=" + ip.DivisionId;
                    rc = dbc.Select(ref errorMessage, Condition, ref tmpLine);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    string lineValues = string.Join(",", tmpLine.Select(b => b.PK_ID).ToArray());
                    Condition = "where PK_ID_LINE in ( " + lineValues + " ) and IS_ACTIVE = 1 and PROCESS_CATEGORY<>'Manufacturing Process'";
                    List<TB_M_PROCESS_MASTER> tmpProcess = new List<TB_M_PROCESS_MASTER>();
                    rc = dbc.Select(ref errorMessage, Condition, ref tmpProcess);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    string processValues = string.Join(",", tmpProcess.Select(b => b.PK_ID).ToArray());

                    if (processValues != "")
                    {
                        whereCondition += " and PK_ID_PROCESS in ( " + processValues + " )";
                    }
                    else
                    {
                        whereCondition += " and PK_ID_PROCESS = 0";
                    }
                }
                else
                {
                    whereCondition += " and PK_ID_PROCESS = " + ip.process;
                }
            }
            else
            {
                if (ip.process == "ALL")
                {
                    List<TB_M_PROCESS_MASTER> tmpProcess = new List<TB_M_PROCESS_MASTER>();
                    var Condition = " Where PK_ID_LINE = '" + ip.linePkId + "'" + "and IS_ACTIVE = 1  and  PROCESS_CATEGORY<>'Manufacturing Process'";
                    rc = dbc.Select(ref errorMessage, Condition, ref tmpProcess);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    string values = string.Join(",", tmpProcess.Select(x => x.PK_ID).ToArray());

                    if (values != "")
                    {
                        whereCondition += " and PK_ID_PROCESS in ( " + values + " )";
                    }
                    else
                    {
                        whereCondition += " and PK_ID_PROCESS = 0";
                    }
                }
                else
                {
                    whereCondition += " and PK_ID_PROCESS = " + ip.process;
                }
            }

            if (ip.declareType != "ALL")
            {
                whereCondition += " and DECLARATION_TYPE = " + ip.declareType;
            }
            else
            {
                whereCondition += " and DECLARATION_TYPE in(5, 6, 8,11) ";
            }

            if (ip.declareType != "ALL" || ip.process != "ALL" || ip.status != "ALL")
            {
                whereCondition += " and IS_REOCCURED = 0 ";
            }

            whereCondition += " order by PK_ID ASC";

            List<TB_R0_VEH_DEFECT_H> tmpDefectPending = new List<TB_R0_VEH_DEFECT_H>();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectPending);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            var tmpDefectPen = JsonConvert.SerializeObject(tmpDefectPending);
            op.pendingDefects = JsonConvert.DeserializeObject<List<TB_R_VEH_DEFECT_H>>(tmpDefectPen);

            string DefectSummaryPKid = string.Join(",", op.pendingDefects.Select(x => x.PK_ID).ToList());
            List<decimal> SummaryPKid = op.pendingDefects.Select(x => x.PK_ID).ToList();

            if (DefectSummaryPKid != "")
            {
                List<TB_R0_VEH_DEFECT_D> tmp = new List<TB_R0_VEH_DEFECT_D>();
                var tmpCondition = "where PK_ID_VEH_DEFECT in (" + DefectSummaryPKid + ")";
                rc = dbc.Select(ref errorMessage, tmpCondition, ref tmp);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                if (ip.status != "ALL")
                {
                    if (ip.status == "Pending")
                    {
                        op.pendingDefects.RemoveAll(x => x.IS_CLOSED == true);

                        var tmpSortdef = JsonConvert.SerializeObject(tmp);
                        op.DefectsDetails = JsonConvert.DeserializeObject<List<TB_R_VEH_DEFECT_D>>(tmpSortdef);
                    }
                    else
                    {
                        foreach (decimal item in SummaryPKid)
                        {
                            var sortedarr = tmp.Where(x => x.PK_ID_VEH_DEFECT == item).ToList();
                            var lastItem = sortedarr.LastOrDefault(x => x.PK_ID_VEH_DEFECT == item);
                            if (lastItem != null)
                            {
                                var tmpSort = JsonConvert.SerializeObject(sortedarr);
                                op.DefectsDetails.AddRange(JsonConvert.DeserializeObject<List<TB_R_VEH_DEFECT_D>>(tmpSort));
                            }
                            else
                            {
                                op.pendingDefects.RemoveAll(x => x.PK_ID == item);
                            }
                        }
                    }
                }
                else
                {
                    var tmpSortdef2 = JsonConvert.SerializeObject(tmp);
                    op.DefectsDetails = JsonConvert.DeserializeObject<List<TB_R_VEH_DEFECT_D>>(tmpSortdef2);
                }
            }

            var areaAllList = op.pendingDefects.Where(x => x.DECLARATION_TYPE == 5).ToList();

            if (areaAllList.Count > 0)
            {
                foreach (var defect in areaAllList)
                {
                    var result = op.ReinspectionValues.Where(x => x.processPkId == defect.PK_ID_PROCESS).ToList();

                    if (result.Count > 0)
                    {
                        ReinspectionValues tmpPhoto = new ReinspectionValues();
                        tmpPhoto.pkId = defect.PK_ID;
                        tmpPhoto.processPkId = defect.PK_ID_PROCESS;
                        tmpPhoto.ReinspectionName = result[0].ReinspectionName;
                        op.ReinspectionValues.Add(tmpPhoto);
                    }
                    else
                    {
                        DataTable oData = new DataTable();
                        string strQuery = @"select COUNT(*) as tmpRow from TB_M_INSP_CHECKITEM IC
                                    JOIN TB_M_RE_INSPECTION_LOC_MASTER RILC ON RILC.PK_ID = IC.PK_ID_RE_INSPECTION_LOCATION 
                                    WHERE RE_INSPECTION_LOC_NAME = 'Online insp.'
                                    and IC.PK_ID in (select DISTINCT PK_ID_INSP_CHECK_ITEM from TB_M_CHECK_ITEM_SFX_PR_MAP
                                    where PK_ID_PROCESS = " + defect.PK_ID_PROCESS + " and IS_ACTIVE = 1)";
                        rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oData);
                        if (rc < 0)
                        {
                            log.Error("Error: " + errorMessage);
                            op.returnValue = rc;
                            op.returnMessage = errorMessage;
                            return rc;
                        }

                        int Count = Convert.ToInt32(oData.Rows[0]["tmpRow"]);

                        ReinspectionValues tmpPhoto = new ReinspectionValues();
                        tmpPhoto.pkId = defect.PK_ID;
                        tmpPhoto.processPkId = defect.PK_ID_PROCESS;
                        tmpPhoto.ReinspectionName = "Offline insp.";
                        if (Count > 0)
                        {
                            tmpPhoto.ReinspectionName = "Online insp.";
                        }
                        op.ReinspectionValues.Add(tmpPhoto);
                    }
                }
            }

            return rc;
        }
    }
}
