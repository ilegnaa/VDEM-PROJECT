using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ShopDefectList;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System;
using System.Globalization;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Bibliography;
using VDEM.Lib.BusinessLogic.Report;

namespace VDEM.Lib.BusinessLogic.ShopDefectList
{
    public class GetShopDefectListBL : BusinessLogicBC
    {

        private int _ppoInspectionValue;
        private int _finalInspectionValue;
        private int _repairOfflineId;
        private int _kakuInspectionValue;
        private int _CSInspection;
        private string _startTime;
        private string _endTime;

        public GetShopDefectListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
        public void Initialize(GetShopDefectListIP ip)
        {
            _ppoInspectionValue = ip.PPOInspection;
            _finalInspectionValue = ip.FinalInspection;
            _repairOfflineId = ip.OfflineInspection;
            _kakuInspectionValue = ip.KakuInspection;
            _CSInspection = ip.CSInspection;
            _startTime = ip.StartTime;
            _endTime = ip.EndTime;
        }
        /// <summary>
        /// Business logic to fetch VehicleDefectList data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing VehicleDefectList data</returns>
        public int GetShopDefectList(ref GetShopDefectListIP ip, ref GetShopDefectListOP op)
        {
            if (ip.ReportType == "Body" && !ip.isVin && !ip.isBody)
            {

                rc = GetBodyWiseShopDefectList(ref ip, ref op);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                return rc;
            }
            if (ip.isVin || ip.isBody)
            {
                rc = GetShopDefectListVINBody(ref ip, ref op);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                return rc;
            }


            List<DateTime> Dates = getDates(ip.Date, ip.Shift, ip.qtrId);
            string FROM_DATE = string.Empty;
            string TO_DATE = string.Empty;
            string dateFrom = string.Empty;
            string dateTo = string.Empty;
            if (Dates.Count > 0)
            {
                if (Dates[0] != DateTime.MinValue)
                {
                    FROM_DATE = Dates[0].ToString("yyyy-MM-dd HH:mm:ss");
                }
                if (Dates[1] != DateTime.MinValue)
                {
                    TO_DATE = Dates[1].ToString("yyyy-MM-dd HH:mm:ss") + ".999";
                }
            }
            dateFrom = FROM_DATE;
            dateTo = TO_DATE;
            List<VW_R_VEHICLE> tmpUniqueVeh = new List<VW_R_VEHICLE>();
            whereCondition = "where H0_CREATED_DATE >= '" + dateFrom + "' and H0_CREATED_DATE <= '" + dateTo + "' and IS_VEHICLE_IN_ASSY = 1 ";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpUniqueVeh);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<VW_R_VEH_PR_SCAN_HIST> tmpUniqueVehScanHis = new List<VW_R_VEH_PR_SCAN_HIST>();
            whereCondition = "where SCANNED_DATE >= '" + dateFrom + "' and SCANNED_DATE <= '" + dateTo + "' and PK_ID_DIVISION = " + ip.divID;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpUniqueVehScanHis);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<int> tmpTotalUniqueVeh = new List<int>();
            //tmpTotalUniqueVeh = tmpUniqueVeh.Select(X => (int)X.PK_ID).ToList();
            tmpTotalUniqueVeh.AddRange(tmpUniqueVehScanHis.Where(x => x.ACTION_INITIATED != 0).Select(X => (int)X.PK_ID_VEHICLE).ToList());
            List<VW_R_VEH_DEFECT_H> tmpZeroDefectsH = new List<VW_R_VEH_DEFECT_H>();
            List<VW_R_VEHICLE> tmpZeroUniqueVeh = new List<VW_R_VEHICLE>();
            string Unqveh = string.Join(",", tmpTotalUniqueVeh);
            if (Unqveh != "")
            {
                whereCondition = "WHERE PK_ID in ( " + Unqveh + " )";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpZeroUniqueVeh);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                string UnqPkIds = string.Join(",", tmpZeroUniqueVeh.Select(x => x.PK_ID).Distinct().ToArray());
                if (UnqPkIds != "")
                {
                    whereCondition = "WHERE PK_ID_VEHICLE in ( " + UnqPkIds + " )";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpZeroDefectsH);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                }
            }
            List<VW_R_VEH_DEFECT_H> tmpOutFlowDefects = new List<VW_R_VEH_DEFECT_H>();
            whereCondition = "where PK_ID in  (select PK_ID_DEFECT_REF from VW_R_VEH_DEFECT_H where PK_ID_DEFECT_REF > 0 AND CREATED_DATE >= '" + dateFrom + "' and CREATED_DATE <= '" + dateTo + "') " +
                             "and CREATED_DATE >= '" + dateFrom + "' and CREATED_DATE <= '" + dateTo + "' and PK_ID_DIVISION = " + ip.divID;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpOutFlowDefects);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<VW_R_VEH_DEFECT_H> tmpDefectH = new List<VW_R_VEH_DEFECT_H>();
            whereCondition = "WHERE created_date >= '" + dateFrom + "' and created_date <= '" + dateTo + @"'";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectH);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if (tmpDefectH.Count == 0)
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }

            string VehiclePkIdH = string.Join(",", tmpDefectH.Select(x => x.PK_ID).Distinct().ToArray());
            string VehiclePkId = string.Join(",", tmpDefectH.Select(x => x.PK_ID_VEHICLE).Distinct().ToArray());
            List<VW_R_VEH_DEFECT_D> tmpDefectD = new List<VW_R_VEH_DEFECT_D>();
            if (VehiclePkIdH != "")
            {
                var idChunks = tmpDefectH.Select(x => x.PK_ID).Distinct().Chunk(5000).ToList();

                foreach (var chunk in idChunks)
                {
                    string idList = string.Join(",", chunk);
                    whereCondition = $"WHERE PK_ID_VEH_DEFECT IN ({idList})";
                    List<VW_R_VEH_DEFECT_D> tmpPart = new List<VW_R_VEH_DEFECT_D>();
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpPart);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    tmpDefectD.AddRange(tmpPart);
                }
            }
            List<VW_R_VEHICLE> tmpVehicle = new List<VW_R_VEHICLE>();
            if (VehiclePkId != "")
            {
                whereCondition = "WHERE PK_ID in ( " + VehiclePkId + " )";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicle);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
            }
            DataTable defectDataList = new DataTable();
                string SqlQueryForDefectList = @"select BM.BRAND_NAME,DM.DIVISION_NAME,LM.LINE_NAME,VDH.DECLARATION_TYPE,VDH.INSPECTION_CHECK_ITEM,VDH.DEFECT_DESCRIPTION,
                                        VDH.ABNORMILITY_CONDITION,DRM.DEFECT_RANK_NAME,DREM.DEFECT_RESP_SHOP_NAME,VDH.IS_CLOSED,VEH.IS_VEHICLE_IN_ASSY,VEH.IS_VEHICLE_IN_QI,VDH.PK_ID_DEFECT_RESP_SHOP,
                                        VDH.ACTUAL_VALUE,AMM.AREA_MAIN_NAME,ZM.ZONE_NAME,DCM.DEFECT_CATAGORY_NAME,IC.MANUFACTURING_LINE,IC.MANUFACTURING_PROCESS,SCMM.MANUFACTURING_LINE as SPEC_MFG_LINE,SCMM.MANUFACTURING_PROCESS as SPEC_MFG_PROCESS,
                                        IC.PK_ID,SCMM.PK_ID,CAST(VDH.CREATED_DATE AS DATE) AS CREATED_DATE,VEH.PK_ID AS PK_ID_VEHICLE,VEH.KAKU_STATUS ,VDH.PK_ID AS PK_ID_DEFECT_H,DEFECT_DECISION.PK_ID AS PK_ID_DEFECT_D,DEFECT_DECISION.REINSPECTION_DECISION
                                        from VW_R_VEH_DEFECT_H VDH
                                        OUTER APPLY(
										SELECT TOP 1 * FROM  VW_R_VEH_DEFECT_D WHERE PK_ID_VEH_DEFECT=VDH.PK_ID order by UPDATE_DATE desc ) DEFECT_DECISION
                                        LEFT JOIN VW_R_VEHICLE VEH on VEH.PK_ID = VDH.PK_ID_VEHICLE
                                        LEFT JOIN TB_M_DIVISION_MASTER DM on DM.PK_ID = VDH.PK_ID_DIVISION
                                        LEFT JOIN TB_M_KATASHIKI_MASTER KM1 ON REPLACE(KM1.KATASHIKI_CD, '-', '') = REPLACE(VEH.MODEL_CD, '-', '')
                                        LEFT JOIN TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = VEH.SUFFIX_CD  and SM.PK_ID_KATASHIKI = KM1.PK_ID
                                        LEFT JOIN TB_M_MODEL_MASTER MM on MM.PK_ID = SM.PK_ID_MODEL
                                        LEFT JOIN TB_M_BRAND_NAME BM on BM.PK_ID = SM.PK_ID_BRAND_NAME
                                        LEFT JOIN TB_M_MODEL_COLOR MC on MC.PK_ID_SUFFIX = SM.PK_ID and MC.VEHICLE_COLOR_CODE = VEH.COLOR_CD
                                        LEFT JOIN TB_M_AREA_MASTER AM on AM.PK_ID = VDH.PK_ID_AREA
                                        LEFT JOIN TB_M_AREA_MAIN AMM on AMM.PK_ID = AM.PK_ID_AREA_MAIN
                                        LEFT JOIN TB_M_ZONE_MASTER ZM on ZM.PK_ID = VDH.PK_ID_VEHICLE_ZONE
                                        LEFT JOIN TB_M_DEFECT_CATAGORY_MASTER DCM on DCM.PK_ID = VDH.PK_ID_DEFECT_CATAGORY
                                        LEFT JOIN TB_M_DEFECT_RANK_MASTER DRM on DRM.PK_ID = DEFECT_DECISION.PK_ID_RANK
                                        LEFT JOIN TB_M_DEFECT_RESP_MASTER DREM on DREM.PK_ID = DEFECT_DECISION.PK_ID_RESP_SHOP
                                        LEFT JOIN TB_M_PROCESS_MASTER PM on PM.PK_ID = VDH.PK_ID_PROCESS
                                        LEFT JOIN TB_M_LINE_MASTER LM on LM.PK_ID = PM.PK_ID_LINE
                                        LEFT JOIN TB_M_INSP_CHECKITEM IC ON IC.PK_ID = VDH.PK_ID_CHECKITEM AND DECLARATION_TYPE = 1 
                                        LEFT JOIN TB_M_SPEC_CHECKLIST_MASTER SCMM ON SCMM.PK_ID = VDH.PK_ID_CHECKITEM AND DECLARATION_TYPE = 2
                                        where VDH.created_date >= '" + dateFrom + "' and VDH.created_date <= '" + dateTo + @"'";

                if (ip.modelID != "ALL")
                {
                    SqlQueryForDefectList += " and MM.PK_ID = " + ip.modelID;
                }
                if (ip.brand != "ALL")
                {
                    SqlQueryForDefectList += " and SM.PK_ID_BRAND_NAME = " + ip.brand;
                }
                if (ip.Engine != "ALL")
                {
                    SqlQueryForDefectList += " and SM.PK_ID_ENGINE_TYPE = " + ip.Engine;
                }
                if (ip.suffix != "ALL")
                {
                    SqlQueryForDefectList += " and SM.VEHICLE_SUFFIX_CODE = '" + ip.suffix +"'";
                }
                if (ip.color != "ALL")
                {
                    SqlQueryForDefectList += " and MC.VEHICLE_COLOR_CODE = '" + ip.color + "'";
                }
                if (ip.area != "ALL")
                {
                    SqlQueryForDefectList += " and AMM.PK_ID = " + ip.area;
                }
                if (ip.zone != "ALL")
                {
                    SqlQueryForDefectList += " and VDH.PK_ID_VEHICLE_ZONE = " + ip.zone;
                }
                if (ip.categoryName != "ALL")
                {
                    SqlQueryForDefectList += " and VDH.PK_ID_DEFECT_CATAGORY = " + ip.categoryName;
                }
                if (ip.rankName != "ALL")
                {
                    SqlQueryForDefectList += " and VDH.PK_ID_DEFECT_RANK = " + ip.rankName;
                }
                if (ip.resp != "ALL")
                {
                    SqlQueryForDefectList += " and VDH.PK_ID_DEFECT_RESP_SHOP = " + ip.resp;
                }
                if (ip.lineId != "ALL")
                {
                    SqlQueryForDefectList += " and LM.PK_ID = " + ip.lineId;
                }
                if (ip.decisionType == "ALL")
                {
                    SqlQueryForDefectList += " and DECLARATION_TYPE in (1,2,3,4,9)";
                }
                if (ip.decisionType != "ALL")
                {
                    SqlQueryForDefectList += " and DECLARATION_TYPE in (" + ip.decisionType + ")";
                }
                if (ip.divID != "ALL")
                {
                    SqlQueryForDefectList += " and VDH.PK_ID_DIVISION =" + ip.divID;
                }
            if (ip.DefectStatus == "0")
            {
                SqlQueryForDefectList += " and VDH.IS_CLOSED = 0";
            }
            if (ip.DefectStatus == "1")
            {
                SqlQueryForDefectList += " and VDH.IS_CLOSED = 1";
            }
            if (ip.DefectStatus == "2")
            {
                SqlQueryForDefectList += " and VEH.IS_VEHICLE_IN_QI = 0";
            }
            if (ip.Description != "")
            {
                SqlQueryForDefectList += " AND (DEFECT_DESCRIPTION like '%" + ip.Description + "%' or INSPECTION_CHECK_ITEM like '%" + ip.Description + "%')";
            }
            if (ip.manual != "ALL")
            {
                SqlQueryForDefectList += " and VEH.MANUAL_CD = '" + ip.manual +"'";
            }
            if (ip.DRR != "BOTH")
            {
                if (ip.DRR == "DRR")
                {
                    SqlQueryForDefectList += " and VDH.PK_ID not in (select PK_ID_DEFECT_REF from VW_R_VEH_DEFECT_H where PK_ID_DEFECT_REF >0)";
                }
                if(ip.DRR == "NOTDRR")
                {
                    SqlQueryForDefectList += " and VDH.PK_ID in (select PK_ID_DEFECT_REF from VW_R_VEH_DEFECT_H where PK_ID_DEFECT_REF >0)";
                }
                
            }

            rc = dbc.ExecuteSql(ref errorMessage, SqlQueryForDefectList, ref defectDataList);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

            if (defectDataList == null || defectDataList.Rows.Count < 1)
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }

            List<defectList> defectList = new List<defectList>();
                if (defectDataList.Rows != null && defectDataList.Rows.Count > 0)
                {
                    foreach (DataRow row in defectDataList.Rows)
                    {
                        defectList tmp = new defectList();

                        tmp.DATE = row["CREATED_DATE"].ToString();
                        tmp.Shift = ip.Shift == "0" ? "ALL" : ip.Shift == "1" ? "W": ip.Shift == "2"? "Y" : "O" ;
                        tmp.BRAND = row["BRAND_NAME"].ToString();
                        tmp.DEFECT_REG_SHOP = row["DIVISION_NAME"].ToString();
                        tmp.DEFECT_REG_LINE = row["LINE_NAME"].ToString();
                        tmp.DEFECT_DESCRIPTION = row["DEFECT_DESCRIPTION"].ToString(); 
                        int declarationType = Convert.ToInt16(row["DECLARATION_TYPE"]);
                        if (declarationType == 1 || declarationType == 2 || declarationType == 3)
                        {
                            tmp.ISSUE_REG_TYPE = "Inspection DPV";
                        }
                        if (declarationType == 4)
                        {
                            tmp.ISSUE_REG_TYPE = "Declaration DPV";
                        }
                        tmp.INSP_CHECK_ITEM = row["INSPECTION_CHECK_ITEM"].ToString();
                        if ((declarationType == 3 || declarationType == 4) && string.IsNullOrEmpty(tmp.INSP_CHECK_ITEM))
                        {
                            tmp.INSP_CHECK_ITEM = row["DEFECT_DESCRIPTION"].ToString();
                        }
                        tmp.ABNORMAL_CONDITION = row["ABNORMILITY_CONDITION"].ToString();
                        tmp.RANK = row["DEFECT_RANK_NAME"].ToString();
                        tmp.RESP_SHOP = row["DEFECT_RESP_SHOP_NAME"].ToString();
                        tmp.AREA_MAIN = row["AREA_MAIN_NAME"].ToString();
                        tmp.ZONE = row["ZONE_NAME"].ToString();
                        tmp.DEFECT_CATEGORY = row["DEFECT_CATAGORY_NAME"].ToString();
                        tmp.MFG_LINE = declarationType == 1 ? row["MANUFACTURING_LINE"].ToString() : declarationType == 2 ? row["SPEC_MFG_LINE"].ToString() : "" ;
                        tmp.MFG_PROCESS = declarationType == 1 ? row["MANUFACTURING_PROCESS"].ToString() : declarationType == 2 ? row["SPEC_MFG_PROCESS"].ToString() : "";
                        tmp.IS_CLOSED = Convert.ToInt16(row["IS_CLOSED"]);
                        tmp.IS_VEHICLE_IN_ASSY = Convert.ToInt16(row["IS_VEHICLE_IN_ASSY"]);
                        tmp.IS_VEHICLE_IN_QI = Convert.ToInt16(row["IS_VEHICLE_IN_QI"]);
                        tmp.PK_ID_DEFECT_RESP_SHOP = Convert.ToInt16(row["PK_ID_DEFECT_RESP_SHOP"]);
                    if (tmp.IS_CLOSED == 1)
                    {
                        tmp.REPAIRED_DPV = 1;
                    }
                    if (tmp.IS_CLOSED == 0)
                    {
                        tmp.REPAIR_PENDING_DPV = 1;
                    }
                    tmp.TOTAL_DPV = 1;
                    tmp.PK_ID_VEHICLE = Convert.ToInt32(row["PK_ID_VEHICLE"]);
                        tmp.PK_ID_DEFECT_H = Convert.ToInt32(row["PK_ID_DEFECT_H"]);
                    var selVehicle = tmpVehicle.SingleOrDefault(x => x.PK_ID == tmp.PK_ID_VEHICLE);
                        if (ip.isManager)
                        {
                            if (selVehicle.KAKU_STATUS == true)
                            {
                                if (selVehicle.UPDATE_ON != null)
                                {
                                    if ((DateTime.Now - selVehicle.UPDATE_ON)?.TotalDays > 9)
                                    {
                                        tmp.isManager = true;
                                    }
                                }
                            }
                        }
                    if (tmpDefectD.Count > 0)
                    {
                        tmp.PK_ID_DEFECT_D = tmpDefectD.Where(x => x.PK_ID_VEH_DEFECT == tmp.PK_ID_DEFECT_H).OrderByDescending(x => x.PK_ID).FirstOrDefault()?.PK_ID;
                    }
                    tmp.DECLARATION_TYPE = Convert.ToInt16(row["DECLARATION_TYPE"]);
                    tmp.REINSPECTION_DECISION = row["REINSPECTION_DECISION"].ToString();
                    defectList.Add(tmp);
                    }

                }

                defectList = defectList.Where(d => d.REINSPECTION_DECISION.ToLower() != "not a defect").ToList();
                if (defectList.Count == 0)
                {
                    op.returnMessage = "No Data Found";
                    op.returnValue = 2;
                    return rc;
                }

                List<TB_M_DEFECT_RESP_MASTER> tmpDefectRespMaster = new List<TB_M_DEFECT_RESP_MASTER>();
                whereCondition = "where IS_ACTIVE = 1";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectRespMaster);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                op.DefectRespMaster = tmpDefectRespMaster;

                op.inspRepairedDefect = defectList.Count(X => X.IS_CLOSED == 1 && X.IS_VEHICLE_IN_QI == 0 && X.ISSUE_REG_TYPE == "Inspection DPV");
                op.decRepairedDefect = defectList.Count(X => X.IS_CLOSED == 1 && X.IS_VEHICLE_IN_QI == 0 && X.ISSUE_REG_TYPE == "Declaration DPV");
                op.totalRepairedDefect = defectList.Count(X => X.IS_CLOSED == 1 && X.IS_VEHICLE_IN_QI == 0);
                op.inspRepairPending = defectList.Count(X => X.IS_CLOSED == 0 && X.IS_VEHICLE_IN_QI == 0 && X.ISSUE_REG_TYPE == "Inspection DPV");
                op.decRepairPending = defectList.Count(X => X.IS_CLOSED == 0 && X.IS_VEHICLE_IN_QI == 0 && X.ISSUE_REG_TYPE == "Declaration DPV");
                op.totalRepairPending = defectList.Count(X => X.IS_CLOSED == 0 && X.IS_VEHICLE_IN_QI == 0);
                op.inspDefOutFlow = tmpOutFlowDefects.Count(X => X.DECLARATION_TYPE == 1 || X.DECLARATION_TYPE == 2);
                op.decDefcOutFlow = tmpOutFlowDefects.Count(X => X.DECLARATION_TYPE == 3 || X.DECLARATION_TYPE == 4);
                op.totalDefOutFlow = tmpOutFlowDefects.Count;
                op.uniqueOutFlowVeh = tmpOutFlowDefects.DistinctBy(X => X.PK_ID_VEHICLE).Count();
                op.uniqueVeh = tmpTotalUniqueVeh.DistinctBy(X => X).Count();
                op.offlineVeh = op.uniqueOutFlowVeh;

               var validZeroDefectVehicles = tmpZeroDefectsH.Where(h => h.IS_CLOSED == true && h.PK_ID_DIVISION == 8 && (h.PK_ID_DEFECT_REF == null || h.PK_ID_DEFECT_REF == 0)
               && h.DECLARATION_TYPE == 4).GroupBy(h => h.PK_ID_VEHICLE).Where(g => g.Count() == 1) .Select(g => g.Key).Distinct().ToList();

               var openDefectVehicles = tmpZeroDefectsH
                .Where(h => h.IS_CLOSED == false && h.PK_ID_DIVISION == 8)
                .Select(h => h.PK_ID_VEHICLE).Distinct() .ToList();

               var vehiclesToExclude = openDefectVehicles
                .Except(validZeroDefectVehicles).ToList().Count();
               decimal zeroDefectVeh= op.uniqueVeh - vehiclesToExclude;
               op.zeroDefectVeh = op.uniqueVeh - vehiclesToExclude;

                List<int> tmpShopWiseTotalDpv = new List<int>();
                List<int> tmpShopWiseDefectRepaired = new List<int>();
                List<int> tmpShopWiseRepairPending = new List<int>();
                List<int> tmpShopWiseDefctsOutFlow = new List<int>();

                for (int i = 0; i < tmpDefectRespMaster.Count; i++)
                {
                    tmpShopWiseTotalDpv.Add(defectList.Where(X => X.PK_ID_DEFECT_RESP_SHOP == (int)tmpDefectRespMaster[i].PK_ID).Count());
                tmpShopWiseDefectRepaired.Add(defectList.Where(X => X.PK_ID_DEFECT_RESP_SHOP == tmpDefectRespMaster[i].PK_ID && X.IS_CLOSED == 1).Count());
                    tmpShopWiseRepairPending.Add(defectList.Where(X => X.PK_ID_DEFECT_RESP_SHOP == tmpDefectRespMaster[i].PK_ID && X.IS_CLOSED == 0).Count());
                    tmpShopWiseDefctsOutFlow.Add(tmpOutFlowDefects.Where(X => X.PK_ID_DEFECT_RESP_SHOP == tmpDefectRespMaster[i].PK_ID && X.IS_CLOSED == false).Count()); ;
                }

                op.tmpShopWiseTotalDpv = tmpShopWiseTotalDpv;
                op.tmpShopWiseDefectRepaired = tmpShopWiseDefectRepaired;
                op.tmpShopWiseRepairPending = tmpShopWiseRepairPending;
                op.tmpShopWiseDefctsOutFlow = tmpShopWiseRepairPending;

                defectList newitem = new defectList();
                newitem.BRAND = "Total";
                newitem.DATE = null;
                newitem.REPAIRED_DPV = defectList.Count(x => x.REPAIRED_DPV == 1);
                newitem.REPAIR_PENDING_DPV = defectList.Count(x => x.REPAIR_PENDING_DPV == 1);
                newitem.TOTAL_DPV = defectList.Count(x => x.TOTAL_DPV == 1);
                newitem.KAKU = null;

                List<defectList> distinctCheckItemList = new List<defectList>();
                distinctCheckItemList = defectList.GroupBy(X => new { X.BRAND, X.INSP_CHECK_ITEM, X.ABNORMAL_CONDITION,X.ISSUE_REG_TYPE }).Select(Y => Y.First()).ToList();

                List<defectList> finalDistinctCheckItemList = new List<defectList>();
                for (int i = 0; i < distinctCheckItemList.Count; i++)
                {

                    distinctCheckItemList[i].REPAIRED_DPV = defectList.Where(X => X.BRAND == distinctCheckItemList[i].BRAND &&
                                                                           X.INSP_CHECK_ITEM == distinctCheckItemList[i].INSP_CHECK_ITEM &&
                                                                           X.ABNORMAL_CONDITION == distinctCheckItemList[i].ABNORMAL_CONDITION && distinctCheckItemList[i].IS_CLOSED == 1).Count();
                    distinctCheckItemList[i].REPAIR_PENDING_DPV = defectList.Where(X => X.BRAND == distinctCheckItemList[i].BRAND &&
                                                           X.INSP_CHECK_ITEM == distinctCheckItemList[i].INSP_CHECK_ITEM &&
                                                           X.ABNORMAL_CONDITION == distinctCheckItemList[i].ABNORMAL_CONDITION && distinctCheckItemList[i].IS_CLOSED == 0).Count();
                    distinctCheckItemList[i].TOTAL_DPV = defectList.Where(X => X.BRAND == distinctCheckItemList[i].BRAND &&
                                                           X.INSP_CHECK_ITEM == distinctCheckItemList[i].INSP_CHECK_ITEM &&
                                                           X.ABNORMAL_CONDITION == distinctCheckItemList[i].ABNORMAL_CONDITION).Count();
                }

                if (ip.format == false)
                {
                    op.uniqueVeh = tmpTotalUniqueVeh.DistinctBy(X => X).Count();
                    op.inspRepairedDefect = (decimal)defectList.Count(X => X.IS_CLOSED == 1 && X.IS_VEHICLE_IN_QI == 0 && X.ISSUE_REG_TYPE == "Inspection DPV") / (op.uniqueVeh > 0 ? (decimal)op.uniqueVeh : 1);
                    op.decRepairedDefect = (decimal)defectList.Count(X => X.IS_CLOSED == 1 && X.IS_VEHICLE_IN_QI == 0 && X.ISSUE_REG_TYPE == "Declaration DPV") / (op.uniqueVeh > 0 ? (decimal)op.uniqueVeh : 1);
                    op.totalRepairedDefect = (decimal)defectList.Count(X => X.IS_CLOSED == 1 && X.IS_VEHICLE_IN_QI == 0) / (op.uniqueVeh > 0 ? (decimal)op.uniqueVeh : 1);
                    op.inspRepairPending = (decimal)defectList.Count(X => X.IS_CLOSED == 0 && X.IS_VEHICLE_IN_QI == 0 && X.ISSUE_REG_TYPE == "Inspection DPV") / (op.uniqueVeh > 0 ? (decimal)op.uniqueVeh : 1);
                    op.decRepairPending = (decimal)defectList.Count(X => X.IS_CLOSED == 0 && X.IS_VEHICLE_IN_QI == 0 && X.ISSUE_REG_TYPE == "Declaration DPV") / (op.uniqueVeh > 0 ? (decimal)op.uniqueVeh : 1);
                    op.totalRepairPending = (decimal)defectList.Count(X => X.IS_CLOSED == 0 && X.IS_VEHICLE_IN_QI == 0) / (op.uniqueVeh > 0 ? (decimal)op.uniqueVeh : 1);
                    op.inspDefOutFlow = tmpOutFlowDefects.Count(X => X.DECLARATION_TYPE == 1 || X.DECLARATION_TYPE == 2);
                    op.decDefcOutFlow = tmpOutFlowDefects.Count(X => X.DECLARATION_TYPE == 3 || X.DECLARATION_TYPE == 4);
                    op.totalDefOutFlow = tmpOutFlowDefects.Count;
                    op.uniqueOutFlowVeh = tmpOutFlowDefects.DistinctBy(X => X.PK_ID_VEHICLE).Count();
                    op.offlineVeh = ((decimal)(op.uniqueVeh - op.uniqueOutFlowVeh) / (op.uniqueVeh > 0 ? (decimal)op.uniqueVeh : 1)) * 100;
                    op.zeroDefectVeh = (int)(((decimal)zeroDefectVeh / (op.uniqueVeh > 0 ? (decimal)op.uniqueVeh : 1)) * 100);
            }
                
                op.defectList = distinctCheckItemList;
                op.defectList.Add(newitem);
                return rc;
        }


        private List<DateTime> getDates(string date, string shift, string qtr)
        {
            DataTable oData = new DataTable();
            string strQuery = @"DECLARE @FROM_DATE DATETIME 
            DECLARE @TO_DATE DATETIME
            EXEC GETQTR_TIMING '" + date + @"'," + shift + @"," + qtr + @", @FROM_DATE OUTPUT, @TO_DATE OUTPUT
            select @FROM_DATE FROM_DATE, @TO_DATE TO_DATE";
            List<DateTime> dates = new List<DateTime>();

            rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oData);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
            }

            DateTime fromdate = DateTime.MinValue;
            DateTime todate = DateTime.MinValue;
            if (oData.Rows != null && oData.Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(oData.Rows[0]["FROM_DATE"].ToString()))
                {
                    fromdate = Convert.ToDateTime(oData.Rows[0]["FROM_DATE"]);
                }
                if (!string.IsNullOrEmpty(oData.Rows[0]["TO_DATE"].ToString()))
                {
                    todate = Convert.ToDateTime(oData.Rows[0]["TO_DATE"]);
                }

            }

            dates.Add(fromdate);
            dates.Add(todate);

            return dates;
        }

        /// <summary>
        /// Business logic to fetch VehicleDefectList data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing VehicleDefectList Bodywise data</returns>
        public int GetBodyWiseShopDefectList(ref GetShopDefectListIP ip, ref GetShopDefectListOP op)
        {

            List<DateTime> Dates = getDates(ip.Date, ip.Shift, ip.qtrId);
            string FROM_DATE = string.Empty;
            string TO_DATE = string.Empty;
            string dateFrom = string.Empty;
            string dateTo = string.Empty;
            if (Dates.Count > 0)
            {
                if (Dates[0] != DateTime.MinValue)
                {
                    FROM_DATE = Dates[0].ToString("yyyy-MM-dd HH:mm:ss");
                }
                if (Dates[1] != DateTime.MinValue)
                {
                    TO_DATE = Dates[1].ToString("yyyy-MM-dd HH:mm:ss") + ".999";
                }
            }
            dateFrom = FROM_DATE;
            dateTo = TO_DATE;
            List<VW_R_VEHICLE> tmpUniqueVeh = new List<VW_R_VEHICLE>();
            whereCondition = "where H0_CREATED_DATE >= '" + dateFrom + "' and H0_CREATED_DATE <= '" + dateTo + "' and IS_VEHICLE_IN_ASSY = 1 ";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpUniqueVeh);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<VW_R_VEH_PR_SCAN_HIST> tmpUniqueVehScanHis = new List<VW_R_VEH_PR_SCAN_HIST>();
            whereCondition = "where SCANNED_DATE >= '" + dateFrom + "' and SCANNED_DATE <= '" + dateTo + "' and PK_ID_DIVISION = " + ip.divID;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpUniqueVehScanHis);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<int> tmpTotalUniqueVeh = new List<int>();

            //tmpTotalUniqueVeh = tmpUniqueVeh.Select(X => (int)X.PK_ID).ToList();
            tmpTotalUniqueVeh.AddRange(tmpUniqueVehScanHis.Where(x => x.ACTION_INITIATED != 0).Select(X => (int)X.PK_ID_VEHICLE).ToList());

             List<VW_R_VEH_DEFECT_H> tmpZeroDefectsH = new List<VW_R_VEH_DEFECT_H>();
            List<VW_R_VEHICLE> tmpZeroUniqueVeh = new List<VW_R_VEHICLE>();
            string Unqveh = string.Join(",", tmpTotalUniqueVeh);
            if (Unqveh != "")
            {
                whereCondition = "WHERE PK_ID in ( " + Unqveh + " )";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpZeroUniqueVeh);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                string UnqPkIds = string.Join(",", tmpZeroUniqueVeh.Select(x => x.PK_ID).Distinct().ToArray());
                if (UnqPkIds != "")
                {
                    whereCondition = "WHERE PK_ID_VEHICLE in ( " + UnqPkIds + " )";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpZeroDefectsH);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                }
            }

            List<VW_R_VEH_DEFECT_H> tmpOutFlowDefects = new List<VW_R_VEH_DEFECT_H>();
            whereCondition = "where PK_ID in  (select PK_ID_DEFECT_REF from VW_R_VEH_DEFECT_H where PK_ID_DEFECT_REF > 0 AND CREATED_DATE >= '" + dateFrom + "' and CREATED_DATE <= '" + dateTo + "') " +
                             "and CREATED_DATE >= '" + dateFrom + "' and CREATED_DATE <= '" + dateTo + "' and PK_ID_DIVISION = " + ip.divID;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpOutFlowDefects);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<VW_R_VEH_DEFECT_H> tmpDefectH = new List<VW_R_VEH_DEFECT_H>();
            whereCondition = "WHERE created_date >= '" + dateFrom + "' and created_date <= '" + dateTo + @"'";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectH);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if (tmpDefectH.Count == 0)
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }

            string VehiclePkIdH = string.Join(",", tmpDefectH.Select(x => x.PK_ID).Distinct().ToArray());
            string VehiclePkId = string.Join(",", tmpDefectH.Select(x => x.PK_ID_VEHICLE).Distinct().ToArray());
            List<VW_R_VEH_DEFECT_D> tmpDefectD = new List<VW_R_VEH_DEFECT_D>();
            if (VehiclePkIdH != "")
            {
                var idChunks = tmpDefectH.Select(x => x.PK_ID).Distinct().Chunk(5000).ToList();

                foreach (var chunk in idChunks)
                {
                    string idList = string.Join(",", chunk);
                    whereCondition = $"WHERE PK_ID_VEH_DEFECT IN ({idList})";
                    List<VW_R_VEH_DEFECT_D> tmpPart = new List<VW_R_VEH_DEFECT_D>();
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpPart);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    tmpDefectD.AddRange(tmpPart);
                }
            }
            List<VW_R_VEHICLE> tmpVehicle = new List<VW_R_VEHICLE>();
            if (VehiclePkId != "")
            {
                whereCondition = "WHERE PK_ID in ( " + VehiclePkId + " )";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicle);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
            }

            DataTable defectDataList = new DataTable();
            string SqlQueryForDefectList = @"select BM.BRAND_NAME,DM.DIVISION_NAME,LM.LINE_NAME,VDH.DECLARATION_TYPE,VDH.INSPECTION_CHECK_ITEM,VDH.DEFECT_DESCRIPTION,
                                        VDH.ABNORMILITY_CONDITION,DRM.DEFECT_RANK_NAME,DREM.DEFECT_RESP_SHOP_NAME,VDH.IS_CLOSED,VEH.IS_VEHICLE_IN_ASSY,VEH.IS_VEHICLE_IN_QI,VDH.PK_ID_DEFECT_RESP_SHOP,
                                        VEH.VIN,VEH.BODY_NO,VEH.ASSEMBLY_SEQ_NO,VEH.SUFFIX_CD,VEH.MANUAL_CD AS VEHICLE_MANUAL_CODE,VEH.COLOR_CD,
                                        VDH.ACTUAL_VALUE,AMM.AREA_MAIN_NAME,ZM.ZONE_NAME,DCM.DEFECT_CATAGORY_NAME,IC.MANUFACTURING_LINE,IC.MANUFACTURING_PROCESS,SCMM.MANUFACTURING_LINE as SPEC_MFG_LINE,SCMM.MANUFACTURING_PROCESS as SPEC_MFG_PROCESS,
                                        IC.PK_ID,SCMM.PK_ID,CAST(VDH.CREATED_DATE AS DATE) AS CREATED_DATE,VEH.PK_ID AS PK_ID_VEHICLE,VEH.KAKU_STATUS ,VDH.PK_ID AS PK_ID_DEFECT_H,DEFECT_DECISION.PK_ID AS PK_ID_DEFECT_D,DEFECT_DECISION.REINSPECTION_DECISION
                                        from VW_R_VEH_DEFECT_H VDH
                                        LEFT JOIN VW_R_VEHICLE VEH on VEH.PK_ID = VDH.PK_ID_VEHICLE
                                        OUTER APPLY(
										SELECT TOP 1 * FROM  VW_R_VEH_DEFECT_D WHERE PK_ID_VEH_DEFECT=VDH.PK_ID order by UPDATE_DATE desc ) DEFECT_DECISION
                                        LEFT JOIN TB_M_DIVISION_MASTER DM on DM.PK_ID = VDH.PK_ID_DIVISION
                                        LEFT JOIN TB_M_KATASHIKI_MASTER KM1 ON REPLACE(KM1.KATASHIKI_CD, '-', '') = REPLACE(VEH.MODEL_CD, '-', '')
                                        LEFT JOIN TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = VEH.SUFFIX_CD  and SM.PK_ID_KATASHIKI = KM1.PK_ID
                                        LEFT JOIN TB_M_MODEL_MASTER MM on MM.PK_ID = SM.PK_ID_MODEL
                                        LEFT JOIN TB_M_BRAND_NAME BM on BM.PK_ID = SM.PK_ID_BRAND_NAME
                                        LEFT JOIN TB_M_MODEL_COLOR MC on MC.PK_ID_SUFFIX = SM.PK_ID and MC.VEHICLE_COLOR_CODE = VEH.COLOR_CD
                                        LEFT JOIN TB_M_AREA_MASTER AM on AM.PK_ID = VDH.PK_ID_AREA
                                        LEFT JOIN TB_M_AREA_MAIN AMM on AMM.PK_ID = AM.PK_ID_AREA_MAIN
                                        LEFT JOIN TB_M_ZONE_MASTER ZM on ZM.PK_ID = VDH.PK_ID_VEHICLE_ZONE
                                        LEFT JOIN TB_M_DEFECT_CATAGORY_MASTER DCM on DCM.PK_ID = VDH.PK_ID_DEFECT_CATAGORY
                                        LEFT JOIN TB_M_DEFECT_RANK_MASTER DRM on DRM.PK_ID = DEFECT_DECISION.PK_ID_RANK
                                        LEFT JOIN TB_M_DEFECT_RESP_MASTER DREM on DREM.PK_ID = DEFECT_DECISION.PK_ID_RESP_SHOP
                                        LEFT JOIN TB_M_PROCESS_MASTER PM on PM.PK_ID = VDH.PK_ID_PROCESS
                                        LEFT JOIN TB_M_LINE_MASTER LM on LM.PK_ID = PM.PK_ID_LINE
                                        LEFT JOIN TB_M_INSP_CHECKITEM IC ON IC.PK_ID = VDH.PK_ID_CHECKITEM AND DECLARATION_TYPE = 1 
                                        LEFT JOIN TB_M_SPEC_CHECKLIST_MASTER SCMM ON SCMM.PK_ID = VDH.PK_ID_CHECKITEM AND DECLARATION_TYPE = 2
                                        where VDH.created_date >= '" + dateFrom + "' and VDH.created_date <= '" + dateTo + @"'";

            if (ip.modelID != "ALL")
            {
                SqlQueryForDefectList += " and MM.PK_ID = " + ip.modelID;
            }
            if (ip.brand != "ALL")
            {
                SqlQueryForDefectList += " and SM.PK_ID_BRAND_NAME = " + ip.brand;
            }
            if (ip.Engine != "ALL")
            {
                SqlQueryForDefectList += " and SM.PK_ID_ENGINE_TYPE = " + ip.Engine;
            }
            if (ip.suffix != "ALL")
            {
                SqlQueryForDefectList += " and SM.VEHICLE_SUFFIX_CODE = '" + ip.suffix + "'";
            }
            if (ip.color != "ALL")
            {
                SqlQueryForDefectList += " and MC.VEHICLE_COLOR_CODE = '" + ip.color + "'";
            }
            if (ip.area != "ALL")
            {
                SqlQueryForDefectList += " and AMM.PK_ID = " + ip.area;
            }
            if (ip.zone != "ALL")
            {
                SqlQueryForDefectList += " and VDH.PK_ID_VEHICLE_ZONE = " + ip.zone;
            }
            if (ip.categoryName != "ALL")
            {
                SqlQueryForDefectList += " and VDH.PK_ID_DEFECT_CATAGORY = " + ip.categoryName;
            }
            if (ip.rankName != "ALL")
            {
                SqlQueryForDefectList += " and VDH.PK_ID_DEFECT_RANK = " + ip.rankName;
            }
            if (ip.resp != "ALL")
            {
                SqlQueryForDefectList += " and VDH.PK_ID_DEFECT_RESP_SHOP = " + ip.resp;
            }
            if (ip.lineId != "ALL")
            {
                SqlQueryForDefectList += " and LM.PK_ID = " + ip.lineId;
            }
            if (ip.decisionType == "ALL")
            {
                SqlQueryForDefectList += " and DECLARATION_TYPE in (1,2,3,4,9)";
            }
            if (ip.decisionType != "ALL")
            {
                SqlQueryForDefectList += " and DECLARATION_TYPE in (" + ip.decisionType + ")";
            }
            if (ip.divID != "ALL")
            {
                SqlQueryForDefectList += " and VDH.PK_ID_DIVISION =" + ip.divID;
            }
            if (ip.DefectStatus == "0")
            {
                SqlQueryForDefectList += " and VDH.IS_CLOSED = 0";
            }
            if (ip.DefectStatus == "1")
            {
                SqlQueryForDefectList += " and VDH.IS_CLOSED = 1";
            }
            if (ip.DefectStatus == "2")
            {
                SqlQueryForDefectList += " and VEH.IS_VEHICLE_IN_QI = 0";
            }
            if (ip.Description != "")
            {
                SqlQueryForDefectList += " AND (DEFECT_DESCRIPTION like '%" + ip.Description + "%' or INSPECTION_CHECK_ITEM like '%" + ip.Description + "%')";
            }
            if (ip.manual != "ALL")
            {
                SqlQueryForDefectList += " and VEH.MANUAL_CD = '" + ip.manual + "'";
            }
            if (ip.DRR != "BOTH")
            {
                if (ip.DRR == "DRR")
                {
                    SqlQueryForDefectList += " and VDH.PK_ID not in (select PK_ID_DEFECT_REF from VW_R_VEH_DEFECT_H where PK_ID_DEFECT_REF >0)";
                }
                if (ip.DRR == "NOTDRR")
                {
                    SqlQueryForDefectList += " and VDH.PK_ID in (select PK_ID_DEFECT_REF from VW_R_VEH_DEFECT_H where PK_ID_DEFECT_REF >0)";
                }

            }
            rc = dbc.ExecuteSql(ref errorMessage, SqlQueryForDefectList, ref defectDataList);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (defectDataList == null || defectDataList.Rows.Count < 1)
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }

            List<defectList> defectList = new List<defectList>();
            if (defectDataList.Rows != null && defectDataList.Rows.Count > 0)
            {
                foreach (DataRow row in defectDataList.Rows)
                {
                    defectList tmp = new defectList();

                    tmp.DATE = row["CREATED_DATE"].ToString();
                    tmp.Shift = ip.Shift == "0" ? "ALL" : ip.Shift == "1" ? "W" : ip.Shift == "2" ? "Y" : "O";
                    tmp.BRAND = row["BRAND_NAME"].ToString();
                    tmp.VIN_NUMBER = row["VIN"].ToString();
                    tmp.BODY_NO = row["BODY_NO"].ToString();
                    tmp.ASSEMBLY_NO = row["ASSEMBLY_SEQ_NO"].ToString();
                    tmp.VEHICLE_MANUAL_CODE= row["VEHICLE_MANUAL_CODE"].ToString();
                    tmp.SUFFIX = tmp.VEHICLE_MANUAL_CODE == "#" ? row["SUFFIX_CD"].ToString() : row["SUFFIX_CD"].ToString() + row["VEHICLE_MANUAL_CODE"].ToString();
                    tmp.COLOR = row["COLOR_CD"].ToString();
                    tmp.DEFECT_REG_SHOP = row["DIVISION_NAME"].ToString();
                    tmp.DEFECT_REG_LINE = row["LINE_NAME"].ToString();
                    tmp.DEFECT_DESCRIPTION = row["DEFECT_DESCRIPTION"].ToString();
                    int declarationType = Convert.ToInt16(row["DECLARATION_TYPE"]);
                    if (declarationType == 1 || declarationType == 2 || declarationType == 3)
                    {
                        tmp.ISSUE_REG_TYPE = "Inspection DPV";
                    }
                    if (declarationType == 4)
                    {
                        tmp.ISSUE_REG_TYPE = "Declaration DPV";
                    }
                    tmp.INSP_CHECK_ITEM = row["INSPECTION_CHECK_ITEM"].ToString();
                    if ((declarationType == 3 || declarationType == 4) && string.IsNullOrEmpty(tmp.INSP_CHECK_ITEM))
                    {
                        tmp.INSP_CHECK_ITEM = row["DEFECT_DESCRIPTION"].ToString();
                    }
                    tmp.ABNORMAL_CONDITION = row["ABNORMILITY_CONDITION"].ToString();
                    tmp.ACTUAL_VALUE = row["ACTUAL_VALUE"].ToString();
                    tmp.RANK = row["DEFECT_RANK_NAME"].ToString();
                    tmp.RESP_SHOP = row["DEFECT_RESP_SHOP_NAME"].ToString();
                    tmp.AREA_MAIN = row["AREA_MAIN_NAME"].ToString();
                    tmp.ZONE = row["ZONE_NAME"].ToString();
                    tmp.DEFECT_CATEGORY = row["DEFECT_CATAGORY_NAME"].ToString();
                    tmp.MFG_LINE = declarationType == 1 ? row["MANUFACTURING_LINE"].ToString() : declarationType == 2 ? row["SPEC_MFG_LINE"].ToString() : "";
                    tmp.MFG_PROCESS = declarationType == 1 ? row["MANUFACTURING_PROCESS"].ToString() : declarationType == 2 ? row["SPEC_MFG_PROCESS"].ToString() : "";
                    tmp.IS_CLOSED = Convert.ToInt16(row["IS_CLOSED"]);
                    tmp.IS_VEHICLE_IN_ASSY = Convert.ToInt16(row["IS_VEHICLE_IN_ASSY"]);
                    tmp.IS_VEHICLE_IN_QI = Convert.ToInt16(row["IS_VEHICLE_IN_QI"]);
                    tmp.PK_ID_DEFECT_RESP_SHOP = Convert.ToInt16(row["PK_ID_DEFECT_RESP_SHOP"]);
                    if (tmp.IS_CLOSED == 1)
                    {
                        tmp.REPAIRED_DPV = 1;
                    }
                    if (tmp.IS_CLOSED == 0)
                    {
                        tmp.REPAIR_PENDING_DPV = 1;
                    }
                    tmp.TOTAL_DPV = 1;
                    tmp.KAKU = Convert.ToInt16(row["KAKU_STATUS"]) == 1 ? "YES" : "NO";
                    tmp.QI = tmp.IS_VEHICLE_IN_QI == 1 ? "YES" : "NO";
                    tmp.PK_ID_VEHICLE = Convert.ToInt32(row["PK_ID_VEHICLE"]);
                    tmp.PK_ID_DEFECT_H = Convert.ToInt32(row["PK_ID_DEFECT_H"]);
                    var selVehicle = tmpVehicle.SingleOrDefault(x => x.PK_ID == tmp.PK_ID_VEHICLE);
                    if (ip.isManager)
                    {
                        if (selVehicle.KAKU_STATUS == true)
                        {
                            if (selVehicle.UPDATE_ON != null)
                            {
                                if ((DateTime.Now - selVehicle.UPDATE_ON)?.TotalDays > 9)
                                {
                                    tmp.isManager = true;
                                }
                            }
                        }
                    }
                    if (tmpDefectD.Count > 0)
                    {
                        tmp.PK_ID_DEFECT_D = tmpDefectD.Where(x => x.PK_ID_VEH_DEFECT == tmp.PK_ID_DEFECT_H).OrderByDescending(x => x.PK_ID).FirstOrDefault().PK_ID;
                    }
                    tmp.DECLARATION_TYPE = Convert.ToInt16(row["DECLARATION_TYPE"]);
                    tmp.REINSPECTION_DECISION = row["REINSPECTION_DECISION"].ToString();
                    defectList.Add(tmp);
                }

            }

            defectList = defectList.Where(d => d.REINSPECTION_DECISION.ToLower() != "not a defect").ToList();
            if (defectList.Count == 0)
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }
            List<TB_M_DEFECT_RESP_MASTER> tmpDefectRespMaster = new List<TB_M_DEFECT_RESP_MASTER>();
            whereCondition = "where IS_ACTIVE = 1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectRespMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.DefectRespMaster = tmpDefectRespMaster;

            op.inspRepairedDefect = defectList.Count(X => X.IS_CLOSED == 1 && X.IS_VEHICLE_IN_QI == 0 && X.ISSUE_REG_TYPE == "Inspection DPV");
            op.decRepairedDefect = defectList.Count(X => X.IS_CLOSED == 1 && X.IS_VEHICLE_IN_QI == 0 && X.ISSUE_REG_TYPE == "Declaration DPV");
            op.totalRepairedDefect = defectList.Count(X => X.IS_CLOSED == 1 && X.IS_VEHICLE_IN_QI == 0);
            op.inspRepairPending = defectList.Count(X => X.IS_CLOSED == 0 && X.IS_VEHICLE_IN_QI == 0 && X.ISSUE_REG_TYPE == "Inspection DPV");
            op.decRepairPending = defectList.Count(X => X.IS_CLOSED == 0 && X.IS_VEHICLE_IN_QI == 0 && X.ISSUE_REG_TYPE == "Declaration DPV");
            op.totalRepairPending = defectList.Count(X => X.IS_CLOSED == 0 && X.IS_VEHICLE_IN_QI == 0);
            op.inspDefOutFlow = tmpOutFlowDefects.Count(X => X.DECLARATION_TYPE == 1 || X.DECLARATION_TYPE == 2);
            op.decDefcOutFlow = tmpOutFlowDefects.Count(X => X.DECLARATION_TYPE == 3 || X.DECLARATION_TYPE == 4);
            op.totalDefOutFlow = tmpOutFlowDefects.Count;
            op.uniqueOutFlowVeh = tmpOutFlowDefects.DistinctBy(X => X.PK_ID_VEHICLE).Count();
            op.uniqueVeh = tmpTotalUniqueVeh.DistinctBy(X => X).Count();
            op.offlineVeh = op.uniqueOutFlowVeh;

            var validZeroDefectVehicles = tmpZeroDefectsH.Where(h => h.IS_CLOSED == true && h.PK_ID_DIVISION == 8 && (h.PK_ID_DEFECT_REF == null || h.PK_ID_DEFECT_REF == 0)
              && h.DECLARATION_TYPE == 4).GroupBy(h => h.PK_ID_VEHICLE).Where(g => g.Count() == 1).Select(g => g.Key).Distinct().ToList();

            var openDefectVehicles = tmpZeroDefectsH
             .Where(h => h.IS_CLOSED == false && h.PK_ID_DIVISION == 8)
             .Select(h => h.PK_ID_VEHICLE).Distinct().ToList();

            var vehiclesToExclude = openDefectVehicles
             .Except(validZeroDefectVehicles).ToList().Count();
            decimal zeroDefectVeh = op.uniqueVeh - vehiclesToExclude;
            op.zeroDefectVeh = op.uniqueVeh - vehiclesToExclude;

            List<int> tmpShopWiseTotalDpv = new List<int>();
            List<int> tmpShopWiseDefectRepaired = new List<int>();
            List<int> tmpShopWiseRepairPending = new List<int>();
            List<int> tmpShopWiseDefctsOutFlow = new List<int>();

            for (int i = 0; i < tmpDefectRespMaster.Count; i++)
            {
                var ddd = (defectList.Where(X => X.PK_ID_DEFECT_RESP_SHOP == (int)tmpDefectRespMaster[i].PK_ID).Count());
                tmpShopWiseTotalDpv.Add(ddd);
                tmpShopWiseDefectRepaired.Add(defectList.Where(X => X.PK_ID_DEFECT_RESP_SHOP == tmpDefectRespMaster[i].PK_ID && X.IS_CLOSED == 1).Count());
                tmpShopWiseRepairPending.Add(defectList.Where(X => X.PK_ID_DEFECT_RESP_SHOP == tmpDefectRespMaster[i].PK_ID && X.IS_CLOSED == 0).Count());
                tmpShopWiseDefctsOutFlow.Add(tmpOutFlowDefects.Where(X => X.PK_ID_DEFECT_RESP_SHOP == tmpDefectRespMaster[i].PK_ID && X.IS_CLOSED == false).Count()); ;
            }

            op.tmpShopWiseTotalDpv = tmpShopWiseTotalDpv;
            op.tmpShopWiseDefectRepaired = tmpShopWiseDefectRepaired;
            op.tmpShopWiseRepairPending = tmpShopWiseRepairPending;
            op.tmpShopWiseDefctsOutFlow = tmpShopWiseRepairPending;


            //List<bodyWiseDefectList> distinctCheckItemList = new List<bodyWiseDefectList>();
            //distinctCheckItemList = defectList.GroupBy(X => new { X.BRAND, X.INSP_CHECK_ITEM, X.ABNORMAL_CONDITION }).Select(Y => Y.First()).ToList();

            //List<bodyWiseDefectList> finalDistinctCheckItemList = new List<bodyWiseDefectList>();
            //for (int i = 0; i < distinctCheckItemList.Count; i++)
            //{

            //    distinctCheckItemList[i].REPAIRED_DPV = defectList.Where(X => X.BRAND == distinctCheckItemList[i].BRAND &&
            //                                                           X.INSP_CHECK_ITEM == distinctCheckItemList[i].INSP_CHECK_ITEM &&
            //                                                           X.ABNORMAL_CONDITION == distinctCheckItemList[i].ABNORMAL_CONDITION && distinctCheckItemList[i].IS_CLOSED == 1).Count();
            //    distinctCheckItemList[i].REPAIR_PENDING_DPV = defectList.Where(X => X.BRAND == distinctCheckItemList[i].BRAND &&
            //                                           X.INSP_CHECK_ITEM == distinctCheckItemList[i].INSP_CHECK_ITEM &&
            //                                           X.ABNORMAL_CONDITION == distinctCheckItemList[i].ABNORMAL_CONDITION && distinctCheckItemList[i].IS_CLOSED == 0).Count();
            //    distinctCheckItemList[i].TOTAL_DPV = defectList.Where(X => X.BRAND == distinctCheckItemList[i].BRAND &&
            //                                           X.INSP_CHECK_ITEM == distinctCheckItemList[i].INSP_CHECK_ITEM &&
            //                                           X.ABNORMAL_CONDITION == distinctCheckItemList[i].ABNORMAL_CONDITION).Count();
            //}

            if (ip.format == false)
            {
                op.uniqueVeh = tmpTotalUniqueVeh.DistinctBy(X => X).Count();
                op.inspRepairedDefect = (decimal)defectList.Count(X => X.IS_CLOSED == 1 && X.IS_VEHICLE_IN_QI == 0 && X.ISSUE_REG_TYPE == "Inspection DPV") / (op.uniqueVeh > 0 ? (decimal)op.uniqueVeh : 1);
                op.decRepairedDefect = (decimal)defectList.Count(X => X.IS_CLOSED == 1 && X.IS_VEHICLE_IN_QI == 0 && X.ISSUE_REG_TYPE == "Declaration DPV") / (op.uniqueVeh > 0 ? (decimal)op.uniqueVeh : 1);
                op.totalRepairedDefect = (decimal)defectList.Count(X => X.IS_CLOSED == 1 && X.IS_VEHICLE_IN_QI == 0) / (op.uniqueVeh > 0 ? (decimal)op.uniqueVeh : 1);
                op.inspRepairPending = (decimal)defectList.Count(X => X.IS_CLOSED == 0 && X.IS_VEHICLE_IN_QI == 0 && X.ISSUE_REG_TYPE == "Inspection DPV") / (op.uniqueVeh > 0 ? (decimal)op.uniqueVeh : 1);
                op.decRepairPending = (decimal)defectList.Count(X => X.IS_CLOSED == 0 && X.IS_VEHICLE_IN_QI == 0 && X.ISSUE_REG_TYPE == "Declaration DPV") / (op.uniqueVeh > 0 ? (decimal)op.uniqueVeh : 1);
                op.totalRepairPending = (decimal)defectList.Count(X => X.IS_CLOSED == 0 && X.IS_VEHICLE_IN_QI == 0) / (op.uniqueVeh > 0 ? (decimal)op.uniqueVeh : 1);
                op.inspDefOutFlow = tmpOutFlowDefects.Count(X => X.DECLARATION_TYPE == 1 || X.DECLARATION_TYPE == 2);
                op.decDefcOutFlow = tmpOutFlowDefects.Count(X => X.DECLARATION_TYPE == 3 || X.DECLARATION_TYPE == 4);
                op.totalDefOutFlow = tmpOutFlowDefects.Count;
                op.uniqueOutFlowVeh = tmpOutFlowDefects.DistinctBy(X => X.PK_ID_VEHICLE).Count();
                op.offlineVeh = ((decimal)(op.uniqueVeh - op.uniqueOutFlowVeh) / (op.uniqueVeh > 0 ? (decimal)op.uniqueVeh : 1)) * 100;
                op.zeroDefectVeh = (int)(((decimal)zeroDefectVeh / (op.uniqueVeh > 0 ? (decimal)op.uniqueVeh : 1)) * 100);
            }

            op.defectList = defectList;
            defectList newitem = new defectList();
            newitem.BRAND = "Total";
            newitem.DATE = null;
            newitem.REPAIRED_DPV = op.defectList.Count(x => x.REPAIRED_DPV == 1);
            newitem.REPAIR_PENDING_DPV = op.defectList.Count(x => x.REPAIR_PENDING_DPV == 1);
            newitem.TOTAL_DPV = op.defectList.Count(x => x.TOTAL_DPV == 1);
            newitem.KAKU = null;
            op.defectList.Add(newitem);
            return rc;
        }

        /// <summary>
        /// Business logic to fetch VehicleDefectList data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing VehicleDefectList Bodywise data</returns>
        public int GetShopDefectListVINBody(ref GetShopDefectListIP ip, ref GetShopDefectListOP op)
        {
            VW_R_VEHICLE tmpVehicle = new VW_R_VEHICLE();
            if (ip.isVin)
            {
                whereCondition = "where VIN = '" + ip.Vin + "'";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicle);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
            }
            if (ip.isBody)
            {
                whereCondition = "where BODY_NO = '" + ip.BodyNo + "'";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicle);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
            }

            List<VW_R_VEH_DEFECT_H> tmpOutFlowDefects = new List<VW_R_VEH_DEFECT_H>();
            whereCondition = "where PK_ID in  (select PK_ID_DEFECT_REF from TB_R_VEH_DEFECT_H where PK_ID_DEFECT_REF > 0) " +
                             " and PK_ID_DIVISION = " + ip.divID +" and PK_ID_VEHICLE = "+ tmpVehicle.PK_ID;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpOutFlowDefects);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }


            List<VW_R_VEH_DEFECT_H> tmpDefectH = new List<VW_R_VEH_DEFECT_H>();
            whereCondition = "WHERE PK_ID_VEHICLE ="+ tmpVehicle.PK_ID;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectH);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpDefectH.Count == 0)
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }

            string VehiclePkIdH = string.Join(",", tmpDefectH.Select(x => x.PK_ID).Distinct().ToArray());

            List<VW_R_VEH_DEFECT_D> tmpDefectD = new List<VW_R_VEH_DEFECT_D>();
            if (VehiclePkIdH != "")
            {   
                whereCondition = "WHERE PK_ID_VEH_DEFECT in ( " + VehiclePkIdH + " )";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectD);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
            }

            string vehOrBodyCondtion = string.Empty;

            if(ip.isVin)
            {
                vehOrBodyCondtion = "where VEH.VIN = '" + ip.Vin + "'";
            }
            if(ip.isBody)
            {
                vehOrBodyCondtion = "where VEH.BODY_NO = '" + ip.BodyNo + "'";
            }

            DataTable defectDataList = new DataTable();
            string SqlQueryForDefectList = @"select BM.BRAND_NAME,DM.DIVISION_NAME,LM.LINE_NAME,VDH.DECLARATION_TYPE,VDH.INSPECTION_CHECK_ITEM,
                                        VDH.ABNORMILITY_CONDITION,DRM.DEFECT_RANK_NAME,DREM.DEFECT_RESP_SHOP_NAME,VDH.IS_CLOSED,VEH.IS_VEHICLE_IN_ASSY,VEH.IS_VEHICLE_IN_QI,VDH.PK_ID_DEFECT_RESP_SHOP,
                                        VDH.ACTUAL_VALUE,AMM.AREA_MAIN_NAME,ZM.ZONE_NAME,DCM.DEFECT_CATAGORY_NAME,IC.MANUFACTURING_LINE,IC.MANUFACTURING_PROCESS,SCMM.MANUFACTURING_LINE as SPEC_MFG_LINE,SCMM.MANUFACTURING_PROCESS as SPEC_MFG_PROCESS,
                                        IC.PK_ID,SCMM.PK_ID,CAST(VDH.CREATED_DATE AS DATE) AS CREATED_DATE,VEH.PK_ID AS PK_ID_VEHICLE,VEH.KAKU_STATUS ,VDH.PK_ID AS PK_ID_DEFECT_H,DEFECT_DECISION.PK_ID AS PK_ID_DEFECT_D,DEFECT_DECISION.REINSPECTION_DECISION,
                                        VEH.VIN,VEH.BODY_NO,VEH.ASSEMBLY_SEQ_NO,VEH.SUFFIX_CD,VEH.COLOR_CD
                                        from VW_R_VEH_DEFECT_H VDH
                                        LEFT JOIN VW_R_VEHICLE VEH on VEH.PK_ID = VDH.PK_ID_VEHICLE
                                        OUTER APPLY(
										SELECT TOP 1 * FROM  VW_R_VEH_DEFECT_D WHERE PK_ID_VEH_DEFECT=VDH.PK_ID order by UPDATE_DATE desc ) DEFECT_DECISION
                                        LEFT JOIN TB_M_DIVISION_MASTER DM on DM.PK_ID = VDH.PK_ID_DIVISION
                                        LEFT JOIN TB_M_KATASHIKI_MASTER KM on KM.KATASHIKI_CD = VEH.MODEL_CD
                                        LEFT JOIN TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = VEH.SUFFIX_CD and SM.PK_ID_KATASHIKI = KM.PK_ID
                                        LEFT JOIN TB_M_MODEL_MASTER MM on MM.PK_ID = SM.PK_ID_MODEL
                                        LEFT JOIN TB_M_BRAND_NAME BM on BM.PK_ID = SM.PK_ID_BRAND_NAME
                                        --LEFT JOIN TB_M_MODEL_COLOR MC on MC.PK_ID_SUFFIX = SM.PK_ID
                                        LEFT JOIN TB_M_AREA_MASTER AM on AM.PK_ID = VDH.PK_ID_AREA
                                        LEFT JOIN TB_M_AREA_MAIN AMM on AMM.PK_ID = AM.PK_ID_AREA_MAIN
                                        LEFT JOIN TB_M_ZONE_MASTER ZM on ZM.PK_ID = VDH.PK_ID_VEHICLE_ZONE
                                        LEFT JOIN TB_M_DEFECT_CATAGORY_MASTER DCM on DCM.PK_ID = VDH.PK_ID_DEFECT_CATAGORY
                                        LEFT JOIN TB_M_DEFECT_RANK_MASTER DRM on DRM.PK_ID = DEFECT_DECISION.PK_ID_RANK
                                        LEFT JOIN TB_M_DEFECT_RESP_MASTER DREM on DREM.PK_ID = DEFECT_DECISION.PK_ID_RESP_SHOP
                                        LEFT JOIN TB_M_PROCESS_MASTER PM on PM.PK_ID = VDH.PK_ID_PROCESS
                                        LEFT JOIN TB_M_LINE_MASTER LM on LM.PK_ID = PM.PK_ID_LINE 
                                        LEFT JOIN TB_M_INSP_CHECKITEM IC ON IC.PK_ID = VDH.PK_ID_CHECKITEM AND DECLARATION_TYPE = 1 
                                        LEFT JOIN TB_M_SPEC_CHECKLIST_MASTER SCMM ON SCMM.PK_ID = VDH.PK_ID_CHECKITEM AND DECLARATION_TYPE = 2 " + vehOrBodyCondtion;

            if (ip.decisionType == "ALL")
            {
                SqlQueryForDefectList += " and DECLARATION_TYPE in (1,2,3,4,9)";
            }
            if (ip.decisionType != "ALL")
            {
                SqlQueryForDefectList += " and DECLARATION_TYPE in (" + ip.decisionType + ")";
            }
            if (ip.divID != "ALL")
            {
                SqlQueryForDefectList += " and VDH.PK_ID_DIVISION =" + ip.divID;
            }

            rc = dbc.ExecuteSql(ref errorMessage, SqlQueryForDefectList, ref defectDataList);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (defectDataList == null || defectDataList.Rows.Count < 1)
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }

            List<defectList> defectList = new List<defectList>();
            if (defectDataList.Rows != null && defectDataList.Rows.Count > 0)
            {
                foreach (DataRow row in defectDataList.Rows)
                {
                    defectList tmp = new defectList();

                    tmp.DATE = row["CREATED_DATE"].ToString();
                    tmp.Shift = ip.Shift == "0" ? "ALL" : ip.Shift == "1" ? "W" : ip.Shift == "2" ? "Y" : "O";
                    tmp.BRAND = row["BRAND_NAME"].ToString();
                    tmp.VIN_NUMBER = row["VIN"].ToString();
                    tmp.BODY_NO = row["BODY_NO"].ToString();
                    tmp.ASSEMBLY_NO = row["ASSEMBLY_SEQ_NO"].ToString();
                    tmp.SUFFIX = row["SUFFIX_CD"].ToString();
                    tmp.COLOR = row["COLOR_CD"].ToString();
                    tmp.DEFECT_REG_SHOP = row["DIVISION_NAME"].ToString();
                    tmp.DEFECT_REG_LINE = row["LINE_NAME"].ToString();
                    int declarationType = Convert.ToInt16(row["DECLARATION_TYPE"]);
                    if (declarationType == 1 || declarationType == 2)
                    {
                        tmp.ISSUE_REG_TYPE = "Inspection DPV";
                    }
                    if (declarationType == 3 || declarationType == 4)
                    {
                        tmp.ISSUE_REG_TYPE = "Declaration DPV";
                    }
                    tmp.INSP_CHECK_ITEM = row["INSPECTION_CHECK_ITEM"].ToString();
                    tmp.ABNORMAL_CONDITION = row["ABNORMILITY_CONDITION"].ToString();
                    tmp.ACTUAL_VALUE = row["ACTUAL_VALUE"].ToString();
                    tmp.RANK = row["DEFECT_RANK_NAME"].ToString();
                    tmp.RESP_SHOP = row["DEFECT_RESP_SHOP_NAME"].ToString();
                    tmp.AREA_MAIN = row["AREA_MAIN_NAME"].ToString();
                    tmp.ZONE = row["ZONE_NAME"].ToString();
                    tmp.DEFECT_CATEGORY = row["DEFECT_CATAGORY_NAME"].ToString();
                    tmp.MFG_LINE = declarationType == 1 ? row["MANUFACTURING_LINE"].ToString() : declarationType == 2 ? row["SPEC_MFG_LINE"].ToString() : "";
                    tmp.MFG_PROCESS = declarationType == 1 ? row["MANUFACTURING_PROCESS"].ToString() : declarationType == 2 ? row["SPEC_MFG_PROCESS"].ToString() : "";
                    tmp.IS_CLOSED = Convert.ToInt16(row["IS_CLOSED"]);
                    tmp.IS_VEHICLE_IN_ASSY = Convert.ToInt16(row["IS_VEHICLE_IN_ASSY"]);
                    tmp.IS_VEHICLE_IN_QI = Convert.ToInt16(row["IS_VEHICLE_IN_QI"]);
                    tmp.PK_ID_DEFECT_RESP_SHOP = Convert.ToInt16(row["PK_ID_DEFECT_RESP_SHOP"]);
                    if (tmp.IS_CLOSED == 1)
                    {
                        tmp.REPAIRED_DPV = 1;
                    }
                    if (tmp.IS_CLOSED == 0)
                    {
                        tmp.REPAIR_PENDING_DPV = 1;
                    }
                    tmp.TOTAL_DPV = 1;
                    tmp.KAKU = Convert.ToInt16(row["KAKU_STATUS"]) == 1 ? "true" : "false";
                    tmp.QI = tmp.IS_VEHICLE_IN_QI == 1 ? "YES" : "NO";
                    tmp.PK_ID_VEHICLE = Convert.ToInt32(row["PK_ID_VEHICLE"]);
                    tmp.PK_ID_DEFECT_H = Convert.ToInt32(row["PK_ID_DEFECT_H"]);
                    var selVehicle = tmpVehicle;
                    if (ip.isManager)
                    {
                        if (selVehicle.KAKU_STATUS == true)
                        {
                            if (selVehicle.UPDATE_ON != null)
                            {
                                if ((DateTime.Now - selVehicle.UPDATE_ON)?.TotalDays > 9)
                                {
                                    tmp.isManager = true;
                                }
                            }
                        }
                    }
                    if (tmpDefectD.Count > 0)
                    {
                        tmp.PK_ID_DEFECT_D = tmpDefectD.Where(x => x.PK_ID_VEH_DEFECT == tmp.PK_ID_DEFECT_H).OrderByDescending(x => x.PK_ID).FirstOrDefault().PK_ID;
                    }
                    tmp.DECLARATION_TYPE = Convert.ToInt16(row["DECLARATION_TYPE"]);
                    tmp.REINSPECTION_DECISION= row["REINSPECTION_DECISION"].ToString();
                    defectList.Add(tmp);
                }
            }
            defectList = defectList.Where(d => d.REINSPECTION_DECISION.ToLower() != "not a defect").ToList();
            if (defectList.Count == 0)
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }
            List<TB_M_DEFECT_RESP_MASTER> tmpDefectRespMaster = new List<TB_M_DEFECT_RESP_MASTER>();
            whereCondition = "where IS_ACTIVE = 1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectRespMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.DefectRespMaster = tmpDefectRespMaster;

            List<int> tmpShopWiseTotalDpv = new List<int>();
            List<int> tmpShopWiseDefectRepaired = new List<int>();
            List<int> tmpShopWiseRepairPending = new List<int>();
            List<int> tmpShopWiseDefctsOutFlow = new List<int>();

            for (int i = 0; i < tmpDefectRespMaster.Count; i++)
            {
                tmpShopWiseTotalDpv.Add(defectList.Where(X => X.PK_ID_DEFECT_RESP_SHOP == (int)tmpDefectRespMaster[i].PK_ID).Count());
                tmpShopWiseDefectRepaired.Add(defectList.Where(X => X.PK_ID_DEFECT_RESP_SHOP == tmpDefectRespMaster[i].PK_ID && X.IS_CLOSED == 1).Count());
                tmpShopWiseRepairPending.Add(defectList.Where(X => X.PK_ID_DEFECT_RESP_SHOP == tmpDefectRespMaster[i].PK_ID && X.IS_CLOSED == 0).Count());
                tmpShopWiseDefctsOutFlow.Add(tmpOutFlowDefects.Where(X => X.PK_ID_DEFECT_RESP_SHOP == tmpDefectRespMaster[i].PK_ID && X.IS_CLOSED == false).Count()); ;
            }

            op.tmpShopWiseTotalDpv = tmpShopWiseTotalDpv;
            op.tmpShopWiseDefectRepaired = tmpShopWiseDefectRepaired;
            op.tmpShopWiseRepairPending = tmpShopWiseRepairPending;
            op.tmpShopWiseDefctsOutFlow = tmpShopWiseRepairPending;


            op.defectList = defectList;
            defectList newitem = new defectList();
            newitem.BRAND = "Total";
            newitem.DATE = null;
            newitem.REPAIRED_DPV = op.defectList.Count(x => x.REPAIRED_DPV == 1);
            newitem.REPAIR_PENDING_DPV = op.defectList.Count(x => x.REPAIR_PENDING_DPV == 1);
            newitem.TOTAL_DPV = op.defectList.Count(x => x.TOTAL_DPV == 1);
            newitem.KAKU = null;
            op.defectList.Add(newitem);
            return rc;
        }
    }
}