//using VDEM.Lib.Database;
//using VDEM.Lib.BusinessLogic.Helper;
//using VDEM.Lib.Interface.ShopDefectList;
//using System.Collections.Generic;
//using System.Linq;
//using System.Data;
//using System;
//using System.Globalization;
//using Microsoft.IdentityModel.Tokens;
//using Microsoft.Extensions.Configuration;
//using System.Data.SqlClient;
//using DocumentFormat.OpenXml.Drawing;
//using DocumentFormat.OpenXml.Spreadsheet;
//using DocumentFormat.OpenXml.Bibliography;
//using VDEM.Lib.BusinessLogic.Report;

//namespace VDEM.Lib.BusinessLogic.ShopDefectList
//{
//    public class GetBodyWiseShopDefectListBL : BusinessLogicBC
//    {

//        private int _ppoInspectionValue;
//        private int _finalInspectionValue;
//        private int _repairOfflineId;
//        private int _kakuInspectionValue;
//        private int _CSInspection;
//        private string _startTime;
//        private string _endTime;

//        public GetBodyWiseShopDefectListBL(ref DBConnection dbco)
//        {
//            dbc = dbco;
//        }
//        public void Initialize(GetShopDefectListIP ip)
//        {
//            _ppoInspectionValue = ip.PPOInspection;
//            _finalInspectionValue = ip.FinalInspection;
//            _repairOfflineId = ip.OfflineInspection;
//            _kakuInspectionValue = ip.KakuInspection;
//            _CSInspection = ip.CSInspection;
//            _startTime = ip.StartTime;
//            _endTime = ip.EndTime;
//        }
//        /// <summary>
//        /// Business logic to fetch VehicleDefectList data based on input
//        /// </summary>
//        /// <param name="ip"></param>
//        /// <param name="op"></param>
//        /// <returns>Object containing VehicleDefectList data</returns>
//        public int GetBodyWiseShopDefectList(ref GetShopDefectListIP ip, ref GetBodyWiseShopDefectListOP op)
//        {
//            DateTime inputDate = Convert.ToDateTime(ip.Date);
//            string formattedInputDate = inputDate.ToString("yyyy-MM-dd");

//            DateTime DateFFromDate = new DateTime();
//            DateTime.TryParse(ip.Date, out DateFFromDate);
//            int yearOfFromDate = DateFFromDate.Year;

//            string @wherecondition = string.Empty;
//            string @wherecondition1 = string.Empty;
//            string shiftName = string.Empty;
//            string divisionName = string.Empty;
//            if (ip.Shift != "0")
//            {
//                shiftName = ip.Shift;
//                @wherecondition = $"Where SHIFT_NAME = '{shiftName}'";
//            }
//            /* else if (ip.division != "ALL")
//             {
//                 shiftName = ip.shift;
//                 @wherecondition1 = $"Where DIVISION_NAME = '{divisionName}'";
//             }*/
//            else
//            {
//                @wherecondition = "";
//            }

//            DataTable tmpShiftTiming = new DataTable();
//            string SqlQueryForShiftTiming = @"select CM.PK_ID_SHIFT_TIMING,STM.FROM_TIME,STM.TO_TIME from TB_M_CALENDER_MASTER CM 
//                        left join TB_M_SHIFT_TIMING_MASTER STM on STM.PK_ID = CM.PK_ID_SHIFT_TIMING
//                        where '" + formattedInputDate +
//                        " 00:00:00.000' BETWEEN CM.FROM_DATE AND CM.TO_DATE and '" +
//                        formattedInputDate +
//                        " 23:59:59.000' BETWEEN CM.FROM_DATE AND CM.TO_DATE and STM.SHIFT_YEAR = " + yearOfFromDate + " AND CM.PK_ID_SHIFT in (select PK_ID from TB_M_SHIFT_MASTER " + @wherecondition + " )";


