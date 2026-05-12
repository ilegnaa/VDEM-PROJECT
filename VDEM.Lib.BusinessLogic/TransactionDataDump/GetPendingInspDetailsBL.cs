using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.TransactionDataDump;
using System.Data;
using System.Collections.Generic;
using System;
using System.Linq;
using Microsoft.Extensions.Configuration;
using System.Configuration;
using DocumentFormat.OpenXml.Drawing;

namespace VDEM.Lib.BusinessLogic.TransactionDataDump
{

    public class GetPendingInspDetailsBL : BusinessLogicBC
    {
        private int _ppoInspectionValue;
        private int _finalInspectionValue;
        private int _repairOfflineId;
        private int _kakuInspectionValue;
        private int _csInspectionValue;
        private string _startTime_2022;
        private string _endTime_2022;

        public GetPendingInspDetailsBL(ref DBConnection dbco)
        {
            dbc = dbco;

        }
        public void Initialize(GetPendingInspDetailsIP ip)
        {
            _ppoInspectionValue = ip.PPOInspection;
            _finalInspectionValue = ip.FinalInspection;
            _repairOfflineId = ip.OfflineInspection;
            _kakuInspectionValue = ip.KakuInspection;
            _csInspectionValue = ip.CSInspection;
            _startTime_2022 = ip.StartTime_2022;
            _endTime_2022 = ip.EndTime_2022;
        }

        /// <summary>
        /// Business logic to fetch detail of specific zone.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing zone data</returns>
        public int GetPendingInspDetails(ref GetPendingInspDetailsIP ip, ref GetPendingInspDetailsOP op)
        {
            Initialize(ip);
            string shiftName = string.Empty;
            if (ip.shift != "ALL")
            {
                shiftName = ip.shift;
            }

            DateTime DateFFromDate = new DateTime();
            DateTime.TryParse(ip.fromdate, out DateFFromDate);
            int yearOfFromDate = DateFFromDate.Year;

            DataTable tmpShiftTiming = new DataTable();
            string SqlQueryForShiftTiming = @"select CM.PK_ID_SHIFT_TIMING,STM.FROM_TIME,STM.TO_TIME from TB_M_CALENDER_MASTER CM 
                        left join TB_M_SHIFT_TIMING_MASTER STM on STM.PK_ID = CM.PK_ID_SHIFT_TIMING
                        where '" + ip.fromdate +
                        " 00:00:00.000' BETWEEN CM.FROM_DATE AND CM.TO_DATE and '" +
                        ip.todate +
                        " 23:59:59.000' BETWEEN CM.FROM_DATE AND CM.TO_DATE and STM.SHIFT_YEAR = " + yearOfFromDate + " AND   CM.PK_ID_SHIFT in (select PK_ID from TB_M_SHIFT_MASTER where SHIFT_NAME = '" + shiftName + "')";

            rc = dbc.ExecuteSql(ref errorMessage, SqlQueryForShiftTiming, ref tmpShiftTiming);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            string shiftSTartingTime = string.Empty;
            string shiftEndingTime = string.Empty;
            if (tmpShiftTiming.Rows != null && tmpShiftTiming.Rows.Count == 1)
            {
                shiftSTartingTime = tmpShiftTiming.Rows[0]["FROM_TIME"].ToString();
                shiftEndingTime = tmpShiftTiming.Rows[0]["TO_TIME"].ToString();
            }
            if (tmpShiftTiming.Rows != null && tmpShiftTiming.Rows.Count > 1)
            {
                int rowCount = tmpShiftTiming.Rows.Count;
                shiftSTartingTime = tmpShiftTiming.Rows[0]["FROM_TIME"].ToString();
                shiftEndingTime = tmpShiftTiming.Rows[rowCount - 1]["TO_TIME"].ToString();
            }

            log.Info("tmpShiftTiming fetching and assigning completed " + DateTime.Now);

            string fromDate = ip.fromdate;
            string todate = ip.todate;
            string fromTime = string.Empty;
            string toTime = string.Empty;
            string dateFrom = string.Empty;
            string dateTo = string.Empty;

            DateTime startDate;
            DateTime endDate;

            if (tmpShiftTiming.Rows != null && tmpShiftTiming.Rows.Count > 1)
            {
                DateTime newDate = DateTime.Parse(ip.todate);
                string tmrsDate = newDate.AddDays(1).ToString("yyyy-MM-dd");
                dateFrom = ip.fromdate + " " + shiftSTartingTime;
                dateTo = tmrsDate + " " + shiftEndingTime;
                startDate = Convert.ToDateTime(dateFrom);
                endDate = Convert.ToDateTime(dateTo);
            }
            else if (tmpShiftTiming.Rows != null && tmpShiftTiming.Rows.Count == 1)
            {
                dateFrom = ip.fromdate + " " + shiftSTartingTime;
                dateTo = ip.todate + " " + shiftEndingTime;
                startDate = Convert.ToDateTime(dateFrom);
                endDate = Convert.ToDateTime(dateTo);
            }
            else
            {
                DateTime newDate = DateTime.Parse(ip.todate);
                string tmrsDate = newDate.AddDays(1).ToString("yyyy-MM-dd");
                dateFrom = ip.fromdate + " " + _startTime_2022;
                dateTo = tmrsDate + " " + _endTime_2022;
                startDate = Convert.ToDateTime(dateFrom);
                endDate = Convert.ToDateTime(dateTo);
            }

            TB_M_LINE_SFX_MAP tmpLineSfxMap = new TB_M_LINE_SFX_MAP();
            //whereCondition = " where PK_ID_LINE = 17";
            whereCondition = "where PK_ID_LINE = " + _ppoInspectionValue;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLineSfxMap);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            List<string> Suffixes = tmpLineSfxMap.SUFFIX_STR.Split(',').ToList();

