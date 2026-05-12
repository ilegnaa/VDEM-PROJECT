using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.DefectDetails;
using VDEM.Lib.Interface.Report;
using VDEM.Lib.Interface.VehicleDefectList;
using VDEM.Lib.BusinessLogic.Report;
using Windows.Devices.Lights;
using Windows.Media.Protection.PlayReady;
using static log4net.Appender.RollingFileAppender;
using static System.Net.Mime.MediaTypeNames;
using static VDEM.Lib.Database.Enumerators.Enumerators.VehicleInspection;
using static VDEM.Lib.Interface.TransactionDataDump.vehDetails;
using System.Configuration;
using Microsoft.Extensions.Configuration;

namespace VDEM.Lib.BusinessLogic.Report
{
    public class LineWiseRangeOfDatesNoBL : BusinessLogicBC
    {

        private int _finalInspectionValue;
        private int _kakuInspectionValue;
        private int _ppoInspectionValue;
        private int _csInspectionValue;
        private string _startTime_2022;
        private string _endTime_2022;
        public LineWiseRangeOfDatesNoBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
        public void Initialize(PostRangeOfDataIP ip)
        {

            _finalInspectionValue = ip.FinalInspection;
            _kakuInspectionValue = ip.KakuInspection;
            _csInspectionValue = ip.CSInspection;
            _ppoInspectionValue = ip.PPOInspection;
            _startTime_2022 = ip.StartTime_2022;
            _endTime_2022 = ip.EndTime_2022;

        }
        public int LineWiseRangeOfDatesNo(ref PostRangeOfDataIP ip, ref PostRangeOfDataOP op)
        {
            Initialize(ip);
            List<TB_M_LINE_MASTER> tmpLine = new List<TB_M_LINE_MASTER>();
            whereCondition = " Where PK_ID > 0 ";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLine);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<TB_M_DEFECT_RESP_MASTER> tmpShop = new List<TB_M_DEFECT_RESP_MASTER>();
            whereCondition = " Where PK_ID > 0 ";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpShop);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<TB_M_DEFECT_RANK_MASTER> tmpRank = new List<TB_M_DEFECT_RANK_MASTER>();
            whereCondition = " Where PK_ID > 0 ";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpRank);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            // Prod
            DateTime dateFromFormat = DateTime.Parse(ip.fromDate);
            // Local
            //DateTime dateFromFormat = DateTime.Parse(ip.fromDate1);
            string newDateFrom = dateFromFormat.ToString("yyyy-MM-dd");
            // Prod
            DateTime dateToFormat = DateTime.Parse(ip.toDate);
            //Local
            //DateTime dateToFormat = DateTime.Parse(ip.toDate1);
            string newDateTo = dateToFormat.ToString("yyyy-MM-dd");

            int NoOfDays = Convert.ToInt16((dateToFormat - dateFromFormat).TotalDays);


            string shiftName = string.Empty;
            if (ip.shift != "ALL")
            {
                shiftName = ip.shift;
            }

            DateTime DateFFromDate = new DateTime();
            DateTime.TryParse(ip.fromDate1, out DateFFromDate);
            int yearOfFromDate = DateFFromDate.Year;

            DataTable tmpShiftTiming = new DataTable();
            string SqlQueryForShiftTiming = @"select CM.PK_ID_SHIFT_TIMING,STM.FROM_TIME,STM.TO_TIME from TB_M_CALENDER_MASTER CM 
                        left join TB_M_SHIFT_TIMING_MASTER STM on STM.PK_ID = CM.PK_ID_SHIFT_TIMING
                        where '" + newDateFrom +
                        " 00:00:00.000' BETWEEN CM.FROM_DATE AND CM.TO_DATE and '" +
                        newDateTo +
                        " 23:59:59.000' BETWEEN CM.FROM_DATE AND CM.TO_DATE and STM.SHIFT_YEAR = " + yearOfFromDate + " AND CM.PK_ID_SHIFT in (select PK_ID from TB_M_SHIFT_MASTER where SHIFT_NAME = '" + shiftName + "')";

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

            string fromDate = newDateFrom;
            string todate = newDateTo;
            string fromTime = string.Empty;
            string toTime = string.Empty;
            string dateFrom = string.Empty;
            string dateTo = string.Empty;

            DateTime startDate;
            DateTime endDate;

            if (tmpShiftTiming.Rows != null && tmpShiftTiming.Rows.Count > 1)
            {
                DateTime newDate = DateTime.Parse(newDateTo);
                string tmrsDate = newDate.AddDays(1).ToString("yyyy-MM-dd");
                dateFrom = newDateFrom + " " + shiftSTartingTime;
                dateTo = tmrsDate + " " + shiftEndingTime;
                startDate = Convert.ToDateTime(dateFrom);
                endDate = Convert.ToDateTime(dateTo);
            }
            else if (tmpShiftTiming.Rows != null && tmpShiftTiming.Rows.Count == 1)
            {
                dateFrom = newDateFrom + " " + shiftSTartingTime;
                dateTo = newDateTo + " " + shiftEndingTime;
                startDate = Convert.ToDateTime(dateFrom);
                endDate = Convert.ToDateTime(dateTo);
            }
            else
            {
                DateTime newDate = DateTime.Parse(newDateTo);
                string tmrsDate = newDate.AddDays(1).ToString("yyyy-MM-dd");
                /*dateFrom = newDateFrom + " 03:00:00";
                dateTo = tmrsDate + " 02:59:50";*/

                dateFrom = newDateFrom + _startTime_2022;
                dateTo = tmrsDate + _endTime_2022;
                startDate = Convert.ToDateTime(dateFrom);
                endDate = Convert.ToDateTime(dateTo);
            }

            whereCondition = "Where DEFECT_CREATED_DATE > '" + dateFrom + "' and DEFECT_CREATED_DATE < '" + dateTo + "'";
            List <TB_R_VEHICLE_DETAILS> tmpVehDefectDetails = new List<TB_R_VEHICLE_DETAILS>();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehDefectDetails);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            DataTable tmpPresentVeh = new DataTable();
            string sqlQueryForPresentVeh = @"
                                            /*DECLARE @KakuLineid int = 10
                                            DECLARE @finalLineid int = 13
                                            DECLARE @csInspection int = 3
                                            */
                                            DECLARE @KakuLineid int = "+ _kakuInspectionValue+@"
                                            DECLARE @finalLineid int = "+ _finalInspectionValue+@"
                                            DECLARE @csInspection int ="+ _csInspectionValue+ @"
                                            

                                            SELECT RV.PK_ID DOKVALUE,FINAL_LINE_SCAN_DTLS.SCANNED_DATE  FINAL_LINE_SCAN_DATE,
                                            NEXT_SCAN_DTLS.SCANNED_DATE NEXT_SCAN_DATE ,NEXT_SCAN_DTLS.PK_ID_LINE NEXT_SCAN_LINE ,
                                            NEXT_SCAN_AFTER_KAKU_DTLS.SCANNED_DATE  NEXT_SCAN_AFTER_KAKU_DATE , NEXT_SCAN_AFTER_KAKU_DTLS.PK_ID_LINE NEXT_SCAN_AFTER_KAKU_LINE,
                                            'DOK' DOKSTATUS , RV.CREATED_DATE N0_DATE , RV.GALC_RO_DATE R0_DATE ,
                                            NEXT_SCAN_DTLS.PK_ID_LINE NEXT_SCAN_AFTER_FINAL_PK_ID_LINE,NEXT_SCAN_DTLS.SCANNED_DATE NEXT_SCAN_AFTER_FINAL_SCANNED_DATE
                                            INTO #TMP_R_VEHICLE_DATA_DOK FROM TB_R_VEHICLE RV
                                            OUTER APPLY(
                                            SELECT TOP 1 SCANNED_DATE FROM TB_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = RV.PK_ID AND PK_ID_LINE = @finalLineid AND PK_ID_PROCESS = 0 ORDER BY PK_ID ASC
                                            )
                                            FINAL_LINE_SCAN_DTLS
                                            OUTER APPLY(
                                            SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM TB_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = RV.PK_ID AND PK_ID_LINE <> @finalLineid AND PK_ID_LINE <> @csInspection AND 
                                            SCANNED_DATE > FINAL_LINE_SCAN_DTLS.SCANNED_DATE ORDER BY PK_ID ASC
                                            )
                                            NEXT_SCAN_DTLS
                                            /*OUTER APPLY(
                                            SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM TB_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = RV.PK_ID AND PK_ID_LINE <> @KakuLineid AND PK_ID_LINE <> @csInspection AND PK_ID_LINE <> 17 AND  
                                            SCANNED_DATE > NEXT_SCAN_DTLS.SCANNED_DATE ORDER BY PK_ID ASC
                                            )*/

                                            OUTER APPLY(
                                            SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM TB_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = RV.PK_ID AND PK_ID_LINE <> @KakuLineid AND PK_ID_LINE <> @csInspection AND PK_ID_LINE <> "+_ppoInspectionValue+ @" AND  
                                            SCANNED_DATE > NEXT_SCAN_DTLS.SCANNED_DATE ORDER BY PK_ID ASC
                                            )
                                            NEXT_SCAN_AFTER_KAKU_DTLS
                                            /*WHERE (NEXT_SCAN_DTLS.PK_ID_LINE = @KakuLineid or NEXT_SCAN_DTLS.PK_ID_LINE = 17) AND */
                                            WHERE (NEXT_SCAN_DTLS.PK_ID_LINE = @KakuLineid or NEXT_SCAN_DTLS.PK_ID_LINE = "+_ppoInspectionValue+ @") AND 
                                            NEXT_SCAN_DTLS.SCANNED_DATE IS NOT NULL 
                                            AND (RV.KAKU_STATUS = 1 AND RV.UPDATE_ON <= ISNULL(NEXT_SCAN_AFTER_KAKU_DTLS.SCANNED_DATE,GETDATE()) OR 
                                            RV.EXPORT_STATUS = 1 AND RV.EXPORT_UPDATE <= ISNULL(NEXT_SCAN_AFTER_KAKU_DTLS.SCANNED_DATE,GETDATE()))

                                            SELECT RV.PK_ID DOKVALUE,FINAL_LINE_SCAN_DTLS.SCANNED_DATE  FINAL_LINE_SCAN_DATE,
                                            NEXT_SCAN_DTLS.SCANNED_DATE NEXT_SCAN_DATE ,NEXT_SCAN_DTLS.PK_ID_LINE NEXT_SCAN_LINE ,
                                            NEXT_SCAN_AFTER_KAKU_DTLS.SCANNED_DATE  NEXT_SCAN_AFTER_KAKU_DATE , NEXT_SCAN_AFTER_KAKU_DTLS.PK_ID_LINE NEXT_SCAN_AFTER_KAKU_LINE,
                                            'NOTDOK' DOKSTATUS , RV.CREATED_DATE N0_DATE , RV.GALC_RO_DATE R0_DATE,
                                            NEXT_SCAN_DTLS.PK_ID_LINE NEXT_SCAN_AFTER_FINAL_PK_ID_LINE,NEXT_SCAN_DTLS.SCANNED_DATE NEXT_SCAN_AFTER_FINAL_SCANNED_DATE
                                            INTO #TMP_R_VEHICLE_DATA_NOTDOK FROM TB_R_VEHICLE RV
                                            OUTER APPLY(
                                            SELECT TOP 1 SCANNED_DATE FROM TB_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = RV.PK_ID AND PK_ID_LINE = @finalLineid AND PK_ID_PROCESS = 0 ORDER BY PK_ID ASC
                                            )
                                            FINAL_LINE_SCAN_DTLS
                                            OUTER APPLY(
                                            SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM TB_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = RV.PK_ID AND PK_ID_LINE <> @finalLineid AND PK_ID_LINE <> @csInspection AND 
                                            SCANNED_DATE > FINAL_LINE_SCAN_DTLS.SCANNED_DATE ORDER BY PK_ID ASC
                                            )
                                            NEXT_SCAN_DTLS
                                            /*OUTER APPLY(
                                            SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM TB_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = RV.PK_ID AND PK_ID_LINE <> @KakuLineid AND PK_ID_LINE <> @csInspection AND PK_ID_LINE <> 17 AND  
                                            SCANNED_DATE > NEXT_SCAN_DTLS.SCANNED_DATE ORDER BY PK_ID ASC
                                            )*/

                                            OUTER APPLY(
                                            SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM TB_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = RV.PK_ID AND PK_ID_LINE <> @KakuLineid AND PK_ID_LINE <> @csInspection AND PK_ID_LINE <> "+_ppoInspectionValue+@" AND  
                                            SCANNED_DATE > NEXT_SCAN_DTLS.SCANNED_DATE ORDER BY PK_ID ASC
                                            )
                                            NEXT_SCAN_AFTER_KAKU_DTLS
                                            WHERE PK_ID NOT IN(
                                            SELECT DOKVALUE FROM  #TMP_R_VEHICLE_DATA_DOK
                                            )

                                            SELECT *
                                            INTO #TMP_R_VEHICLE_DATA
                                            FROM (
                                            SELECT * FROM #TMP_R_VEHICLE_DATA_DOK
                                            UNION
                                            SELECT * FROM #TMP_R_VEHICLE_DATA_NOTDOK
                                            ) AS Combined;

                                            DROP TABLE #TMP_R_VEHICLE_DATA_DOK
                                            DROP TABLE #TMP_R_VEHICLE_DATA_NOTDOK

                                            -------------------------------------------------------------------------------------------------------------------------------------
                                            SELECT PK_ID,PK_ID_PROCESS,PK_ID_VEHICLE,PK_ID_DEFECT_RANK,IS_CLOSED,DEFECT_NO,
                                            DECLARATION_TYPE,IS_REOCCURED,CREATED_DATE,UPDATE_DATE,DEFECT_STATUS.REINSPECTION_DECISION,
                                            DEFECT_STATUS.PK_ID_RESP_SHOP INTO #TMP_R_VEH_DEFECT_H 
                                            FROM TB_R_VEH_DEFECT_H VDH
                                            OUTER APPLY(
                                            SELECT TOP 1 REINSPECTION_DECISION,PK_ID_RESP_SHOP FROM TB_R_VEH_DEFECT_D WHERE PK_ID_VEH_DEFECT = VDH.PK_ID ORDER BY PK_ID DESC
                                            )DEFECT_STATUS
                                            WHERE PK_ID_VEHICLE IN(SELECT DOKVALUE FROM #TMP_R_VEHICLE_DATA) AND DEFECT_NO NOT LIKE '%EX%'

                                            --------------------------------------------------------------------------------------------------------------------------------------

                                            SELECT DISTINCT VDH.PK_ID INTO #TMP_R_TOTAL_DEFECTS FROM #TMP_R_VEH_DEFECT_H VDH
                                            JOIN VW_R_VEH_PR_SCAN_HIST SH ON SH.PK_ID_VEHICLE = VDH.PK_ID_VEHICLE
                                            LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
                                            JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
                                            OUTER APPLY(
                                            SELECT TOP 1 PK_ID_PROCESS FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND SCANNED_DATE > VDH.CREATED_DATE ORDER BY PK_ID ASC
                                            )LINE_ENDSCAN_STATUS
                                            WHERE SH.PK_ID_VEHICLE IN (SELECT DOKVALUE FROM #TMP_R_VEHICLE_DATA) AND ((SH.PK_ID_PROCESS = 0 AND PM.PK_ID_LINE = SH.PK_ID_LINE)  OR (LM.IS_MANDATORY = 0 AND LINE_ENDSCAN_STATUS.PK_ID_PROCESS = 0)) AND
                                            VDH.DECLARATION_TYPE IN(1,2,7,3,4) AND VDH.IS_REOCCURED = 0 AND VDH.REINSPECTION_DECISION <> 'Not a Defect' AND VDH.REINSPECTION_DECISION IS NOT NULL
                                            AND VDH.DEFECT_NO NOT LIKE '%CS%' 

                                            --------------------------------------------------------------------------------------------------------------------------------------

                                            SELECT DISTINCT PK_ID , 'ONLINE' DPVSTATUS INTO #TMP_R_ONLINE_CONFIRMED  FROM (
                                            SELECT DISTINCT VDH.PK_ID FROM #TMP_R_VEH_DEFECT_H VDH
                                            JOIN VW_R_VEH_PR_SCAN_HIST SH ON SH.PK_ID_VEHICLE = VDH.PK_ID_VEHICLE
                                            LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
                                            JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
                                            OUTER APPLY(
                                            SELECT TOP 1 PK_ID_PROCESS FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND SCANNED_DATE > VDH.CREATED_DATE ORDER BY PK_ID ASC
                                            )LINE_ENDSCAN_STATUS
                                            WHERE SH.PK_ID_VEHICLE IN (SELECT DOKVALUE FROM #TMP_R_VEHICLE_DATA)  AND
                                            VDH.DEFECT_NO NOT LIKE '%CS%' AND
                                            VDH.DECLARATION_TYPE IN(1,2,7,3,4) AND ((SH.PK_ID_PROCESS = 0 AND PM.PK_ID_LINE = SH.PK_ID_LINE)  OR (LM.IS_MANDATORY = 0 AND LINE_ENDSCAN_STATUS.PK_ID_PROCESS = 0)) AND 
                                            VDH.IS_CLOSED = 1 AND VDH.UPDATE_DATE <= ISNULL((SELECT NEXT_SCAN_DATE FROM #TMP_R_VEHICLE_DATA WHERE DOKVALUE = VDH.PK_ID_VEHICLE),  GETDATE()) AND 
                                            VDH.IS_REOCCURED = 0 AND VDH.REINSPECTION_DECISION <> 'Not a Defect' AND  VDH.REINSPECTION_DECISION IS NOT NULL

                                            UNION

                                            SELECT DISTINCT VDH.PK_ID FROM #TMP_R_VEH_DEFECT_H VDH
                                            JOIN VW_R_VEH_PR_SCAN_HIST SH ON SH.PK_ID_VEHICLE = VDH.PK_ID_VEHICLE
                                            LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
                                            JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
                                            OUTER APPLY(
                                            SELECT TOP 1 PK_ID_PROCESS FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND SCANNED_DATE > VDH.CREATED_DATE ORDER BY PK_ID ASC
                                            )LINE_ENDSCAN_STATUS
                                            WHERE SH.PK_ID_VEHICLE IN (SELECT DOKVALUE FROM #TMP_R_VEHICLE_DATA) AND VDH.IS_REOCCURED = 0 AND VDH.DEFECT_NO NOT LIKE '%CS%' AND 
                                            ((SELECT NEXT_SCAN_LINE FROM #TMP_R_VEHICLE_DATA WHERE DOKVALUE = VDH.PK_ID_VEHICLE) = @KakuLineid OR (SELECT NEXT_SCAN_LINE FROM #TMP_R_VEHICLE_DATA WHERE DOKVALUE = VDH.PK_ID_VEHICLE) IS NULL) AND 
                                            VDH.DECLARATION_TYPE IN(1,2,7,3,4) AND VDH.IS_CLOSED = 1 AND ((SH.PK_ID_PROCESS = 0 AND PM.PK_ID_LINE = SH.PK_ID_LINE)  OR (LM.IS_MANDATORY = 0 AND LINE_ENDSCAN_STATUS.PK_ID_PROCESS = 0)) AND 
                                            VDH.UPDATE_DATE <= ISNULL((SELECT NEXT_SCAN_AFTER_KAKU_DATE FROM #TMP_R_VEHICLE_DATA WHERE DOKVALUE = VDH.PK_ID_VEHICLE),GETDATE()) AND 
                                            VDH.REINSPECTION_DECISION <> 'Not a Defect' AND VDH.REINSPECTION_DECISION IS NOT NULL
                                            )TMP_ONLINE_CONFIRMED
                                            ---------------------------------------------------------------------------------------------------------------------------------------

                                            SELECT *
                                            INTO #TMP_R_TOTAL_DPV
                                            FROM (
                                            SELECT PK_ID ,DPVSTATUS FROM #TMP_R_ONLINE_CONFIRMED
                                            UNION
                                            SELECT PK_ID, 'OFFLINE' DPVSTATUS FROM #TMP_R_TOTAL_DEFECTS TD
                                            WHERE TD.PK_ID NOT IN (SELECT PK_ID FROM #TMP_R_ONLINE_CONFIRMED)
                                            ) AS Combined;

                                            ----------------------------------------------------------------------------------------------------------------------------------------

                                            SELECT VED.DOKVALUE PK_ID_VEHICLE , TVDH.PK_ID PK_ID_DEFECT_H ,
                                            VED.DOKSTATUS DOKSTATUS, VEDH.DPVSTATUS, LM.PK_ID  PK_ID_LINE,
                                            DEFECT_STATUS.PK_ID_RESP_SHOP as PK_ID_SHOP,
                                            CASE ISNULL(DEFECT_STATUS.PK_ID_RANK, 0) WHEN 0 THEN TVDH.PK_ID_DEFECT_RANK
                                            ELSE DEFECT_STATUS.PK_ID_RANK END AS PK_ID_RANK,
                                            TVDH.DECLARATION_TYPE ,VED.N0_DATE, VED.R0_DATE ,
                                            TVDH.CREATED_DATE DEFECT_CREATED_DATE,VED.FINAL_LINE_SCAN_DATE,VED.NEXT_SCAN_AFTER_FINAL_PK_ID_LINE,VED.NEXT_SCAN_AFTER_FINAL_SCANNED_DATE
                                            FROM TB_R_VEH_DEFECT_H  TVDH 
                                            LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = TVDH.PK_ID_PROCESS
                                            LEFT JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
                                            LEFT JOIN #TMP_R_VEHICLE_DATA VED ON VED.DOKVALUE = TVDH.PK_ID_VEHICLE
                                            LEFT JOIN #TMP_R_TOTAL_DPV VEDH ON VEDH.PK_ID = TVDH.PK_ID
                                            OUTER APPLY(
                                            SELECT TOP 1 VDD.PK_ID_RESP_SHOP , VDD.PK_ID_RANK FROM TB_R_VEH_DEFECT_D VDD
                                            WHERE VDD.PK_ID_VEH_DEFECT = TVDH.PK_ID ORDER BY VDD.PK_ID DESC
                                            )DEFECT_STATUS
                                            WHERE TVDH.PK_ID IN (SELECT PK_ID FROM #TMP_R_TOTAL_DPV) 

                                            ----------------------------------------------------------------------------------------------------------------------------------------
                                            DROP TABLE #TMP_R_VEHICLE_DATA
                                            DROP TABLE #TMP_R_VEH_DEFECT_H
                                            DROP TABLE #TMP_R_TOTAL_DEFECTS
                                            DROP TABLE #TMP_R_ONLINE_CONFIRMED
                                            DROP TABLE #TMP_R_TOTAL_DPV
                                            ";

            rc = dbc.ExecuteSql(ref errorMessage, sqlQueryForPresentVeh, ref tmpPresentVeh);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            List<TB_R_VEHICLE_DETAILS> tmpPresentVehList = new List<TB_R_VEHICLE_DETAILS>();
            if (tmpPresentVeh.Rows != null && tmpPresentVeh.Rows.Count > 0)
            {
                foreach (DataRow row in tmpPresentVeh.Rows)
                {
                    TB_R_VEHICLE_DETAILS tmp = new TB_R_VEHICLE_DETAILS();
                    tmp.PK_ID_VEHICLE = Convert.ToInt64(row["PK_ID_VEHICLE"]);
                    tmp.PK_ID_DEFECT_H = Convert.ToInt64(row["PK_ID_DEFECT_H"]);
                    tmp.DEFECT_LINE = row["DEFECT_LINE"].ToString();
                    tmp.DPVSTATUS = row["DPVSTATUS"].ToString();
                    tmp.PK_ID_LINE = Convert.ToInt64(row["PK_ID_LINE"]);
                    tmp.PK_ID_SHOP = Convert.ToInt64(row["PK_ID_SHOP"]);
                    tmp.PK_ID_RANK = Convert.ToInt64(row["PK_ID_RANK"]);
                    tmp.DECLARATION_TYPE = row["DECLARATION_TYPE"].ToString();
                    tmp.N0_DATE = Convert.ToDateTime(row["N0_DATE"]);
                    if (!string.IsNullOrEmpty(row["R0_DATE"].ToString()))
                     {
                        tmp.R0_DATE = Convert.ToDateTime(row["R0_DATE"]);
                    }
                    if (!string.IsNullOrEmpty(row["DEFECT_CREATED_DATE"].ToString()))
                    {
                        tmp.DEFECT_CREATED_DATE = Convert.ToDateTime(row["DEFECT_CREATED_DATE"]);
                    }
                    if (!string.IsNullOrEmpty(row["FINAL_LINE_SCAN_DATE"].ToString()))
                    {
                        tmp.FINAL_LINE_SCAN_DATE = Convert.ToDateTime(row["FINAL_LINE_SCAN_DATE"]);
                    }
                    if (!string.IsNullOrEmpty(row["NEXT_SCAN_AFTER_FINAL_PK_ID_LINE"].ToString()))
                    {
                        tmp.NEXT_SCAN_AFTER_FINAL_PK_ID_LINE = Convert.ToInt64(row["NEXT_SCAN_AFTER_FINAL_PK_ID_LINE"]);
                    }
                    if (!string.IsNullOrEmpty(row["NEXT_SCAN_AFTER_FINAL_SCANNED_DATE"].ToString()))
                    {
                        tmp.NEXT_SCAN_AFTER_FINAL_SCANNED_DATE = Convert.ToDateTime(row["NEXT_SCAN_AFTER_FINAL_SCANNED_DATE"]);
                    }
                    tmpPresentVehList.Add(tmp);
                }
            }

            if(tmpPresentVehList.Count > 0)
            {
                tmpVehDefectDetails.AddRange(tmpPresentVehList);
            }

            whereCondition = "Where CREATED_DATE > '" + dateFrom + "' and CREATED_DATE < '" + dateTo + "'";
            List<VW_R_VEHICLE> tmpVehN0Details = new List<VW_R_VEHICLE>();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehN0Details);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            whereCondition = "Where GALC_RO_DATE > '" + dateFrom + "' and GALC_RO_DATE < '" + dateTo + "' and KAKU_STATUS = 1";
            List<VW_R_VEHICLE> tmpVehR0Details = new List<VW_R_VEHICLE>();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehR0Details);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<VW_R_VEH_PR_SCAN_HIST> tmpScanHistory = new List<VW_R_VEH_PR_SCAN_HIST>();
            DataTable tmpScanHistoryList = new DataTable();
            string sqlQueryForScanHistory = @"select  * from VW_R_VEH_PR_SCAN_HIST Where SCANNED_DATE > '" + dateFrom + "' and SCANNED_DATE < '" + dateTo + "'";

            rc = dbc.ExecuteSql(ref errorMessage, sqlQueryForScanHistory, ref tmpScanHistoryList);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpScanHistoryList.Rows != null && tmpScanHistoryList.Rows.Count > 0)
            {
                foreach (DataRow row in tmpScanHistoryList.Rows)
                {
                    VW_R_VEH_PR_SCAN_HIST tmp = new VW_R_VEH_PR_SCAN_HIST();
                    tmp.PK_ID_VEHICLE = Convert.ToInt64(row["PK_ID_VEHICLE"]);
                    tmp.SCANNED_DATE = Convert.ToDateTime(row["SCANNED_DATE"]);
                    tmp.ACTION_INITIATED = Convert.ToInt64(row["ACTION_INITIATED"]);
                    tmp.PK_ID_LINE = Convert.ToInt64(row["PK_ID_LINE"]);
                    tmpScanHistory.Add(tmp);
                }
            }


            DataTable tmpOfflineVeh = new DataTable();
            string sqlQueryForOfflineVeh = @"SELECT VDH.PK_ID,SUBSTRING(VDH.DEFECT_NO,1,2) as LINE_CODE,
                                            DEFECT_STATUS.PK_ID_RESP_SHOP as PK_ID_SHOP,
                                            CASE ISNULL(DEFECT_STATUS.PK_ID_RANK, 0) WHEN 0 THEN VDH.PK_ID_DEFECT_RANK
                                            ELSE DEFECT_STATUS.PK_ID_RANK END AS PK_ID_RANK
                                            FROM VW_R_VEH_PR_SCAN_HIST SH
                                            left join TB_R_VEHICLE_DETAILS VD on VD.PK_ID_VEHICLE = SH.PK_ID_VEHICLE
                                            JOIN VW_R_VEH_DEFECT_H VDH ON VDH.PK_ID_VEHICLE = VD.PK_ID_VEHICLE
                                            LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
                                            left join TB_M_LINE_MASTER LM on LM.PK_ID = PM.PK_ID_LINE
                                            OUTER APPLY(  
                                            SELECT TOP 1 PK_ID_PROCESS LINE_ENDSCAN_STATUS_PK_ID_PROCESS FROM VW_R_VEH_PR_SCAN_HIST WHERE 
                                            PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND SCANNED_DATE > VDH.CREATED_DATE ORDER BY PK_ID ASC  
                                            )LINE_ENDSCAN_STATUS
                                            OUTER APPLY(  
                                            SELECT TOP 1 REINSPECTION_DECISION,PK_ID_RESP_SHOP,PK_ID_RANK FROM VW_R_VEH_DEFECT_D WHERE PK_ID_VEH_DEFECT = VDH.PK_ID ORDER BY PK_ID DESC  
                                            )DEFECT_STATUS  
                                            WHERE VD.FINAL_LINE_SCAN_DATE IS NOT NULL AND VD.FINAL_LINE_SCAN_DATE >= '" + dateFrom+@"' 
                                            AND VD.FINAL_LINE_SCAN_DATE <= '"+dateTo+@"' AND 
                                            VDH.IS_REOCCURED = 0 AND VDH.DEFECT_NO NOT LIKE '%CS%'  AND 
                                            (VD.NEXT_SCAN_AFTER_FINAL_PK_ID_LINE = 10 OR VDH.UPDATE_DATE <= ISNULL(VD.NEXT_SCAN_AFTER_FINAL_SCANNED_DATE,GETDATE()) 
                                            OR VD.NEXT_SCAN_AFTER_FINAL_PK_ID_LINE IS NULL) AND 
                                            VDH.DECLARATION_TYPE IN(1,2,7,3,4) AND VDH.IS_CLOSED = 1 AND ((SH.PK_ID_PROCESS = 0 AND PM.PK_ID_LINE = SH.PK_ID_LINE) OR 
                                            (LM.IS_MANDATORY = 0 AND LINE_ENDSCAN_STATUS.LINE_ENDSCAN_STATUS_PK_ID_PROCESS = 0)) AND 
                                            VDH.UPDATE_DATE <= ISNULL(VD.NEXT_SCAN_AFTER_KAKU_SCANNED_DATE,GETDATE()) AND 
                                            DEFECT_STATUS.REINSPECTION_DECISION <> 'Not a Defect' AND  DEFECT_STATUS.REINSPECTION_DECISION is NOT null";

            rc = dbc.ExecuteSql(ref errorMessage, sqlQueryForOfflineVeh, ref tmpOfflineVeh);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<offVehicles> offVehiclesList = new List<offVehicles>();
            if (tmpOfflineVeh.Rows != null && tmpOfflineVeh.Rows.Count > 0)
            {
                foreach (DataRow row in tmpOfflineVeh.Rows)
                {
                    offVehicles tmp = new offVehicles();
                    tmp.PK_ID = Convert.ToInt64(row["PK_ID"]);
                    tmp.LINE_CODE = row["LINE_CODE"].ToString();
                    tmp.PK_ID_SHOP = Convert.ToInt64(row["PK_ID_SHOP"]);
                    tmp.PK_ID_RANK = Convert.ToInt64(row["PK_ID_RANK"]);

                    offVehiclesList.Add(tmp);
                }
            }

            DataSet tmpData = new DataSet();
            List<string> QuerLists = new List<string>();

            QuerLists.Add(@"SELECT  SH.PK_ID_VEHICLE,FINAL_LINE_SCAN_DTLS.SCANNED_DATE FROM VW_R_VEH_PR_SCAN_HIST SH
                            JOIN VW_R_VEHICLE RV ON RV.PK_ID = SH.PK_ID_VEHICLE
                            OUTER APPLY(
                            SELECT TOP 1 SCANNED_DATE FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_LINE = 13 AND PK_ID_PROCESS = 0 ORDER BY PK_ID ASC
                            )
                            FINAL_LINE_SCAN_DTLS
                            OUTER APPLY(
                            SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_LINE <> 13 AND PK_ID_LINE <> 3 AND 
                            SCANNED_DATE > FINAL_LINE_SCAN_DTLS.SCANNED_DATE ORDER BY PK_ID ASC
                            )
                            NEXT_SCAN_DTLS
                            /*OUTER APPLY(
                            SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_LINE <> 10 AND PK_ID_LINE <> 3 AND PK_ID_LINE <> 17 AND  
                            SCANNED_DATE > NEXT_SCAN_DTLS.SCANNED_DATE ORDER BY PK_ID ASC
                            )*/
                            OUTER APPLY(
                            SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_LINE <> "+_kakuInspectionValue+@" AND PK_ID_LINE <> "+_csInspectionValue+@" AND PK_ID_LINE <> "+_ppoInspectionValue+@" AND  
                            SCANNED_DATE > NEXT_SCAN_DTLS.SCANNED_DATE ORDER BY PK_ID ASC
                            )
                            NEXT_SCAN_AFTER_KAKU_DTLS
                            WHERE FINAL_LINE_SCAN_DTLS.SCANNED_DATE >= '" + dateFrom+ @"' AND FINAL_LINE_SCAN_DTLS.SCANNED_DATE <= '"+dateTo+ @"' AND SH.PK_ID_PROCESS = 0 
                           /* AND (NEXT_SCAN_DTLS.PK_ID_LINE = 10 or NEXT_SCAN_DTLS.PK_ID_LINE = 17) AND */
                            AND (NEXT_SCAN_DTLS.PK_ID_LINE = 10 or NEXT_SCAN_DTLS.PK_ID_LINE = "+_ppoInspectionValue+@") AND 
                            NEXT_SCAN_DTLS.SCANNED_DATE IS NOT NULL 
                            AND (RV.KAKU_STATUS = 1 AND RV.UPDATE_ON <= ISNULL(NEXT_SCAN_AFTER_KAKU_DTLS.SCANNED_DATE,GETDATE()) OR 
                            RV.EXPORT_STATUS = 1 AND RV.EXPORT_UPDATE <= ISNULL(NEXT_SCAN_AFTER_KAKU_DTLS.SCANNED_DATE,GETDATE()))");

            QuerLists.Add(@"SELECT SH.PK_ID_VEHICLE FINAL_LN_FIRST_VEH_OVERALL, FINAL_LINE_SCAN_DTLS.SCANNED_DATE FROM VW_R_VEH_PR_SCAN_HIST SH
                            JOIN VW_R_VEHICLE RV ON RV.PK_ID = SH.PK_ID_VEHICLE
                            OUTER APPLY(
                            SELECT TOP 1 SCANNED_DATE FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_LINE = 13 AND 
                            PK_ID_PROCESS = 0 ORDER BY PK_ID ASC
                            )
                            FINAL_LINE_SCAN_DTLS
                            WHERE SH.PK_ID_PROCESS = 0 AND FINAL_LINE_SCAN_DTLS.SCANNED_DATE >= '" + dateFrom + @"' AND 
                            FINAL_LINE_SCAN_DTLS.SCANNED_DATE <= '" + dateTo + @"' AND 
                            FINAL_LINE_SCAN_DTLS.SCANNED_DATE IS NOT NULL");

            rc = dbc.ExecuteSql(ref errorMessage, QuerLists, ref tmpData);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<vehicles> dokVehicle= new List<vehicles>();
            List<vehicles> finalVehicle= new List<vehicles>();
            if (tmpData.Tables.Count > 0)
            {

                if (tmpData.Tables["Table1"].Rows.Count > 0)
                {
                    foreach (DataRow row in tmpData.Tables["Table1"].Rows)
                    {
                        vehicles tmpveh = new vehicles();
                        tmpveh.PK_ID = row["PK_ID_VEHICLE"].ToString();
                        tmpveh.SCANNED_DATE = Convert.ToDateTime(row["SCANNED_DATE"]);
                        dokVehicle.Add(tmpveh);
                    }

                }

                if (tmpData.Tables["Table2"].Rows.Count > 0)
                {
                    foreach (DataRow row in tmpData.Tables["Table2"].Rows)
                    {
                        vehicles tmpveh = new vehicles();
                        tmpveh.PK_ID = row["FINAL_LN_FIRST_VEH_OVERALL"].ToString();
                        tmpveh.SCANNED_DATE = Convert.ToDateTime(row["SCANNED_DATE"]);
                        finalVehicle.Add(tmpveh);
                    }

                }
            }

            string dateFromNew = string.Empty;
            string dateToNew = string.Empty;
            DateTime startDateNew;
            DateTime endDateNew;
            ArrayList LineList = new ArrayList();
            ArrayList ShopList = new ArrayList();
            ArrayList RankList = new ArrayList();

            /*dateFromNew = newDateFrom + " 03:00:00";
            dateToNew = newDateFrom + " 02:59:50";*/

            dateFromNew = newDateFrom + _startTime_2022;
            dateToNew = newDateFrom + _endTime_2022;
            startDateNew = Convert.ToDateTime(dateFromNew);
            endDateNew = Convert.ToDateTime(dateToNew);

            

            if (ip.DPVNO == "NOS")
            {
                for (int i = 0; i <= NoOfDays; i++)
                {

                    //startDateNew = startDateNew;
                    endDateNew = endDateNew.AddDays(1);
                    List<TB_R_VEHICLE_DETAILS> tmp = new List<TB_R_VEHICLE_DETAILS>();

                    tmp = tmpVehDefectDetails.Where(X => X.DEFECT_CREATED_DATE > startDateNew && X.DEFECT_CREATED_DATE < endDateNew).ToList();

                    int tmpOverAllDok = dokVehicle.Where(X => X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew).GroupBy(Y => Y.PK_ID).Distinct().Count();
                    int FinalLineOverallCount = finalVehicle.Where(X => X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew).GroupBy(Y => Y.PK_ID).Distinct().Count();

                    int TotalVeh = tmpScanHistory.Where(X => X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew && X.ACTION_INITIATED != 0).GroupBy(Y => Y.PK_ID_VEHICLE).Count();
                    int uniqueVeh = tmpVehN0Details.Where(X => X.CREATED_DATE >= startDateNew && X.CREATED_DATE <= endDateNew && tmpScanHistory.Any(Y => Y.PK_ID_VEHICLE == X.PK_ID && Y.ACTION_INITIATED != 0)).Count();
                    int plantStock = TotalVeh - uniqueVeh;
                    DateTime displayDate = dateFromFormat.AddDays(i);
                    string[] tmpArray = new string[400];
                    string[] tmpShopArray = new string[400];
                    string[] tmpRankArray = new string[400];

                    tmpRankArray[0] = tmpShopArray[0] = tmpArray[0] = displayDate.ToString("dd-MM-yyyy");
                    tmpRankArray[1] = tmpShopArray[1] = tmpArray[1] = tmpVehN0Details.Where(x => Convert.ToDateTime(x.CREATED_DATE) > startDateNew && Convert.ToDateTime(x.CREATED_DATE) < endDateNew
                                                        && tmpScanHistory.Any(Y => Y.PK_ID_VEHICLE == x.PK_ID)).Count().ToString();
                    tmpRankArray[2] = tmpShopArray[2] = tmpArray[2] = tmpVehR0Details.Where(x => Convert.ToDateTime(x.GALC_RO_DATE) > startDateNew && Convert.ToDateTime(x.GALC_RO_DATE) < endDateNew).Count().ToString();
                    tmpRankArray[3] = tmpShopArray[3] = tmpArray[3] = TotalVeh.ToString();
                    tmpRankArray[4] = tmpShopArray[4] = tmpArray[4] = uniqueVeh.ToString();
                    tmpRankArray[5] = tmpShopArray[5] = tmpArray[5] = plantStock.ToString();
                    tmpRankArray[6] = tmpShopArray[6] = tmpArray[6] = "";

                    if (FinalLineOverallCount <= 0)
                    {
                        tmpRankArray[7] = tmpShopArray[7] = tmpArray[7] = ((tmpOverAllDok / 1) * 100).ToString();
                    }
                    if (FinalLineOverallCount > 0)
                    {
                        tmpRankArray[7] = tmpShopArray[7] = tmpArray[7] = ((tmpOverAllDok * 100 / FinalLineOverallCount)).ToString();
                    }
                    tmpRankArray[8] = tmpShopArray[8] = tmpArray[8] = tmp.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count().ToString();
                    tmpRankArray[9] = tmpShopArray[9] = tmpArray[9] = tmp.Where(X => X.DPVSTATUS == "ONLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count().ToString();
                    tmpRankArray[10] = tmpShopArray[10] = tmpArray[10] = tmp.Where(X => X.DPVSTATUS == "OFFLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count().ToString();
                    tmpRankArray[11] = tmpShopArray[11] = tmpArray[11] = tmp.Where(X => X.DECLARATION_TYPE == "1" || X.DECLARATION_TYPE == "2" || X.DECLARATION_TYPE == "3").
                                                                        GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count().ToString();
                    tmpRankArray[12] = tmpShopArray[12] = tmpArray[12] = tmp.Where(X => X.DECLARATION_TYPE == "4").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count().ToString();
                    tmpRankArray[13] = tmpShopArray[13] = tmpArray[13] = "";


                    int numberCount = 14;
                    int ShopnumberCount = 14;
                    int RanknumberCount = 14;

                    for (int j = 0; j < tmpLine.Count; j++)
                    {
                        List<TB_R_VEHICLE_DETAILS> tmpLineList = new List<TB_R_VEHICLE_DETAILS>();
                        List<TB_R_VEHICLE_DETAILS> tmpLineList1 = new List<TB_R_VEHICLE_DETAILS>();
                        tmpLineList = tmp.Where(X => X.PK_ID_LINE == tmpLine[j].PK_ID).ToList();

                        int finalLineCount = tmpVehDefectDetails.Count(X => X.FINAL_LINE_SCAN_DATE >= startDateNew && X.FINAL_LINE_SCAN_DATE <= endDateNew);

                        List<TB_R_VEHICLE_DETAILS> tmpFinalLineList = new List<TB_R_VEHICLE_DETAILS>();

                        List<offVehicles> offVehiclesList1 = new List<offVehicles>();
                        offVehiclesList1 = offVehiclesList.Where(X => X.LINE_CODE == tmpLine[j].LINE_CODE).ToList();
                        tmpLineList1 = tmpLineList.Where(X => X.FINAL_LINE_SCAN_DATE >= startDateNew && X.FINAL_LINE_SCAN_DATE <= endDateNew).ToList();
                        int offlineCount = tmpLineList1.Where(X => !offVehiclesList1.Any(Y => Y.PK_ID == X.PK_ID_DEFECT_H)).GroupBy(Y => Y.PK_ID_VEHICLE).Distinct().Count();

                        if (FinalLineOverallCount <= 0)
                        {
                            tmpArray[numberCount] = (((FinalLineOverallCount - offlineCount) * 100 / 1)).ToString();
                        }
                        if (FinalLineOverallCount > 0)
                        {
                            tmpArray[numberCount] = (((FinalLineOverallCount - offlineCount) * 100 / FinalLineOverallCount)).ToString();
                        }

                        tmpArray[numberCount + 1] = tmpLineList.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count().ToString();
                        tmpArray[numberCount + 2] = tmpLineList.Where(X => X.DPVSTATUS == "ONLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count().ToString();
                        tmpArray[numberCount + 3] = tmpLineList.Where(X => X.DPVSTATUS == "OFFLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count().ToString();
                        tmpArray[numberCount + 4] = tmpLineList.Count(X => X.DECLARATION_TYPE == "1" || X.DECLARATION_TYPE == "2" || X.DECLARATION_TYPE == "3").ToString();
                        tmpArray[numberCount + 5] = tmpLineList.Count(X => X.DECLARATION_TYPE == "4").ToString();
                        tmpArray[numberCount + 6] = "";

                        numberCount = numberCount + 7;

                        for (int k = 0; k < tmpShop.Count; k++)
                        {
                            tmpArray[numberCount] = tmpLineList.Count(X => X.PK_ID_SHOP == tmpShop[k].PK_ID).ToString();
                            numberCount++;
                        }
                        tmpArray[numberCount] = "";
                        numberCount++;

                        for (int l = 0; l < tmpRank.Count; l++)
                        {
                            tmpArray[numberCount] = tmpLineList.Count(X => X.PK_ID_RANK == tmpRank[l].PK_ID).ToString();
                            numberCount++;
                        }
                        tmpArray[numberCount] = "";
                        numberCount++;


                        List<VW_R_VEH_PR_SCAN_HIST> tmpscanList = new List<VW_R_VEH_PR_SCAN_HIST>();
                        tmpscanList = tmpScanHistory.Where(X => X.PK_ID_LINE == tmpLine[j].PK_ID && X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew && X.ACTION_INITIATED != 0).ToList();
                        int TotalVehLineWise = tmpscanList.GroupBy(X => X.PK_ID_VEHICLE).Count();
                        int uniqueVehLineWise = tmpVehN0Details.Where(X => X.CREATED_DATE >= startDateNew && X.CREATED_DATE <= endDateNew && tmpScanHistory.Any(Y => Y.PK_ID_VEHICLE == X.PK_ID && Y.PK_ID_LINE == tmpLine[j].PK_ID && Y.ACTION_INITIATED != 0)).Count();
                        int plantStockLineWise = TotalVehLineWise - uniqueVehLineWise;

                        tmpArray[numberCount] = TotalVehLineWise.ToString();
                        numberCount++;
                        tmpArray[numberCount] = uniqueVehLineWise.ToString();
                        numberCount++;
                        tmpArray[numberCount] = plantStockLineWise.ToString();
                        numberCount++;
                        tmpArray[numberCount] = "";
                        numberCount++;

                        int lineWithDefects = tmpscanList.Where(X => tmpLineList.Any(Y => Y.PK_ID_VEHICLE == X.PK_ID_VEHICLE && Y.PK_ID_LINE == tmpLine[j].PK_ID)).GroupBy(Z => Z.PK_ID_VEHICLE).Count();
                        int lineZeroDefects = TotalVehLineWise - lineWithDefects;

                        tmpArray[numberCount] = lineWithDefects.ToString();
                        numberCount++;
                        tmpArray[numberCount] = lineZeroDefects.ToString();
                        numberCount++;
                        tmpArray[numberCount] = "";
                        numberCount++;


                        if (j == 8)
                        {
                            break;
                        }
                    }
                    LineList.Add(tmpArray);


                    for (int m = 0; m < tmpShop.Count; m++)
                    {
                        List<TB_R_VEHICLE_DETAILS> tmpShopList = new List<TB_R_VEHICLE_DETAILS>();
                        List<TB_R_VEHICLE_DETAILS> tmpShopList1 = new List<TB_R_VEHICLE_DETAILS>();
                        tmpShopList = tmp.Where(X => X.PK_ID_SHOP == tmpShop[m].PK_ID).ToList();

                        int finalLineCount = tmpVehDefectDetails.Count(X => X.FINAL_LINE_SCAN_DATE >= startDateNew && X.FINAL_LINE_SCAN_DATE <= endDateNew);
                        List<TB_R_VEHICLE_DETAILS> tmpFinalShopList = new List<TB_R_VEHICLE_DETAILS>();
                        tmpFinalShopList = tmpVehDefectDetails.Where(X => X.FINAL_LINE_SCAN_DATE >= startDateNew && X.FINAL_LINE_SCAN_DATE <= endDateNew
                                           && X.PK_ID_SHOP == tmpShop[m].PK_ID).ToList();
                        //int offlineCount = tmpShopList.Count(X => !OfflinePkIds.Contains(X.PK_ID));
                        //tmpShopList1 = tmpShopList.Where(X => !offVehiclesList.Any(Y => Y.PK_ID == X.PK_ID)).ToList();
                        //int offlineCount = tmpShopList1.Count();

                        List<offVehicles> offVehiclesList1 = new List<offVehicles>();
                        offVehiclesList1 = offVehiclesList.Where(X => X.PK_ID_SHOP == tmpShop[m].PK_ID).ToList();
                        tmpShopList1 = tmpShopList.Where(X => X.FINAL_LINE_SCAN_DATE >= startDateNew && X.FINAL_LINE_SCAN_DATE <= endDateNew).ToList();
                        int offlineCount = tmpShopList1.Where(X => !offVehiclesList1.Any(Y => Y.PK_ID == X.PK_ID_DEFECT_H)).GroupBy(Y => Y.PK_ID_VEHICLE).Distinct().Count();

                        if (FinalLineOverallCount <= 0)
                        {
                            tmpShopArray[ShopnumberCount] = (((FinalLineOverallCount - offlineCount) * 100 / 1)).ToString();
                        }
                        if (FinalLineOverallCount > 0)
                        {
                            tmpShopArray[ShopnumberCount] = (((FinalLineOverallCount - offlineCount) * 100 / FinalLineOverallCount)).ToString();
                        }

                        tmpShopArray[ShopnumberCount + 1] = tmpShopList.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count().ToString();
                        tmpShopArray[ShopnumberCount + 2] = tmpShopList.Where(X => X.DPVSTATUS == "ONLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count().ToString();
                        tmpShopArray[ShopnumberCount + 3] = tmpShopList.Where(X => X.DPVSTATUS == "OFFLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count().ToString();
                        tmpShopArray[ShopnumberCount + 4] = tmpShopList.Count(X => X.DECLARATION_TYPE == "1" || X.DECLARATION_TYPE == "2" || X.DECLARATION_TYPE == "3").ToString();
                        tmpShopArray[ShopnumberCount + 5] = tmpShopList.Count(X => X.DECLARATION_TYPE == "4").ToString();
                        tmpShopArray[ShopnumberCount + 6] = "";

                        ShopnumberCount = ShopnumberCount + 7;

                        for (int n = 0; n < tmpRank.Count; n++)
                        {
                            tmpShopArray[ShopnumberCount] = tmpShopList.Count(X => X.PK_ID_RANK == tmpRank[n].PK_ID).ToString();
                            ShopnumberCount++;
                        }
                        tmpShopArray[ShopnumberCount] = "";
                        ShopnumberCount++;
                    }
                    ShopList.Add(tmpShopArray);

                    for (int p = 0; p < tmpRank.Count; p++)
                    {
                        List<TB_R_VEHICLE_DETAILS> tmpRankList = new List<TB_R_VEHICLE_DETAILS>();
                        List<TB_R_VEHICLE_DETAILS> tmpRankList1 = new List<TB_R_VEHICLE_DETAILS>();
                        tmpRankList = tmp.Where(X => X.PK_ID_RANK == tmpRank[p].PK_ID).ToList();

                        int finalLineCount = tmpVehDefectDetails.Count(X => X.FINAL_LINE_SCAN_DATE >= startDateNew && X.FINAL_LINE_SCAN_DATE <= endDateNew);
                        List<TB_R_VEHICLE_DETAILS> tmpFinalRankList = new List<TB_R_VEHICLE_DETAILS>();
                        tmpFinalRankList = tmpVehDefectDetails.Where(X => X.FINAL_LINE_SCAN_DATE >= startDateNew && X.FINAL_LINE_SCAN_DATE <= endDateNew
                                           && X.PK_ID_RANK == tmpRank[p].PK_ID).ToList();
                        //int offlineCount = tmpRankList.Count(X => !OfflinePkIds.Contains(X.PK_ID));
                        //tmpRankList1 = tmpRankList1.Where(X => !offVehiclesList.Any(Y => Y.PK_ID == X.PK_ID)).ToList();
                        //int offlineCount = tmpRankList1.Count();

                        List<offVehicles> offVehiclesList1 = new List<offVehicles>();
                        offVehiclesList1 = offVehiclesList.Where(X => X.PK_ID_RANK == tmpRank[p].PK_ID).ToList();
                        tmpRankList1 = tmpRankList.Where(X => X.FINAL_LINE_SCAN_DATE >= startDateNew && X.FINAL_LINE_SCAN_DATE <= endDateNew).ToList();
                        int offlineCount = tmpRankList1.Where(X => !offVehiclesList1.Any(Y => Y.PK_ID == X.PK_ID_DEFECT_H)).GroupBy(Y => Y.PK_ID_VEHICLE).Distinct().Count();
                        //FinalLineOverallCount

                        if (FinalLineOverallCount <= 0)
                        {
                            tmpRankArray[RanknumberCount] = (((FinalLineOverallCount - offlineCount) * 100 / 1)).ToString();
                        }
                        if (FinalLineOverallCount > 0)
                        {
                            tmpRankArray[RanknumberCount] = (((FinalLineOverallCount - offlineCount) * 100 / FinalLineOverallCount)).ToString();
                        }

                        tmpRankArray[RanknumberCount + 1] = tmpRankList.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count().ToString();
                        tmpRankArray[RanknumberCount + 2] = tmpRankList.Where(X => X.DPVSTATUS == "ONLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count().ToString();
                        tmpRankArray[RanknumberCount + 3] = tmpRankList.Where(X => X.DPVSTATUS == "OFFLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count().ToString();
                        tmpRankArray[RanknumberCount + 4] = tmpRankList.Count(X => X.DECLARATION_TYPE == "1" || X.DECLARATION_TYPE == "2" || X.DECLARATION_TYPE == "3").ToString();
                        tmpRankArray[RanknumberCount + 5] = tmpRankList.Count(X => X.DECLARATION_TYPE == "4").ToString();
                        tmpRankArray[RanknumberCount + 6] = "";

                        RanknumberCount = RanknumberCount + 7;
                    }

                    RankList.Add(tmpRankArray);

                    startDateNew = startDateNew.AddDays(1);
                    //endDateNew = endDateNew.AddDays(1);
                }
            }

            if (ip.DPVNO == "DPV")
            {
                for (int i = 0; i <= NoOfDays; i++)
                {

                    startDateNew = startDateNew;
                    endDateNew = endDateNew.AddDays(1);
                    List<TB_R_VEHICLE_DETAILS> tmp = new List<TB_R_VEHICLE_DETAILS>();

                    tmp = tmpVehDefectDetails.Where(X => X.DEFECT_CREATED_DATE > startDateNew && X.DEFECT_CREATED_DATE < endDateNew).ToList();

                    List<TB_R_VEHICLE_DETAILS> tmpFinalLineOverallList = new List<TB_R_VEHICLE_DETAILS>();
                    int tmpOverAllDok = dokVehicle.Where(X => X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew).GroupBy(Y => Y.PK_ID).Distinct().Count();
                    int FinalLineOverallCount = finalVehicle.Where(X => X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew).GroupBy(Y => Y.PK_ID).Distinct().Count();

                    int TotalVeh = tmpScanHistory.Where(X => X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew && X.ACTION_INITIATED != 0).GroupBy(Y => Y.PK_ID_VEHICLE).Distinct().Count();
                    int uniqueVeh = tmpVehN0Details.Where(X => X.CREATED_DATE >= startDateNew && X.CREATED_DATE <= endDateNew && tmpScanHistory.Any(Y => Y.PK_ID_VEHICLE == X.PK_ID && Y.ACTION_INITIATED != 0)).Count();
                    int plantStock = TotalVeh - uniqueVeh;
                    DateTime displayDate = dateFromFormat.AddDays(i);
                    string[] tmpArray = new string[400];
                    string[] tmpShopArray = new string[400];
                    string[] tmpRankArray = new string[400];

                    tmpRankArray[0] = tmpShopArray[0] = tmpArray[0] = displayDate.ToString("dd-MM-yyyy");
                    tmpRankArray[1] = tmpShopArray[1] = tmpArray[1] = tmpVehN0Details.Where(x => Convert.ToDateTime(x.CREATED_DATE) > startDateNew && Convert.ToDateTime(x.CREATED_DATE) < endDateNew
                                                         && tmpScanHistory.Any(Y => Y.PK_ID_VEHICLE == x.PK_ID)).Count().ToString();
                tmpRankArray[2] = tmpShopArray[2] = tmpArray[2] = tmpVehR0Details.Where(x => Convert.ToDateTime(x.GALC_RO_DATE) > startDateNew && Convert.ToDateTime(x.GALC_RO_DATE) < endDateNew).
                                                        GroupBy(Y => Y.PK_ID).Distinct().Count().ToString();
                    tmpRankArray[3] = tmpShopArray[3] = tmpArray[3] = TotalVeh.ToString();
                    tmpRankArray[4] = tmpShopArray[4] = tmpArray[4] = uniqueVeh.ToString();
                    tmpRankArray[5] = tmpShopArray[5] = tmpArray[5] = plantStock.ToString();
                    tmpRankArray[6] = tmpShopArray[6] = tmpArray[6] = "";

                    if (FinalLineOverallCount <= 0)
                    {
                        tmpRankArray[7] = tmpShopArray[7] = tmpArray[7] = ((tmpOverAllDok / 1) * 100).ToString();
                    }
                    if (FinalLineOverallCount > 0)
                    {
                        tmpRankArray[7] = tmpShopArray[7] = tmpArray[7] = ((tmpOverAllDok * 100 / FinalLineOverallCount)).ToString();
                    }
                    if(TotalVeh > 0)
                    {
                        tmpRankArray[8] = tmpShopArray[8] = tmpArray[8] = Math.Round((double)tmp.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count()/ TotalVeh,2).ToString();
                        tmpRankArray[9] = tmpShopArray[9] = tmpArray[9] = Math.Round((double)tmp.Where(X => X.DPVSTATUS == "ONLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / TotalVeh, 2).ToString();
                        tmpRankArray[10] = tmpShopArray[10] = tmpArray[10] = Math.Round((double)tmp.Where(X => X.DPVSTATUS == "OFFLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / TotalVeh, 2).ToString();
                        tmpRankArray[11] = tmpShopArray[11] = tmpArray[11] = Math.Round((double)tmp.Where(X => X.DECLARATION_TYPE == "1" || X.DECLARATION_TYPE == "2" || X.DECLARATION_TYPE == "3").
                                                                            GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / TotalVeh, 2).ToString();
                        tmpRankArray[12] = tmpShopArray[12] = tmpArray[12] = Math.Round((double)tmp.Where(X => X.DECLARATION_TYPE == "4").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / TotalVeh, 2).ToString();
                    }
                    if (TotalVeh <= 0)
                    {
                        tmpRankArray[8] = tmpShopArray[8] = tmpArray[8] = (tmp.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count()/1).ToString();
                        tmpRankArray[9] = tmpShopArray[9] = tmpArray[9] = (tmp.Where(X => X.DPVSTATUS == "ONLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1).ToString();
                        tmpRankArray[10] = tmpShopArray[10] = tmpArray[10] = (tmp.Where(X => X.DPVSTATUS == "OFFLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1).ToString();
                        tmpRankArray[11] = tmpShopArray[11] = tmpArray[11] = (tmp.Where(X => X.DECLARATION_TYPE == "1" || X.DECLARATION_TYPE == "2" || X.DECLARATION_TYPE == "3").
                                                                            GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1).ToString();
                        tmpRankArray[12] = tmpShopArray[12] = tmpArray[12] = (tmp.Where(X => X.DECLARATION_TYPE == "4").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1).ToString();
                    }
                    tmpRankArray[13] = tmpShopArray[13] = tmpArray[13] = "";


                    int numberCount = 14;
                    int ShopnumberCount = 14;
                    int RanknumberCount = 14;

                    for (int j = 0; j < tmpLine.Count; j++)
                    {
                        List<TB_R_VEHICLE_DETAILS> tmpLineList = new List<TB_R_VEHICLE_DETAILS>();
                        List<TB_R_VEHICLE_DETAILS> tmpLineList1 = new List<TB_R_VEHICLE_DETAILS>();
                        tmpLineList = tmp.Where(X => X.PK_ID_LINE == tmpLine[j].PK_ID).ToList();

                        int finalLineCount = tmpVehDefectDetails.Count(X => X.FINAL_LINE_SCAN_DATE >= startDateNew && X.FINAL_LINE_SCAN_DATE <= endDateNew);

                        List<TB_R_VEHICLE_DETAILS> tmpFinalLineList = new List<TB_R_VEHICLE_DETAILS>();
                        tmpFinalLineList = tmpVehDefectDetails.Where(X => X.FINAL_LINE_SCAN_DATE >= startDateNew && X.FINAL_LINE_SCAN_DATE <= endDateNew
                                           && X.PK_ID_LINE == tmpLine[j].PK_ID).ToList();
                        //int offlineCount = tmpLineList.Count(X => !OfflinePkIds.Contains(X.PK_ID));
                        //tmpLineList1 = tmpLineList.Where(X => !offVehiclesList.Any(Y => Y.PK_ID == X.PK_ID)).ToList();
                        //int offlineCount = tmpLineList1.Count();

                        List<offVehicles> offVehiclesList1 = new List<offVehicles>();
                        offVehiclesList1 = offVehiclesList.Where(X => X.LINE_CODE == tmpLine[j].LINE_CODE).ToList();
                        tmpLineList1 = tmpLineList.Where(X => X.FINAL_LINE_SCAN_DATE >= startDateNew && X.FINAL_LINE_SCAN_DATE <= endDateNew).ToList();
                        int offlineCount = tmpLineList1.Where(X => !offVehiclesList1.Any(Y => Y.PK_ID == X.PK_ID_DEFECT_H)).GroupBy(Y => Y.PK_ID_VEHICLE).Distinct().Count();

                        if (FinalLineOverallCount <= 0)
                        {
                            tmpArray[numberCount] = (((FinalLineOverallCount - offlineCount) * 100 / 1)).ToString();
                        }
                        if (FinalLineOverallCount > 0)
                        {
                            tmpArray[numberCount] = (((FinalLineOverallCount - offlineCount) * 100 / FinalLineOverallCount)).ToString();
                        }
                        if(TotalVeh > 0)
                        {
                            //double name = (((double)(tmpLineList.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count())) / TotalVeh).ToString();
                            //int names = tmpLineList.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count();
                            //double result = (double)names / TotalVeh;
                            tmpArray[numberCount + 1] = Math.Round(((double)(tmpLineList.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count())) / TotalVeh, 2).ToString();
                            tmpArray[numberCount + 2] = Math.Round(((double)(tmpLineList.Where(X => X.DPVSTATUS == "ONLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count())) / TotalVeh,2).ToString();
                            tmpArray[numberCount + 3] = Math.Round(((double)(tmpLineList.Where(X => X.DPVSTATUS == "OFFLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count())) / TotalVeh, 2).ToString();
                            tmpArray[numberCount + 4] = Math.Round(((double)(tmpLineList.Count(X => X.DECLARATION_TYPE == "1" || X.DECLARATION_TYPE == "2" || X.DECLARATION_TYPE == "3"))) / TotalVeh, 2).ToString();
                            tmpArray[numberCount + 5] = Math.Round(((double)(tmpLineList.Count(X => X.DECLARATION_TYPE == "4")))/TotalVeh, 2).ToString();
                        }
                        if (TotalVeh <= 0)
                        {
                            tmpArray[numberCount + 1] = ((tmpLineList.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count()) / 1).ToString();
                            tmpArray[numberCount + 2] = ((tmpLineList.Where(X => X.DPVSTATUS == "ONLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count()) / 1).ToString();
                            tmpArray[numberCount + 3] = ((tmpLineList.Where(X => X.DPVSTATUS == "OFFLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count()) / 1).ToString();
                            tmpArray[numberCount + 4] = ((tmpLineList.Count(X => X.DECLARATION_TYPE == "1" || X.DECLARATION_TYPE == "2" || X.DECLARATION_TYPE == "3")) / 1).ToString();
                            tmpArray[numberCount + 5] = ((tmpLineList.Count(X => X.DECLARATION_TYPE == "4")) / 1).ToString();
                        }
                        tmpArray[numberCount + 6] = "";

                        numberCount = numberCount + 7;

                        for (int k = 0; k < tmpShop.Count; k++)
                        {
                            if (TotalVeh > 0)
                            {
                                tmpArray[numberCount] = Math.Round((double)tmpLineList.Count(X => X.PK_ID_SHOP == tmpShop[k].PK_ID)/ TotalVeh,2).ToString();
                            }
                            if (TotalVeh <= 0)
                            {
                                tmpArray[numberCount] = (tmpLineList.Count(X => X.PK_ID_SHOP == tmpShop[k].PK_ID)/1).ToString();
                            }
                                numberCount++;
                        }
                        tmpArray[numberCount] = "";
                        numberCount++;

                        for (int l = 0; l < tmpRank.Count; l++)
                        {
                            if (TotalVeh > 0)
                            {
                                tmpArray[numberCount] = Math.Round((double)tmpLineList.Count(X => X.PK_ID_RANK == tmpRank[l].PK_ID)/TotalVeh,2).ToString();
                            }
                            if (TotalVeh <= 0)
                            {
                                tmpArray[numberCount] = (tmpLineList.Count(X => X.PK_ID_RANK == tmpRank[l].PK_ID )/ 1).ToString();
                            }
                            
                            numberCount++;
                        }
                        tmpArray[numberCount] = "";
                        numberCount++;

                        List<VW_R_VEH_PR_SCAN_HIST> tmpscanList = new List<VW_R_VEH_PR_SCAN_HIST>();
                        tmpscanList = tmpScanHistory.Where(X => X.PK_ID_LINE == tmpLine[j].PK_ID && X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew && X.ACTION_INITIATED != 0).ToList();
                        int TotalVehLineWise = tmpscanList.GroupBy(X => X.PK_ID_VEHICLE).Count();
                        int uniqueVehLineWise = tmpVehN0Details.Where(X => X.CREATED_DATE >= startDateNew && X.CREATED_DATE <= endDateNew && tmpScanHistory.Any(Y => Y.PK_ID_VEHICLE == X.PK_ID && Y.PK_ID_LINE == tmpLine[j].PK_ID && Y.ACTION_INITIATED != 0)).Count();
                        int plantStockLineWise = TotalVehLineWise - uniqueVehLineWise;

                        tmpArray[numberCount] = TotalVehLineWise.ToString();
                        numberCount++;
                        tmpArray[numberCount] = uniqueVehLineWise.ToString();
                        numberCount++;
                        tmpArray[numberCount] = plantStockLineWise.ToString();
                        numberCount++;
                        tmpArray[numberCount] = "";
                        numberCount++;


                        int lineWithDefects = tmpscanList.Where(X => tmpLineList.Any(Y => Y.PK_ID_VEHICLE == X.PK_ID_VEHICLE && Y.PK_ID_LINE == tmpLine[j].PK_ID)).GroupBy(Z => Z.PK_ID_VEHICLE).Count();
                        int lineZeroDefects = TotalVehLineWise - lineWithDefects;

                        tmpArray[numberCount] = lineWithDefects.ToString();
                        numberCount++;
                        tmpArray[numberCount] = lineZeroDefects.ToString();
                        numberCount++;
                        tmpArray[numberCount] = "";
                        numberCount++;


                        if (j == 8)
                        {
                            break;
                        }
                    }
                    LineList.Add(tmpArray);


                    for (int m = 0; m < tmpShop.Count; m++)
                    {
                        List<TB_R_VEHICLE_DETAILS> tmpShopList = new List<TB_R_VEHICLE_DETAILS>();
                        List<TB_R_VEHICLE_DETAILS> tmpShopList1 = new List<TB_R_VEHICLE_DETAILS>();
                        tmpShopList = tmp.Where(X => X.PK_ID_SHOP == tmpShop[m].PK_ID).ToList();

                        int finalLineCount = tmpVehDefectDetails.Count(X => X.FINAL_LINE_SCAN_DATE >= startDateNew && X.FINAL_LINE_SCAN_DATE <= endDateNew);
                        List<TB_R_VEHICLE_DETAILS> tmpFinalShopList = new List<TB_R_VEHICLE_DETAILS>();
                        tmpFinalShopList = tmpVehDefectDetails.Where(X => X.FINAL_LINE_SCAN_DATE >= startDateNew && X.FINAL_LINE_SCAN_DATE <= endDateNew
                                           && X.PK_ID_SHOP == tmpShop[m].PK_ID).ToList();
                        //int offlineCount = tmpShopList.Count(X => !OfflinePkIds.Contains(X.PK_ID));
                        //tmpShopList1 = tmpShopList.Where(X => !offVehiclesList.Any(Y => Y.PK_ID == X.PK_ID)).ToList();
                        //int offlineCount = tmpShopList1.Count();

                        List<offVehicles> offVehiclesList1 = new List<offVehicles>();
                        offVehiclesList1 = offVehiclesList.Where(X => X.PK_ID_SHOP == tmpShop[m].PK_ID).ToList();
                        tmpShopList1 = tmpShopList.Where(X => X.FINAL_LINE_SCAN_DATE >= startDateNew && X.FINAL_LINE_SCAN_DATE <= endDateNew).ToList();
                        int offlineCount = tmpShopList1.Where(X => !offVehiclesList1.Any(Y => Y.PK_ID == X.PK_ID_DEFECT_H)).GroupBy(Y => Y.PK_ID_VEHICLE).Distinct().Count();

                        if (FinalLineOverallCount <= 0)
                        {
                            tmpShopArray[ShopnumberCount] = (((FinalLineOverallCount - offlineCount) * 100 / 1)).ToString();
                        }
                        if (FinalLineOverallCount > 0)
                        {
                            tmpShopArray[ShopnumberCount] = (((FinalLineOverallCount - offlineCount) * 100 / FinalLineOverallCount)).ToString();
                        }

                        if(TotalVeh > 0)
                        {
                            tmpShopArray[ShopnumberCount + 1] = Math.Round((double)tmpShopList.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count()/TotalVeh,2).ToString();
                            tmpShopArray[ShopnumberCount + 1] = Math.Round((double)tmpShopList.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / TotalVeh, 2).ToString();
                            tmpShopArray[ShopnumberCount + 2] = Math.Round((double)tmpShopList.Where(X => X.DPVSTATUS == "ONLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / TotalVeh, 2).ToString();
                            tmpShopArray[ShopnumberCount + 3] = Math.Round((double)tmpShopList.Where(X => X.DPVSTATUS == "OFFLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / TotalVeh, 2).ToString();
                            tmpShopArray[ShopnumberCount + 4] = Math.Round((double)tmpShopList.Count(X => X.DECLARATION_TYPE == "1" || X.DECLARATION_TYPE == "2" || X.DECLARATION_TYPE == "3") / TotalVeh, 2).ToString();
                            tmpShopArray[ShopnumberCount + 5] = Math.Round((double)tmpShopList.Count(X => X.DECLARATION_TYPE == "4") / TotalVeh, 2).ToString();
                        }
                        if (TotalVeh <= 0)
                        {
                            tmpShopArray[ShopnumberCount + 1] = (tmpShopList.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1).ToString();
                            tmpShopArray[ShopnumberCount + 1] = (tmpShopList.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1).ToString();
                            tmpShopArray[ShopnumberCount + 2] = (tmpShopList.Where(X => X.DPVSTATUS == "ONLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1).ToString();
                            tmpShopArray[ShopnumberCount + 3] = (tmpShopList.Where(X => X.DPVSTATUS == "OFFLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1).ToString();
                            tmpShopArray[ShopnumberCount + 4] = (tmpShopList.Count(X => X.DECLARATION_TYPE == "1" || X.DECLARATION_TYPE == "2" || X.DECLARATION_TYPE == "3") / 1).ToString();
                            tmpShopArray[ShopnumberCount + 5] = (tmpShopList.Count(X => X.DECLARATION_TYPE == "4") / 1).ToString();
                        }

                        tmpShopArray[ShopnumberCount + 6] = "";

                        ShopnumberCount = ShopnumberCount + 7;

                        for (int n = 0; n < tmpRank.Count; n++)
                        {
                            if (TotalVeh > 0)
                            {
                                tmpShopArray[ShopnumberCount] = Math.Round((double)tmpShopList.Count(X => X.PK_ID_RANK == tmpRank[n].PK_ID)/TotalVeh,2).ToString();
                            }
                            if (TotalVeh <= 0)
                            {
                                tmpShopArray[ShopnumberCount] = (tmpShopList.Count(X => X.PK_ID_RANK == tmpRank[n].PK_ID)/1).ToString();
                            }
                            ShopnumberCount++;
                        }
                        tmpShopArray[ShopnumberCount] = "";
                        ShopnumberCount++;
                    }
                    ShopList.Add(tmpShopArray);

                    for (int p = 0; p < tmpRank.Count; p++)
                    {
                        List<TB_R_VEHICLE_DETAILS> tmpRankList = new List<TB_R_VEHICLE_DETAILS>();
                        List<TB_R_VEHICLE_DETAILS> tmpRankList1 = new List<TB_R_VEHICLE_DETAILS>();
                        tmpRankList = tmp.Where(X => X.PK_ID_RANK == tmpRank[p].PK_ID).ToList();

                        int finalLineCount = tmpVehDefectDetails.Count(X => X.FINAL_LINE_SCAN_DATE >= startDateNew && X.FINAL_LINE_SCAN_DATE <= endDateNew);
                        List<TB_R_VEHICLE_DETAILS> tmpFinalRankList = new List<TB_R_VEHICLE_DETAILS>();
                        tmpFinalRankList = tmpVehDefectDetails.Where(X => X.FINAL_LINE_SCAN_DATE >= startDateNew && X.FINAL_LINE_SCAN_DATE <= endDateNew
                                           && X.PK_ID_RANK == tmpRank[p].PK_ID).ToList();
                        //int offlineCount = tmpRankList.Count(X => !OfflinePkIds.Contains(X.PK_ID));
                        //tmpRankList1 = tmpRankList.Where(X => !offVehiclesList.Any(Y => Y.PK_ID == X.PK_ID)).ToList();
                        //int offlineCount = tmpRankList1.Count();

                        List<offVehicles> offVehiclesList1 = new List<offVehicles>();
                        offVehiclesList1 = offVehiclesList.Where(X => X.PK_ID_RANK == tmpRank[p].PK_ID).ToList();
                        tmpRankList1 = tmpRankList.Where(X => X.FINAL_LINE_SCAN_DATE >= startDateNew && X.FINAL_LINE_SCAN_DATE <= endDateNew).ToList();
                        int offlineCount = tmpRankList1.Where(X => !offVehiclesList1.Any(Y => Y.PK_ID == X.PK_ID_DEFECT_H)).GroupBy(Y => Y.PK_ID_VEHICLE).Distinct().Count();

                        if (FinalLineOverallCount <= 0)
                        {
                            tmpRankArray[RanknumberCount] = (((FinalLineOverallCount - offlineCount) * 100 / 1)).ToString();
                        }
                        if (FinalLineOverallCount > 0)
                        {
                            tmpRankArray[RanknumberCount] = (((FinalLineOverallCount - offlineCount) * 100 / FinalLineOverallCount)).ToString();
                        }

                        if(TotalVeh> 0)
                        {
                            tmpRankArray[RanknumberCount + 1] = Math.Round((double)tmpRankList.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / TotalVeh,2).ToString();
                            tmpRankArray[RanknumberCount + 2] = Math.Round((double)tmpRankList.Where(X => X.DPVSTATUS == "ONLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / TotalVeh, 2).ToString();
                            tmpRankArray[RanknumberCount + 3] = Math.Round((double)tmpRankList.Where(X => X.DPVSTATUS == "OFFLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / TotalVeh, 2).ToString();
                            tmpRankArray[RanknumberCount + 4] = Math.Round((double)tmpRankList.Count(X => X.DECLARATION_TYPE == "1" || X.DECLARATION_TYPE == "2" || X.DECLARATION_TYPE == "3") / TotalVeh, 2).ToString();
                            tmpRankArray[RanknumberCount + 5] = Math.Round((double)tmpRankList.Count(X => X.DECLARATION_TYPE == "4") / TotalVeh, 2).ToString();
                        }
                        if(TotalVeh <= 0)
                        {
                            tmpRankArray[RanknumberCount + 1] = (tmpRankList.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count()/1).ToString();
                            tmpRankArray[RanknumberCount + 2] = (tmpRankList.Where(X => X.DPVSTATUS == "ONLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1).ToString();
                            tmpRankArray[RanknumberCount + 3] = (tmpRankList.Where(X => X.DPVSTATUS == "OFFLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1).ToString();
                            tmpRankArray[RanknumberCount + 4] = (tmpRankList.Count(X => X.DECLARATION_TYPE == "1" || X.DECLARATION_TYPE == "2" || X.DECLARATION_TYPE == "3") / 1).ToString();
                            tmpRankArray[RanknumberCount + 5] = (tmpRankList.Count(X => X.DECLARATION_TYPE == "4") / 1).ToString();
                        }
                        tmpRankArray[RanknumberCount + 6] = "";

                        RanknumberCount = RanknumberCount + 7;
                    }

                    RankList.Add(tmpRankArray);

                    startDateNew = startDateNew.AddDays(1);
                    //endDateNew = endDateNew.AddDays(1);
                }
            }

            op.sampleList1 = LineList;
            op.sampleShopList= ShopList;
            op.sampleRankList= RankList;


            return rc;
        }
    }

    //public class vehicles
    //{
    //    public string PK_ID { get; set; }
    //    public DateTime SCANNED_DATE { get; set; }

    //    public vehicles()
    //    {
    //        PK_ID = string.Empty;
    //    }
    //}

    //public class offVehicles
    //{
    //    public decimal PK_ID { get; set; }
    //    public string LINE_CODE { get; set; }
    //    public decimal PK_ID_SHOP { get; set; }
    //    public decimal PK_ID_RANK { get; set; }

    //    public offVehicles()
    //    {
    //        LINE_CODE = string.Empty;
    //    }
    //}

}