//            rc = dbc.ExecuteSql(ref errorMessage, SqlQueryForShiftTiming, ref tmpShiftTiming);
//            if (rc < 0)
//            {
//                log.Error("Error: " + errorMessage);
//                op.returnMessage = errorMessage;
//                op.returnValue = rc;
//                return rc;
//            }
//            string shiftSTartingTime = string.Empty;
//            string shiftEndingTime = string.Empty;
//            if (tmpShiftTiming.Rows != null && tmpShiftTiming.Rows.Count == 1)
//            {
//                shiftSTartingTime = tmpShiftTiming.Rows[0]["FROM_TIME"].ToString();
//                shiftEndingTime = tmpShiftTiming.Rows[0]["TO_TIME"].ToString();
//            }
//            if (tmpShiftTiming.Rows != null && tmpShiftTiming.Rows.Count > 1)
//            {
//                int rowCount = tmpShiftTiming.Rows.Count;
//                shiftSTartingTime = tmpShiftTiming.Rows[0]["FROM_TIME"].ToString();
//                shiftEndingTime = tmpShiftTiming.Rows[rowCount - 1]["TO_TIME"].ToString();
//            }

//            string fromDate = formattedInputDate;
//            string todate = formattedInputDate;
//            string fromTime = string.Empty;
//            string toTime = string.Empty;
//            string dateFrom = string.Empty;
//            string dateTo = string.Empty;

//            DateTime startDate;
//            DateTime endDate;

//            if (tmpShiftTiming.Rows != null && tmpShiftTiming.Rows.Count > 1)
//            {
//                DateTime newDate = DateTime.Parse(formattedInputDate);
//                string tmrsDate = newDate.AddDays(1).ToString("yyyy-MM-dd");
//                dateFrom = formattedInputDate + " " + shiftSTartingTime;
//                dateTo = tmrsDate + " " + shiftEndingTime;
//                startDate = Convert.ToDateTime(dateFrom);
//                endDate = Convert.ToDateTime(dateTo);

//            }
//            else if (tmpShiftTiming.Rows != null && tmpShiftTiming.Rows.Count == 1)
//            {
//                dateFrom = formattedInputDate + " " + shiftSTartingTime;
//                dateTo = formattedInputDate + " " + shiftEndingTime;
//                startDate = Convert.ToDateTime(dateFrom);
//                endDate = Convert.ToDateTime(dateTo);
//            }
//            else
//            {
//                DateTime newDate = DateTime.Parse(formattedInputDate);
//                string tmrsDate = newDate.AddDays(1).ToString("yyyy-MM-dd");
//                /*dateFrom = ip.fromdate + " 03:00:00";
//                dateTo = tmrsDate + " 02:59:50";*/

//                dateFrom = formattedInputDate + " " + _startTime;
//                dateTo = tmrsDate + " " + _endTime;
//                startDate = Convert.ToDateTime(dateFrom);
//                endDate = Convert.ToDateTime(dateTo);
//            }

//            List<VW_R_VEHICLE> tmpUniqueVeh = new List<VW_R_VEHICLE>();
//            whereCondition = "where (created_date >= '"+ dateFrom + "' and created_date <= '"+ dateTo +"')or" +
//                            " (H0_CREATED_DATE >= '"+ dateFrom + "' and H0_CREATED_DATE <= '"+ dateTo +"')";
//            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpUniqueVeh);
//            if (rc < 0)
//            {
//                log.Error("Error: " + errorMessage);
//                op.returnMessage = errorMessage;
//                op.returnValue = rc;
//                return rc;
//            }

//            List<VW_R_VEH_PR_SCAN_HIST> tmpUniqueVehScanHis = new List<VW_R_VEH_PR_SCAN_HIST>();
//            whereCondition = "where SCANNED_DATE >= '"+ dateFrom + "' and SCANNED_DATE <= '"+ dateTo +"' and PK_ID_DIVISION = "+ ip.divID;
//            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpUniqueVehScanHis);
//            if (rc < 0)
//            {
//                log.Error("Error: " + errorMessage);
//                op.returnMessage = errorMessage;
//                op.returnValue = rc;
//                return rc;
//            }

//            List<int> tmpTotalUniqueVeh = new List<int>();

//            tmpTotalUniqueVeh = tmpUniqueVeh.Select(X => (int)X.PK_ID).ToList();
//            tmpTotalUniqueVeh.AddRange(tmpUniqueVehScanHis.Select(X => (int)X.PK_ID_VEHICLE).ToList());