            DataTable tmpPendingInspection = new DataTable();
            string SqlQueryForPendingInsp = @"select * INTO #TMP_R_VEH_DEFECT_H from VW_R_VEH_DEFECT_H VDH
                                            where VDH.CREATED_DATE >= '" + dateFrom + "'and VDH.CREATED_DATE <= '" + dateTo + @"' and VDH.DECLARATION_TYPE in(5,6,8,11)
                                            select * INTO #TMP_R_VEHICLE from VW_R_VEHICLE WHERE PK_ID IN(select DISTINCT PK_ID_VEHICLE FROM #TMP_R_VEH_DEFECT_H)
                                            SELECT * INTO #TMP_R_VEH_PR_SCAN_HIST FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE IN(select PK_ID FROM #TMP_R_VEHICLE)
                                            SELECT * INTO #TMP_R_VEH_DEFECT_D FROM VW_R_VEH_DEFECT_D WHERE PK_ID_VEH_DEFECT IN(SELECT PK_ID FROM #TMP_R_VEH_DEFECT_H)
                                            select VEH.VIN,VEH.BODY_NO,VEH.SUFFIX_CD,VEH.MANUAL_CD,VEH.COLOR_CD,BM.BRAND_NAME,VDH.CREATED_BY,VDH.CREATED_DATE,
                                            VDH.INSPECTION_DEPT,DIM.DIVISION_NAME,LM.LINE_NAME,PM.PROCESS_NAME,VDH.VEHICLE_AREA,VDH.INSPECTION_CHECK_ITEM,
                                            RM.REASON,VDH.DEFECT_RESP_SHOP,DEFECT_DETAILS.CREATED_BY  as RE_CREATED_BY,DEFECT_DETAILS.CREATED_DATE as RE_CREATED_DATE,
                                            DEFECT_DETAILS.ACTUAL_VALUE,DEFECT_DETAILS.REINSPECTION_DECISION,LM1.LINE_NAME as RE_LINE_NAME,VDH.DECLARATION_TYPE,
                                            RILM.RE_INSPECTION_LOC_NAME,VDH.IS_REOCCURED,VDH.PK_ID_SPEC_CHECK_ITEM_MAP,
                                            FINAL_LINE_SCAN_DTLS.SCANNED_DATE as FINAL_LINE_DATE,FINAL_LINE_SCAN_DTLS.PK_ID_LINE as FINAL_LINE_PK_ID_LINE,
                                            NEXT_SCAN_AFTER_FINAL.SCANNED_DATE as NEXT_LINE_DATE,NEXT_SCAN_AFTER_FINAL.PK_ID_LINE as NEXT_LINE_PK_ID_LINE,
                                            NEXT_SCAN_AFTER_FINAL_FOR_DOK.SCANNED_DATE as NEXT_LINE_DATE_FOR_DOK,NEXT_SCAN_AFTER_FINAL_FOR_DOK.PK_ID_LINE as NEXT_LINE_PK_ID_LINE_FOR_DOK,
                                            NEXT_SCAN_AFTER_KAKU_FOR_DOK.SCANNED_DATE as KAKU_LINE_DATE_FOR_DOK,NEXT_SCAN_AFTER_KAKU_FOR_DOK.PK_ID_LINE as KAKU_LINE_PK_ID_LINE_FOR_DOK,
                                            VEH.KAKU_STATUS,VEH.UPDATE_ON,
                                            FINAL_LINE_SCAN_DTLS_EXP.SCANNED_DATE as FINAL_LINE_DATE_EXP,FINAL_LINE_SCAN_DTLS_EXP.PK_ID_LINE as FINAL_LINE_PK_ID_LINE_EXP,
                                            NEXT_SCAN_AFTER_FINAL_FOR_DOK_EXP.SCANNED_DATE as NEXT_LINE_DATE_FOR_DOK_EXP,NEXT_SCAN_AFTER_FINAL_FOR_DOK_EXP.PK_ID_LINE as NEXT_LINE_PK_ID_LINE_FOR_DOK_EXP,
                                            NEXT_SCAN_AFTER_KAKU_FOR_DOK_EXP.SCANNED_DATE as KAKU_LINE_DATE_FOR_DOK_EXP,NEXT_SCAN_AFTER_KAKU_FOR_DOK_EXP.PK_ID_LINE as KAKU_LINE_PK_ID_LINE_FOR_DOK_EXP,
                                            VEH.EXPORT_STATUS,VEH.EXPORT_UPDATE,OFFLINE_LINE_SCAN_DTLS.SCANNED_DATE as OFF_SCANNED_DATE
                                            from #TMP_R_VEH_DEFECT_H VDH
                                            left join #TMP_R_VEHICLE VEH on VEH.PK_ID = VDH.PK_ID_VEHICLE
                                            left join TB_M_KATASHIKI_MASTER KM1 ON REPLACE(KM1.KATASHIKI_CD, '-', '') = REPLACE(VEH.MODEL_CD, '-', '')
                                            left join TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = VEH.SUFFIX_CD  and SM.PK_ID_KATASHIKI = KM1.PK_ID 
                                            left join TB_M_BRAND_NAME BM on BM.PK_ID = SM.PK_ID_BRAND_NAME
                                            left join TB_M_PROCESS_MASTER PM on PM.PK_ID = VDH.PK_ID_PROCESS
                                            left join TB_M_LINE_MASTER LM on LM.PK_ID = PM.PK_ID_LINE
                                            left join TB_M_DIVISION_MASTER DIM on DIM.PK_ID = PM.PK_ID_DIVISION
                                            left join TB_M_SPEC_CHECKLIST_MASTER SCM on SCM.PK_ID = VDH.PK_ID_CHECKITEM 
                                            left join TB_M_RE_INSPECTION_LOC_MASTER RILM on RILM.PK_ID = SCM.PK_ID_RE_INSPECTION_LOCATION
                                            left join TB_M_REASON_MASTER RM on RM.PK_ID = VDH.PK_ID_REASON
                                            OUTER APPLY(
                                            select top 1 PK_ID_VEH_DEFECT,CREATED_BY,CREATED_DATE,PK_ID_LINE,REINSPECTION_DECISION,PK_ID_RESP_SHOP,
                                            REPAIRED_BY,ACTUAL_VALUE from #TMP_R_VEH_DEFECT_D where
                                            PK_ID_VEH_DEFECT = VDH.PK_ID order by CREATED_DATE desc)DEFECT_DETAILS
                                            left join TB_M_LINE_MASTER LM1 on LM1.PK_ID = DEFECT_DETAILS.PK_ID_LINE
                                            /*OUTER APPLY( 
                                            SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND PK_ID_LINE = 13 ORDER BY PK_ID ASC
                                            )*/
                                            OUTER APPLY( 
                                            SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND PK_ID_LINE = " + _finalInspectionValue + @" ORDER BY PK_ID ASC
                                            )

                                            FINAL_LINE_SCAN_DTLS
                                            /*OUTER APPLY(
                                            SELECT TOP 1 SCANNED_DATE, PK_ID_LINE
                                            FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND PK_ID_LINE = 17 ORDER BY PK_ID ASC
                                            )FINAL_LINE_SCAN_DTLS_EXP 
                                            OUTER APPLY(
                                            SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND
                                            SCANNED_DATE > FINAL_LINE_SCAN_DTLS.SCANNED_DATE AND PK_ID_LINE <> 13 ORDER BY PK_ID ASC
                                            )
                                            NEXT_SCAN_AFTER_FINAL
                                            OUTER APPLY(
                                            SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND
                                            SCANNED_DATE > FINAL_LINE_SCAN_DTLS.SCANNED_DATE AND PK_ID_LINE <> 13 AND PK_ID_LINE <> 3 ORDER BY PK_ID ASC
                                            )
                                            NEXT_SCAN_AFTER_FINAL_FOR_DOK
                                            OUTER APPLY(SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND 
                                            SCANNED_DATE > FINAL_LINE_SCAN_DTLS_EXP.SCANNED_DATE AND PK_ID_LINE <> 17 AND PK_ID_LINE <> 3 ORDER BY PK_ID ASC)
                                            NEXT_SCAN_AFTER_FINAL_FOR_DOK_EXP 
                                            OUTER APPLY(
                                            SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND
                                            SCANNED_DATE > NEXT_SCAN_AFTER_FINAL.SCANNED_DATE AND PK_ID_LINE <> 10 AND PK_ID_LINE <> 3 ORDER BY PK_ID ASC 
                                            )
                                            NEXT_SCAN_AFTER_KAKU_FOR_DOK
                                            OUTER APPLY(
                                            SELECT TOP 1 SCANNED_DATE FROM TB_R0_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND PK_ID_LINE = 12 AND SCANNED_DATE 
                                            < FINAL_LINE_SCAN_DTLS.SCANNED_DATE
                                            )
                                            OFFLINE_LINE_SCAN_DTLS
                                            OUTER APPLY(SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND 
                                            SCANNED_DATE > NEXT_SCAN_AFTER_FINAL_FOR_DOK_EXP.SCANNED_DATE AND PK_ID_LINE <> 10 AND PK_ID_LINE <> 3 ORDER BY PK_ID ASC)
                                            NEXT_SCAN_AFTER_KAKU_FOR_DOK_EXP */
                                            