//            List<VW_R_VEH_DEFECT_H> tmpOutFlowDefects = new List<VW_R_VEH_DEFECT_H>();
//            whereCondition = "where PK_ID in  (select PK_ID_DEFECT_REF from TB_R_VEH_DEFECT_H where PK_ID_DEFECT_REF > 0) " +
//                             "and CREATED_DATE >= '"+ dateFrom + "' and CREATED_DATE <= '"+ dateTo +"' and PK_ID_DIVISION = " + ip.divID;
//            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpOutFlowDefects);
//            if (rc < 0)
//            {
//                log.Error("Error: " + errorMessage);
//                op.returnMessage = errorMessage;
//                op.returnValue = rc;
//                return rc;
//            }



//            DataTable defectDataList = new DataTable();
//            string SqlQueryForDefectList = @"select BM.BRAND_NAME,DM.DIVISION_NAME,LM.LINE_NAME,VDH.DECLARATION_TYPE,VDH.INSPECTION_CHECK_ITEM,
//                                        VDH.ABNORMILITY_CONDITION,DRM.DEFECT_RANK_NAME,DREM.DEFECT_RESP_SHOP_NAME,VDH.IS_CLOSED,VEH.IS_VEHICLE_IN_ASSY,VEH.IS_VEHICLE_IN_QI,VDH.PK_ID_DEFECT_RESP_SHOP
//                                        from VW_R_VEH_DEFECT_H VDH
//                                        LEFT JOIN VW_R_VEHICLE VEH on VEH.PK_ID = VDH.PK_ID_VEHICLE
//                                        LEFT JOIN TB_M_DIVISION_MASTER DM on DM.PK_ID = VDH.PK_ID_DIVISION
//                                        LEFT JOIN TB_M_KATASHIKI_MASTER KM on KM.KATASHIKI_CD = VEH.MODEL_CD
//                                        LEFT JOIN TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = VEH.SUFFIX_CD and SM.PK_ID_KATASHIKI = KM.PK_ID
//                                        LEFT JOIN TB_M_MODEL_MASTER MM on MM.PK_ID = SM.PK_ID_MODEL
//                                        LEFT JOIN TB_M_BRAND_NAME BM on BM.PK_ID = SM.PK_ID_BRAND_NAME
//                                        LEFT JOIN TB_M_MODEL_COLOR MC on MC.PK_ID_SUFFIX = SM.PK_ID
//                                        LEFT JOIN TB_M_AREA_MASTER AM on AM.PK_ID = VDH.PK_ID_AREA
//                                        LEFT JOIN TB_M_AREA_MAIN AMM on AMM.PK_ID = AM.PK_ID_AREA_MAIN
//                                        LEFT JOIN TB_M_ZONE_MASTER ZM on ZM.PK_ID = VDH.PK_ID_VEHICLE_ZONE
//                                        LEFT JOIN TB_M_DEFECT_CATAGORY_MASTER DCM on DCM.PK_ID = VDH.PK_ID_DEFECT_CATAGORY
//                                        LEFT JOIN TB_M_DEFECT_RANK_MASTER DRM on DRM.PK_ID = VDH.PK_ID_DEFECT_RANK
//                                        LEFT JOIN TB_M_DEFECT_RESP_MASTER DREM on DREM.PK_ID = VDH.PK_ID_DEFECT_RESP_SHOP
//                                        LEFT JOIN TB_M_PROCESS_MASTER PM on PM.PK_ID = VDH.PK_ID_PROCESS
//                                        LEFT JOIN TB_M_LINE_MASTER LM on LM.PK_ID = PM.PK_ID_LINE
//                                        where VDH.created_date >= '" + dateFrom + "' and VDH.created_date <= '"+ dateTo + @"' 
                                        
                                         
//                                        ";