                                            OUTER APPLY(
                                            SELECT TOP 1 SCANNED_DATE, PK_ID_LINE
                                            FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND PK_ID_LINE = " + _ppoInspectionValue + @" ORDER BY PK_ID ASC
                                            )FINAL_LINE_SCAN_DTLS_EXP 
                                            OUTER APPLY(
                                            SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND
                                            SCANNED_DATE > FINAL_LINE_SCAN_DTLS.SCANNED_DATE AND PK_ID_LINE <> " + _finalInspectionValue + @" ORDER BY PK_ID ASC
                                            )
                                            NEXT_SCAN_AFTER_FINAL
                                            OUTER APPLY(
                                            SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND
                                            SCANNED_DATE > FINAL_LINE_SCAN_DTLS.SCANNED_DATE AND PK_ID_LINE <> " + _finalInspectionValue + @" AND PK_ID_LINE <> " + _csInspectionValue + @" ORDER BY PK_ID ASC
                                            )
                                            NEXT_SCAN_AFTER_FINAL_FOR_DOK
                                            OUTER APPLY(SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND 
                                            SCANNED_DATE > FINAL_LINE_SCAN_DTLS_EXP.SCANNED_DATE AND PK_ID_LINE <> " + _ppoInspectionValue + @" AND PK_ID_LINE <> " + _csInspectionValue + @" ORDER BY PK_ID ASC)
                                            NEXT_SCAN_AFTER_FINAL_FOR_DOK_EXP 
                                            OUTER APPLY(
                                            SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND
                                            SCANNED_DATE > NEXT_SCAN_AFTER_FINAL.SCANNED_DATE AND PK_ID_LINE <> " + _kakuInspectionValue + @" AND PK_ID_LINE <> " + _csInspectionValue + @" ORDER BY PK_ID ASC 
                                            )
                                            NEXT_SCAN_AFTER_KAKU_FOR_DOK
                                            OUTER APPLY(
                                            SELECT TOP 1 SCANNED_DATE FROM TB_R0_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND PK_ID_LINE = " + _repairOfflineId + @" AND SCANNED_DATE 
                                            < FINAL_LINE_SCAN_DTLS.SCANNED_DATE
                                            )
                                            OFFLINE_LINE_SCAN_DTLS
                                            OUTER APPLY(SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND 
                                            SCANNED_DATE > NEXT_SCAN_AFTER_FINAL_FOR_DOK_EXP.SCANNED_DATE AND PK_ID_LINE <> " + _kakuInspectionValue + @" AND PK_ID_LINE <> " + _csInspectionValue + @" ORDER BY PK_ID ASC)
                                            NEXT_SCAN_AFTER_KAKU_FOR_DOK_EXP";


            if (ip.division != "ALL")
            {
                SqlQueryForPendingInsp = SqlQueryForPendingInsp + " WHERE VDH.PK_ID_DIVISION = " + ip.division + " ";
            }

            SqlQueryForPendingInsp = SqlQueryForPendingInsp +
                "    DROP TABLE #TMP_R_VEH_DEFECT_H " +
                "DROP TABLE #TMP_R_VEHICLE " +
                "DROP TABLE #TMP_R_VEH_PR_SCAN_HIST " +
                "DROP TABLE #TMP_R_VEH_DEFECT_D ";


            rc = dbc.ExecuteSql(ref errorMessage, SqlQueryForPendingInsp, ref tmpPendingInspection);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            int slNo = 0;

            List<pendingInspData> pendingInspDataList = new List<pendingInspData>();
            if (tmpPendingInspection.Rows != null && tmpPendingInspection.Rows.Count > 0)
            {
                foreach (DataRow row in tmpPendingInspection.Rows)
                {
                    string declarationType = string.Empty;
                    pendingInspData tmp = new pendingInspData();
                    bool isExpVeh = false;
                    slNo += 1;
                    tmp.SL_NO = slNo.ToString();
                    tmp.VIN = row["VIN"].ToString();
                    tmp.BODY_NO = row["BODY_NO"].ToString();
                    tmp.VEH_SUFFIX = row["MANUAL_CD"].ToString() != "#" && row["MANUAL_CD"] != null ? row["SUFFIX_CD"].ToString() + row["MANUAL_CD"].ToString() : row["SUFFIX_CD"].ToString();
                    tmp.VEH_COLOR = row["COLOR_CD"].ToString();
                    tmp.VEH_BRAND = row["BRAND_NAME"].ToString();
                    tmp.PENDING_DECLARATION_USER_ID = row["CREATED_BY"].ToString();
                    if (!string.IsNullOrEmpty(row["CREATED_DATE"].ToString()))
                    {
                        tmp.PENDING_DECLARATION_TIME = Convert.ToDateTime(row["CREATED_DATE"]);
                    }

                    tmp.PENDING_DECLARATION_SHIFT = "";
                    tmp.INSPECTION_PENDING_DEPT = row["INSPECTION_DEPT"].ToString();
                    tmp.INSPECTION_PENDING_LINE = row["LINE_NAME"].ToString();

                    tmp.INSPECTION_PENDING_PROCESS = row["PROCESS_NAME"].ToString();

                    tmp.VEHICLE_AREA = row["VEHICLE_AREA"].ToString();
                    tmp.VEH_CHECK_ITEM_OR_SPEC_ITEM = row["INSPECTION_CHECK_ITEM"].ToString();
                    tmp.INSPECTION_PENDING_REASON = row["REASON"].ToString();
                    tmp.INSPECTION_PENDING_RESP = row["DEFECT_RESP_SHOP"].ToString();

                    tmp.RE_INSPECTED_USER_ID = row["RE_CREATED_BY"].ToString();
                    if (!string.IsNullOrEmpty(row["RE_CREATED_DATE"].ToString()))
                    {
                        tmp.RE_INSPECTED_TIME = Convert.ToDateTime(row["RE_CREATED_DATE"]);
                    }

                    tmp.RE_INSPECTED_SHIFT = "";
                    tmp.ACTUAL_VALUE = row["ACTUAL_VALUE"].ToString();
                    tmp.RE_INSPECTION_STATUS = row["REINSPECTION_DECISION"].ToString();
                    tmp.RE_INSPECTED_LINE = row["RE_LINE_NAME"].ToString();
                    tmp.IS_REOCCURED = row["IS_REOCCURED"].ToString();
                    tmp.PK_ID_SPEC_CHECK_ITEM_MAP = row["PK_ID_SPEC_CHECK_ITEM_MAP"].ToString();

                    tmp.DECLARATION_TYPE = row["DECLARATION_TYPE"].ToString();
                    if (tmp.DECLARATION_TYPE == "5")
                    {
                        tmp.INSPECTION_PENDING_CHECK_TYPE = "Area Inspection";
                    }
                    if (tmp.DECLARATION_TYPE == "6")
                    {
                        tmp.INSPECTION_PENDING_CHECK_TYPE = "Spec Inspection";
                        tmp.STANDARD_RE_INSPECTION_LOC = row["RE_INSPECTION_LOC_NAME"].ToString();
                    }
                    if (tmp.DECLARATION_TYPE == "11")
                    {
                        tmp.INSPECTION_PENDING_CHECK_TYPE = "Docking Inspection";
                    }
                    if (string.IsNullOrEmpty(tmp.RE_INSPECTION_STATUS) && tmp.RE_INSPECTED_TIME != default(DateTime))
                    {
                        tmp.RE_INSPECTION_STATUS = "Pending Inspection";
                    }
                    if (!string.IsNullOrEmpty(row["UPDATE_ON"].ToString()))
                    {
                        tmp.VEH_UPDATE_ON = Convert.ToDateTime(row["UPDATE_ON"].ToString());
                    }
                    tmp.VDEM_KAKU_STATUS = row["KAKU_STATUS"].ToString();


                    DateTime? resultDate = null;
                    DateTime? nextScanDateForDok = null;
                    string nextScanLine = string.Empty;
                    DateTime? kakuScanDateForDok = null;
                    string nextScanLineForDok = null;
                    DateTime? offlineScannedDate = null;

                    if (!string.IsNullOrEmpty(row["FINAL_LINE_DATE"].ToString()))
                    {
                        resultDate = Convert.ToDateTime(row["FINAL_LINE_DATE"]);
                    }
                    if (!string.IsNullOrEmpty(row["NEXT_LINE_DATE_FOR_DOK"].ToString()))
                    {
                        nextScanDateForDok = Convert.ToDateTime(row["NEXT_LINE_DATE_FOR_DOK"]);
                    }
                    nextScanLine = row["NEXT_LINE_PK_ID_LINE"].ToString();
                    if (!string.IsNullOrEmpty(row["KAKU_LINE_DATE_FOR_DOK"].ToString()))
                    {
                        kakuScanDateForDok = Convert.ToDateTime(row["KAKU_LINE_DATE_FOR_DOK"]);
                    }
                    if (!string.IsNullOrEmpty(row["NEXT_LINE_PK_ID_LINE_FOR_DOK"].ToString()))
                    {
                        nextScanLineForDok = row["NEXT_LINE_PK_ID_LINE_FOR_DOK"].ToString();
                    }

                    if ((resultDate != null && tmp.RE_INSPECTED_TIME != default(DateTime)) && (tmp.RE_INSPECTED_TIME > resultDate))
                    {
                        tmp.RE_INSP_AFTER_FINAL_LINE = "YES";
                    }
                    else
                    {
                        tmp.RE_INSP_AFTER_FINAL_LINE = "NO";
                    }

                    //if (resultDate != null && resultDate >= startDate &&
                    //               resultDate <= endDate)
                    //{
                    //    if (nextScanDateForDok != null)
                    //    {
                    //        if (nextScanLine == "10")
                    //        {
                    //            bool? isKakuDone = false;

                    //            if (kakuScanDateForDok == null)
                    //            {
                    //                isKakuDone = tmp.VDEM_KAKU_STATUS == "YES" ? true : false;
                    //            }
                    //            else
                    //            {
                    //                if (tmp.VEH_UPDATE_ON != null)
                    //                {
                    //                    isKakuDone = kakuScanDateForDok > tmp.VEH_UPDATE_ON
                    //                && tmp.VDEM_KAKU_STATUS == "YES" ? true : false;
                    //                }
                    //            }

                    //            if (isKakuDone == true)
                    //            {
                    //                tmp.DOK_STATUS = "DOK";
                    //            }
                    //            else
                    //            {
                    //                tmp.DOK_STATUS = "Not DOK";
                    //            }
                    //        }
                    //        else
                    //        {
                    //            tmp.DOK_STATUS = "Not DOK";
                    //        }
                    //    }
                    //    else
                    //    {
                    //        tmp.DOK_STATUS = "Not DOK";
                    //    }
                    //}


                    tmp.PLANT_DOK_STATUS = "Not DOK";

                    DateTime? ExportUpdate = null;

                    if (!string.IsNullOrEmpty(row["EXPORT_UPDATE"].ToString()))
                    {
                        ExportUpdate = Convert.ToDateTime(row["EXPORT_UPDATE"]);
                    }
                    if (!string.IsNullOrEmpty(row["OFF_SCANNED_DATE"].ToString()))
                    {
                        offlineScannedDate = Convert.ToDateTime(row["OFF_SCANNED_DATE"]);
                    }

                    var ExportStatus = row["EXPORT_STATUS"].ToString() == "False" ? false : true;
                    if (offlineScannedDate != null)
                    {
                        tmp.PLANT_DOK_STATUS = "Not DOK";
                    }
                    else
                    {
                        if (resultDate != null && resultDate >= startDate &&
                                   resultDate <= endDate)
                        {
                            if (nextScanDateForDok != null)
                            {
                                if (nextScanLineForDok == Convert.ToString(_kakuInspectionValue) || nextScanLineForDok == Convert.ToString(_ppoInspectionValue))
                                {
                                    bool? isKakuDone = false;

                                    if (kakuScanDateForDok == null)
                                    {
                                        isKakuDone = ExportStatus == true ? true : tmp.VDEM_KAKU_STATUS == "YES" ? true : false;
                                    }
                                    else
                                    {
                                        if (ExportUpdate != null)
                                        {
                                            isKakuDone = kakuScanDateForDok > ExportUpdate && ExportStatus == true ? true : false;
                                        }
                                        else if (tmp.VEH_UPDATE_ON != null)
                                        {
                                            isKakuDone = kakuScanDateForDok > tmp.VEH_UPDATE_ON && tmp.VDEM_KAKU_STATUS == "YES" ? true : false;
                                        }
                                    }

                                    if (isKakuDone == true)
                                    {
                                        tmp.PLANT_DOK_STATUS = "DOK";
                                    }
                                }
                            }
                        }
                    }

                    DateTime? resultDateExp = null;
                    DateTime? nextScanDateForDokExp = null;
                    string nextScanLineForDokExp = null;
                    //string kakuScanLineForDokExp = null;
                    DateTime? kakuScanDateForDokExp = null;

                    if (!string.IsNullOrEmpty(row["FINAL_LINE_DATE_EXP"].ToString()))
                    {
                        resultDateExp = Convert.ToDateTime(row["FINAL_LINE_DATE_EXP"]);
                    }
                    if (!string.IsNullOrEmpty(row["NEXT_LINE_DATE_FOR_DOK_EXP"].ToString()))
                    {
                        nextScanDateForDokExp = Convert.ToDateTime(row["NEXT_LINE_DATE_FOR_DOK_EXP"]);
                    }
                    if (!string.IsNullOrEmpty(row["NEXT_LINE_PK_ID_LINE_FOR_DOK_EXP"].ToString()))
                    {
                        nextScanLineForDokExp = row["NEXT_LINE_PK_ID_LINE_FOR_DOK_EXP"].ToString();
                    }
                    if (!string.IsNullOrEmpty(row["KAKU_LINE_DATE_FOR_DOK_EXP"].ToString()))
                    {
                        kakuScanDateForDokExp = Convert.ToDateTime(row["KAKU_LINE_DATE_FOR_DOK_EXP"]);
                    }

                    isExpVeh = Suffixes.Any(x => x == tmp.VEH_SUFFIX);

                    if (isExpVeh == true)
                    {
                        tmp.EXPORT_DOK_STATUS = tmp.PPO_DOK_STATUS = "Not DOK";
                    }

                    if (resultDateExp != null && resultDateExp >= startDate &&
                                                       resultDateExp <= endDate)
                    {
                        if (nextScanDateForDokExp != null)
                        {
                            if (nextScanLineForDokExp == Convert.ToString(_kakuInspectionValue))
                            {
                                bool? isKakuDone = false;

                                if (kakuScanDateForDokExp == null)
                                {
                                    isKakuDone = tmp.VDEM_KAKU_STATUS == "YES" ? true : false;
                                }
                                else
                                {
                                    if (tmp.VEH_UPDATE_ON != null)
                                    {
                                        isKakuDone = kakuScanDateForDokExp > tmp.VEH_UPDATE_ON
                                    && tmp.VDEM_KAKU_STATUS == "YES" ? true : false;
                                    }
                                }

                                if (isKakuDone == true)
                                {
                                    tmp.EXPORT_DOK_STATUS = tmp.PPO_DOK_STATUS = "DOK";
                                }
                            }
                        }
                    }

                    if (isExpVeh == true && offlineScannedDate != null)
                    {
                        tmp.EXPORT_DOK_STATUS = tmp.PPO_DOK_STATUS = "Not DOK";
                    }

                    pendingInspDataList.Add(tmp);

                }

            }