//            if(ip.modelID != "ALL")
//            {
//                SqlQueryForDefectList += " and and MM.PK_ID = " + ip.modelID;
//            }
//            if (ip.brand != "ALL")
//            {
//                SqlQueryForDefectList += " and SM.PK_ID_BRAND_NAME = " + ip.brand;
//            }
//            if (ip.Engine != "ALL")
//            {
//                SqlQueryForDefectList += " and SM.PK_ID_ENGINE_TYPE = " + ip.Engine;
//            }
//            if (ip.suffix != "ALL")
//            {
//                SqlQueryForDefectList += " and SM.PK_ID = " + ip.suffix;
//            }
//            if (ip.color != "ALL")
//            {
//                SqlQueryForDefectList += " and MC.PK_ID = " + ip.color;
//            }
//            if (ip.area != "ALL")
//            {
//                SqlQueryForDefectList += " and AMM.PK_ID = " + ip.area;
//            }
//            if (ip.zone != "ALL")
//            {
//                SqlQueryForDefectList += " and VDH.PK_ID_VEHICLE_ZONE = " + ip.zone;
//            }
//            if (ip.categoryName != "ALL")
//            {
//                SqlQueryForDefectList += " and VDH.PK_ID_DEFECT_CATAGORY = " + ip.categoryName;
//            }
//            if (ip.rankName != "ALL")
//            {
//                SqlQueryForDefectList += " and VDH.PK_ID_DEFECT_RANK = " + ip.rankName;
//            }
//            if (ip.resp != "ALL")
//            {
//                SqlQueryForDefectList += " and VDH.PK_ID_DEFECT_RESP_SHOP = " + ip.resp;
//            }
//            if (ip.lineId != "ALL")
//            {
//                SqlQueryForDefectList += " and LM.PK_ID = " + ip.lineId;
//            }
//            if (ip.decisionType == "ALL")
//            {
//                SqlQueryForDefectList += " and DECLARATION_TYPE in (1,2,3,4)";
//            }
//            if (ip.decisionType != "ALL")
//            {
//                SqlQueryForDefectList += " and DECLARATION_TYPE in ("+ip.decisionType+")";
//            }
//            if (ip.divID != "ALL")
//            {
//                SqlQueryForDefectList += " and VDH.PK_ID_DIVISION =" + ip.divID;
//            }

//            rc = dbc.ExecuteSql(ref errorMessage, SqlQueryForDefectList, ref defectDataList);
//            if (rc < 0)
//            {
//                log.Error("Error: " + errorMessage);
//                op.returnMessage = errorMessage;
//                op.returnValue = rc;
//                return rc;
//            }
//            List<defectList> defectList = new List<defectList>();
//            if (defectDataList.Rows != null && defectDataList.Rows.Count > 0)
//            {
//                foreach (DataRow row in defectDataList.Rows)
//                {
//                    defectList tmp = new defectList();

//                    tmp.BRAND = row["BRAND_NAME"].ToString(); ;
//                    tmp.DEFECT_REG_SHOP = row["DIVISION_NAME"].ToString(); ;
//                    tmp.DEFECT_REG_LINE = row["LINE_NAME"].ToString(); ;
//                    tmp.ISSUE_REG_TYPE = row["DECLARATION_TYPE"].ToString(); 
//                    if(tmp.ISSUE_REG_TYPE == "1" || tmp.ISSUE_REG_TYPE =="2")
//                    {
//                        tmp.ISSUE_REG_TYPE = "Inspection DPV";
//                    }
//                    if (tmp.ISSUE_REG_TYPE == "3" || tmp.ISSUE_REG_TYPE == "4")
//                    {
//                        tmp.ISSUE_REG_TYPE = "Declaration DPV";
//                    }
//                    tmp.INSP_CHECK_ITEM = row["INSPECTION_CHECK_ITEM"].ToString(); ;
//                    tmp.ABNORMAL_CONDITION = row["ABNORMILITY_CONDITION"].ToString(); ;
//                    tmp.RANK = row["DEFECT_RANK_NAME"].ToString(); ;
//                    tmp.RESP_SHOP = row["DEFECT_RESP_SHOP_NAME"].ToString(); ;
//                    tmp.IS_CLOSED = Convert.ToInt16(row["IS_CLOSED"]);
//                    tmp.IS_VEHICLE_IN_ASSY = Convert.ToInt16(row["IS_VEHICLE_IN_ASSY"]);
//                    tmp.IS_VEHICLE_IN_QI = Convert.ToInt16(row["IS_VEHICLE_IN_QI"]);
//                    tmp.PK_ID_DEFECT_RESP_SHOP = Convert.ToInt16(row["PK_ID_DEFECT_RESP_SHOP"]);
//                    defectList.Add(tmp);
//                }