            DataTable tmpShiftTimingMaster = new DataTable();
            string SqlQueryForShiftTimingMaster = @"select * from TB_M_SHIFT_TIMING_MASTER WHERE SHIFT_YEAR = YEAR(GETDATE())";
            rc = dbc.ExecuteSql(ref errorMessage, SqlQueryForShiftTimingMaster, ref tmpShiftTimingMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<shiftTiming> tmpShiftTimingMasterList = new List<shiftTiming>();
            if (tmpShiftTimingMaster.Rows != null && tmpShiftTimingMaster.Rows.Count > 0)
            {
                foreach (DataRow row in tmpShiftTimingMaster.Rows)
                {
                    shiftTiming tmp = new shiftTiming();

                    tmp.PK_ID = row["PK_ID"].ToString();
                    tmp.SHIFT_NAME = row["SHIFT_NAME"].ToString();

                    string[] startTime = row["FROM_TIME"].ToString().Split(":");
                    string[] endTime = row["TO_TIME"].ToString().Split(":");

                    tmp.FROM_TIME = new TimeSpan(Convert.ToInt32(startTime[0]), Convert.ToInt32(startTime[1]), Convert.ToInt32(startTime[2]));
                    tmp.TO_TIME = new TimeSpan(Convert.ToInt32(endTime[0]), Convert.ToInt32(endTime[1]), Convert.ToInt32(endTime[2]));
                    tmpShiftTimingMasterList.Add(tmp);
                }
            }

            DataTable tmpCalenderMaster = new DataTable();
            string SqlQueryForCalender = @"select CM.FROM_DATE,CM.TO_DATE,CM.PK_ID_SHIFT_TIMING,CM.PK_ID_SHIFT,
                                           SM.SHIFT_NAME from TB_M_CALENDER_MASTER CM
                                           left join TB_M_SHIFT_MASTER SM on SM.PK_ID = CM.PK_ID_SHIFT";
            rc = dbc.ExecuteSql(ref errorMessage, SqlQueryForCalender, ref tmpCalenderMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<calender> tmpCalenderList = new List<calender>();
            if (tmpCalenderMaster.Rows != null && tmpCalenderMaster.Rows.Count > 0)
            {
                foreach (DataRow row in tmpCalenderMaster.Rows)
                {
                    calender tmp = new calender();
                    if (!string.IsNullOrEmpty(row["FROM_DATE"].ToString()))
                    {
                        tmp.FROM_DATE = Convert.ToDateTime(row["FROM_DATE"]);
                    }
                    if (!string.IsNullOrEmpty(row["TO_DATE"].ToString()))
                    {
                        tmp.TO_DATE = Convert.ToDateTime(row["TO_DATE"]);
                    }
                    tmp.PK_ID_SHIFT_TIMING = row["PK_ID_SHIFT_TIMING"].ToString();
                    tmp.PK_ID_SHIFT = row["PK_ID_SHIFT"].ToString();
                    tmp.SHIFT_NAME = row["SHIFT_NAME"].ToString();

                    tmpCalenderList.Add(tmp);
                }
            }

            var pendingDeclarationShiftName = string.Empty;
            var reInspectedShiftName = string.Empty;
            for (int i = 0; i < pendingInspDataList.Count; i++)
            {
                pendingInspData tmp = new pendingInspData();

                if (pendingInspDataList[i].IS_REOCCURED == "True")
                {
                    if (pendingInspDataList[i].DECLARATION_TYPE == "5")
                    {
                        if (!string.IsNullOrEmpty(pendingInspDataList[i].VEHICLE_AREA))
                        {
                            tmp = pendingInspDataList.FirstOrDefault(x => x.VIN == pendingInspDataList[i].VIN
                                  && x.VEHICLE_AREA == pendingInspDataList[i].VEHICLE_AREA && x.IS_REOCCURED == "False");
                            if (tmp != null)
                            {
                                pendingInspDataList[i].RE_INSPECTION_STATUS = "Refer Sl No : " + tmp.SL_NO;
                            }
                        }
                        else
                        {
                            if (string.IsNullOrEmpty(pendingInspDataList[i].VEHICLE_AREA))
                            {
                                if (!string.IsNullOrEmpty(pendingInspDataList[i].INSPECTION_PENDING_PROCESS))
                                {
                                    tmp = pendingInspDataList.FirstOrDefault(x => x.VIN == pendingInspDataList[i].VIN
                                          && x.INSPECTION_PENDING_PROCESS == pendingInspDataList[i].INSPECTION_PENDING_PROCESS && x.IS_REOCCURED == "False");
                                    if (tmp != null)
                                    {
                                        pendingInspDataList[i].RE_INSPECTION_STATUS = "Refer Sl No : " + tmp.SL_NO;
                                    }
                                }
                            }
                        }
                    }

                    if (pendingInspDataList[i].DECLARATION_TYPE == "6")
                    {
                        tmp = pendingInspDataList.FirstOrDefault(x => x.VIN == pendingInspDataList[i].VIN
                              && x.PK_ID_SPEC_CHECK_ITEM_MAP == pendingInspDataList[i].PK_ID_SPEC_CHECK_ITEM_MAP && x.IS_REOCCURED == "False");
                        if (tmp != null)
                        {
                            pendingInspDataList[i].RE_INSPECTION_STATUS = "Refer Sl No : " + tmp.SL_NO;
                        }
                    }
                }



                if (pendingInspDataList[i].PENDING_DECLARATION_TIME != default(DateTime))
                {
                    TimeSpan pendingDeclarationTime = Convert.ToDateTime(pendingInspDataList[i].PENDING_DECLARATION_TIME).TimeOfDay;


                    List<shiftTiming> shiftTiming = new List<shiftTiming>();
                    shiftTiming = tmpShiftTimingMasterList.Where(x => x.FROM_TIME < pendingDeclarationTime && x.TO_TIME > pendingDeclarationTime).ToList();

                    if (shiftTiming.Count > 0)
                    {
                        pendingDeclarationShiftName = tmpCalenderList.SingleOrDefault(x => Convert.ToDateTime(x.FROM_DATE) < Convert.ToDateTime(pendingInspDataList[i].PENDING_DECLARATION_TIME)
                                            && Convert.ToDateTime(x.TO_DATE) > Convert.ToDateTime(pendingInspDataList[i].PENDING_DECLARATION_TIME)
                                            && x.PK_ID_SHIFT_TIMING == shiftTiming[0].PK_ID).SHIFT_NAME;

                        pendingInspDataList[i].PENDING_DECLARATION_SHIFT = pendingDeclarationShiftName;
                    }

                }

                if (pendingInspDataList[i].RE_INSPECTED_TIME != default(DateTime))
                {
                    TimeSpan reInspectedTime = Convert.ToDateTime(pendingInspDataList[i].RE_INSPECTED_TIME).TimeOfDay;


                    List<shiftTiming> shiftTiming = new List<shiftTiming>();
                    shiftTiming = tmpShiftTimingMasterList.Where(x => x.FROM_TIME < reInspectedTime && x.TO_TIME > reInspectedTime).ToList();

                    if (shiftTiming.Count > 0)
                    {
                        reInspectedShiftName = tmpCalenderList.SingleOrDefault(x => Convert.ToDateTime(x.FROM_DATE) < Convert.ToDateTime(pendingInspDataList[i].RE_INSPECTED_TIME)
                                            && Convert.ToDateTime(x.TO_DATE) > Convert.ToDateTime(pendingInspDataList[i].RE_INSPECTED_TIME)
                                            && x.PK_ID_SHIFT_TIMING == shiftTiming[0].PK_ID).SHIFT_NAME;

                        pendingInspDataList[i].RE_INSPECTED_SHIFT = reInspectedShiftName;
                    }

                }
            }

            op.pendingInspData = pendingInspDataList;
            return rc;
        }
    }
}