//            }

//            List<TB_M_DEFECT_RESP_MASTER> tmpDefectRespMaster = new List<TB_M_DEFECT_RESP_MASTER>();
//            whereCondition = "where IS_ACTIVE = 1";
//            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectRespMaster);
//            if (rc < 0)
//            {
//                log.Error("Error: " + errorMessage);
//                op.returnMessage = errorMessage;
//                op.returnValue = rc;
//                return rc;
//            }
//            op.DefectRespMaster = tmpDefectRespMaster;

//            op.inspRepairedDefect = defectList.Count(X => X.IS_CLOSED == 1 && X.IS_VEHICLE_IN_QI == 0 &&  X.ISSUE_REG_TYPE == "Inspection DPV");
//            op.decRepairedDefect = defectList.Count(X => X.IS_CLOSED == 1 && X.IS_VEHICLE_IN_QI == 0 && X.ISSUE_REG_TYPE == "Declaration DPV");
//            op.totalRepairedDefect = defectList.Count(X => X.IS_CLOSED == 1 &&  X.IS_VEHICLE_IN_QI == 0 );
//            op.inspRepairPending = defectList.Count(X => X.IS_CLOSED == 0 && X.IS_VEHICLE_IN_QI == 0 && X.ISSUE_REG_TYPE == "Inspection DPV");
//            op.decRepairPending = defectList.Count(X => X.IS_CLOSED == 0 && X.IS_VEHICLE_IN_QI == 0 && X.ISSUE_REG_TYPE == "Declaration DPV");
//            op.totalRepairPending = defectList.Count(X => X.IS_CLOSED == 0 && X.IS_VEHICLE_IN_QI == 0);
//            op.inspDefOutFlow = tmpOutFlowDefects.Count(X => X.DECLARATION_TYPE == 1 || X.DECLARATION_TYPE == 2);
//            op.decDefcOutFlow = tmpOutFlowDefects.Count(X => X.DECLARATION_TYPE == 3 || X.DECLARATION_TYPE == 4);
//            op.totalDefOutFlow = tmpOutFlowDefects.Count;
//            op.uniqueOutFlowVeh = tmpOutFlowDefects.DistinctBy(X => X.PK_ID_VEHICLE).Count();
//            op.uniqueVeh = tmpTotalUniqueVeh.DistinctBy(X => X).Count();
//            op.offlineVeh = op.uniqueOutFlowVeh;
//            op.zeroDefectVeh = 0;
            
//            List<int> tmpShopWiseTotalDpv = new List<int>();
//            List<int> tmpShopWiseDefectRepaired = new List<int>();
//            List<int> tmpShopWiseRepairPending = new List<int>();
//            List<int> tmpShopWiseDefctsOutFlow = new List<int>();
            
//            for(int i=0; i< tmpDefectRespMaster.Count; i++)
//            {
//                var ddd = (defectList.Where(X => X.PK_ID_DEFECT_RESP_SHOP == (int)tmpDefectRespMaster[i].PK_ID).Count());
//                tmpShopWiseTotalDpv.Add(ddd);
//                tmpShopWiseDefectRepaired.Add(defectList.Where(X => X.PK_ID_DEFECT_RESP_SHOP == tmpDefectRespMaster[i].PK_ID && X.IS_CLOSED == 1).Count());
//                tmpShopWiseRepairPending.Add(defectList.Where(X => X.PK_ID_DEFECT_RESP_SHOP == tmpDefectRespMaster[i].PK_ID && X.IS_CLOSED == 0).Count());
//                tmpShopWiseDefctsOutFlow.Add(tmpOutFlowDefects.Where(X => X.PK_ID_DEFECT_RESP_SHOP == tmpDefectRespMaster[i].PK_ID && X.IS_CLOSED == false).Count()); ; 
//            }

//            op.tmpShopWiseTotalDpv = tmpShopWiseTotalDpv;
//            op.tmpShopWiseDefectRepaired = tmpShopWiseDefectRepaired;
//            op.tmpShopWiseRepairPending = tmpShopWiseRepairPending;
//            op.tmpShopWiseDefctsOutFlow = tmpShopWiseRepairPending;


//            List<defectList> distinctCheckItemList = new List<defectList>();
//            distinctCheckItemList = defectList.GroupBy(X => new {X.BRAND, X.INSP_CHECK_ITEM, X.ABNORMAL_CONDITION }).Select(Y => Y.First()).ToList();

//            List<defectList> finalDistinctCheckItemList = new List<defectList>();
//            for (int i=0; i<distinctCheckItemList.Count; i++)
//            {
                
//                    distinctCheckItemList[i].REPAIRED_DPV = defectList.Where(X => X.BRAND == distinctCheckItemList[i].BRAND &&
//                                                                           X.INSP_CHECK_ITEM == distinctCheckItemList[i].INSP_CHECK_ITEM &&
//                                                                           X.ABNORMAL_CONDITION == distinctCheckItemList[i].ABNORMAL_CONDITION && distinctCheckItemList[i].IS_CLOSED == 1).Count();
//                    distinctCheckItemList[i].REPAIR_PENDING_DPV = defectList.Where(X => X.BRAND == distinctCheckItemList[i].BRAND &&
//                                                           X.INSP_CHECK_ITEM == distinctCheckItemList[i].INSP_CHECK_ITEM &&
//                                                           X.ABNORMAL_CONDITION == distinctCheckItemList[i].ABNORMAL_CONDITION && distinctCheckItemList[i].IS_CLOSED == 0).Count();
//                    distinctCheckItemList[i].TOTAL_DPV = defectList.Where(X => X.BRAND == distinctCheckItemList[i].BRAND &&
//                                                           X.INSP_CHECK_ITEM == distinctCheckItemList[i].INSP_CHECK_ITEM &&
//                                                           X.ABNORMAL_CONDITION == distinctCheckItemList[i].ABNORMAL_CONDITION).Count();
//            }

//            if(ip.format == false)
//            {
//                op.uniqueVeh = tmpTotalUniqueVeh.DistinctBy(X => X).Count();
//                op.inspRepairedDefect = defectList.Count(X => X.IS_CLOSED == 1 && X.IS_VEHICLE_IN_QI == 0 && X.ISSUE_REG_TYPE == "Inspection DPV") / op.uniqueVeh;
//                op.decRepairedDefect = defectList.Count(X => X.IS_CLOSED == 1 && X.IS_VEHICLE_IN_QI == 0 && X.ISSUE_REG_TYPE == "Declaration DPV") / op.uniqueVeh;
//                op.totalRepairedDefect = defectList.Count(X => X.IS_CLOSED == 1 && X.IS_VEHICLE_IN_QI == 0) / op.uniqueVeh;
//                op.inspRepairPending = defectList.Count(X => X.IS_CLOSED == 0 && X.IS_VEHICLE_IN_QI == 0 && X.ISSUE_REG_TYPE == "Inspection DPV" ) / op.uniqueVeh;
//                op.decRepairPending = defectList.Count(X => X.IS_CLOSED == 0 && X.IS_VEHICLE_IN_QI == 0 && X.ISSUE_REG_TYPE == "Declaration DPV" ) / op.uniqueVeh;
//                op.totalRepairPending = defectList.Count(X => X.IS_CLOSED == 0 && X.IS_VEHICLE_IN_QI == 0) / op.uniqueVeh;
//                op.inspDefOutFlow = tmpOutFlowDefects.Count(X => X.DECLARATION_TYPE == 1 || X.DECLARATION_TYPE == 2);
//                op.decDefcOutFlow = tmpOutFlowDefects.Count(X => X.DECLARATION_TYPE == 3 || X.DECLARATION_TYPE == 4);
//                op.totalDefOutFlow = tmpOutFlowDefects.Count;
//                op.uniqueOutFlowVeh = tmpOutFlowDefects.DistinctBy(X => X.PK_ID_VEHICLE).Count();
                
//                op.offlineVeh = ((op.uniqueVeh-op.uniqueOutFlowVeh)/op.uniqueVeh)*100;
//                op.zeroDefectVeh = 0;
//            }

//            op.defectList = distinctCheckItemList;
//            return rc;
//        }


//    }
//}