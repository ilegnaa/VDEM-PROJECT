using DocumentFormat.OpenXml.Drawing;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Text.RegularExpressions;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.Report;
using VDEM.Lib.Interface.TransactionDataDump;
using Windows.Devices.Lights;
using Windows.Perception.People;

namespace VDEM.Lib.BusinessLogic.Report
{
    public class GetPlantKpiMetricsBL : BusinessLogicBC
    {
        private  int _csInspectionValue;
        private int _cngInspectionValue;
        private int _rclInspectionValue;
        private  int _finalInspectionValue;
        private int _ppoInspectionValue;
        private int _functionInspectionValue;
        private int _trimInspectionValue;
        private int _onlineInspectionValue;
        private int _repairOfflineId;
        private int _kakuInspectionValue;
        private int _manufacturingInspectionValue;
        private string _startTime;
        private string _endTime;

        public GetPlantKpiMetricsBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
        public void Initialize(GetPlantKpiMetricsIP ip)
        {
            _csInspectionValue = ip.CSInspection;
            _manufacturingInspectionValue = ip.ManufacturingLine;
            _cngInspectionValue = ip.CngInspection;
            _rclInspectionValue = ip.RclInspection;
            _finalInspectionValue = ip.FinalInspection;
            _kakuInspectionValue = ip.KakuInspection;
            _functionInspectionValue = ip.FunctionInspection;
            _trimInspectionValue = ip.TrimInspection;
            _onlineInspectionValue = ip.OnlineReConfirmation;
            _ppoInspectionValue = ip.PPOInspection;
            _repairOfflineId = ip.OfflineInspection;
            _startTime = ip.StartTime;
            _endTime = ip.EndTime;
        }
        public int GetPlantKpiMetrics(ref GetPlantKpiMetricsIP ip, ref GetPlantKpiMetricsOP op)
        {
            Initialize(ip);
            List<TB_M_LINE_MASTER> tmpLine = new List<TB_M_LINE_MASTER>();
            whereCondition = "where IS_ACTIVE = 1 AND PK_ID_DIVISION="+ip.DivisionId+" order by DISPLAY_SEQUENCE";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLine);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            List<TB_M_DEFECT_RESP_MASTER> tmpShop = new List<TB_M_DEFECT_RESP_MASTER>();
            whereCondition = "where IS_ACTIVE = 1 order by DISPLAY_SEQUENCE";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpShop);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            List<TB_M_DEFECT_RANK_MASTER> tmpRank = new List<TB_M_DEFECT_RANK_MASTER>();
            whereCondition = "where IS_ACTIVE = 1 order by DISPLAY_SEQUENCE";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpRank);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            List<TB_M_CALENDER_MASTER> tmpCalender = new List<TB_M_CALENDER_MASTER>();
            whereCondition = " Where PK_ID > 0 ";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCalender);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            List<TB_M_SHIFT_TIMING_MASTER> tmpShiftTming = new List<TB_M_SHIFT_TIMING_MASTER>();
            whereCondition = " Where PK_ID > 0 ";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpShiftTming);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            DateTime dateFromFormat = DateTime.Parse(ip.fromDate);
            string newDateFrom = dateFromFormat.ToString("yyyy-MM-dd");
            DateTime dateToFormat = DateTime.Parse(ip.toDate);
            string newDateTo = dateToFormat.ToString("yyyy-MM-dd");

            int NoOfDays = Convert.ToInt16((dateToFormat - dateFromFormat).TotalDays);

            string dateFrom = string.Empty;
            string dateTo = string.Empty;

            DateTime newDate = DateTime.Parse(newDateTo);
            string tmrsDate = newDate.AddDays(1).ToString("yyyy-MM-dd");
            dateFrom = newDateFrom +" "+ _startTime;
            dateTo = tmrsDate +" "+ _endTime;
            string defectLine = ip.PlantCode == "PLANT 2" ? "EX" : "PP";
            string defectCodeWildcard = ip.PlantCode == "PLANT 2" ? "%EX%" : "%PP%";

            DateTime today = DateTime.Today;
            bool isTodaysDataRequired = today.Date >= DateTime.Parse(dateFrom).Date && today.Date <= DateTime.Parse(dateTo).Date;

            string todaysdateFormat1 = dateFromFormat.ToString("dd-MM-yyyy");
            string todaysdateFormat2 = dateFromFormat.ToString("yyyy-MM-dd");

            whereCondition = "Where DEFECT_CREATED_DATE > '" + dateFrom + "' and DEFECT_CREATED_DATE < '" + dateTo + "'";
            if (ip.DPVType != "ALL")
            {
                whereCondition = whereCondition + " and DPVSTATUS = '" + ip.DPVType.ToUpper() + "'";
            }
            if (ip.modelID != "ALL")
            {
                whereCondition = whereCondition + " and PK_ID_MODEL = " + ip.modelID ;
            }
            if (ip.issueType != "ALL")
            {
                whereCondition = whereCondition + " and DECLARATION_TYPE in (" + ip.issueType + ")";
            }

            List<TB_R_VEHICLE_DETAILS> tmpVehDefectDetails = new List<TB_R_VEHICLE_DETAILS>();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehDefectDetails);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            //List<VW_R_VEH_DEFECT_H> tmpDefectH = new List<VW_R_VEH_DEFECT_H>();
            //whereCondition = "WHERE IS_REOCCURED = 0 AND DEFECT_NO NOT LIKE '%CS%'";
            //rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectH);
            //if (rc < 0)
            //{
            //    log.Error("Error: " + errorMessage);
            //    op.returnMessage = errorMessage;
            //    op.returnValue = rc;
            //    return rc;
            //}
            DataTable tmpPresentVeh = new DataTable();
            string sqlQueryForPresentVeh = @"
                                            /*DECLARE @KakuLineid int = 10
                                            DECLARE @finalLineid int = 13
                                            DECLARE @csInspection int = 3*/
                                            
                                            DECLARE @KakuLineid int = "+_kakuInspectionValue+@"
                                            DECLARE @finalLineid int = "+_finalInspectionValue+@"
                                            DECLARE @csInspection int = "+_csInspectionValue+@"
                                            DECLARE @repairOfflineId int =" + _repairOfflineId + @"

                                            SELECT RV.PK_ID DOKVALUE,FINAL_LINE_SCAN_DTLS.SCANNED_DATE  FINAL_LINE_SCAN_DATE,
                                            NEXT_SCAN_DTLS.SCANNED_DATE NEXT_SCAN_DATE ,NEXT_SCAN_DTLS.PK_ID_LINE NEXT_SCAN_LINE ,
                                            NEXT_SCAN_AFTER_KAKU_DTLS.SCANNED_DATE  NEXT_SCAN_AFTER_KAKU_DATE , NEXT_SCAN_AFTER_KAKU_DTLS.PK_ID_LINE NEXT_SCAN_AFTER_KAKU_LINE,
                                            RV.CREATED_DATE N0_DATE , RV.GALC_RO_DATE R0_DATE ,
                                            NEXT_SCAN_DTLS.PK_ID_LINE NEXT_SCAN_AFTER_FINAL_PK_ID_LINE,NEXT_SCAN_DTLS.SCANNED_DATE NEXT_SCAN_AFTER_FINAL_SCANNED_DATE,
                                            NEXT_SCAN_AFTER_KAKU_DTLS.SCANNED_DATE as NEXT_SCAN_AFTER_KAKU_SCANNED_DATE,SM.PK_ID_MODEL
                                            INTO #TMP_R_VEHICLE_DATA FROM TB_R_VEHICLE RV
                                            LEFT JOIN TB_M_KATASHIKI_MASTER KM on replace(KM.KATASHIKI_CD,'-','')  = replace(RV.MODEL_CD,'-','')
                                            LEFT JOIN TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = RV.SUFFIX_CD  and SM.PK_ID_KATASHIKI = KM.PK_ID
                                            OUTER APPLY(
                                            SELECT TOP 1 SCANNED_DATE FROM TB_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = RV.PK_ID AND PK_ID_LINE = @finalLineid AND PK_ID_PROCESS = 0 AND VEHICLE_ENTRY = 1 AND PK_ID_DIVISION="+ip.DivisionId+ @" ORDER BY PK_ID ASC
                                            )
                                            FINAL_LINE_SCAN_DTLS
                                            OUTER APPLY(
                                            SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM TB_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = RV.PK_ID AND PK_ID_LINE <> @finalLineid AND 
                                            SCANNED_DATE > FINAL_LINE_SCAN_DTLS.SCANNED_DATE AND PK_ID_DIVISION="+ip.DivisionId+ @" ORDER BY PK_ID ASC
                                            )
                                            NEXT_SCAN_DTLS
                                            OUTER APPLY(
                                            SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM TB_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = RV.PK_ID AND PK_ID_LINE <> @KakuLineid  AND  
                                            SCANNED_DATE > NEXT_SCAN_DTLS.SCANNED_DATE AND PK_ID_DIVISION="+ip.DivisionId+ @" ORDER BY PK_ID ASC
                                            )
                                            NEXT_SCAN_AFTER_KAKU_DTLS
 
                                            -------------------------------------------------------------------------------------------------------------------------------------
                                            SELECT * INTO #TMP_OFFLINE_SCAN FROM TB_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE IN (SELECT DOKVALUE FROM #TMP_R_VEHICLE_DATA) AND PK_ID_LINE = @repairOfflineId AND PK_ID_DIVISION="+ip.DivisionId+ @"
                                            -------------------------------------------------------------------------------------------------------------------------------------

                                            SELECT PK_ID,PK_ID_PROCESS,PK_ID_VEHICLE,PK_ID_DEFECT_RANK,IS_CLOSED,DEFECT_NO,
                                            DECLARATION_TYPE,IS_REOCCURED,CREATED_DATE,UPDATE_DATE,DEFECT_STATUS.REINSPECTION_DECISION,
                                            DEFECT_STATUS.PK_ID_RESP_SHOP INTO #TMP_R_VEH_DEFECT_H 
                                            FROM TB_R_VEH_DEFECT_H VDH
                                            OUTER APPLY(
                                            SELECT TOP 1 REINSPECTION_DECISION,PK_ID_RESP_SHOP FROM TB_R_VEH_DEFECT_D WHERE PK_ID_VEH_DEFECT = VDH.PK_ID ORDER BY PK_ID DESC
                                            )DEFECT_STATUS
                                            WHERE PK_ID_VEHICLE IN(SELECT DOKVALUE FROM #TMP_R_VEHICLE_DATA) and DEFECT_NO not like '" + defectCodeWildcard + @"' AND VDH.PK_ID_DIVISION="+ip.DivisionId+ @"

                                            -----------------------------------------------------------------------------------------------------------------------------------------

                                            SELECT DISTINCT VDH.PK_ID INTO #TMP_R_TOTAL_DEFECTS FROM #TMP_R_VEH_DEFECT_H VDH
                                            JOIN TB_R_VEH_PR_SCAN_HIST SH ON SH.PK_ID_VEHICLE = VDH.PK_ID_VEHICLE
                                            LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
                                            JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
                                            OUTER APPLY(
                                            SELECT TOP 1 PK_ID_PROCESS FROM TB_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND SCANNED_DATE > VDH.CREATED_DATE ORDER BY PK_ID ASC
                                            )LINE_ENDSCAN_STATUS
                                            WHERE SH.PK_ID_VEHICLE IN (SELECT DOKVALUE FROM #TMP_R_VEHICLE_DATA) AND ((SH.PK_ID_PROCESS = 0 AND PM.PK_ID_LINE = SH.PK_ID_LINE)  OR (LM.IS_MANDATORY = 0 AND LINE_ENDSCAN_STATUS.PK_ID_PROCESS = 0)) AND
                                            VDH.DECLARATION_TYPE IN(1,2,3,4) AND VDH.IS_REOCCURED = 0 AND VDH.REINSPECTION_DECISION <> 'Not a Defect' AND VDH.REINSPECTION_DECISION IS NOT NULL
                                            --------------------------------------------------------------------------------------------------------------------------------------

                                            SELECT DISTINCT PK_ID , 'ONLINE' DPVSTATUS INTO #TMP_R_ONLINE_CONFIRMED  FROM (
                                            SELECT DISTINCT VDH.PK_ID FROM #TMP_R_VEH_DEFECT_H VDH
                                            JOIN TB_R_VEH_PR_SCAN_HIST SH ON SH.PK_ID_VEHICLE = VDH.PK_ID_VEHICLE
                                            LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
                                            JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
                                            OUTER APPLY(
                                            SELECT TOP 1 PK_ID_PROCESS FROM TB_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND SCANNED_DATE > VDH.CREATED_DATE AND PK_ID_DIVISION="+ip.DivisionId+ @"  ORDER BY PK_ID ASC
                                            )LINE_ENDSCAN_STATUS
                                            OUTER APPLY(
                                            SELECT TOP 1 SCANNED_DATE FROM #TMP_OFFLINE_SCAN WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND SCANNED_DATE > VDH.CREATED_DATE AND SCANNED_DATE < VDH.UPDATE_DATE 
                                            ORDER BY PK_ID ASC
                                            )OFFLINE_LENDSCAN_STATUS
                                            WHERE SH.PK_ID_VEHICLE IN (SELECT DOKVALUE FROM #TMP_R_VEHICLE_DATA)  AND
                                            VDH.DECLARATION_TYPE IN(1,2,3,4) AND ((SH.PK_ID_PROCESS = 0 AND PM.PK_ID_LINE = SH.PK_ID_LINE)  OR (LM.IS_MANDATORY = 0 AND LINE_ENDSCAN_STATUS.PK_ID_PROCESS = 0)) AND 
                                            VDH.IS_CLOSED = 1 AND VDH.UPDATE_DATE <= ISNULL((SELECT TOP 1 FINAL_LINE_SCAN_DATE FROM #TMP_R_VEHICLE_DATA WHERE DOKVALUE = VDH.PK_ID_VEHICLE ORDER BY FINAL_LINE_SCAN_DATE DESC),  GETDATE()) AND 
                                            VDH.IS_REOCCURED = 0 AND VDH.REINSPECTION_DECISION <> 'Not a Defect' AND  VDH.REINSPECTION_DECISION IS NOT NULL AND SH.PK_ID_DIVISION=" + ip.DivisionId+ @" AND OFFLINE_LENDSCAN_STATUS.SCANNED_DATE IS NULL AND
                                            SUBSTRING(VDH.DEFECT_NO,1,2) <> 'OF'

                                            union

                                            SELECT DISTINCT VDH.PK_ID FROM #TMP_R_VEH_DEFECT_H VDH
                                            JOIN VW_R_VEH_PR_SCAN_HIST SH ON SH.PK_ID_VEHICLE = VDH.PK_ID_VEHICLE
                                            LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
                                            JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
                                            OUTER APPLY(
                                            SELECT TOP 1 PK_ID_PROCESS FROM TB_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND SCANNED_DATE > VDH.CREATED_DATE AND PK_ID_DIVISION="+ip.DivisionId+ @" ORDER BY PK_ID ASC
                                            )LINE_ENDSCAN_STATUS
                                            OUTER APPLY(
                                            SELECT TOP 1 SCANNED_DATE FROM #TMP_OFFLINE_SCAN WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND SCANNED_DATE > VDH.CREATED_DATE AND SCANNED_DATE < VDH.UPDATE_DATE 
                                            ORDER BY PK_ID ASC
                                            )OFFLINE_LENDSCAN_STATUS
                                            WHERE SH.PK_ID_VEHICLE IN (SELECT DOKVALUE FROM #TMP_R_VEHICLE_DATA)  AND
                                            VDH.DECLARATION_TYPE IN(1,2,3,4) AND ((SH.PK_ID_PROCESS = 0 AND PM.PK_ID_LINE = SH.PK_ID_LINE)  OR (LM.IS_MANDATORY = 0 AND LINE_ENDSCAN_STATUS.PK_ID_PROCESS = 0)) AND 
                                            VDH.IS_CLOSED = 1 AND VDH.UPDATE_DATE <= ISNULL((SELECT TOP 1 NEXT_SCAN_DATE FROM #TMP_R_VEHICLE_DATA WHERE DOKVALUE = VDH.PK_ID_VEHICLE ORDER BY NEXT_SCAN_DATE DESC),  GETDATE()) AND 
                                            VDH.IS_REOCCURED = 0 AND VDH.REINSPECTION_DECISION <> 'Not a Defect' AND  VDH.REINSPECTION_DECISION IS NOT NULL AND SH.PK_ID_DIVISION=" + ip.DivisionId+ @" AND OFFLINE_LENDSCAN_STATUS.SCANNED_DATE IS NULL AND
                                            SUBSTRING(VDH.DEFECT_NO,1,2) <> 'OF'

                                            UNION

                                            SELECT DISTINCT VDH.PK_ID FROM #TMP_R_VEH_DEFECT_H VDH
                                            JOIN TB_R_VEH_PR_SCAN_HIST SH ON SH.PK_ID_VEHICLE = VDH.PK_ID_VEHICLE
                                            LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
                                            JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
                                            OUTER APPLY(
                                            SELECT TOP 1 PK_ID_PROCESS FROM TB_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND SCANNED_DATE > VDH.CREATED_DATE AND PK_ID_DIVISION="+ip.DivisionId+ @" ORDER BY PK_ID ASC
                                            )LINE_ENDSCAN_STATUS
                                            OUTER APPLY(
                                            SELECT TOP 1 SCANNED_DATE FROM #TMP_OFFLINE_SCAN WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND SCANNED_DATE > VDH.CREATED_DATE AND SCANNED_DATE < VDH.UPDATE_DATE 
                                            ORDER BY PK_ID ASC
                                            )OFFLINE_LENDSCAN_STATUS
                                            WHERE SH.PK_ID_VEHICLE IN (SELECT DOKVALUE FROM #TMP_R_VEHICLE_DATA) AND VDH.IS_REOCCURED = 0 AND SH.PK_ID_DIVISION="+ip.DivisionId+ @" AND 
                                            ((SELECT TOP 1 NEXT_SCAN_LINE FROM #TMP_R_VEHICLE_DATA WHERE DOKVALUE = VDH.PK_ID_VEHICLE ORDER BY NEXT_SCAN_LINE DESC) = @KakuLineid OR (SELECT TOP 1 NEXT_SCAN_LINE FROM #TMP_R_VEHICLE_DATA WHERE DOKVALUE = VDH.PK_ID_VEHICLE ORDER BY NEXT_SCAN_LINE DESC) IS NULL) AND 
                                            VDH.DECLARATION_TYPE IN(1,2,3,4) AND VDH.IS_CLOSED = 1 AND ((SH.PK_ID_PROCESS = 0 AND PM.PK_ID_LINE = SH.PK_ID_LINE)  OR (LM.IS_MANDATORY = 0 AND LINE_ENDSCAN_STATUS.PK_ID_PROCESS = 0)) AND 
                                            VDH.UPDATE_DATE <= ISNULL((SELECT TOP 1 NEXT_SCAN_AFTER_KAKU_DATE FROM #TMP_R_VEHICLE_DATA WHERE DOKVALUE = VDH.PK_ID_VEHICLE ORDER BY NEXT_SCAN_AFTER_KAKU_DATE DESC),GETDATE()) AND 
                                            VDH.REINSPECTION_DECISION <> 'Not a Defect' AND VDH.REINSPECTION_DECISION IS NOT NULL AND OFFLINE_LENDSCAN_STATUS.SCANNED_DATE IS NULL AND
                                            SUBSTRING(VDH.DEFECT_NO,1,2) <> 'OF' AND SH.PK_ID_DIVISION=" + ip.DivisionId+ @" 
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
                                            SUBSTRING(TVDH.DEFECT_NO,1,2) DEFECT_LINE, VEDH.DPVSTATUS, LM.PK_ID  PK_ID_LINE,
                                            DEFECT_STATUS.PK_ID_RESP_SHOP ,
                                            TVDH.PK_ID_DEFECT_RANK AS PK_ID_RANK,
                                            TVDH.DECLARATION_TYPE ,VED.N0_DATE, VED.R0_DATE ,
                                            TVDH.CREATED_DATE DEFECT_CREATED_DATE, VED.FINAL_LINE_SCAN_DATE, VED.NEXT_SCAN_AFTER_FINAL_PK_ID_LINE, VED.NEXT_SCAN_AFTER_FINAL_SCANNED_DATE,
                                            VED.NEXT_SCAN_AFTER_KAKU_SCANNED_DATE
                                            FROM TB_R_VEH_DEFECT_H  TVDH 
                                            LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = TVDH.PK_ID_PROCESS
                                            LEFT JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
                                            LEFT JOIN #TMP_R_VEHICLE_DATA VED ON VED.DOKVALUE = TVDH.PK_ID_VEHICLE
                                            LEFT JOIN #TMP_R_TOTAL_DPV VEDH ON VEDH.PK_ID = TVDH.PK_ID
                                            OUTER APPLY(
                                            SELECT TOP 1 VDD.PK_ID_RESP_SHOP , VDD.PK_ID_RANK FROM TB_R_VEH_DEFECT_D VDD
                                            WHERE VDD.PK_ID_VEH_DEFECT = TVDH.PK_ID ORDER BY VDD.PK_ID DESC
                                            )DEFECT_STATUS
                                            WHERE TVDH.PK_ID IN (SELECT PK_ID FROM #TMP_R_TOTAL_DPV) AND TVDH.PK_ID_DIVISION=" + ip.DivisionId+@"
                                            ";

            if (ip.DPVType != "ALL")
            {
                sqlQueryForPresentVeh = sqlQueryForPresentVeh + " and DPVSTATUS = '" + ip.DPVType.ToUpper() + "'";
            }
            if (ip.modelID != "ALL")
            {
                sqlQueryForPresentVeh = sqlQueryForPresentVeh + " and PK_ID_MODEL = " + ip.modelID;
            }
            if (ip.issueType != "ALL")
            {
                sqlQueryForPresentVeh = sqlQueryForPresentVeh + " and DECLARATION_TYPE in (" + ip.issueType + ")";
            }

            sqlQueryForPresentVeh = sqlQueryForPresentVeh + @" 
            ----------------------------------------------------------------------------------------------------------------------------------------
                                            DROP TABLE #TMP_R_VEHICLE_DATA
                                            DROP TABLE #TMP_R_VEH_DEFECT_H
                                            DROP TABLE #TMP_R_TOTAL_DEFECTS
                                            DROP TABLE #TMP_R_ONLINE_CONFIRMED
                                            DROP TABLE #TMP_R_TOTAL_DPV
                                            DROP TABLE #TMP_OFFLINE_SCAN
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
                    tmp.PK_ID_SHOP = Convert.ToInt64(row["PK_ID_RESP_SHOP"]);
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

            if (tmpPresentVehList.Count > 0)
            {
                tmpVehDefectDetails.AddRange(tmpPresentVehList);
            }

            DataTable tmpPresentVehR0 = new DataTable();
            string sqlQueryForPresentVehR0 = @"
                                            /*DECLARE @KakuLineid int = 10
                                            DECLARE @finalLineid int = 13
                                            DECLARE @csInspection int = 3*/
                                            
                                            DECLARE @KakuLineid int = " + _kakuInspectionValue + @"
                                            DECLARE @finalLineid int = " + _finalInspectionValue + @"
                                            DECLARE @csInspection int = " + _csInspectionValue + @"
                                            DECLARE @repairOfflineId int =" + _repairOfflineId + @"

                                           SELECT RV.PK_ID DOKVALUE,FINAL_LINE_SCAN_DTLS.SCANNED_DATE  FINAL_LINE_SCAN_DATE,
                                            NEXT_SCAN_DTLS.SCANNED_DATE NEXT_SCAN_DATE ,NEXT_SCAN_DTLS.PK_ID_LINE NEXT_SCAN_LINE ,
                                            NEXT_SCAN_AFTER_KAKU_DTLS.SCANNED_DATE  NEXT_SCAN_AFTER_KAKU_DATE , NEXT_SCAN_AFTER_KAKU_DTLS.PK_ID_LINE NEXT_SCAN_AFTER_KAKU_LINE,
                                            RV.CREATED_DATE N0_DATE , RV.GALC_RO_DATE R0_DATE ,
                                            NEXT_SCAN_DTLS.PK_ID_LINE NEXT_SCAN_AFTER_FINAL_PK_ID_LINE,NEXT_SCAN_DTLS.SCANNED_DATE NEXT_SCAN_AFTER_FINAL_SCANNED_DATE,
                                            NEXT_SCAN_AFTER_KAKU_DTLS.SCANNED_DATE as NEXT_SCAN_AFTER_KAKU_SCANNED_DATE,SM.PK_ID_MODEL,RV.GALC_RO_DATE
                                            INTO #TMP_R0_VEHICLE_DATA FROM TB_R0_VEHICLE RV
                                            LEFT JOIN TB_M_KATASHIKI_MASTER KM on replace(KM.KATASHIKI_CD,'-','')  = replace(RV.MODEL_CD,'-','')
                                            LEFT JOIN TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = RV.SUFFIX_CD  and SM.PK_ID_KATASHIKI = KM.PK_ID
                                            OUTER APPLY(
                                            SELECT TOP 1 SCANNED_DATE FROM TB_R0_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = RV.PK_ID AND PK_ID_LINE = @finalLineid AND PK_ID_PROCESS = 0 AND VEHICLE_ENTRY = 1 AND PK_ID_DIVISION="+ip.DivisionId+ @" ORDER BY PK_ID ASC
                                            )
                                            FINAL_LINE_SCAN_DTLS
                                            OUTER APPLY(
                                            SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM TB_R0_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = RV.PK_ID AND PK_ID_LINE <> @finalLineid AND 
                                            SCANNED_DATE > FINAL_LINE_SCAN_DTLS.SCANNED_DATE AND PK_ID_DIVISION="+ip.DivisionId+ @" ORDER BY PK_ID ASC
                                            )
                                            NEXT_SCAN_DTLS
                                            OUTER APPLY(
                                            SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM TB_R0_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = RV.PK_ID AND PK_ID_LINE <> @KakuLineid  AND  
                                            SCANNED_DATE > NEXT_SCAN_DTLS.SCANNED_DATE AND PK_ID_DIVISION="+ip.DivisionId+ @" ORDER BY PK_ID ASC
                                            )
                                            NEXT_SCAN_AFTER_KAKU_DTLS
                                            WHERE RV.GALC_RO_DATE >  CAST(CAST(GETDATE() AS DATE) AS DATETIME) + CAST('00:00:00' AS DATETIME)
                                            -------------------------------------------------------------------------------------------------------------------------------------
                                            SELECT * INTO #TMP_OFFLINE_SCAN FROM TB_R0_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE IN (SELECT DOKVALUE FROM #TMP_R0_VEHICLE_DATA) AND PK_ID_LINE = @repairOfflineId AND PK_ID_DIVISION="+ip.DivisionId+ @"
                                            -------------------------------------------------------------------------------------------------------------------------------------
                                            SELECT PK_ID,PK_ID_PROCESS,PK_ID_VEHICLE,PK_ID_DEFECT_RANK,IS_CLOSED,DEFECT_NO,
                                            DECLARATION_TYPE,IS_REOCCURED,CREATED_DATE,UPDATE_DATE,DEFECT_STATUS.REINSPECTION_DECISION,
                                            DEFECT_STATUS.PK_ID_RESP_SHOP INTO #TMP_R0_VEH_DEFECT_H 
                                            FROM TB_R0_VEH_DEFECT_H VDH
                                            OUTER APPLY(
		                                            SELECT TOP 1 REINSPECTION_DECISION,PK_ID_RESP_SHOP FROM TB_R0_VEH_DEFECT_D WHERE PK_ID_VEH_DEFECT = VDH.PK_ID ORDER BY PK_ID DESC
                                            )DEFECT_STATUS
                                            WHERE PK_ID_VEHICLE IN(SELECT DOKVALUE FROM #TMP_R0_VEHICLE_DATA) and DEFECT_NO not like '" + defectCodeWildcard + @"' AND VDH.PK_ID_DIVISION="+ip.DivisionId+ @" 

                                            --------------------------------------------------------------------------------------------------------------------------------------

                                            SELECT DISTINCT VDH.PK_ID INTO #TMP_R0_TOTAL_DEFECTS FROM #TMP_R0_VEH_DEFECT_H VDH
                                            JOIN TB_R0_VEH_PR_SCAN_HIST SH ON SH.PK_ID_VEHICLE = VDH.PK_ID_VEHICLE
                                            LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
                                            JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
                                            OUTER APPLY(
                                            SELECT TOP 1 PK_ID_PROCESS FROM TB_R0_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND SCANNED_DATE > VDH.CREATED_DATE ORDER BY PK_ID ASC
                                            )LINE_ENDSCAN_STATUS
                                            WHERE SH.PK_ID_VEHICLE IN (SELECT DOKVALUE FROM #TMP_R0_VEHICLE_DATA) AND ((SH.PK_ID_PROCESS = 0 AND PM.PK_ID_LINE = SH.PK_ID_LINE)  OR (LM.IS_MANDATORY = 0 AND LINE_ENDSCAN_STATUS.PK_ID_PROCESS = 0)) AND
                                            VDH.DECLARATION_TYPE IN(1,2,3,4) AND VDH.IS_REOCCURED = 0 AND VDH.REINSPECTION_DECISION <> 'Not a Defect' AND VDH.REINSPECTION_DECISION IS NOT NULL AND SH.PK_ID_DIVISION="+ip.DivisionId+ @"

                                            --------------------------------------------------------------------------------------------------------------------------------------

                                            SELECT DISTINCT PK_ID , 'ONLINE' DPVSTATUS INTO #TMP_R0_ONLINE_CONFIRMED  FROM (
                                            SELECT DISTINCT VDH.PK_ID FROM #TMP_R0_VEH_DEFECT_H VDH
                                            JOIN TB_R0_VEH_PR_SCAN_HIST SH ON SH.PK_ID_VEHICLE = VDH.PK_ID_VEHICLE
                                            LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
                                            JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
                                            OUTER APPLY(
                                            SELECT TOP 1 PK_ID_PROCESS FROM TB_R0_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND SCANNED_DATE > VDH.CREATED_DATE AND PK_ID_DIVISION="+ip.DivisionId+ @" ORDER BY PK_ID ASC
                                            )LINE_ENDSCAN_STATUS
                                            OUTER APPLY(
                                            SELECT TOP 1 SCANNED_DATE FROM #TMP_OFFLINE_SCAN WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND SCANNED_DATE > VDH.CREATED_DATE AND SCANNED_DATE < VDH.UPDATE_DATE 
                                            ORDER BY PK_ID ASC
                                            )OFFLINE_LENDSCAN_STATUS
                                            WHERE SH.PK_ID_VEHICLE IN (SELECT DOKVALUE FROM #TMP_R0_VEHICLE_DATA)  AND
                                            VDH.DECLARATION_TYPE IN(1,2,3,4) AND ((SH.PK_ID_PROCESS = 0 AND PM.PK_ID_LINE = SH.PK_ID_LINE)  OR (LM.IS_MANDATORY = 0 AND LINE_ENDSCAN_STATUS.PK_ID_PROCESS = 0)) AND 
                                            VDH.IS_CLOSED = 1 AND VDH.UPDATE_DATE <= ISNULL((SELECT TOP 1 FINAL_LINE_SCAN_DATE FROM #TMP_R0_VEHICLE_DATA WHERE DOKVALUE = VDH.PK_ID_VEHICLE ORDER BY FINAL_LINE_SCAN_DATE DESC),  GETDATE()) AND 
                                            VDH.IS_REOCCURED = 0 AND VDH.REINSPECTION_DECISION <> 'Not a Defect' AND  VDH.REINSPECTION_DECISION IS NOT NULL AND OFFLINE_LENDSCAN_STATUS.SCANNED_DATE IS NULL AND
                                            SUBSTRING(VDH.DEFECT_NO,1,2) <> 'OF' AND SH.PK_ID_DIVISION=" + ip.DivisionId+ @"

                                            union

                                            SELECT DISTINCT VDH.PK_ID FROM #TMP_R0_VEH_DEFECT_H VDH
                                            JOIN TB_R0_VEH_PR_SCAN_HIST SH ON SH.PK_ID_VEHICLE = VDH.PK_ID_VEHICLE
                                            LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
                                            JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
                                            OUTER APPLY(
                                            SELECT TOP 1 PK_ID_PROCESS FROM TB_R0_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND SCANNED_DATE > VDH.CREATED_DATE AND PK_ID_DIVISION="+ip.DivisionId+ @" ORDER BY PK_ID ASC
                                            )LINE_ENDSCAN_STATUS
                                            OUTER APPLY(
                                            SELECT TOP 1 SCANNED_DATE FROM #TMP_OFFLINE_SCAN WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND SCANNED_DATE > VDH.CREATED_DATE AND SCANNED_DATE < VDH.UPDATE_DATE 
                                            ORDER BY PK_ID ASC
                                            )OFFLINE_LENDSCAN_STATUS
                                            WHERE SH.PK_ID_VEHICLE IN (SELECT DOKVALUE FROM #TMP_R0_VEHICLE_DATA)  AND
                                            VDH.DECLARATION_TYPE IN(1,2,3,4) AND ((SH.PK_ID_PROCESS = 0 AND PM.PK_ID_LINE = SH.PK_ID_LINE)  OR (LM.IS_MANDATORY = 0 AND LINE_ENDSCAN_STATUS.PK_ID_PROCESS = 0)) AND 
                                            VDH.IS_CLOSED = 1 AND VDH.UPDATE_DATE <= ISNULL((SELECT TOP 1 NEXT_SCAN_DATE FROM #TMP_R0_VEHICLE_DATA WHERE DOKVALUE = VDH.PK_ID_VEHICLE ORDER BY NEXT_SCAN_DATE DESC),  GETDATE()) AND 
                                            VDH.IS_REOCCURED = 0 AND VDH.REINSPECTION_DECISION <> 'Not a Defect' AND  VDH.REINSPECTION_DECISION IS NOT NULL AND OFFLINE_LENDSCAN_STATUS.SCANNED_DATE IS NULL AND
                                            SUBSTRING(VDH.DEFECT_NO,1,2) <> 'OF' AND SH.PK_ID_DIVISION=" + ip.DivisionId+ @"

                                            UNION

                                            SELECT DISTINCT VDH.PK_ID FROM #TMP_R0_VEH_DEFECT_H VDH
                                            JOIN TB_R0_VEH_PR_SCAN_HIST SH ON SH.PK_ID_VEHICLE = VDH.PK_ID_VEHICLE
                                            LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
                                            JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
                                            OUTER APPLY(
                                            SELECT TOP 1 PK_ID_PROCESS FROM TB_R0_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND SCANNED_DATE > VDH.CREATED_DATE AND PK_ID_DIVISION="+ip.DivisionId+ @" ORDER BY PK_ID ASC
                                            )LINE_ENDSCAN_STATUS
                                            OUTER APPLY(
                                            SELECT TOP 1 SCANNED_DATE FROM #TMP_OFFLINE_SCAN WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND SCANNED_DATE > VDH.CREATED_DATE AND SCANNED_DATE < VDH.UPDATE_DATE 
                                            ORDER BY PK_ID ASC
                                            )OFFLINE_LENDSCAN_STATUS
                                            WHERE SH.PK_ID_VEHICLE IN (SELECT DOKVALUE FROM #TMP_R0_VEHICLE_DATA) AND VDH.IS_REOCCURED = 0 AND SH.PK_ID_DIVISION="+ip.DivisionId+ @" AND 
                                            ((SELECT TOP 1 NEXT_SCAN_LINE FROM #TMP_R0_VEHICLE_DATA WHERE DOKVALUE = VDH.PK_ID_VEHICLE ORDER BY NEXT_SCAN_LINE DESC) = @KakuLineid OR (SELECT TOP 1 NEXT_SCAN_LINE FROM #TMP_R0_VEHICLE_DATA WHERE DOKVALUE = VDH.PK_ID_VEHICLE ORDER BY NEXT_SCAN_LINE DESC) IS NULL) AND 
                                            VDH.DECLARATION_TYPE IN(1,2,3,4) AND VDH.IS_CLOSED = 1 AND ((SH.PK_ID_PROCESS = 0 AND PM.PK_ID_LINE = SH.PK_ID_LINE)  OR (LM.IS_MANDATORY = 0 AND LINE_ENDSCAN_STATUS.PK_ID_PROCESS = 0)) AND 
                                            VDH.UPDATE_DATE <= ISNULL((SELECT TOP 1 NEXT_SCAN_AFTER_KAKU_DATE FROM #TMP_R0_VEHICLE_DATA WHERE DOKVALUE = VDH.PK_ID_VEHICLE ORDER BY NEXT_SCAN_AFTER_KAKU_DATE DESC),GETDATE()) AND 
                                            VDH.REINSPECTION_DECISION <> 'Not a Defect' AND VDH.REINSPECTION_DECISION IS NOT NULL AND OFFLINE_LENDSCAN_STATUS.SCANNED_DATE IS NULL AND
                                            SUBSTRING(VDH.DEFECT_NO,1,2) <> 'OF' 
                                            )TMP_ONLINE_CONFIRMED
                                            ---------------------------------------------------------------------------------------------------------------------------------------

                                            SELECT *
                                            INTO #TMP_R0_TOTAL_DPV
                                            FROM (
                                                SELECT PK_ID ,DPVSTATUS FROM #TMP_R0_ONLINE_CONFIRMED
                                                UNION
                                                SELECT PK_ID, 'OFFLINE' DPVSTATUS FROM #TMP_R0_TOTAL_DEFECTS TD
                                                WHERE TD.PK_ID NOT IN (SELECT PK_ID FROM #TMP_R0_ONLINE_CONFIRMED)
                                            ) AS Combined;

                                            ----------------------------------------------------------------------------------------------------------------------------------------
                                            
                                            SELECT VED.DOKVALUE PK_ID_VEHICLE , TVDH.PK_ID PK_ID_DEFECT_H ,
                                            SUBSTRING(TVDH.DEFECT_NO,1,2) DEFECT_LINE, VEDH.DPVSTATUS, LM.PK_ID  PK_ID_LINE,
                                            DEFECT_STATUS.PK_ID_RESP_SHOP ,
                                            TVDH.PK_ID_DEFECT_RANK AS PK_ID_RANK,
                                            TVDH.DECLARATION_TYPE ,VED.N0_DATE, VED.R0_DATE ,
                                            TVDH.CREATED_DATE DEFECT_CREATED_DATE, VED.FINAL_LINE_SCAN_DATE, VED.NEXT_SCAN_AFTER_FINAL_PK_ID_LINE, VED.NEXT_SCAN_AFTER_FINAL_SCANNED_DATE,
                                            VED.NEXT_SCAN_AFTER_KAKU_SCANNED_DATE
                                            FROM TB_R0_VEH_DEFECT_H  TVDH 
                                            LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = TVDH.PK_ID_PROCESS
                                            LEFT JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
                                            LEFT JOIN #TMP_R0_VEHICLE_DATA VED ON VED.DOKVALUE = TVDH.PK_ID_VEHICLE
                                            LEFT JOIN #TMP_R0_TOTAL_DPV VEDH ON VEDH.PK_ID = TVDH.PK_ID
                                            OUTER APPLY(
                                            SELECT TOP 1 VDD.PK_ID_RESP_SHOP , VDD.PK_ID_RANK FROM TB_R0_VEH_DEFECT_D VDD
                                            WHERE VDD.PK_ID_VEH_DEFECT = TVDH.PK_ID ORDER BY VDD.PK_ID DESC
                                            )DEFECT_STATUS
                                            WHERE TVDH.PK_ID IN (SELECT PK_ID FROM #TMP_R0_TOTAL_DPV) and  VED.GALC_RO_DATE >  CAST(CAST(GETDATE() AS DATE) AS DATETIME) + CAST('00:00:00' AS DATETIME) AND TVDH.PK_ID_DIVISION=" + ip.DivisionId+ @" 
                                            ";

            if (ip.DPVType != "ALL")
            {
                sqlQueryForPresentVehR0 = sqlQueryForPresentVehR0 + " and DPVSTATUS = '" + ip.DPVType.ToUpper() + "'";
            }
            if (ip.modelID != "ALL")
            {
                sqlQueryForPresentVehR0 = sqlQueryForPresentVehR0 + " and PK_ID_MODEL = " + ip.modelID;
            }
            if (ip.issueType != "ALL")
            {
                sqlQueryForPresentVehR0 = sqlQueryForPresentVehR0 + " and DECLARATION_TYPE in (" + ip.issueType + ")";
            }

            sqlQueryForPresentVehR0 = sqlQueryForPresentVehR0 + @" 
            ----------------------------------------------------------------------------------------------------------------------------------------
                                            DROP TABLE #TMP_R0_VEHICLE_DATA
                                            DROP TABLE #TMP_R0_VEH_DEFECT_H
                                            DROP TABLE #TMP_R0_TOTAL_DEFECTS
                                            DROP TABLE #TMP_R0_ONLINE_CONFIRMED
                                            DROP TABLE #TMP_R0_TOTAL_DPV
                                            DROP TABLE #TMP_OFFLINE_SCAN
                                            ";

            rc = dbc.ExecuteSql(ref errorMessage, sqlQueryForPresentVehR0, ref tmpPresentVehR0);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            List<TB_R_VEHICLE_DETAILS> tmpPresentVehListR0 = new List<TB_R_VEHICLE_DETAILS>();
            if (tmpPresentVehR0.Rows != null && tmpPresentVehR0.Rows.Count > 0)
            {
                foreach (DataRow row in tmpPresentVehR0.Rows)
                {
                    TB_R_VEHICLE_DETAILS tmp = new TB_R_VEHICLE_DETAILS();
                    tmp.PK_ID_VEHICLE = Convert.ToInt64(row["PK_ID_VEHICLE"]);
                    tmp.PK_ID_DEFECT_H = Convert.ToInt64(row["PK_ID_DEFECT_H"]);
                    tmp.DEFECT_LINE = row["DEFECT_LINE"].ToString();
                    tmp.DPVSTATUS = row["DPVSTATUS"].ToString();
                    tmp.PK_ID_LINE = Convert.ToInt64(row["PK_ID_LINE"]);
                    tmp.PK_ID_SHOP = Convert.ToInt64(row["PK_ID_RESP_SHOP"]);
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
                    tmpPresentVehListR0.Add(tmp);
                }
            }

            if (tmpPresentVehListR0.Count > 0)
            {
                tmpVehDefectDetails.AddRange(tmpPresentVehListR0);
            }


            DataTable tmpPresentVehExp = new DataTable();
            string sqlQueryForPresentVehExp = @"/*DECLARE @KakuLineid int = 10
                                                DECLARE @finalLineid int = 17
                                                DECLARE @csInspection int = 3*/
                                                DECLARE @KakuLineid int = " + _kakuInspectionValue + @"
                                               DECLARE @finalLineid int = " + _ppoInspectionValue + @"
                                               DECLARE @csInspection int = " + _csInspectionValue + @"
                                                DECLARE @repairOfflineId int =" + _repairOfflineId + @"

                                                SELECT RV.PK_ID DOKVALUE,FINAL_LINE_SCAN_DTLS.SCANNED_DATE  FINAL_LINE_SCAN_DATE,
                                                NEXT_SCAN_DTLS.SCANNED_DATE NEXT_SCAN_DATE ,NEXT_SCAN_DTLS.PK_ID_LINE NEXT_SCAN_LINE ,
                                                NEXT_SCAN_AFTER_KAKU_DTLS.SCANNED_DATE  NEXT_SCAN_AFTER_KAKU_DATE , NEXT_SCAN_AFTER_KAKU_DTLS.PK_ID_LINE NEXT_SCAN_AFTER_KAKU_LINE,
                                                RV.CREATED_DATE N0_DATE , RV.GALC_RO_DATE R0_DATE ,
                                                NEXT_SCAN_DTLS.PK_ID_LINE NEXT_SCAN_AFTER_FINAL_PK_ID_LINE,NEXT_SCAN_DTLS.SCANNED_DATE NEXT_SCAN_AFTER_FINAL_SCANNED_DATE,
                                                NEXT_SCAN_AFTER_KAKU_DTLS.SCANNED_DATE as NEXT_SCAN_AFTER_KAKU_SCANNED_DATE,SM.PK_ID_MODEL
                                                INTO #TMP_R_VEHICLE_DATA FROM TB_R_VEHICLE RV
                                            LEFT JOIN TB_M_KATASHIKI_MASTER KM on replace(KM.KATASHIKI_CD,'-','')  = replace(RV.MODEL_CD,'-','')
                                            LEFT JOIN TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = RV.SUFFIX_CD  and SM.PK_ID_KATASHIKI = KM.PK_ID
                                                OUTER APPLY(
                                                SELECT TOP 1 SCANNED_DATE FROM TB_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = RV.PK_ID AND PK_ID_LINE = @finalLineid AND PK_ID_PROCESS = 0 AND VEHICLE_ENTRY = 1 AND PK_ID_DIVISION="+ip.DivisionId+ @" ORDER BY PK_ID ASC
                                                )
                                                FINAL_LINE_SCAN_DTLS
                                                OUTER APPLY(
                                                SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM TB_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = RV.PK_ID AND PK_ID_LINE <> @finalLineid AND 
                                                SCANNED_DATE > FINAL_LINE_SCAN_DTLS.SCANNED_DATE AND PK_ID_DIVISION="+ip.DivisionId+ @" ORDER BY PK_ID ASC
                                                )
                                                NEXT_SCAN_DTLS
                                                OUTER APPLY(
                                                SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM TB_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = RV.PK_ID AND PK_ID_LINE <> @KakuLineid  AND  
                                                SCANNED_DATE > NEXT_SCAN_DTLS.SCANNED_DATE AND PK_ID_DIVISION="+ip.DivisionId+ @" ORDER BY PK_ID ASC
                                                )
                                                NEXT_SCAN_AFTER_KAKU_DTLS
 
                                                -------------------------------------------------------------------------------------------------------------------------------------
                                                SELECT * INTO #TMP_OFFLINE_SCAN FROM TB_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE IN (SELECT DOKVALUE FROM #TMP_R_VEHICLE_DATA) AND PK_ID_LINE = @repairOfflineId AND PK_ID_DIVISION="+ip.DivisionId+ @"
                                                -------------------------------------------------------------------------------------------------------------------------------------

                                                SELECT PK_ID,PK_ID_PROCESS,PK_ID_VEHICLE,PK_ID_DEFECT_RANK,IS_CLOSED,DEFECT_NO,
                                                DECLARATION_TYPE,IS_REOCCURED,CREATED_DATE,UPDATE_DATE,DEFECT_STATUS.REINSPECTION_DECISION,
                                                DEFECT_STATUS.PK_ID_RESP_SHOP INTO #TMP_R_VEH_DEFECT_H 
                                                FROM TB_R_VEH_DEFECT_H VDH
                                                OUTER APPLY(
                                                SELECT TOP 1 REINSPECTION_DECISION,PK_ID_RESP_SHOP FROM TB_R_VEH_DEFECT_D WHERE PK_ID_VEH_DEFECT = VDH.PK_ID ORDER BY PK_ID DESC
                                                )DEFECT_STATUS
                                                WHERE PK_ID_VEHICLE IN(SELECT DOKVALUE FROM #TMP_R_VEHICLE_DATA) and DEFECT_NO  like '" + defectCodeWildcard + @"' AND VDH.PK_ID_DIVISION="+ip.DivisionId+ @"

                                                --------------------------------------------------------------------------------------------------------------------------------------

                                                SELECT DISTINCT VDH.PK_ID INTO #TMP_R_TOTAL_DEFECTS FROM #TMP_R_VEH_DEFECT_H VDH
                                                JOIN TB_R_VEH_PR_SCAN_HIST SH ON SH.PK_ID_VEHICLE = VDH.PK_ID_VEHICLE
                                                LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
                                                JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
                                                OUTER APPLY(
                                                SELECT TOP 1 PK_ID_PROCESS FROM TB_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND SCANNED_DATE > VDH.CREATED_DATE AND PK_ID_DIVISION="+ip.DivisionId+ @" ORDER BY PK_ID ASC
                                                )LINE_ENDSCAN_STATUS
                                                WHERE SH.PK_ID_VEHICLE IN (SELECT DOKVALUE FROM #TMP_R_VEHICLE_DATA) AND ((SH.PK_ID_PROCESS = 0 AND PM.PK_ID_LINE = SH.PK_ID_LINE)  OR (LM.IS_MANDATORY = 0 AND LINE_ENDSCAN_STATUS.PK_ID_PROCESS = 0)) AND
                                                VDH.DECLARATION_TYPE IN(1,2,3,4) AND VDH.IS_REOCCURED = 0 AND VDH.REINSPECTION_DECISION <> 'Not a Defect' AND VDH.REINSPECTION_DECISION IS NOT NULL AND SH.PK_ID_DIVISION="+ip.DivisionId+ @"
                                                --------------------------------------------------------------------------------------------------------------------------------------

                                                SELECT DISTINCT PK_ID , 'ONLINE' DPVSTATUS INTO #TMP_R_ONLINE_CONFIRMED  FROM (
                                                SELECT DISTINCT VDH.PK_ID FROM #TMP_R_VEH_DEFECT_H VDH
                                                JOIN TB_R_VEH_PR_SCAN_HIST SH ON SH.PK_ID_VEHICLE = VDH.PK_ID_VEHICLE
                                                LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
                                                JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
                                                OUTER APPLY(
                                                SELECT TOP 1 PK_ID_PROCESS FROM TB_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND SCANNED_DATE > VDH.CREATED_DATE AND PK_ID_DIVISION="+ip.DivisionId+ @" ORDER BY PK_ID ASC
                                                )LINE_ENDSCAN_STATUS
                                                OUTER APPLY(
                                                SELECT TOP 1 SCANNED_DATE FROM #TMP_OFFLINE_SCAN WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND SCANNED_DATE > VDH.CREATED_DATE AND SCANNED_DATE < VDH.UPDATE_DATE 
                                                ORDER BY PK_ID ASC
                                                )OFFLINE_LENDSCAN_STATUS
                                                WHERE SH.PK_ID_VEHICLE IN (SELECT DOKVALUE FROM #TMP_R_VEHICLE_DATA)  AND
                                                VDH.DECLARATION_TYPE IN(1,2,3,4) AND ((SH.PK_ID_PROCESS = 0 AND PM.PK_ID_LINE = SH.PK_ID_LINE)  OR (LM.IS_MANDATORY = 0 AND LINE_ENDSCAN_STATUS.PK_ID_PROCESS = 0)) AND 
                                                VDH.IS_CLOSED = 1 AND VDH.UPDATE_DATE <= ISNULL((SELECT TOP 1 FINAL_LINE_SCAN_DATE FROM #TMP_R_VEHICLE_DATA WHERE DOKVALUE = VDH.PK_ID_VEHICLE ORDER BY FINAL_LINE_SCAN_DATE DESC),  GETDATE()) AND 
                                                VDH.IS_REOCCURED = 0 AND VDH.REINSPECTION_DECISION <> 'Not a Defect' AND  VDH.REINSPECTION_DECISION IS NOT NULL AND SH.PK_ID_DIVISION=" + ip.DivisionId+ @" 
                                                AND OFFLINE_LENDSCAN_STATUS.SCANNED_DATE IS NULL AND
                                                SUBSTRING(VDH.DEFECT_NO,1,2) <> 'OF'

                                                union

                                                SELECT DISTINCT VDH.PK_ID FROM #TMP_R_VEH_DEFECT_H VDH
                                                JOIN TB_R_VEH_PR_SCAN_HIST SH ON SH.PK_ID_VEHICLE = VDH.PK_ID_VEHICLE
                                                LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
                                                JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
                                                OUTER APPLY(
                                                SELECT TOP 1 PK_ID_PROCESS FROM TB_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND SCANNED_DATE > VDH.CREATED_DATE AND PK_ID_DIVISION="+ip.DivisionId+ @" ORDER BY PK_ID ASC
                                                )LINE_ENDSCAN_STATUS
                                                OUTER APPLY(
                                                SELECT TOP 1 SCANNED_DATE FROM #TMP_OFFLINE_SCAN WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND SCANNED_DATE > VDH.CREATED_DATE AND SCANNED_DATE < VDH.UPDATE_DATE 
                                                ORDER BY PK_ID ASC
                                                )OFFLINE_LENDSCAN_STATUS
                                                WHERE SH.PK_ID_VEHICLE IN (SELECT DOKVALUE FROM #TMP_R_VEHICLE_DATA)  AND
                                                VDH.DECLARATION_TYPE IN(1,2,3,4) AND ((SH.PK_ID_PROCESS = 0 AND PM.PK_ID_LINE = SH.PK_ID_LINE)  OR (LM.IS_MANDATORY = 0 AND LINE_ENDSCAN_STATUS.PK_ID_PROCESS = 0)) AND 
                                                VDH.IS_CLOSED = 1 AND VDH.UPDATE_DATE <= ISNULL((SELECT TOP 1 NEXT_SCAN_DATE FROM #TMP_R_VEHICLE_DATA WHERE DOKVALUE = VDH.PK_ID_VEHICLE ORDER BY NEXT_SCAN_DATE DESC),  GETDATE()) AND 
                                                VDH.IS_REOCCURED = 0 AND VDH.REINSPECTION_DECISION <> 'Not a Defect' AND  VDH.REINSPECTION_DECISION IS NOT NULL AND SH.PK_ID_DIVISION=" + ip.DivisionId+ @" 
                                                AND OFFLINE_LENDSCAN_STATUS.SCANNED_DATE IS NULL AND
                                                SUBSTRING(VDH.DEFECT_NO,1,2) <> 'OF'

                                                UNION

                                                SELECT DISTINCT VDH.PK_ID FROM #TMP_R_VEH_DEFECT_H VDH
                                                JOIN TB_R_VEH_PR_SCAN_HIST SH ON SH.PK_ID_VEHICLE = VDH.PK_ID_VEHICLE
                                                LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
                                                JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
                                                OUTER APPLY(
                                                SELECT TOP 1 PK_ID_PROCESS FROM TB_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND SCANNED_DATE > VDH.CREATED_DATE AND SH.PK_ID_DIVISION="+ip.DivisionId+ @"  ORDER BY PK_ID ASC
                                                )LINE_ENDSCAN_STATUS
                                                OUTER APPLY(
                                                SELECT TOP 1 SCANNED_DATE FROM #TMP_OFFLINE_SCAN WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND SCANNED_DATE > VDH.CREATED_DATE AND SCANNED_DATE < VDH.UPDATE_DATE 
                                                ORDER BY PK_ID ASC
                                                )OFFLINE_LENDSCAN_STATUS
                                                WHERE SH.PK_ID_VEHICLE IN (SELECT DOKVALUE FROM #TMP_R_VEHICLE_DATA) AND VDH.IS_REOCCURED = 0 AND SH.PK_ID_DIVISION="+ip.DivisionId+ @" AND 
                                                ((SELECT TOP 1 NEXT_SCAN_LINE FROM #TMP_R_VEHICLE_DATA WHERE DOKVALUE = VDH.PK_ID_VEHICLE ORDER BY NEXT_SCAN_LINE DESC) = @KakuLineid OR (SELECT TOP 1 NEXT_SCAN_LINE FROM #TMP_R_VEHICLE_DATA WHERE DOKVALUE = VDH.PK_ID_VEHICLE ORDER BY NEXT_SCAN_LINE DESC) IS NULL) AND 
                                                VDH.DECLARATION_TYPE IN(1,2,3,4) AND VDH.IS_CLOSED = 1 AND ((SH.PK_ID_PROCESS = 0 AND PM.PK_ID_LINE = SH.PK_ID_LINE)  OR (LM.IS_MANDATORY = 0 AND LINE_ENDSCAN_STATUS.PK_ID_PROCESS = 0)) AND 
                                                VDH.UPDATE_DATE <= ISNULL((SELECT TOP 1 NEXT_SCAN_AFTER_KAKU_DATE FROM #TMP_R_VEHICLE_DATA WHERE DOKVALUE = VDH.PK_ID_VEHICLE ORDER BY NEXT_SCAN_AFTER_KAKU_DATE DESC),GETDATE()) AND 
                                                VDH.REINSPECTION_DECISION <> 'Not a Defect' AND VDH.REINSPECTION_DECISION IS NOT NULL
                                                AND OFFLINE_LENDSCAN_STATUS.SCANNED_DATE IS NULL AND
                                                SUBSTRING(VDH.DEFECT_NO,1,2) <> 'OF'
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
                                                SUBSTRING(TVDH.DEFECT_NO,1,2) DEFECT_LINE, VEDH.DPVSTATUS, LM.PK_ID  PK_ID_LINE,
                                                DEFECT_STATUS.PK_ID_RESP_SHOP ,
                                                TVDH.PK_ID_DEFECT_RANK AS PK_ID_RANK,
                                                TVDH.DECLARATION_TYPE ,VED.N0_DATE, VED.R0_DATE ,
                                                TVDH.CREATED_DATE DEFECT_CREATED_DATE, VED.FINAL_LINE_SCAN_DATE, VED.NEXT_SCAN_AFTER_FINAL_PK_ID_LINE, VED.NEXT_SCAN_AFTER_FINAL_SCANNED_DATE,
                                                VED.NEXT_SCAN_AFTER_KAKU_SCANNED_DATE
                                                FROM TB_R_VEH_DEFECT_H  TVDH 
                                                LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = TVDH.PK_ID_PROCESS
                                                LEFT JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
                                                LEFT JOIN #TMP_R_VEHICLE_DATA VED ON VED.DOKVALUE = TVDH.PK_ID_VEHICLE
                                                LEFT JOIN #TMP_R_TOTAL_DPV VEDH ON VEDH.PK_ID = TVDH.PK_ID
                                                OUTER APPLY(
                                                SELECT TOP 1 VDD.PK_ID_RESP_SHOP , VDD.PK_ID_RANK FROM TB_R_VEH_DEFECT_D VDD
                                                WHERE VDD.PK_ID_VEH_DEFECT = TVDH.PK_ID ORDER BY VDD.PK_ID DESC
                                                )DEFECT_STATUS
                                                WHERE TVDH.PK_ID IN (SELECT PK_ID FROM #TMP_R_TOTAL_DPV) AND TVDH.PK_ID_DIVISION=" + ip.DivisionId+@"  ";

            if (ip.DPVType != "ALL")
            {
                sqlQueryForPresentVehExp = sqlQueryForPresentVehExp + " and DPVSTATUS = '" + ip.DPVType.ToUpper() + "'";
            }
            if (ip.modelID != "ALL")
            {
                sqlQueryForPresentVehExp = sqlQueryForPresentVehExp + " and PK_ID_MODEL = " + ip.modelID;
            }
            if (ip.issueType != "ALL")
            {
                sqlQueryForPresentVehExp = sqlQueryForPresentVehExp + " and DECLARATION_TYPE in (" + ip.issueType + ")";
            }

            sqlQueryForPresentVehExp = sqlQueryForPresentVehExp + @" 
            ----------------------------------------------------------------------------------------------------------------------------------------
                                            DROP TABLE #TMP_R_VEHICLE_DATA
                                            DROP TABLE #TMP_R_VEH_DEFECT_H
                                            DROP TABLE #TMP_R_TOTAL_DEFECTS
                                            DROP TABLE #TMP_R_ONLINE_CONFIRMED
                                            DROP TABLE #TMP_R_TOTAL_DPV
                                            DROP TABLE #TMP_OFFLINE_SCAN
                                            ";

            rc = dbc.ExecuteSql(ref errorMessage, sqlQueryForPresentVehExp, ref tmpPresentVehExp);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            List<TB_R_VEHICLE_DETAILS> tmpPresentVehListExp = new List<TB_R_VEHICLE_DETAILS>();
            if (tmpPresentVehExp.Rows != null && tmpPresentVehExp.Rows.Count > 0)
            {
                foreach (DataRow row in tmpPresentVehExp.Rows)
                {
                    TB_R_VEHICLE_DETAILS tmp = new TB_R_VEHICLE_DETAILS();
                    tmp.PK_ID_VEHICLE = Convert.ToInt64(row["PK_ID_VEHICLE"]);
                    tmp.PK_ID_DEFECT_H = Convert.ToInt64(row["PK_ID_DEFECT_H"]);
                    tmp.DEFECT_LINE = row["DEFECT_LINE"].ToString();
                    tmp.DPVSTATUS = row["DPVSTATUS"].ToString();
                    tmp.PK_ID_LINE = Convert.ToInt64(row["PK_ID_LINE"]);
                    tmp.PK_ID_SHOP = Convert.ToInt64(row["PK_ID_RESP_SHOP"]);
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
                    tmpPresentVehListExp.Add(tmp);
                }
            }

            if (tmpPresentVehList.Count > 0)
            {
                tmpVehDefectDetails.AddRange(tmpPresentVehListExp);
            }

            DataTable tmpPresentVehExpR0 = new DataTable();
            string sqlQueryForPresentVehExpR0 = @"/*DECLARE @KakuLineid int = 10
                                                DECLARE @finalLineid int = 17
                                                DECLARE @csInspection int = 3*/
                                                DECLARE @KakuLineid int = " + _kakuInspectionValue + @"
                                               DECLARE @finalLineid int = " + _ppoInspectionValue + @"
                                               DECLARE @csInspection int = " + _csInspectionValue + @"
                                                DECLARE @repairOfflineId int =" + _repairOfflineId + @"

                                                   SELECT RV.PK_ID DOKVALUE,FINAL_LINE_SCAN_DTLS.SCANNED_DATE  FINAL_LINE_SCAN_DATE,
                                                    NEXT_SCAN_DTLS.SCANNED_DATE NEXT_SCAN_DATE ,NEXT_SCAN_DTLS.PK_ID_LINE NEXT_SCAN_LINE ,
                                                    NEXT_SCAN_AFTER_KAKU_DTLS.SCANNED_DATE  NEXT_SCAN_AFTER_KAKU_DATE , NEXT_SCAN_AFTER_KAKU_DTLS.PK_ID_LINE NEXT_SCAN_AFTER_KAKU_LINE,
                                                    RV.CREATED_DATE N0_DATE , RV.GALC_RO_DATE R0_DATE ,
                                                    NEXT_SCAN_DTLS.PK_ID_LINE NEXT_SCAN_AFTER_FINAL_PK_ID_LINE,NEXT_SCAN_DTLS.SCANNED_DATE NEXT_SCAN_AFTER_FINAL_SCANNED_DATE,
                                                    NEXT_SCAN_AFTER_KAKU_DTLS.SCANNED_DATE as NEXT_SCAN_AFTER_KAKU_SCANNED_DATE,SM.PK_ID_MODEL,RV.GALC_RO_DATE
                                                    INTO #TMP_R0_VEHICLE_DATA FROM TB_R0_VEHICLE RV
                                            LEFT JOIN TB_M_KATASHIKI_MASTER KM on replace(KM.KATASHIKI_CD,'-','')  = replace(RV.MODEL_CD,'-','')
                                            LEFT JOIN TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = RV.SUFFIX_CD  and SM.PK_ID_KATASHIKI = KM.PK_ID
                                                    OUTER APPLY(
                                                    SELECT TOP 1 SCANNED_DATE FROM TB_R0_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = RV.PK_ID AND PK_ID_LINE = @finalLineid AND PK_ID_PROCESS = 0 AND VEHICLE_ENTRY = 1 AND PK_ID_DIVISION="+ip.DivisionId+ @" ORDER BY PK_ID ASC
                                                    )
                                                    FINAL_LINE_SCAN_DTLS
                                                    OUTER APPLY(
                                                    SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM TB_R0_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = RV.PK_ID AND PK_ID_LINE <> @finalLineid AND 
                                                    SCANNED_DATE > FINAL_LINE_SCAN_DTLS.SCANNED_DATE AND PK_ID_DIVISION="+ip.DivisionId+ @" ORDER BY PK_ID ASC
                                                    )
                                                    NEXT_SCAN_DTLS
                                                    OUTER APPLY(
                                                    SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM TB_R0_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = RV.PK_ID AND PK_ID_LINE <> @KakuLineid  AND  
                                                    SCANNED_DATE > NEXT_SCAN_DTLS.SCANNED_DATE AND PK_ID_DIVISION="+ip.DivisionId+ @" ORDER BY PK_ID ASC
                                                    )
                                                    NEXT_SCAN_AFTER_KAKU_DTLS
                                                    WHERE RV.GALC_RO_DATE >  CAST(CAST(GETDATE() AS DATE) AS DATETIME) + CAST('00:00:00' AS DATETIME)
                                                    -------------------------------------------------------------------------------------------------------------------------------------
                                                    SELECT * INTO #TMP_OFFLINE_SCAN FROM TB_R0_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE IN (SELECT DOKVALUE FROM #TMP_R0_VEHICLE_DATA) AND PK_ID_LINE = @repairOfflineId AND PK_ID_DIVISION="+ip.DivisionId+ @"
                                                    -------------------------------------------------------------------------------------------------------------------------------------
                                                    SELECT PK_ID,PK_ID_PROCESS,PK_ID_VEHICLE,PK_ID_DEFECT_RANK,IS_CLOSED,DEFECT_NO,
                                                    DECLARATION_TYPE,IS_REOCCURED,CREATED_DATE,UPDATE_DATE,DEFECT_STATUS.REINSPECTION_DECISION,
                                                    DEFECT_STATUS.PK_ID_RESP_SHOP INTO #TMP_R0_VEH_DEFECT_H 
                                                    FROM TB_R0_VEH_DEFECT_H VDH
                                                    OUTER APPLY(
		                                                    SELECT TOP 1 REINSPECTION_DECISION,PK_ID_RESP_SHOP FROM TB_R0_VEH_DEFECT_D WHERE PK_ID_VEH_DEFECT = VDH.PK_ID ORDER BY PK_ID DESC
                                                    )DEFECT_STATUS
                                                    WHERE PK_ID_VEHICLE IN(SELECT DOKVALUE FROM #TMP_R0_VEHICLE_DATA) and DEFECT_NO like '" + defectCodeWildcard + @" AND VDH.PK_ID_DIVISION="+ip.DivisionId+ @" '

                                                    --------------------------------------------------------------------------------------------------------------------------------------

                                                    SELECT DISTINCT VDH.PK_ID INTO #TMP_R0_TOTAL_DEFECTS FROM #TMP_R0_VEH_DEFECT_H VDH
                                                    JOIN TB_R0_VEH_PR_SCAN_HIST SH ON SH.PK_ID_VEHICLE = VDH.PK_ID_VEHICLE
                                                    LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
                                                    JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
                                                    OUTER APPLY(
                                                    SELECT TOP 1 PK_ID_PROCESS FROM TB_R0_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND SCANNED_DATE > VDH.CREATED_DATE ORDER BY PK_ID ASC
                                                    )LINE_ENDSCAN_STATUS
                                                    WHERE SH.PK_ID_VEHICLE IN (SELECT DOKVALUE FROM #TMP_R0_VEHICLE_DATA) AND ((SH.PK_ID_PROCESS = 0 AND PM.PK_ID_LINE = SH.PK_ID_LINE)  OR (LM.IS_MANDATORY = 0 AND LINE_ENDSCAN_STATUS.PK_ID_PROCESS = 0)) AND
                                                    VDH.DECLARATION_TYPE IN(1,2,3,4) AND VDH.IS_REOCCURED = 0 AND VDH.REINSPECTION_DECISION <> 'Not a Defect' AND VDH.REINSPECTION_DECISION IS NOT NULL AND SH.PK_ID_DIVISION="+ip.DivisionId+ @"

                                                    --------------------------------------------------------------------------------------------------------------------------------------

                                                    SELECT DISTINCT PK_ID , 'ONLINE' DPVSTATUS INTO #TMP_R0_ONLINE_CONFIRMED  FROM (
                                                    SELECT DISTINCT VDH.PK_ID FROM #TMP_R0_VEH_DEFECT_H VDH
                                                    JOIN TB_R0_VEH_PR_SCAN_HIST SH ON SH.PK_ID_VEHICLE = VDH.PK_ID_VEHICLE
                                                    LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
                                                    JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
                                                    OUTER APPLY(
                                                    SELECT TOP 1 PK_ID_PROCESS FROM TB_R0_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND SCANNED_DATE > VDH.CREATED_DATE AND PK_ID_DIVISION="+ip.DivisionId+ @" ORDER BY PK_ID ASC
                                                    )LINE_ENDSCAN_STATUS
                                                    OUTER APPLY(
                                                    SELECT TOP 1 SCANNED_DATE FROM #TMP_OFFLINE_SCAN WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND SCANNED_DATE > VDH.CREATED_DATE AND SCANNED_DATE < VDH.UPDATE_DATE 
                                                    ORDER BY PK_ID ASC
                                                    )OFFLINE_LENDSCAN_STATUS
                                                    WHERE SH.PK_ID_VEHICLE IN (SELECT DOKVALUE FROM #TMP_R0_VEHICLE_DATA)  AND
                                                    VDH.DECLARATION_TYPE IN(1,2,3,4) AND ((SH.PK_ID_PROCESS = 0 AND PM.PK_ID_LINE = SH.PK_ID_LINE)  OR (LM.IS_MANDATORY = 0 AND LINE_ENDSCAN_STATUS.PK_ID_PROCESS = 0)) AND 
                                                    VDH.IS_CLOSED = 1 AND VDH.UPDATE_DATE <= ISNULL((SELECT TOP 1 FINAL_LINE_SCAN_DATE FROM #TMP_R0_VEHICLE_DATA WHERE DOKVALUE = VDH.PK_ID_VEHICLE ORDER BY FINAL_LINE_SCAN_DATE DESC),  GETDATE()) AND 
                                                    VDH.IS_REOCCURED = 0 AND VDH.REINSPECTION_DECISION <> 'Not a Defect' AND  VDH.REINSPECTION_DECISION IS NOT NULL 
                                                    AND OFFLINE_LENDSCAN_STATUS.SCANNED_DATE IS NULL AND
                                                    SUBSTRING(VDH.DEFECT_NO,1,2) <> 'OF' AND SH.PK_ID_DIVISION=" + ip.DivisionId+ @"

                                                    union

                                                    SELECT DISTINCT VDH.PK_ID FROM #TMP_R0_VEH_DEFECT_H VDH
                                                    JOIN TB_R0_VEH_PR_SCAN_HIST SH ON SH.PK_ID_VEHICLE = VDH.PK_ID_VEHICLE
                                                    LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
                                                    JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
                                                    OUTER APPLY(
                                                    SELECT TOP 1 PK_ID_PROCESS FROM TB_R0_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND SCANNED_DATE > VDH.CREATED_DATE AND PK_ID_DIVISION="+ip.DivisionId+ @" ORDER BY PK_ID ASC
                                                    )LINE_ENDSCAN_STATUS
                                                    OUTER APPLY(
                                                    SELECT TOP 1 SCANNED_DATE FROM #TMP_OFFLINE_SCAN WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND SCANNED_DATE > VDH.CREATED_DATE AND SCANNED_DATE < VDH.UPDATE_DATE 
                                                    ORDER BY PK_ID ASC
                                                    )OFFLINE_LENDSCAN_STATUS
                                                    WHERE SH.PK_ID_VEHICLE IN (SELECT DOKVALUE FROM #TMP_R0_VEHICLE_DATA)  AND
                                                    VDH.DECLARATION_TYPE IN(1,2,3,4) AND ((SH.PK_ID_PROCESS = 0 AND PM.PK_ID_LINE = SH.PK_ID_LINE)  OR (LM.IS_MANDATORY = 0 AND LINE_ENDSCAN_STATUS.PK_ID_PROCESS = 0)) AND 
                                                    VDH.IS_CLOSED = 1 AND VDH.UPDATE_DATE <= ISNULL((SELECT TOP 1 NEXT_SCAN_DATE FROM #TMP_R0_VEHICLE_DATA WHERE DOKVALUE = VDH.PK_ID_VEHICLE ORDER BY NEXT_SCAN_DATE DESC),  GETDATE()) AND 
                                                    VDH.IS_REOCCURED = 0 AND VDH.REINSPECTION_DECISION <> 'Not a Defect' AND  VDH.REINSPECTION_DECISION IS NOT NULL 
                                                    AND OFFLINE_LENDSCAN_STATUS.SCANNED_DATE IS NULL AND
                                                    SUBSTRING(VDH.DEFECT_NO,1,2) <> 'OF' AND SH.PK_ID_DIVISION=" + ip.DivisionId+ @"

                                                    UNION

                                                    SELECT DISTINCT VDH.PK_ID FROM #TMP_R0_VEH_DEFECT_H VDH
                                                    JOIN TB_R0_VEH_PR_SCAN_HIST SH ON SH.PK_ID_VEHICLE = VDH.PK_ID_VEHICLE
                                                    LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
                                                    JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
                                                    OUTER APPLY(
                                                    SELECT TOP 1 PK_ID_PROCESS FROM TB_R0_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND SCANNED_DATE > VDH.CREATED_DATE AND PK_ID_DIVISION="+ip.DivisionId+ @" ORDER BY PK_ID ASC
                                                    )LINE_ENDSCAN_STATUS
                                                    OUTER APPLY(
                                                    SELECT TOP 1 SCANNED_DATE FROM #TMP_OFFLINE_SCAN WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND SCANNED_DATE > VDH.CREATED_DATE AND SCANNED_DATE < VDH.UPDATE_DATE 
                                                    ORDER BY PK_ID ASC
                                                    )OFFLINE_LENDSCAN_STATUS
                                                    WHERE SH.PK_ID_VEHICLE IN (SELECT DOKVALUE FROM #TMP_R0_VEHICLE_DATA) AND VDH.IS_REOCCURED = 0 AND SH.PK_ID_DIVISION="+ip.DivisionId+ @" AND 
                                                    ((SELECT NEXT_SCAN_LINE FROM #TMP_R0_VEHICLE_DATA WHERE DOKVALUE = VDH.PK_ID_VEHICLE) = @KakuLineid OR (SELECT TOP 1 NEXT_SCAN_LINE FROM #TMP_R0_VEHICLE_DATA WHERE DOKVALUE = VDH.PK_ID_VEHICLE ORDER BY NEXT_SCAN_LINE DESC) IS NULL) AND 
                                                    VDH.DECLARATION_TYPE IN(1,2,3,4) AND VDH.IS_CLOSED = 1 AND ((SH.PK_ID_PROCESS = 0 AND PM.PK_ID_LINE = SH.PK_ID_LINE)  OR (LM.IS_MANDATORY = 0 AND LINE_ENDSCAN_STATUS.PK_ID_PROCESS = 0)) AND 
                                                    VDH.UPDATE_DATE <= ISNULL((SELECT TOP 1 NEXT_SCAN_AFTER_KAKU_DATE FROM #TMP_R0_VEHICLE_DATA WHERE DOKVALUE = VDH.PK_ID_VEHICLE ORDER BY NEXT_SCAN_AFTER_KAKU_DATE DESC),GETDATE()) AND 
                                                    VDH.REINSPECTION_DECISION <> 'Not a Defect' AND VDH.REINSPECTION_DECISION IS NOT NULL
                                                    AND OFFLINE_LENDSCAN_STATUS.SCANNED_DATE IS NULL AND
                                                    SUBSTRING(VDH.DEFECT_NO,1,2) <> 'OF'
                                                    )TMP_ONLINE_CONFIRMED
                                                    ---------------------------------------------------------------------------------------------------------------------------------------

                                                    SELECT *
                                                    INTO #TMP_R0_TOTAL_DPV
                                                    FROM (
                                                        SELECT PK_ID ,DPVSTATUS FROM #TMP_R0_ONLINE_CONFIRMED
                                                        UNION
                                                        SELECT PK_ID, 'OFFLINE' DPVSTATUS FROM #TMP_R0_TOTAL_DEFECTS TD
                                                        WHERE TD.PK_ID NOT IN (SELECT PK_ID FROM #TMP_R0_ONLINE_CONFIRMED)
                                                    ) AS Combined;

                                                    ----------------------------------------------------------------------------------------------------------------------------------------
                                            
                                                    SELECT VED.DOKVALUE PK_ID_VEHICLE , TVDH.PK_ID PK_ID_DEFECT_H ,
                                                    SUBSTRING(TVDH.DEFECT_NO,1,2) DEFECT_LINE, VEDH.DPVSTATUS, LM.PK_ID  PK_ID_LINE,
                                                    DEFECT_STATUS.PK_ID_RESP_SHOP ,
                                                    TVDH.PK_ID_DEFECT_RANK AS PK_ID_RANK,
                                                    TVDH.DECLARATION_TYPE ,VED.N0_DATE, VED.R0_DATE ,
                                                    TVDH.CREATED_DATE DEFECT_CREATED_DATE, VED.FINAL_LINE_SCAN_DATE, VED.NEXT_SCAN_AFTER_FINAL_PK_ID_LINE, VED.NEXT_SCAN_AFTER_FINAL_SCANNED_DATE,
                                                    VED.NEXT_SCAN_AFTER_KAKU_SCANNED_DATE
                                                    FROM TB_R0_VEH_DEFECT_H  TVDH 
                                                    LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = TVDH.PK_ID_PROCESS
                                                    LEFT JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
                                                    LEFT JOIN #TMP_R0_VEHICLE_DATA VED ON VED.DOKVALUE = TVDH.PK_ID_VEHICLE
                                                    LEFT JOIN #TMP_R0_TOTAL_DPV VEDH ON VEDH.PK_ID = TVDH.PK_ID
                                                    OUTER APPLY(
                                                    SELECT TOP 1 VDD.PK_ID_RESP_SHOP , VDD.PK_ID_RANK FROM TB_R0_VEH_DEFECT_D VDD
                                                    WHERE VDD.PK_ID_VEH_DEFECT = TVDH.PK_ID ORDER BY VDD.PK_ID DESC
                                                    )DEFECT_STATUS
                                                    WHERE TVDH.PK_ID IN (SELECT PK_ID FROM #TMP_R0_TOTAL_DPV) and  VED.GALC_RO_DATE >  CAST(CAST(GETDATE() AS DATE) AS DATETIME) + CAST('00:00:00' AS DATETIME) AND TVDH.PK_ID_DIVISION=" + ip.DivisionId+ @" ";

            if (ip.DPVType != "ALL")
            {
                sqlQueryForPresentVehExpR0 = sqlQueryForPresentVehExpR0 + " and DPVSTATUS = '" + ip.DPVType.ToUpper() + "'";
            }
            if (ip.modelID != "ALL")
            {
                sqlQueryForPresentVehExpR0 = sqlQueryForPresentVehExpR0 + " and PK_ID_MODEL = " + ip.modelID;
            }
            if (ip.issueType != "ALL")
            {
                sqlQueryForPresentVehExpR0 = sqlQueryForPresentVehExpR0 + " and DECLARATION_TYPE in (" + ip.issueType + ")";
            }

            sqlQueryForPresentVehExpR0 = sqlQueryForPresentVehExpR0 + @" 
            ----------------------------------------------------------------------------------------------------------------------------------------
                                            DROP TABLE #TMP_R0_VEHICLE_DATA
                                            DROP TABLE #TMP_R0_VEH_DEFECT_H
                                            DROP TABLE #TMP_R0_TOTAL_DEFECTS
                                            DROP TABLE #TMP_R0_ONLINE_CONFIRMED
                                            DROP TABLE #TMP_R0_TOTAL_DPV
                                            DROP TABLE #TMP_OFFLINE_SCAN
                                            ";

            rc = dbc.ExecuteSql(ref errorMessage, sqlQueryForPresentVehExpR0, ref tmpPresentVehExpR0);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            List<TB_R_VEHICLE_DETAILS> tmpPresentVehListExpR0 = new List<TB_R_VEHICLE_DETAILS>();
            if (tmpPresentVehExpR0.Rows != null && tmpPresentVehExpR0.Rows.Count > 0)
            {
                foreach (DataRow row in tmpPresentVehExpR0.Rows)
                {
                    TB_R_VEHICLE_DETAILS tmp = new TB_R_VEHICLE_DETAILS();
                    tmp.PK_ID_VEHICLE = Convert.ToInt64(row["PK_ID_VEHICLE"]);
                    tmp.PK_ID_DEFECT_H = Convert.ToInt64(row["PK_ID_DEFECT_H"]);
                    tmp.DEFECT_LINE = row["DEFECT_LINE"].ToString();
                    tmp.DPVSTATUS = row["DPVSTATUS"].ToString();
                    tmp.PK_ID_LINE = Convert.ToInt64(row["PK_ID_LINE"]);
                    tmp.PK_ID_SHOP = Convert.ToInt64(row["PK_ID_RESP_SHOP"]);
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
                    tmpPresentVehListExpR0.Add(tmp);
                }
            }

            if (tmpPresentVehListExpR0.Count > 0)
            {
                tmpVehDefectDetails.AddRange(tmpPresentVehListExpR0);
            }


            //whereCondition = "Where CREATED_DATE > '" + dateFrom + "' and CREATED_DATE < '" + dateTo + "'";
            List<VW_R_VEHICLE> tmpVehN0Details = new List<VW_R_VEHICLE>();
            DataTable tmpVehN0List = new DataTable();
            string sqlQueryForN0Veh = @"select * from VW_R_VEHICLE RV
                                        LEFT JOIN TB_M_KATASHIKI_MASTER KM on replace(KM.KATASHIKI_CD,'-','')  = replace(RV.MODEL_CD,'-','')
                                        LEFT JOIN TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = RV.SUFFIX_CD  and SM.PK_ID_KATASHIKI = KM.PK_ID
                                        where RV.CREATED_DATE > '" + dateFrom + "' and RV.CREATED_DATE <= '" + dateTo + "'";

            if(ip.modelID != "ALL")
            {
                sqlQueryForN0Veh = sqlQueryForN0Veh + " and SM.PK_ID_MODEL = " + ip.modelID;
            }

            rc = dbc.ExecuteSql(ref errorMessage, sqlQueryForN0Veh, ref tmpVehN0List);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if (tmpVehN0List.Rows != null && tmpVehN0List.Rows.Count > 0)
            {
                foreach (DataRow row in tmpVehN0List.Rows)
                {
                    VW_R_VEHICLE tmp = new VW_R_VEHICLE();
                    tmp.PK_ID = Convert.ToInt64(row["PK_ID"]);
                    tmp.SUFFIX_CD = row["SUFFIX_CD"].ToString();
                    tmp.COLOR_CD = row["COLOR_CD"].ToString();
                    tmp.BODY_NO = row["BODY_NO"].ToString();
                    tmp.VIN = row["VIN"].ToString();
                    tmp.CREATED_DATE = Convert.ToDateTime(row["CREATED_DATE"]);
                    tmpVehN0Details.Add(tmp);
                }
            }
            //rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehN0Details);
            //if (rc < 0)
            //{
            //    log.Error("Error: " + errorMessage);
            //    op.returnMessage = errorMessage;
            //    op.returnValue = rc;
            //    return rc;
            //}

            //whereCondition = "Where GALC_RO_DATE > '" + dateFrom + "' and GALC_RO_DATE < '" + dateTo + "' and KAKU_STATUS = 1";


            List<VW_R_VEHICLE> tmpVehR0Details = new List<VW_R_VEHICLE>();
            DataTable tmpVehR0List = new DataTable();
            string sqlQueryForR0Veh = @"select * from VW_R_VEHICLE RV
                                         LEFT JOIN TB_M_KATASHIKI_MASTER KM on replace(KM.KATASHIKI_CD,'-','')  = replace(RV.MODEL_CD,'-','')
                                         LEFT JOIN TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = RV.SUFFIX_CD  and SM.PK_ID_KATASHIKI = KM.PK_ID
                                        Where GALC_RO_DATE > '" + dateFrom + "' and GALC_RO_DATE < '" + dateTo + "' and KAKU_STATUS = 1";

            if (ip.modelID != "ALL")
            {
                sqlQueryForR0Veh = sqlQueryForR0Veh + " and SM.PK_ID_MODEL = " + ip.modelID;
            }

            rc = dbc.ExecuteSql(ref errorMessage, sqlQueryForR0Veh, ref tmpVehR0List);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if (tmpVehR0List.Rows != null && tmpVehR0List.Rows.Count > 0)
            {
                foreach (DataRow row in tmpVehR0List.Rows)
                {
                    VW_R_VEHICLE tmp = new VW_R_VEHICLE();
                    tmp.PK_ID = Convert.ToInt64(row["PK_ID"]);
                    tmp.SUFFIX_CD = row["SUFFIX_CD"].ToString();
                    tmp.COLOR_CD = row["COLOR_CD"].ToString();
                    tmp.BODY_NO = row["BODY_NO"].ToString();
                    tmp.VIN = row["VIN"].ToString();
                    tmp.CREATED_DATE = Convert.ToDateTime(row["CREATED_DATE"]);
                    tmp.GALC_RO_DATE = Convert.ToDateTime(row["GALC_RO_DATE"]);
                    tmpVehR0Details.Add(tmp);
                }
            }
            //rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehR0Details);
            //if (rc < 0)
            //{
            //    log.Error("Error: " + errorMessage);
            //    op.returnMessage = errorMessage;
            //    op.returnValue = rc;
            //    return rc;
            //}

            List<VW_R_VEH_PR_SCAN_HIST> tmpScanHistory = new List<VW_R_VEH_PR_SCAN_HIST>();
            DataTable tmpScanHistoryList = new DataTable();
            string sqlQueryForScanHistory = @"select  * from VW_R_VEH_PR_SCAN_HIST SH
                                            LEFT JOIN VW_R_VEHICLE RV on RV.PK_ID = SH.PK_ID_VEHICLE
                                            LEFT JOIN TB_M_KATASHIKI_MASTER KM on replace(KM.KATASHIKI_CD,'-','')  = replace(RV.MODEL_CD,'-','')
                                         LEFT JOIN TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = RV.SUFFIX_CD  and SM.PK_ID_KATASHIKI = KM.PK_ID
                                            Where SCANNED_DATE > '" + dateFrom + "' and SCANNED_DATE < '" + dateTo + "' and SH.PK_ID_DIVISION ="+ ip.DivisionId;

            if (ip.modelID != "ALL")
            {
                sqlQueryForScanHistory = sqlQueryForScanHistory + " and SM.PK_ID_MODEL = " + ip.modelID;

            }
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
                    tmp.PK_ID_PROCESS = Convert.ToInt64(row["PK_ID_PROCESS"]);
                    tmp.VEHICLE_ENTRY = Convert.ToInt64(row["VEHICLE_ENTRY"]);
                    tmpScanHistory.Add(tmp);
                }
            }

            string queryListCondition = string.Empty;

            if (ip.modelID != "ALL")
            {
                queryListCondition = " and SM.PK_ID_MODEL = " + ip.modelID;
            }

            DataTable tmpOfflineVeh = new DataTable();
            string sqlQueryForOfflineVeh = @"SELECT SH.* INTO #TMP_R_VEH_PR_SCAN_HIST FROM TB_R_VEH_PR_SCAN_HIST SH
                                            LEFT JOIN VW_R_VEHICLE RV ON RV.PK_ID = SH.PK_ID_VEHICLE
                                            LEFT JOIN TB_M_KATASHIKI_MASTER KM  ON  REPLACE(KM.KATASHIKI_CD,'-', '') = REPLACE(RV.MODEL_CD, '-', '')
                                            LEFT JOIN TB_M_SUFFIX_MASTER SM ON SM.VEHICLE_SUFFIX_CODE = RV.SUFFIX_CD AND SM.PK_ID_KATASHIKI=KM.PK_ID
                                            WHERE SH.PK_ID_VEHICLE IN(
                                            SELECT DISTINCT SH.PK_ID_VEHICLE FROM VW_R_VEH_PR_SCAN_HIST SH
                                            WHERE SCANNED_DATE >= '" + dateFrom + @"' AND SCANNED_DATE <= '" + dateTo + @"')
                                            AND SH.PK_ID_DIVISION= " + ip.DivisionId+ @";

                                            INSERT INTO #TMP_R_VEH_PR_SCAN_HIST SELECT SH.*  FROM TB_R0_VEH_PR_SCAN_HIST SH
                                            LEFT JOIN VW_R_VEHICLE RV ON RV.PK_ID = SH.PK_ID_VEHICLE
                                            LEFT JOIN TB_M_KATASHIKI_MASTER KM  ON  REPLACE(KM.KATASHIKI_CD,'-', '') = REPLACE(RV.MODEL_CD, '-', '')
                                            LEFT JOIN TB_M_SUFFIX_MASTER SM ON SM.VEHICLE_SUFFIX_CODE = RV.SUFFIX_CD AND SM.PK_ID_KATASHIKI=KM.PK_ID
                                            WHERE SH.PK_ID_VEHICLE IN(
                                            SELECT DISTINCT SH.PK_ID_VEHICLE FROM VW_R_VEH_PR_SCAN_HIST SH
                                            WHERE SCANNED_DATE >= '" + dateFrom + @"' AND SCANNED_DATE <= '" + dateTo + @"')
                                            AND SH.PK_ID_DIVISION= " + ip.DivisionId+ @";
                            
                                            SELECT * INTO #TMP_OFFLINE_SCAN FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE IN (SELECT PK_ID_VEHICLE FROM #TMP_R_VEH_PR_SCAN_HIST) AND PK_ID_LINE = 12

                                            SELECT RV.PK_ID,RV.KAKU_STATUS,RV.UPDATE_ON,
                                            FINAL_LINE_SCAN_DTLS.SCANNED_DATE FINAL_LINE_SCAN_DTLS_SCANNED_DATE,
                                            NEXT_SCAN_AFTER_FINAL.PK_ID_LINE NEXT_SCAN_AFTER_FINAL_PK_ID_LINE,NEXT_SCAN_AFTER_FINAL.SCANNED_DATE NEXT_SCAN_AFTER_FINAL_SCANNED_DATE,
                                            KAKU_LINE_SCAN_DTLS.SCANNED_DATE KAKU_LINE_SCAN_DTLS_SCANNED_DATE,
                                            NEXT_SCAN_AFTER_KAKU.PK_ID_LINE NEXT_SCAN_AFTER_KAKU_PK_ID_LINE,NEXT_SCAN_AFTER_KAKU.SCANNED_DATE NEXT_SCAN_AFTER_KAKU_SCANNED_DATE
                                            INTO #TMP_R_VEHICLE FROM VW_R_VEHICLE RV
                                            LEFT JOIN TB_M_KATASHIKI_MASTER KM on replace(KM.KATASHIKI_CD,'-','')  = replace(RV.MODEL_CD,'-','')
                                            LEFT JOIN TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = RV.SUFFIX_CD  and SM.PK_ID_KATASHIKI = KM.PK_ID
                                            /*OUTER APPLY(
                                            SELECT TOP 1 SCANNED_DATE FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = RV.PK_ID AND PK_ID_PROCESS = 0 AND PK_ID_LINE = 13 ORDER BY PK_ID ASC
                                            )
                                            FINAL_LINE_SCAN_DTLS
                                            OUTER APPLY(
                                            SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = RV.PK_ID AND 
                                            SCANNED_DATE > FINAL_LINE_SCAN_DTLS.SCANNED_DATE AND PK_ID_LINE <> 13 AND PK_ID_DIVISION="+ip.DivisionId+ @" ORDER BY PK_ID ASC
                                            )
                                            NEXT_SCAN_AFTER_FINAL
                                            OUTER APPLY(
                                            SELECT TOP 1 SCANNED_DATE FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = RV.PK_ID 
                                            AND SCANNED_DATE > NEXT_SCAN_AFTER_FINAL.SCANNED_DATE AND PK_ID_LINE = 10 AND PK_ID_DIVISION="+ip.DivisionId+ @" ORDER BY PK_ID ASC
                                            )
                                            KAKU_LINE_SCAN_DTLS
                                            OUTER APPLY(
                                            SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = RV.PK_ID AND 
                                            SCANNED_DATE > NEXT_SCAN_AFTER_FINAL.SCANNED_DATE AND PK_ID_LINE <> 10 AND PK_ID_DIVISION="+ip.DivisionId+@" ORDER BY PK_ID ASC
                                            )
                                            NEXT_SCAN_AFTER_KAKU*/

                                            OUTER APPLY(
                                            SELECT TOP 1 SCANNED_DATE FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = RV.PK_ID AND PK_ID_PROCESS = 0 AND PK_ID_LINE = " + _finalInspectionValue+ @" AND PK_ID_DIVISION="+ip.DivisionId+@" ORDER BY PK_ID ASC
                                            )
                                            FINAL_LINE_SCAN_DTLS
                                            OUTER APPLY(
                                            SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = RV.PK_ID AND 
                                            SCANNED_DATE > FINAL_LINE_SCAN_DTLS.SCANNED_DATE AND PK_ID_LINE <> " + _finalInspectionValue+ @" AND PK_ID_DIVISION="+ip.DivisionId+@" ORDER BY PK_ID ASC
                                            )
                                            NEXT_SCAN_AFTER_FINAL
                                            OUTER APPLY(
                                            SELECT TOP 1 SCANNED_DATE FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = RV.PK_ID 
                                            AND SCANNED_DATE > NEXT_SCAN_AFTER_FINAL.SCANNED_DATE AND PK_ID_LINE = " + _kakuInspectionValue+ @" AND PK_ID_DIVISION="+ip.DivisionId+@" ORDER BY PK_ID ASC
                                            )
                                            KAKU_LINE_SCAN_DTLS
                                            OUTER APPLY(
                                            SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = RV.PK_ID AND 
                                            SCANNED_DATE > NEXT_SCAN_AFTER_FINAL.SCANNED_DATE AND PK_ID_LINE <> " + _kakuInspectionValue+ @" AND PK_ID_DIVISION="+ip.DivisionId+@" ORDER BY PK_ID ASC
                                            )
                                            NEXT_SCAN_AFTER_KAKU
                                            WHERE RV.PK_ID IN(
                                            SELECT DISTINCT PK_ID_VEHICLE FROM #TMP_R_VEH_PR_SCAN_HIST
                                            )" + queryListCondition + @" 


                                            SELECT PK_ID,PK_ID_PROCESS,PK_ID_VEHICLE,PK_ID_DEFECT_RANK,IS_CLOSED,DEFECT_NO,DECLARATION_TYPE,IS_REOCCURED,CREATED_DATE,UPDATE_DATE,
                                            DEFECT_STATUS.REINSPECTION_DECISION,DEFECT_STATUS.PK_ID_RESP_SHOP,PK_ID_DIVISION INTO #TMP_R_VEH_DEFECT_H 
                                            FROM VW_R_VEH_DEFECT_H VDH
                                            OUTER APPLY(
                                            SELECT TOP 1 REINSPECTION_DECISION,PK_ID_RESP_SHOP FROM VW_R_VEH_DEFECT_D WHERE PK_ID_VEH_DEFECT = VDH.PK_ID ORDER BY PK_ID DESC
                                            )DEFECT_STATUS
                                            WHERE PK_ID_VEHICLE IN(SELECT PK_ID FROM #TMP_R_VEHICLE) AND DEFECT_NO NOT LIKE '" + defectCodeWildcard + @"' AND VDH.PK_ID_DIVISION= "+ip.DivisionId+ @"

                                             SELECT DISTINCT VDH.PK_ID_VEHICLE,VDH.DEFECT_NO,LEFT(VDH.DEFECT_NO, 2) as LINE_CODE,
                                             DEFECT_STATUS.PK_ID_RESP_SHOP as PK_ID_SHOP,
                                            CASE ISNULL(DEFECT_STATUS.PK_ID_RANK, 0) WHEN 0 THEN VDH.PK_ID_DEFECT_RANK
                                            ELSE DEFECT_STATUS.PK_ID_RANK END AS PK_ID_RANK,FINAL_LINE_SCAN_DTLS_SCANNED_DATE
											                                            FROM #TMP_R_VEH_DEFECT_H VDH 
                                            JOIN #TMP_R_VEHICLE RV ON RV.PK_ID = VDH.PK_ID_VEHICLE
                                            LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
                                            LEFT JOIN #TMP_R_VEH_PR_SCAN_HIST SH ON SH.PK_ID_VEHICLE = VDH.PK_ID_VEHICLE
                                            left join TB_M_LINE_MASTER LM on LM.PK_ID = PM.PK_ID_LINE
                                            left join TB_M_DEFECT_RANK_MASTER RM on RM.PK_ID = VDH.PK_ID_DEFECT_RANK
                                            left join TB_M_DEFECT_RESP_MASTER SM on SM.PK_ID = VDH.PK_ID_RESP_SHOP
                                            OUTER APPLY(
		                                            SELECT TOP 1 REINSPECTION_DECISION,PK_ID_RESP_SHOP,PK_ID_RANK FROM VW_R_VEH_DEFECT_D WHERE PK_ID_VEH_DEFECT = VDH.PK_ID ORDER BY PK_ID DESC
                                            )DEFECT_STATUS
                                            OUTER APPLY(
                                            SELECT TOP 1 PK_ID_PROCESS FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND SCANNED_DATE > VDH.CREATED_DATE AND PK_ID_DIVISION=" + ip.DivisionId+ @" ORDER BY PK_ID ASC
                                            )LINE_ENDSCAN_STATUS
                                            WHERE  ((SH.PK_ID_PROCESS = 0 AND PM.PK_ID_LINE = SH.PK_ID_LINE)  OR (LM.IS_MANDATORY = 0 AND LINE_ENDSCAN_STATUS.PK_ID_PROCESS = 0)) AND SH.PK_ID_DIVISION="+ip.DivisionId+@" AND 
                                            FINAL_LINE_SCAN_DTLS_SCANNED_DATE IS NOT NULL AND FINAL_LINE_SCAN_DTLS_SCANNED_DATE >= '" + dateFrom + @"' AND FINAL_LINE_SCAN_DTLS_SCANNED_DATE <= '" + dateTo + @"' AND 
                                            VDH.DECLARATION_TYPE IN(1,2,3,4) AND VDH.IS_REOCCURED = 0 AND DEFECT_STATUS.REINSPECTION_DECISION <> 'Not a Defect' AND  DEFECT_STATUS.REINSPECTION_DECISION is NOT null
                                            AND VDH.DEFECT_NO NOT LIKE '%CS%' and VDH.DEFECT_NO not like '" + defectCodeWildcard + @"' AND VDH.PK_ID NOT IN(
                                            SELECT DISTINCT VDH.PK_ID FROM #TMP_R_VEH_PR_SCAN_HIST SH
                                            JOIN #TMP_R_VEH_DEFECT_H VDH ON VDH.PK_ID_VEHICLE = SH.PK_ID_VEHICLE
                                            JOIN #TMP_R_VEHICLE RV ON RV.PK_ID = VDH.PK_ID_VEHICLE
                                            LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
                                            left join TB_M_LINE_MASTER LM on LM.PK_ID = PM.PK_ID_LINE
                                            OUTER APPLY(
		                                            SELECT TOP 1 REINSPECTION_DECISION,PK_ID_RESP_SHOP FROM VW_R_VEH_DEFECT_D WHERE PK_ID_VEH_DEFECT = VDH.PK_ID ORDER BY PK_ID DESC
                                            )DEFECT_STATUS
                                            OUTER APPLY(
                                            SELECT TOP 1 PK_ID_PROCESS FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND SCANNED_DATE > VDH.CREATED_DATE AND PK_ID_DIVISION=" + ip.DivisionId+ @" ORDER BY PK_ID ASC
                                            )LINE_ENDSCAN_STATUS
                                            OUTER APPLY(
                                            SELECT TOP 1 SCANNED_DATE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE 
                                            AND SCANNED_DATE > VDH.CREATED_DATE AND SCANNED_DATE < VDH.UPDATE_DATE AND PK_ID_LINE = 12
                                            ORDER BY PK_ID ASC
                                            )OFFLINE_LENDSCAN_STATUS
                                            WHERE FINAL_LINE_SCAN_DTLS_SCANNED_DATE IS NOT NULL AND FINAL_LINE_SCAN_DTLS_SCANNED_DATE >= '" + dateFrom + @"' AND FINAL_LINE_SCAN_DTLS_SCANNED_DATE <= '" + dateTo + @"' AND SH.PK_ID_DIVISION="+ip.DivisionId+ @" AND 
                                            VDH.IS_REOCCURED = 0 AND VDH.DEFECT_NO NOT LIKE '%CS%' AND VDH.PK_ID_DIVISION="+ip.DivisionId+@" AND 
                                            (NEXT_SCAN_AFTER_FINAL_PK_ID_LINE = 10 OR VDH.UPDATE_DATE <= ISNULL(NEXT_SCAN_AFTER_FINAL_SCANNED_DATE,GETDATE()) OR NEXT_SCAN_AFTER_FINAL_PK_ID_LINE IS NULL) AND 
                                            VDH.DECLARATION_TYPE IN(1,2,3,4) AND VDH.IS_CLOSED = 1 AND ((SH.PK_ID_PROCESS = 0 AND PM.PK_ID_LINE = SH.PK_ID_LINE) OR (LM.IS_MANDATORY = 0 AND LINE_ENDSCAN_STATUS.PK_ID_PROCESS = 0)) AND 
                                            VDH.UPDATE_DATE <= ISNULL(NEXT_SCAN_AFTER_KAKU_SCANNED_DATE,GETDATE()) AND 
                                            DEFECT_STATUS.REINSPECTION_DECISION <> 'Not a Defect' AND  DEFECT_STATUS.REINSPECTION_DECISION is NOT null and VDH.DEFECT_NO not like '" + defectCodeWildcard + @"'
                                            AND OFFLINE_LENDSCAN_STATUS.SCANNED_DATE IS NULL AND SUBSTRING(VDH.DEFECT_NO, 1, 2) <> 'OF') 


                                            drop table #TMP_R_VEHICLE
                                            drop table #TMP_OFFLINE_SCAN
                                            drop table #TMP_R_VEH_DEFECT_H
                                            drop table #TMP_R_VEH_PR_SCAN_HIST";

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
                    //tmp.PK_ID = Convert.ToInt64(row["OFFLINE_VEHICLES_COUNT"]);
                    tmp.PK_ID = Convert.ToInt64(row["PK_ID_VEHICLE"]);
                    tmp.LINE_CODE = row["LINE_CODE"].ToString();
                    tmp.PK_ID_SHOP = Convert.ToInt64(row["PK_ID_SHOP"]);
                    tmp.PK_ID_RANK = Convert.ToInt64(row["PK_ID_RANK"]);
                    tmp.SCANNED_DATE = Convert.ToDateTime(row["FINAL_LINE_SCAN_DTLS_SCANNED_DATE"]);

                    offVehiclesList.Add(tmp);
                }
            }
            DataSet tmpData = new DataSet();
            List<string> QuerLists = new List<string>();

            

            QuerLists.Add(@"SELECT  SH.PK_ID_VEHICLE,FINAL_LINE_SCAN_DTLS.SCANNED_DATE FROM VW_R_VEH_PR_SCAN_HIST SH
                            JOIN VW_R_VEHICLE RV ON RV.PK_ID = SH.PK_ID_VEHICLE
                            LEFT JOIN TB_M_KATASHIKI_MASTER KM on replace(KM.KATASHIKI_CD,'-','')  = replace(RV.MODEL_CD,'-','')
                                         LEFT JOIN TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = RV.SUFFIX_CD  and SM.PK_ID_KATASHIKI = KM.PK_ID
                           /* OUTER APPLY(
                            SELECT TOP 1 SCANNED_DATE FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_LINE = 13 AND PK_ID_PROCESS = 0 ORDER BY PK_ID ASC
                            )
                            FINAL_LINE_SCAN_DTLS
                            OUTER APPLY(
	                        /*//SELECT TOP 1 SCANNED_DATE FROM TB_R0_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_LINE = 12 AND SCANNED_DATE < FINAL_LINE_SCAN_DTLS.SCANNED_DATE
	                        //)
	                        //OFFLINE_LINE_SCAN_DTLS
                            //OUTER APPLY(*/
                            SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_LINE <> 13 AND PK_ID_LINE <> 3 AND 
                            SCANNED_DATE > FINAL_LINE_SCAN_DTLS.SCANNED_DATE ORDER BY PK_ID ASC
                            )
                            NEXT_SCAN_DTLS
                            OUTER APPLY(
                            SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_LINE <> 10 AND PK_ID_LINE <> 3 AND PK_ID_LINE <> 17 AND  
                            SCANNED_DATE > NEXT_SCAN_DTLS.SCANNED_DATE ORDER BY PK_ID ASC
                            )
                            NEXT_SCAN_AFTER_KAKU_DTLS*/

                             OUTER APPLY(
                            SELECT TOP 1 SCANNED_DATE FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_LINE = "+_finalInspectionValue+ @" AND PK_ID_PROCESS = 0 AND PK_ID_DIVISION="+ip.DivisionId+@" ORDER BY PK_ID ASC
                            )
                            FINAL_LINE_SCAN_DTLS
                            OUTER APPLY(
	                        SELECT TOP 1 SCANNED_DATE FROM TB_R0_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_LINE = "+_repairOfflineId+ @" AND SCANNED_DATE < FINAL_LINE_SCAN_DTLS.SCANNED_DATE AND PK_ID_DIVISION="+ip.DivisionId+ @"
	                        )
	                        OFFLINE_LINE_SCAN_DTLS
                            OUTER APPLY(
                            SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_LINE <> " + _finalInspectionValue+@" AND PK_ID_LINE <> "+_csInspectionValue+ @" AND 
                            SCANNED_DATE > FINAL_LINE_SCAN_DTLS.SCANNED_DATE AND PK_ID_DIVISION="+ip.DivisionId+@" ORDER BY PK_ID ASC
                            )
                            NEXT_SCAN_DTLS
                            OUTER APPLY(
                            SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_LINE <> " + _kakuInspectionValue+@" AND PK_ID_LINE <> "+_csInspectionValue+@" AND PK_ID_LINE <> "+_ppoInspectionValue+ @" AND  
                            SCANNED_DATE > NEXT_SCAN_DTLS.SCANNED_DATE AND PK_ID_DIVISION="+ip.DivisionId+@" ORDER BY PK_ID ASC
                            )
                            NEXT_SCAN_AFTER_KAKU_DTLS

                            WHERE FINAL_LINE_SCAN_DTLS.SCANNED_DATE >= '" + dateFrom + @"' AND FINAL_LINE_SCAN_DTLS.SCANNED_DATE <= '" + dateTo + @"' AND SH.PK_ID_PROCESS = 0 AND SH.PK_ID_DIVISION="+ip.DivisionId+@" 
                            AND (NEXT_SCAN_DTLS.PK_ID_LINE = " + _kakuInspectionValue+ @" or NEXT_SCAN_DTLS.PK_ID_LINE = "+_ppoInspectionValue+@") AND 
                            NEXT_SCAN_DTLS.SCANNED_DATE IS NOT NULL 
                            AND (RV.KAKU_STATUS = 1 AND RV.UPDATE_ON <= ISNULL(NEXT_SCAN_AFTER_KAKU_DTLS.SCANNED_DATE,GETDATE()) OR 
                            RV.EXPORT_STATUS = 1 AND RV.EXPORT_UPDATE <= ISNULL(NEXT_SCAN_AFTER_KAKU_DTLS.SCANNED_DATE,GETDATE())) 
                            AND OFFLINE_LINE_SCAN_DTLS.SCANNED_DATE IS NULL
                            " + queryListCondition );

            QuerLists.Add(@"SELECT SH.PK_ID_VEHICLE FINAL_LN_FIRST_VEH_OVERALL, FINAL_LINE_SCAN_DTLS.SCANNED_DATE FROM VW_R_VEH_PR_SCAN_HIST SH
                            JOIN VW_R_VEHICLE RV ON RV.PK_ID = SH.PK_ID_VEHICLE
                            LEFT JOIN TB_M_KATASHIKI_MASTER KM on replace(KM.KATASHIKI_CD,'-','')  = replace(RV.MODEL_CD,'-','')
                                         LEFT JOIN TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = RV.SUFFIX_CD  and SM.PK_ID_KATASHIKI = KM.PK_ID
                            OUTER APPLY(
                            SELECT TOP 1 SCANNED_DATE FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_LINE = 13 AND PK_ID_DIVISION="+ip.DivisionId+@" AND 
                            PK_ID_PROCESS = 0 ORDER BY PK_ID ASC
                            )
                            FINAL_LINE_SCAN_DTLS
                            WHERE SH.PK_ID_PROCESS = 0 AND FINAL_LINE_SCAN_DTLS.SCANNED_DATE >= '" + dateFrom + @"' AND SH.PK_ID_DIVISION="+ip.DivisionId+@" AND 
                            FINAL_LINE_SCAN_DTLS.SCANNED_DATE <= '" + dateTo + @"' AND 
                            FINAL_LINE_SCAN_DTLS.SCANNED_DATE IS NOT NULL" + queryListCondition);

            QuerLists.Add(@"SELECT  SH.PK_ID_VEHICLE,FINAL_LINE_SCAN_DTLS.SCANNED_DATE FROM VW_R_VEH_PR_SCAN_HIST SH
                            JOIN VW_R_VEHICLE RV ON RV.PK_ID = SH.PK_ID_VEHICLE
                            LEFT JOIN TB_M_KATASHIKI_MASTER KM on replace(KM.KATASHIKI_CD,'-','')  = replace(RV.MODEL_CD,'-','')
                                         LEFT JOIN TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = RV.SUFFIX_CD  and SM.PK_ID_KATASHIKI = KM.PK_ID

                            /*OUTER APPLY(
                            SELECT TOP 1 SCANNED_DATE FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_LINE = 17 AND PK_ID_PROCESS = 0 ORDER BY PK_ID ASC
                            )
                            FINAL_LINE_SCAN_DTLS
                            OUTER APPLY(
	                        /*//SELECT TOP 1 SCANNED_DATE FROM TB_R0_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_LINE = 12 AND SCANNED_DATE < FINAL_LINE_SCAN_DTLS.SCANNED_DATE
	                        //)
	                        //OFFLINE_LINE_SCAN_DTLS
                         //   OUTER APPLY(*/
                            SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_LINE <> 17 AND PK_ID_LINE <> 3 AND 
                            SCANNED_DATE > FINAL_LINE_SCAN_DTLS.SCANNED_DATE ORDER BY PK_ID ASC
                            )
                            NEXT_SCAN_DTLS
                            OUTER APPLY(
                            SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_LINE <> 10 AND PK_ID_LINE <> 3 AND
                            SCANNED_DATE > NEXT_SCAN_DTLS.SCANNED_DATE ORDER BY PK_ID ASC
                            )
                            NEXT_SCAN_AFTER_KAKU_DTLS*/


                            OUTER APPLY(
                            SELECT TOP 1 SCANNED_DATE FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_LINE = "+_ppoInspectionValue+ @" AND PK_ID_PROCESS = 0 AND PK_ID_DIVISION="+ip.DivisionId+@" ORDER BY PK_ID ASC
                            )
                            FINAL_LINE_SCAN_DTLS
                            OUTER APPLY(
	                        /*//SELECT TOP 1 SCANNED_DATE FROM TB_R0_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_LINE = " + _repairOfflineId+ @" AND SCANNED_DATE < FINAL_LINE_SCAN_DTLS.SCANNED_DATE AND PK_ID_DIVISION="+ip.DivisionId+ @"
	                        //)
	                        //OFFLINE_LINE_SCAN_DTLS
                         //   OUTER APPLY(*/
                            SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_LINE <> " + _ppoInspectionValue+@" AND PK_ID_LINE <> "+_csInspectionValue+@" AND 
                            SCANNED_DATE > FINAL_LINE_SCAN_DTLS.SCANNED_DATE ORDER BY PK_ID ASC
                            )
                            NEXT_SCAN_DTLS
                            OUTER APPLY(
                            SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_LINE <> "+_kakuInspectionValue+@" AND PK_ID_LINE <> "+_csInspectionValue+ @" AND
                            SCANNED_DATE > NEXT_SCAN_DTLS.SCANNED_DATE AND PK_ID_DIVISION="+ip.DivisionId+@" ORDER BY PK_ID ASC
                            )
                            NEXT_SCAN_AFTER_KAKU_DTLS

                            WHERE FINAL_LINE_SCAN_DTLS.SCANNED_DATE >= '" + dateFrom + @"' AND FINAL_LINE_SCAN_DTLS.SCANNED_DATE <= '" + dateTo + @"' AND SH.PK_ID_PROCESS = 0 AND SH.PK_ID_DIVISION="+ip.DivisionId+@"
                            /*AND (NEXT_SCAN_DTLS.PK_ID_LINE = 10) AND*/
                            AND (NEXT_SCAN_DTLS.PK_ID_LINE = " + _kakuInspectionValue+@") AND

                            NEXT_SCAN_DTLS.SCANNED_DATE IS NOT NULL 
                            AND (RV.KAKU_STATUS = 1 AND RV.UPDATE_ON <= ISNULL(NEXT_SCAN_AFTER_KAKU_DTLS.SCANNED_DATE,GETDATE())) 
                            /*//AND OFFLINE_LINE_SCAN_DTLS.SCANNED_DATE IS NULL*/
                            " + queryListCondition);

            QuerLists.Add(@"SELECT SH.PK_ID_VEHICLE FINAL_LN_FIRST_VEH_OVERALL, FINAL_LINE_SCAN_DTLS.SCANNED_DATE FROM VW_R_VEH_PR_SCAN_HIST SH
                            JOIN VW_R_VEHICLE RV ON RV.PK_ID = SH.PK_ID_VEHICLE
                            LEFT JOIN TB_M_KATASHIKI_MASTER KM on replace(KM.KATASHIKI_CD,'-','')  = replace(RV.MODEL_CD,'-','')
                                         LEFT JOIN TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = RV.SUFFIX_CD  and SM.PK_ID_KATASHIKI = KM.PK_ID
                           /* OUTER APPLY(
                            SELECT TOP 1 SCANNED_DATE FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_LINE = 17 AND 
                            PK_ID_PROCESS = 0 ORDER BY PK_ID ASC
                            )*/

                            OUTER APPLY(
                            SELECT TOP 1 SCANNED_DATE FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_LINE = "+_ppoInspectionValue+ @" AND 
                            PK_ID_PROCESS = 0 AND PK_ID_DIVISION="+ip.DivisionId+@" ORDER BY PK_ID ASC
                            )
                            FINAL_LINE_SCAN_DTLS
                            WHERE SH.PK_ID_PROCESS = 0 AND FINAL_LINE_SCAN_DTLS.SCANNED_DATE >= '" + dateFrom + @"' AND SH.PK_ID_DIVISION="+ip.DivisionId+@" AND 
                            FINAL_LINE_SCAN_DTLS.SCANNED_DATE <= '" + dateTo + @"' AND 
                            FINAL_LINE_SCAN_DTLS.SCANNED_DATE IS NOT NULL" + queryListCondition);


            rc = dbc.ExecuteSql(ref errorMessage, QuerLists, ref tmpData);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            List<vehicles> dokVehicle = new List<vehicles>();
            List<vehicles> dokExpVehicle = new List<vehicles>();
            List<vehicles> finalVehicle = new List<vehicles>();
            List<vehicles> finalExpVehicle = new List<vehicles>();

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

                if (tmpData.Tables["Table3"].Rows.Count > 0)
                {
                    foreach (DataRow row in tmpData.Tables["Table3"].Rows)
                    {
                        vehicles tmpExpveh = new vehicles();
                        tmpExpveh.PK_ID = row["PK_ID_VEHICLE"].ToString();
                        tmpExpveh.SCANNED_DATE = Convert.ToDateTime(row["SCANNED_DATE"]);
                        dokExpVehicle.Add(tmpExpveh);
                    }

                }

                if (tmpData.Tables["Table4"].Rows.Count > 0)
                {
                    foreach (DataRow row in tmpData.Tables["Table4"].Rows)
                    {
                        vehicles tmpveh1 = new vehicles();
                        tmpveh1.PK_ID = row["FINAL_LN_FIRST_VEH_OVERALL"].ToString();
                        tmpveh1.SCANNED_DATE = Convert.ToDateTime(row["SCANNED_DATE"]);
                        finalExpVehicle.Add(tmpveh1);
                    }

                }


            }

            DataTable tmpUniqueVeh = new DataTable();
            string sqlQueryForUniqueVeh = @"select  VSH.PK_ID_VEHICLE as PK_ID_VEHICLE,VEH.CREATED_DATE,VSH.PK_ID_LINE,VSH.ACTION_INITIATED,VSH.SCANNED_DATE,
                                            VSH.PK_ID_DIVISION from VW_R_VEHICLE VEH
                                            left join VW_R_VEH_PR_SCAN_HIST VSH on VSH.PK_ID_VEHICLE = VEH.PK_ID  
                                            LEFT JOIN TB_M_KATASHIKI_MASTER KM on replace(KM.KATASHIKI_CD,'-','')  = replace(VEH.MODEL_CD,'-','')
                                         LEFT JOIN TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = VEH.SUFFIX_CD  and SM.PK_ID_KATASHIKI = KM.PK_ID
                                            where VEH.CREATED_DATE >= '" + dateFrom + "' and VEH.CREATED_DATE <= '" + dateTo + @"' and VEH.IS_VEHICLE_IN_QI =1 " + queryListCondition;
                                            

            rc = dbc.ExecuteSql(ref errorMessage, sqlQueryForUniqueVeh, ref tmpUniqueVeh);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            List<uniqueVeh> uniqueVehList = new List<uniqueVeh>();
            if (tmpUniqueVeh.Rows != null && tmpUniqueVeh.Rows.Count > 0)
            {
                foreach (DataRow row in tmpUniqueVeh.Rows)
                {
                    uniqueVeh tmp = new uniqueVeh();
                    tmp.PK_ID_VEHICLE = Convert.ToInt64(row["PK_ID_VEHICLE"]);
                    tmp.PK_ID_LINE = Convert.ToInt64(row["PK_ID_LINE"]);
                    tmp.VEH_CREATED_DATE = Convert.ToDateTime(row["CREATED_DATE"]);
                    tmp.ACTION_INITIATED = Convert.ToInt64(row["ACTION_INITIATED"]);
                    tmp.VEH_SCANNED_DATE = Convert.ToDateTime(row["SCANNED_DATE"]);
                    tmp.PK_ID_DIVISION = Convert.ToInt64(row["PK_ID_DIVISION"]);
                    uniqueVehList.Add(tmp);
                }
            }

            DataTable tmpDefectVeh = new DataTable();
            //string sqlQueryForDefectVeh = @"SELECT  VSH.PK_ID_VEHICLE,VSH.PK_ID_LINE,VSH.SCANNED_DATE,PM.PK_ID_LINE AS PM_PK_ID_LINE FROM VW_R_VEH_PR_SCAN_HIST VSH 
            //                                JOIN VW_R_VEH_DEFECT_H VDH on VDH.PK_ID_VEHICLE = VSH.PK_ID_VEHICLE
            //                                JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
            //                                JOIN VW_R_VEHICLE VEH on VEH.PK_ID = VSH.PK_ID_VEHICLE
            //                                JOIN TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = VEH.SUFFIX_CD
            //                                OUTER APPLY(
            //                                SELECT TOP 1 REINSPECTION_DECISION,PK_ID_RESP_SHOP FROM VW_R_VEH_DEFECT_D WHERE PK_ID_VEH_DEFECT = VDH.PK_ID ORDER BY PK_ID DESC
            //                                )DEFECT_STATUS
            //                                WHERE 
            //                                VSH.SCANNED_DATE >= '" + dateFrom + @"' AND VSH.SCANNED_DATE <= '" + dateTo + @"'
            //                                AND VSH.PK_ID_PROCESS = 0 AND VDH.DECLARATION_TYPE IN(1,2,3,4)  AND 
            //                                DEFECT_STATUS.REINSPECTION_DECISION <> 'Not a Defect' 
            //                                AND DEFECT_STATUS.REINSPECTION_DECISION IS NOT NULL" + queryListCondition;
            string sqlQueryForDefectVeh = @"select VDH.PK_ID_VEHICLE,PM.PK_ID_LINE,DEFECT_STATUS.PK_ID_RESP_SHOP,VEH.GALC_RO_DATE from VW_R_VEH_DEFECT_H VDH
                                        JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
                                        JOIN VW_R_VEHICLE VEH on VEH.PK_ID = VDH.PK_ID_VEHICLE
                                        OUTER APPLY(
                                        SELECT TOP 1 REINSPECTION_DECISION,PK_ID_RESP_SHOP FROM VW_R_VEH_DEFECT_D WHERE PK_ID_VEH_DEFECT = VDH.PK_ID ORDER BY PK_ID DESC
                                        )DEFECT_STATUS
                                        where PK_ID_VEHICLE in (select RV.PK_ID from VW_R_VEHICLE RV
                                         JOIN TB_M_KATASHIKI_MASTER KM on replace(KM.KATASHIKI_CD,'-','')  = replace(RV.MODEL_CD,'-','')
                                         JOIN TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = RV.SUFFIX_CD  and SM.PK_ID_KATASHIKI = KM.PK_ID
                                        Where RV.GALC_RO_DATE > '" + dateFrom + @"' and RV.GALC_RO_DATE < '" + dateTo + @"' and KAKU_STATUS = 1" + queryListCondition + @") AND VDH.PK_ID_DIVISION="+ip.DivisionId+@" 
                                        and VDH.DECLARATION_TYPE in (1,2,3,4) and DEFECT_STATUS.REINSPECTION_DECISION <> 'Not a Defect' AND DEFECT_STATUS.REINSPECTION_DECISION IS NOT NULL";


            rc = dbc.ExecuteSql(ref errorMessage, sqlQueryForDefectVeh, ref tmpDefectVeh);
                if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            List<withDefectVeh> withDefectVehs = new List<withDefectVeh>();
            if (tmpDefectVeh.Rows != null && tmpDefectVeh.Rows.Count > 0)
            {
                foreach (DataRow row in tmpDefectVeh.Rows)
                {
                    withDefectVeh tmp = new withDefectVeh();
                    tmp.PK_ID_VEHICLE = Convert.ToInt64(row["PK_ID_VEHICLE"]);
                    tmp.PK_ID_LINE = Convert.ToInt64(row["PK_ID_LINE"]);
                    tmp.PM_PK_ID_LINE = Convert.ToInt64(row["PK_ID_LINE"]);
                    tmp.PK_ID_SHOP = Convert.ToInt64(row["PK_ID_RESP_SHOP"]);
                    //tmp.VEH_SCANNED_DATE = Convert.ToDateTime(row["SCANNED_DATE"]);
                    tmp.GALC_RO_DATE = Convert.ToDateTime(row["GALC_RO_DATE"]);

                    withDefectVehs.Add(tmp);
                }
            }

            DataTable tmpZeroDefectVeh = new DataTable();
            string sqlQueryForZeroDefectVeh = @"SELECT DISTINCT PK_ID_VEHICLE,PK_ID_LINE,VEHICLE_ENTRY,SCANNED_DATE FROM VW_R_VEH_PR_SCAN_HIST WHERE 
         /*                                     SCANNED_DATE >= '" + dateFrom + "' AND SCANNED_DATE <= '" + dateTo + @"' AND PK_ID_LINE = 13 AND VEHICLE_ENTRY = 1 */
                                                SCANNED_DATE >= '" + dateFrom + "' AND SCANNED_DATE <= '" + dateTo + @"' AND PK_ID_LINE = "+_finalInspectionValue+ @" AND VEHICLE_ENTRY = 1 AND PK_ID_DIVISION="+ip.DivisionId+ @" 

                                                AND PK_ID_PROCESS = 0 AND PK_ID_VEHICLE NOT IN(SELECT PK_ID_VEHICLE FROM VW_R_VEH_DEFECT_H VDH 
                                                JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS 
                                                JOIN VW_R_VEHICLE VEH on VEH.PK_ID = VDH.PK_ID_VEHICLE
                                                 JOIN TB_M_KATASHIKI_MASTER KM on replace(KM.KATASHIKI_CD,'-','')  = replace(VEH.MODEL_CD,'-','')
                                          JOIN TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = VEH.SUFFIX_CD  and SM.PK_ID_KATASHIKI = KM.PK_ID
                                                OUTER APPLY(
		                                        SELECT TOP 1 REINSPECTION_DECISION,PK_ID_RESP_SHOP FROM VW_R_VEH_DEFECT_D WHERE PK_ID_VEH_DEFECT = VDH.PK_ID ORDER BY PK_ID DESC
                                                )DEFECT_STATUS
                                                WHERE VDH.DECLARATION_TYPE IN(1,2,3,4) AND DEFECT_STATUS.REINSPECTION_DECISION <> 'Not a Defect' AND VDH.PK_ID_DIVISION="+ip.DivisionId+@" AND  
                                                DEFECT_STATUS.REINSPECTION_DECISION IS NOT NULL" + queryListCondition +")";

            rc = dbc.ExecuteSql(ref errorMessage, sqlQueryForZeroDefectVeh, ref tmpZeroDefectVeh);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            List<zeroDefectVeh> zeroDefectVehs = new List<zeroDefectVeh>();
            if (tmpZeroDefectVeh.Rows != null && tmpZeroDefectVeh.Rows.Count > 0)
            {
                foreach (DataRow row in tmpZeroDefectVeh.Rows)
                {
                    zeroDefectVeh tmp = new zeroDefectVeh();
                    tmp.PK_ID_VEHICLE = Convert.ToInt64(row["PK_ID_VEHICLE"]);
                    tmp.PK_ID_LINE = Convert.ToInt64(row["PK_ID_LINE"]);
                    tmp.VEH_SCANNED_DATE = Convert.ToDateTime(row["SCANNED_DATE"]);

                    zeroDefectVehs.Add(tmp);
                }
            }



            DateTime startDateNew = Convert.ToDateTime(dateFrom);
            DateTime endDateNew = Convert.ToDateTime(dateFrom);

            ArrayList LineList = new ArrayList();
            ArrayList ShopList = new ArrayList();
            ArrayList RankList = new ArrayList();
            ArrayList dates = new ArrayList();
            List<string> tmpDatesList = new List<string>();
            //string[] tmpDatesArray = new string[1];

            DataSet tmpDataDirectPass = new DataSet();
            List<string> QuerListsDirectPass = new List<string>();

            QuerListsDirectPass.Add(@"SELECT SH.PK_ID_VEHICLE,SH.PK_ID_LINE,SH.SCANNED_DATE FROM VW_R_VEH_PR_SCAN_HIST SH
                            JOIN VW_R_VEHICLE VEH on VEH.PK_ID = SH.PK_ID_VEHICLE
                             JOIN TB_M_KATASHIKI_MASTER KM on replace(KM.KATASHIKI_CD,'-','')  = replace(VEH.MODEL_CD,'-','')
                              JOIN TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = VEH.SUFFIX_CD  and SM.PK_ID_KATASHIKI = KM.PK_ID
							OUTER APPLY(
							SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE   
							AND SCANNED_DATE > SH.SCANNED_DATE AND PK_ID_LINE <> SH.PK_ID_LINE AND PK_ID_DIVISION="+ip.DivisionId+ @"
							)
							OFFLINE_SCAN_DTLS
							OUTER APPLY(
							SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE   
							AND SCANNED_DATE > OFFLINE_SCAN_DTLS.SCANNED_DATE AND PK_ID_LINE <> SH.PK_ID_LINE AND PK_ID_DIVISION="+ip.DivisionId+@"
							)
							OFFLINE_SCAN_DTLS_2
							WHERE SH.SCANNED_DATE >= '" + dateFrom + "' AND SH.SCANNED_DATE <= '" + dateTo + @"' AND SH.PK_ID_LINE = 6 AND SH.PK_ID_PROCESS = 0 AND SH.PK_ID_DIVISION="+ip.DivisionId+@" AND 
                           /* ((OFFLINE_SCAN_DTLS.PK_ID_LINE IN (SELECT PK_ID_DESTINATION_LINE FROM TB_M_LINE_FLOW_DETAILS WHERE PK_ID_LINE = 6) OR OFFLINE_SCAN_DTLS.PK_ID_LINE IS NULL) OR
							(OFFLINE_SCAN_DTLS.PK_ID_LINE = 15 AND OFFLINE_SCAN_DTLS_2.PK_ID_LINE = 13)
							)*/
                            
                            ((OFFLINE_SCAN_DTLS.PK_ID_LINE IN (SELECT PK_ID_DESTINATION_LINE FROM TB_M_LINE_FLOW_DETAILS WHERE PK_ID_LINE = " + _functionInspectionValue+@") OR OFFLINE_SCAN_DTLS.PK_ID_LINE IS NULL) OR
							(OFFLINE_SCAN_DTLS.PK_ID_LINE = "+ _rclInspectionValue+@" AND OFFLINE_SCAN_DTLS_2.PK_ID_LINE = " +_finalInspectionValue+@")
							)" + queryListCondition);
            QuerListsDirectPass.Add(@"SELECT SH.PK_ID_VEHICLE,SH.PK_ID_LINE,SH.SCANNED_DATE FROM VW_R_VEH_PR_SCAN_HIST SH
                            JOIN VW_R_VEHICLE VEH on VEH.PK_ID = SH.PK_ID_VEHICLE
                             JOIN TB_M_KATASHIKI_MASTER KM on replace(KM.KATASHIKI_CD,'-','')  = replace(VEH.MODEL_CD,'-','')
                              JOIN TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = VEH.SUFFIX_CD  and SM.PK_ID_KATASHIKI = KM.PK_ID
							OUTER APPLY(
							SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE   
							AND SCANNED_DATE > SH.SCANNED_DATE AND PK_ID_LINE <> SH.PK_ID_LINE AND PK_ID_DIVISION="+ip.DivisionId+ @"
							)
							OFFLINE_SCAN_DTLS
							OUTER APPLY(
							SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE   
							AND SCANNED_DATE > OFFLINE_SCAN_DTLS.SCANNED_DATE AND PK_ID_LINE <> SH.PK_ID_LINE AND PK_ID_DIVISION="+ip.DivisionId+@"
							)
							OFFLINE_SCAN_DTLS_2
							/*WHERE SH.SCANNED_DATE >= '" + dateFrom + "' AND SH.SCANNED_DATE <= '" + dateTo + @"' AND SH.PK_ID_LINE = 7 AND SH.PK_ID_PROCESS = 0 AND 
                            ((OFFLINE_SCAN_DTLS.PK_ID_LINE IN (SELECT PK_ID_DESTINATION_LINE FROM TB_M_LINE_FLOW_DETAILS WHERE PK_ID_LINE = 7) OR OFFLINE_SCAN_DTLS.PK_ID_LINE IS NULL) OR
							(OFFLINE_SCAN_DTLS.PK_ID_LINE = 14 AND OFFLINE_SCAN_DTLS_2.PK_ID_LINE = 6 or OFFLINE_SCAN_DTLS_2.PK_ID_LINE=19 or OFFLINE_SCAN_DTLS_2.PK_ID_LINE=14  ))*/

                            WHERE SH.SCANNED_DATE >= '" + dateFrom + @"' AND SH.SCANNED_DATE <= '" + dateTo + @"' AND SH.PK_ID_LINE = "+_trimInspectionValue+ @" AND SH.PK_ID_PROCESS = 0 AND SH.PK_ID_DIVISION="+ip.DivisionId+@" AND 
                            ((OFFLINE_SCAN_DTLS.PK_ID_LINE IN (SELECT PK_ID_DESTINATION_LINE FROM TB_M_LINE_FLOW_DETAILS WHERE PK_ID_LINE = " + _trimInspectionValue+@") OR OFFLINE_SCAN_DTLS.PK_ID_LINE IS NULL) OR
							(OFFLINE_SCAN_DTLS.PK_ID_LINE = "+_cngInspectionValue+@" AND (OFFLINE_SCAN_DTLS_2.PK_ID_LINE = "+_functionInspectionValue+@" or OFFLINE_SCAN_DTLS_2.PK_ID_LINE="+_onlineInspectionValue+@"))
                                                OR (OFFLINE_SCAN_DTLS.PK_ID_LINE = "+_cngInspectionValue+@" ))" + queryListCondition);
            QuerListsDirectPass.Add(@"SELECT SH.PK_ID_VEHICLE,SH.PK_ID_LINE,SH.SCANNED_DATE FROM VW_R_VEH_PR_SCAN_HIST SH
                            JOIN VW_R_VEHICLE VEH on VEH.PK_ID = SH.PK_ID_VEHICLE
                             JOIN TB_M_KATASHIKI_MASTER KM on replace(KM.KATASHIKI_CD,'-','')  = replace(VEH.MODEL_CD,'-','')
                              JOIN TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = VEH.SUFFIX_CD  and SM.PK_ID_KATASHIKI = KM.PK_ID
							OUTER APPLY(
							SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE   
						    AND SCANNED_DATE > SH.SCANNED_DATE AND PK_ID_LINE <> SH.PK_ID_LINE AND PK_ID_DIVISION="+ip.DivisionId+@"
							)
							OFFLINE_SCAN_DTLS
							/*WHERE SH.SCANNED_DATE >= '" + dateFrom + "' AND SH.SCANNED_DATE <= '" + dateTo + @"' AND SH.PK_ID_LINE = 13 AND SH.PK_ID_PROCESS = 0 AND 
                            (OFFLINE_SCAN_DTLS.PK_ID_LINE IN (SELECT PK_ID_DESTINATION_LINE FROM TB_M_LINE_FLOW_DETAILS WHERE PK_ID_LINE = 13) OR OFFLINE_SCAN_DTLS.PK_ID_LINE IS NULL)*/

                            WHERE SH.SCANNED_DATE >= '" + dateFrom + @"' AND SH.SCANNED_DATE <= '" + dateTo + @"' AND SH.PK_ID_LINE = "+_finalInspectionValue+ @" AND SH.PK_ID_PROCESS = 0 AND SH.PK_ID_DIVISION="+ip.DivisionId+@" AND 
                            (OFFLINE_SCAN_DTLS.PK_ID_LINE IN (SELECT PK_ID_DESTINATION_LINE FROM TB_M_LINE_FLOW_DETAILS WHERE PK_ID_LINE = " + _finalInspectionValue+@") OR OFFLINE_SCAN_DTLS.PK_ID_LINE IS NULL)" + queryListCondition);
            QuerListsDirectPass.Add(@"SELECT SH.PK_ID_VEHICLE,SH.PK_ID_LINE,SH.SCANNED_DATE FROM VW_R_VEH_PR_SCAN_HIST SH
                            JOIN VW_R_VEHICLE VEH on VEH.PK_ID = SH.PK_ID_VEHICLE
                             JOIN TB_M_KATASHIKI_MASTER KM on replace(KM.KATASHIKI_CD,'-','')  = replace(VEH.MODEL_CD,'-','')
                             JOIN TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = VEH.SUFFIX_CD  and SM.PK_ID_KATASHIKI = KM.PK_ID
							OUTER APPLY(
							SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE   
						    AND SCANNED_DATE > SH.SCANNED_DATE AND PK_ID_LINE <> SH.PK_ID_LINE AND PK_ID_DIVISION="+ip.DivisionId+@"
							)
							OFFLINE_SCAN_DTLS
							/*WHERE SH.SCANNED_DATE >= '" + dateFrom + "' AND SH.SCANNED_DATE <= '" + dateTo + @"' AND SH.PK_ID_LINE = 14 AND SH.PK_ID_PROCESS = 0 AND 
                            (OFFLINE_SCAN_DTLS.PK_ID_LINE IN (SELECT PK_ID_DESTINATION_LINE FROM TB_M_LINE_FLOW_DETAILS WHERE PK_ID_LINE = 14) OR OFFLINE_SCAN_DTLS.PK_ID_LINE IS NULL)*/

                             WHERE SH.SCANNED_DATE >= '" + dateFrom + @"' AND SH.SCANNED_DATE <= '" + dateTo + @"' AND SH.PK_ID_LINE = "+_cngInspectionValue+ @" AND SH.PK_ID_PROCESS = 0 AND SH.PK_ID_DIVISION="+ip.DivisionId+@" AND 
                            (OFFLINE_SCAN_DTLS.PK_ID_LINE IN (SELECT PK_ID_DESTINATION_LINE FROM TB_M_LINE_FLOW_DETAILS WHERE PK_ID_LINE = " + _cngInspectionValue+@") OR OFFLINE_SCAN_DTLS.PK_ID_LINE IS NULL)" + queryListCondition);

            QuerListsDirectPass.Add("select * from TB_R_VEHICLE_SHOP_REFEED where _DATE >= CONVERT(date,'" + dateFrom + "') and _DATE <= CONVERT(date,'" + dateTo + "')");
            QuerListsDirectPass.Add("select * from TB_R_VEHICLE_RANK_REFEED where _DATE >= CONVERT(date,'" + dateFrom + "') and _DATE <= CONVERT(date,'" + dateTo + "')");

            if (isTodaysDataRequired)
            {
                QuerListsDirectPass.Add(@"DECLARE @REPORT_DATE_ORG_1 VARCHAR(50) = '" + todaysdateFormat1 + @"';
                                        DECLARE @REPORT_DATE_ORG_2 VARCHAR(50) = '" + todaysdateFormat1 + @"';
                                        DECLARE @FROM_DATE_ORG_1 DATETIME
                                        DECLARE @TO_DATE_ORG_1 DATETIME
                                        DECLARE @FROM_DATE_ORG_2 DATETIME
                                        DECLARE @TO_DATE_ORG_2 DATETIME
                                        DECLARE @REPORT_DATE VARCHAR(50) = '" + todaysdateFormat2 + @"';
                                        DECLARE @EndDate DATE = DATEADD(DAY, 1, @REPORT_DATE);
                                        DECLARE @CurrentDate DATE = @REPORT_DATE; 
                                        DECLARE @TOTAL_VEHICLES NUMERIC(18,0)
                                        DECLARE @TOTAL_INSPECTION NUMERIC(18,0)
                                        DECLARE @RE_FEED_NOS NUMERIC(18,0)
                                        DECLARE @FROM_DATE DATETIME
                                        DECLARE @TO_DATE DATETIME
                                        DECLARE @_DATE DATETIME

                                        EXEC GETQTR_TIMING @REPORT_DATE_ORG_1, 0, 5, @FROM_DATE_ORG_1 OUTPUT, @TO_DATE_ORG_1 OUTPUT
                                        EXEC GETQTR_TIMING @REPORT_DATE_ORG_2, 0, 5, @FROM_DATE_ORG_2 OUTPUT, @TO_DATE_ORG_2 OUTPUT

                                        SELECT * INTO #TMP_R_VEHICLE FROM VW_R_VEHICLE WHERE PK_ID IN( 
                                        SELECT DISTINCT SH.PK_ID_VEHICLE FROM VW_R_VEH_PR_SCAN_HIST SH 
                                        WHERE SCANNED_DATE >= @FROM_DATE_ORG_1 AND SCANNED_DATE <= @TO_DATE_ORG_2 AND SH.PK_ID_DIVISION="+ip.DivisionId+ @")
 
                                        SELECT * INTO #TMP_R_VEH_PR_SCAN_HIST FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE IN(

                                        SELECT DISTINCT SH.PK_ID_VEHICLE FROM VW_R_VEH_PR_SCAN_HIST SH
                                        WHERE SCANNED_DATE >= @FROM_DATE_ORG_1 AND SCANNED_DATE <= @TO_DATE_ORG_2 AND SH.PK_ID_DIVISION="+ip.DivisionId+@")
 
                                        SELECT PK_ID,PK_ID_PROCESS,PK_ID_VEHICLE,PK_ID_DEFECT_RANK,IS_CLOSED,DEFECT_NO,DECLARATION_TYPE,IS_REOCCURED,CREATED_DATE,UPDATE_DATE,DEFECT_STATUS.REINSPECTION_DECISION,
                                        DEFECT_STATUS.PK_ID_RESP_SHOP INTO #TMP_R_VEH_DEFECT_H FROM VW_R_VEH_DEFECT_H VDH
                                        OUTER APPLY(
                                        SELECT TOP 1 REINSPECTION_DECISION,PK_ID_RESP_SHOP FROM VW_R_VEH_DEFECT_D WHERE PK_ID_VEH_DEFECT = VDH.PK_ID ORDER BY PK_ID DESC
                                        )DEFECT_STATUS
                                        WHERE PK_ID_VEHICLE IN(SELECT PK_ID FROM #TMP_R_VEHICLE) AND DEFECT_NO NOT LIKE '" + defectCodeWildcard + @"' AND VDH.PK_ID_DIVISION="+ip.DivisionId+@"
                                        WHILE @CurrentDate < @EndDate

                                        BEGIN

                                        SET @REPORT_DATE = CONVERT(VARCHAR(10), @CurrentDate, 103)
                                        EXEC GETQTR_TIMING @REPORT_DATE, 0, 5, @FROM_DATE OUTPUT, @TO_DATE OUTPUT
                                        SELECT * INTO #TMP_R_VEH_PR_SCAN_HIST_MOD FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE IN(

                                        SELECT DISTINCT SH.PK_ID_VEHICLE FROM #TMP_R_VEH_PR_SCAN_HIST SH
                                        WHERE SCANNED_DATE >= @FROM_DATE AND SCANNED_DATE <= @TO_DATE)
 
                                        SELECT PK_ID_VEHICLE,VEHICLE_ENTRY INTO #TMP_TOTAL_INSPECTION FROM

                                        (SELECT distinct PK_ID_VEHICLE,VEHICLE_ENTRY FROM #TMP_R_VEH_PR_SCAN_HIST_MOD WHERE SCANNED_DATE >= @FROM_DATE AND SCANNED_DATE <= @TO_DATE
                                        AND PK_ID_PROCESS = 0)VEH_INSPECTION_DETAILS
 
                                        SELECT * INTO #TMP_R_VEH_DEFECT_H_MOD FROM #TMP_R_VEH_DEFECT_H VDH WHERE PK_ID_VEHICLE IN(SELECT PK_ID_VEHICLE FROM #TMP_TOTAL_INSPECTION GROUP BY PK_ID_VEHICLE HAVING COUNT(*) > 1)
 
                                        
                                        select CONVERT(DATETIME, CONVERT(DATE, @FROM_DATE)) as _DATE, PK_ID,DEFECT_RESP_SHOP_NAME,TOTAL_VEHICLES.VEHICLES_COUNT,
                                        ISNULL(CONVERT(DECIMAL(5, 2), (CONVERT(DECIMAL(10, 2), TOTAL_VEHICLES.VEHICLES_COUNT) / NULLIF(TOTAL_SHOP_VEHICLES.TOTAL_VEHICLE_COUNT, 0)) * 100), 0) 
                                        AS VEHICLE_PERCENTAGE FROM TB_M_DEFECT_RESP_MASTER DRM
                                        OUTER APPLY(
                                        SELECT COUNT(DISTINCT VDH.PK_ID_VEHICLE) VEHICLES_COUNT FROM #TMP_R_VEH_DEFECT_H_MOD VDH 
                                        LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
                                        JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
                                        LEFT JOIN #TMP_R_VEH_PR_SCAN_HIST_MOD SH ON SH.PK_ID_VEHICLE = VDH.PK_ID_VEHICLE
                                        OUTER APPLY(
                                        SELECT TOP 1 PK_ID_PROCESS FROM #TMP_R_VEH_PR_SCAN_HIST_MOD WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND SCANNED_DATE > VDH.CREATED_DATE ORDER BY PK_ID ASC
                                        )LINE_ENDSCAN_STATUS
                                        WHERE VDH.PK_ID_RESP_SHOP = DRM.PK_ID AND ((SH.PK_ID_PROCESS = 0 AND PM.PK_ID_LINE = SH.PK_ID_LINE)  OR (LM.IS_MANDATORY = 0 AND LINE_ENDSCAN_STATUS.PK_ID_PROCESS = 0)) AND 
                                        VDH.CREATED_DATE >= @FROM_DATE AND VDH.CREATED_DATE <= @TO_DATE AND VDH.DECLARATION_TYPE IN(1,2,3,4) AND 
                                        VDH.IS_REOCCURED = 0 AND VDH.REINSPECTION_DECISION <> 'Not a Defect' AND  VDH.REINSPECTION_DECISION is NOT null
                                        AND VDH.DEFECT_NO NOT LIKE '%CS%'
                                        )TOTAL_VEHICLES
                                        CROSS JOIN ( SELECT SUM(VEHICLE_COUNT) AS TOTAL_VEHICLE_COUNT 
                                        FROM ( SELECT COUNT(DISTINCT VDH.PK_ID_VEHICLE) AS VEHICLE_COUNT FROM #TMP_R_VEH_DEFECT_H_MOD VDH 
                                        LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
                                        JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
                                        LEFT JOIN #TMP_R_VEH_PR_SCAN_HIST_MOD SH ON SH.PK_ID_VEHICLE = VDH.PK_ID_VEHICLE
                                        OUTER APPLY(
                                        SELECT TOP 1 PK_ID_PROCESS FROM #TMP_R_VEH_PR_SCAN_HIST_MOD WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND SCANNED_DATE > VDH.CREATED_DATE ORDER BY PK_ID ASC
                                        )LINE_ENDSCAN_STATUS
                                        WHERE VDH.CREATED_DATE >= @FROM_DATE AND VDH.CREATED_DATE <= @TO_DATE AND 
                                        ((SH.PK_ID_PROCESS = 0 AND PM.PK_ID_LINE = SH.PK_ID_LINE)  OR (LM.IS_MANDATORY = 0 AND LINE_ENDSCAN_STATUS.PK_ID_PROCESS = 0)) AND 
                                        VDH.DECLARATION_TYPE IN(1, 2, 3, 4) AND VDH.IS_REOCCURED = 0 
                                        AND VDH.REINSPECTION_DECISION <> 'Not a Defect' AND VDH.REINSPECTION_DECISION IS NOT NULL AND VDH.DEFECT_NO NOT LIKE '%CS%'
                                        GROUP BY VDH.PK_ID_RESP_SHOP ) AS DEFECTS
                                        )AS TOTAL_SHOP_VEHICLES
                                        SET @CurrentDate = DATEADD(DAY, 1, @CurrentDate);
                                        DROP TABLE #TMP_R_VEH_DEFECT_H_MOD;
                                        DROP TABLE #TMP_R_VEH_PR_SCAN_HIST_MOD;
                                        DROP TABLE #TMP_TOTAL_INSPECTION;
                                        END
                                        DROP TABLE #TMP_R_VEH_PR_SCAN_HIST;
                                        DROP TABLE #TMP_R_VEHICLE;
                                        DROP TABLE #TMP_R_VEH_DEFECT_H;");


                QuerListsDirectPass.Add(@"DECLARE @REPORT_DATE_ORG_1 VARCHAR(50) = '" + todaysdateFormat1 + @"';
                                        DECLARE @REPORT_DATE_ORG_2 VARCHAR(50) = '" + todaysdateFormat1 + @"';
                                        DECLARE @FROM_DATE_ORG_1 DATETIME
                                        DECLARE @TO_DATE_ORG_1 DATETIME
                                        DECLARE @FROM_DATE_ORG_2 DATETIME
                                        DECLARE @TO_DATE_ORG_2 DATETIME
                                        DECLARE @REPORT_DATE VARCHAR(50) = '" + todaysdateFormat2 + @"';
                                        DECLARE @EndDate DATE = DATEADD(DAY, 1, @REPORT_DATE);
                                        DECLARE @CurrentDate DATE = @REPORT_DATE; 
                                        DECLARE @TOTAL_VEHICLES NUMERIC(18,0)
                                        DECLARE @TOTAL_INSPECTION NUMERIC(18,0)
                                        DECLARE @RE_FEED_NOS NUMERIC(18,0)
                                        DECLARE @FROM_DATE DATETIME
                                        DECLARE @TO_DATE DATETIME
                                        DECLARE @_DATE DATETIME

                                        EXEC GETQTR_TIMING @REPORT_DATE_ORG_1, 0, 5, @FROM_DATE_ORG_1 OUTPUT, @TO_DATE_ORG_1 OUTPUT
                                        EXEC GETQTR_TIMING @REPORT_DATE_ORG_2, 0, 5, @FROM_DATE_ORG_2 OUTPUT, @TO_DATE_ORG_2 OUTPUT
 
                                        SELECT * INTO #TMP_R_VEHICLE FROM VW_R_VEHICLE WHERE PK_ID IN( 
                                        SELECT DISTINCT SH.PK_ID_VEHICLE FROM VW_R_VEH_PR_SCAN_HIST SH 
                                        WHERE SCANNED_DATE >= @FROM_DATE_ORG_1 AND SCANNED_DATE <= @TO_DATE_ORG_2 AND SH.PK_ID_DIVISION="+ip.DivisionId+ @") 
 
                                        SELECT * INTO #TMP_R_VEH_PR_SCAN_HIST FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE IN(
                                        SELECT DISTINCT SH.PK_ID_VEHICLE FROM VW_R_VEH_PR_SCAN_HIST SH
                                        WHERE SCANNED_DATE >= @FROM_DATE_ORG_1 AND SCANNED_DATE <= @TO_DATE_ORG_2 AND PK_ID_DIVISION="+ip.DivisionId+@"
                                        )
 
                                        SELECT PK_ID,PK_ID_PROCESS,PK_ID_VEHICLE,PK_ID_DEFECT_RANK,IS_CLOSED,DEFECT_NO,DECLARATION_TYPE,IS_REOCCURED,CREATED_DATE,UPDATE_DATE,DEFECT_STATUS.REINSPECTION_DECISION,
                                        DEFECT_STATUS.PK_ID_RANK INTO #TMP_R_VEH_DEFECT_H FROM VW_R_VEH_DEFECT_H VDH
                                        OUTER APPLY(
                                        SELECT TOP 1 REINSPECTION_DECISION,PK_ID_RANK FROM VW_R_VEH_DEFECT_D WHERE PK_ID_VEH_DEFECT = VDH.PK_ID ORDER BY PK_ID DESC
                                        )DEFECT_STATUS
                                        WHERE PK_ID_VEHICLE IN(SELECT PK_ID FROM #TMP_R_VEHICLE) AND DEFECT_NO NOT LIKE '" + defectCodeWildcard + @"' AND VDH.PK_ID_DIVISION="+ip.DivisionId+@"
                                        WHILE @CurrentDate < @EndDate
                                        BEGIN

                                        SET @REPORT_DATE = CONVERT(VARCHAR(10), @CurrentDate, 103)
                                        EXEC GETQTR_TIMING @REPORT_DATE, 0, 5, @FROM_DATE OUTPUT, @TO_DATE OUTPUT
 
                                        SELECT * INTO #TMP_R_VEH_PR_SCAN_HIST_MOD FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE IN(
                                        SELECT DISTINCT SH.PK_ID_VEHICLE FROM #TMP_R_VEH_PR_SCAN_HIST SH
                                        WHERE SCANNED_DATE >= @FROM_DATE AND SCANNED_DATE <= @TO_DATE
                                        )
 
                                        SELECT PK_ID_VEHICLE,VEHICLE_ENTRY INTO #TMP_TOTAL_INSPECTION FROM
                                        (SELECT distinct PK_ID_VEHICLE,VEHICLE_ENTRY FROM #TMP_R_VEH_PR_SCAN_HIST_MOD WHERE SCANNED_DATE >= @FROM_DATE AND SCANNED_DATE <= @TO_DATE
                                        AND PK_ID_PROCESS = 0)VEH_INSPECTION_DETAILS
                                        SELECT * INTO #TMP_R_VEH_DEFECT_H_MOD FROM #TMP_R_VEH_DEFECT_H VDH WHERE PK_ID_VEHICLE IN(SELECT PK_ID_VEHICLE FROM #TMP_TOTAL_INSPECTION GROUP BY PK_ID_VEHICLE HAVING COUNT(*) > 1)

                                        
                                        SELECT CONVERT(DATETIME, CONVERT(DATE, @FROM_DATE)) as _DATE, PK_ID as PK_ID_RANK,DEFECT_RANK_NAME,TOTAL_VEHICLES.VEHICLES_COUNT ,
                                        ISNULL(CONVERT(DECIMAL(5, 2), (CONVERT(DECIMAL(10, 2), TOTAL_VEHICLES.VEHICLES_COUNT) / NULLIF(TOTAL_SHOP_VEHICLES.TOTAL_VEHICLE_COUNT, 0)) * 100), 0) 
                                        AS VEHICLE_PERCENTAGE
                                        FROM TB_M_DEFECT_RANK_MASTER DRM
                                        OUTER APPLY(
                                        SELECT COUNT(DISTINCT VDH.PK_ID_VEHICLE) VEHICLES_COUNT FROM #TMP_R_VEH_DEFECT_H_MOD VDH 
                                        LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
                                        JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
                                        LEFT JOIN #TMP_R_VEH_PR_SCAN_HIST_MOD SH ON SH.PK_ID_VEHICLE = VDH.PK_ID_VEHICLE
                                        OUTER APPLY(
                                        SELECT TOP 1 PK_ID_PROCESS FROM #TMP_R_VEH_PR_SCAN_HIST_MOD WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND SCANNED_DATE > VDH.CREATED_DATE ORDER BY PK_ID ASC
                                        )LINE_ENDSCAN_STATUS
                                        WHERE VDH.PK_ID_RANK = DRM.PK_ID AND ((SH.PK_ID_PROCESS = 0 AND PM.PK_ID_LINE = SH.PK_ID_LINE)  OR (LM.IS_MANDATORY = 0 AND LINE_ENDSCAN_STATUS.PK_ID_PROCESS = 0)) AND 
                                        VDH.CREATED_DATE >= @FROM_DATE AND VDH.CREATED_DATE <= @TO_DATE AND VDH.DECLARATION_TYPE IN(1,2,3,4) AND 
                                        VDH.IS_REOCCURED = 0 AND VDH.REINSPECTION_DECISION <> 'Not a Defect' AND  VDH.REINSPECTION_DECISION is NOT null
                                        AND VDH.DEFECT_NO NOT LIKE '%CS%'
                                        )TOTAL_VEHICLES
                                        CROSS JOIN ( SELECT SUM(VEHICLE_COUNT) AS TOTAL_VEHICLE_COUNT 
                                        FROM ( SELECT COUNT(DISTINCT VDH.PK_ID_VEHICLE) AS VEHICLE_COUNT FROM #TMP_R_VEH_DEFECT_H_MOD VDH 
                                        LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
                                        JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
                                        LEFT JOIN #TMP_R_VEH_PR_SCAN_HIST_MOD SH ON SH.PK_ID_VEHICLE = VDH.PK_ID_VEHICLE
                                        OUTER APPLY(
                                        SELECT TOP 1 PK_ID_PROCESS FROM #TMP_R_VEH_PR_SCAN_HIST_MOD WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND SCANNED_DATE > VDH.CREATED_DATE ORDER BY PK_ID ASC
                                        )LINE_ENDSCAN_STATUS
                                        WHERE VDH.CREATED_DATE >= @FROM_DATE AND VDH.CREATED_DATE <= @TO_DATE AND 
                                        ((SH.PK_ID_PROCESS = 0 AND PM.PK_ID_LINE = SH.PK_ID_LINE)  OR (LM.IS_MANDATORY = 0 AND LINE_ENDSCAN_STATUS.PK_ID_PROCESS = 0)) AND 
                                        VDH.DECLARATION_TYPE IN(1, 2, 3, 4) AND VDH.IS_REOCCURED = 0 
                                        AND VDH.REINSPECTION_DECISION <> 'Not a Defect' AND VDH.REINSPECTION_DECISION IS NOT NULL AND VDH.DEFECT_NO NOT LIKE '%CS%'
                                        GROUP BY VDH.PK_ID_RANK ) AS DEFECTS
                                        )AS TOTAL_SHOP_VEHICLES
                                        SET @CurrentDate = DATEADD(DAY, 1, @CurrentDate);
 
                                        DROP TABLE #TMP_R_VEH_DEFECT_H_MOD;
                                        DROP TABLE #TMP_R_VEH_PR_SCAN_HIST_MOD;
                                        DROP TABLE #TMP_TOTAL_INSPECTION;

                                        END
                                        DROP TABLE #TMP_R_VEH_PR_SCAN_HIST;
                                        DROP TABLE #TMP_R_VEHICLE;
                                        DROP TABLE #TMP_R_VEH_DEFECT_H;");
            }

            rc = dbc.ExecuteSql(ref errorMessage, QuerListsDirectPass, ref tmpDataDirectPass);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<zeroDefectVeh> directPassVehFun = new List<zeroDefectVeh>();
            List<zeroDefectVeh> directPassVehTrim = new List<zeroDefectVeh>();
            List<zeroDefectVeh> directPassVehFinal = new List<zeroDefectVeh>();
            List<zeroDefectVeh> directPassVehCNG = new List<zeroDefectVeh>();
            List<shopReInsp> shopWiseReInspVehicle = new List<shopReInsp>();
            List<rankReInsp> rankWiseReInspVehicle = new List<rankReInsp>();

            if (tmpDataDirectPass.Tables.Count > 0)
            {

                if (tmpDataDirectPass.Tables["Table1"].Rows.Count > 0)
                {
                    foreach (DataRow row in tmpDataDirectPass.Tables["Table1"].Rows)
                    {
                        zeroDefectVeh tmpveh = new zeroDefectVeh();
                        tmpveh.PK_ID_VEHICLE = Convert.ToInt64(row["PK_ID_VEHICLE"]);
                        tmpveh.PK_ID_LINE = Convert.ToInt64(row["PK_ID_LINE"]);
                        tmpveh.VEH_SCANNED_DATE = Convert.ToDateTime(row["SCANNED_DATE"]);
                        directPassVehFun.Add(tmpveh);
                    }

                }
                if (tmpDataDirectPass.Tables["Table2"].Rows.Count > 0)
                {
                    foreach (DataRow row in tmpDataDirectPass.Tables["Table2"].Rows)
                    {
                        zeroDefectVeh tmpveh = new zeroDefectVeh();
                        tmpveh.PK_ID_VEHICLE = Convert.ToInt64(row["PK_ID_VEHICLE"]);
                        tmpveh.PK_ID_LINE = Convert.ToInt64(row["PK_ID_LINE"]);
                        tmpveh.VEH_SCANNED_DATE = Convert.ToDateTime(row["SCANNED_DATE"]);
                        directPassVehTrim.Add(tmpveh);
                    }

                }
                if (tmpDataDirectPass.Tables["Table3"].Rows.Count > 0)
                {
                    foreach (DataRow row in tmpDataDirectPass.Tables["Table3"].Rows)
                    {
                        zeroDefectVeh tmpveh = new zeroDefectVeh();
                        tmpveh.PK_ID_VEHICLE = Convert.ToInt64(row["PK_ID_VEHICLE"]);
                        tmpveh.PK_ID_LINE = Convert.ToInt64(row["PK_ID_LINE"]);
                        tmpveh.VEH_SCANNED_DATE = Convert.ToDateTime(row["SCANNED_DATE"]);
                        directPassVehFinal.Add(tmpveh);
                    }

                }
                if (tmpDataDirectPass.Tables["Table4"].Rows.Count > 0)
                {
                    foreach (DataRow row in tmpDataDirectPass.Tables["Table4"].Rows)
                    {
                        zeroDefectVeh tmpveh = new zeroDefectVeh();
                        tmpveh.PK_ID_VEHICLE = Convert.ToInt64(row["PK_ID_VEHICLE"]);
                        tmpveh.PK_ID_LINE = Convert.ToInt64(row["PK_ID_LINE"]);
                        tmpveh.VEH_SCANNED_DATE = Convert.ToDateTime(row["SCANNED_DATE"]);
                        directPassVehCNG.Add(tmpveh);
                    }

                }
                if (tmpDataDirectPass.Tables["Table5"].Rows.Count > 0)
                {
                    foreach (DataRow row in tmpDataDirectPass.Tables["Table5"].Rows)
                    {
                        shopReInsp tmpveh = new shopReInsp();
                        tmpveh._DATE = Convert.ToDateTime(row["_DATE"]);
                        tmpveh.PK_ID_SHOP = Convert.ToInt64(row["PK_ID_SHOP"]);
                        tmpveh.SHOP_NAME = row["SHOP_NAME"].ToString();
                        tmpveh.VEHICLE_COUNT = Convert.ToInt64(row["VEHICLE_COUNT"]);
                        tmpveh.VEHICLE_PERCENTAGE = row["VEHICLE_PERCENTAGE"].ToString();
                        shopWiseReInspVehicle.Add(tmpveh);
                    }

                }
                if (tmpDataDirectPass.Tables["Table6"].Rows.Count > 0)
                {
                    foreach (DataRow row in tmpDataDirectPass.Tables["Table6"].Rows)
                    {
                        rankReInsp tmpveh = new rankReInsp();
                        tmpveh._DATE = Convert.ToDateTime(row["_DATE"]);
                        tmpveh.PK_ID_RANK = Convert.ToInt64(row["PK_ID_RANK"]);
                        tmpveh.RANK_NAME = row["RANK_NAME"].ToString();
                        tmpveh.VEHICLE_COUNT = Convert.ToInt64(row["VEHICLE_COUNT"]);
                        tmpveh.VEHICLE_PERCENTAGE = row["VEHICLE_PERCENTAGE"].ToString();
                        rankWiseReInspVehicle.Add(tmpveh);
                    }

                }

                if (isTodaysDataRequired)
                {
                    if (tmpDataDirectPass.Tables["Table7"].Rows.Count > 0)
                    {
                        foreach (DataRow row in tmpDataDirectPass.Tables["Table7"].Rows)
                        {
                            shopReInsp tmpveh = new shopReInsp();
                            tmpveh._DATE = Convert.ToDateTime(row["_DATE"]);
                            tmpveh.PK_ID_SHOP = Convert.ToInt64(row["PK_ID"]);
                            tmpveh.SHOP_NAME = row["DEFECT_RESP_SHOP_NAME"].ToString();
                            tmpveh.VEHICLE_COUNT = Convert.ToInt64(row["VEHICLES_COUNT"]);
                            tmpveh.VEHICLE_PERCENTAGE = row["VEHICLE_PERCENTAGE"].ToString();
                            shopWiseReInspVehicle.Add(tmpveh);
                        }

                    }

                    if (tmpDataDirectPass.Tables["Table8"].Rows.Count > 0)
                    {
                        foreach (DataRow row in tmpDataDirectPass.Tables["Table8"].Rows)
                        {
                            rankReInsp tmpveh = new rankReInsp();
                            tmpveh._DATE = Convert.ToDateTime(row["_DATE"]);
                            tmpveh.PK_ID_RANK = Convert.ToInt64(row["PK_ID_RANK"]);
                            tmpveh.RANK_NAME = row["DEFECT_RANK_NAME"].ToString();
                            tmpveh.VEHICLE_COUNT = Convert.ToInt64(row["VEHICLES_COUNT"]);
                            tmpveh.VEHICLE_PERCENTAGE = row["VEHICLE_PERCENTAGE"].ToString();
                            rankWiseReInspVehicle.Add(tmpveh);
                        }

                    }
                }

            }


            int divID = ip.DivisionId;

            if (ip.DPVNO == "NOS")
            {
                DateTime startDateInput = startDateNew;
                for (int i = 0; i <= NoOfDays; i++)
                {
                    DateTime loopDate = startDateInput.AddDays(i);
                    decimal year = Convert.ToDecimal(loopDate.Year);


                    TB_M_CALENDER_MASTER tmpCalenderNew = new TB_M_CALENDER_MASTER();
                    List<TB_M_SHIFT_TIMING_MASTER> tmpShiftTimingNew = new List<TB_M_SHIFT_TIMING_MASTER>();
                    if (ip.shift != "ALL")
                    {
                        decimal shift = Convert.ToDecimal(ip.shift);

                        tmpCalenderNew = tmpCalender.First(X => loopDate >= X.FROM_DATE && loopDate <= X.TO_DATE && X.YEAR == year && X.PK_ID_SHIFT == shift);

                        tmpShiftTimingNew = tmpShiftTming.Where(X => X.PK_ID == tmpCalenderNew.PK_ID_SHIFT_TIMING && X.SHIFT_YEAR == year).ToList();

                        if (tmpShiftTimingNew.Count > 1)
                        {
                            string tmptmrsDate = loopDate.AddDays(1).ToString("yyyy-MM-dd");
                            dateFrom = loopDate.ToString("yyyy-MM-dd") + " " + tmpShiftTimingNew[0].FROM_TIME;

                            dateTo = tmptmrsDate + " " + tmpShiftTimingNew[1].TO_TIME;
                        }
                        if (tmpShiftTimingNew.Count == 1)
                        {
                            dateFrom = loopDate.ToString("yyyy-MM-dd") + " " + tmpShiftTimingNew[0].FROM_TIME;
                            dateTo = loopDate.ToString("yyyy-MM-dd") + " " + tmpShiftTimingNew[0].TO_TIME;

                        }
                        startDateNew = Convert.ToDateTime(dateFrom);
                        endDateNew = Convert.ToDateTime(dateTo);
                    }
                    else
                    {
                        DateTime tmpnewDate = loopDate;
                        string tmptmrsDate = tmpnewDate.AddDays(1).ToString("yyyy-MM-dd");

                        dateFrom = loopDate.ToString("yyyy-MM-dd") + " " + _startTime;
                        dateTo = tmptmrsDate + " " + _endTime;

                        startDateNew = Convert.ToDateTime(dateFrom);
                        endDateNew = Convert.ToDateTime(dateTo);
                    }

                    List<TB_R_VEHICLE_DETAILS> tmp = new List<TB_R_VEHICLE_DETAILS>();
                    tmp = tmpVehDefectDetails.Where(X => X.DEFECT_CREATED_DATE > startDateNew && X.DEFECT_CREATED_DATE < endDateNew).ToList();
                    //var tmpdjoin = (from vdet in tmp join defh in tmpDefectH on vdet.PK_ID_DEFECT_H equals defh.PK_ID select vdet).ToList();
                    int tmpOverAllDok = dokVehicle.Where(X => X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew).GroupBy(Y => Y.PK_ID).Distinct().Count();
                    int FinalLineOverallCount = finalVehicle.Where(X => X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew).GroupBy(Y => Y.PK_ID).Distinct().Count();
                    int TotalVeh = tmpScanHistory.Where(X => X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew && X.ACTION_INITIATED != 0).GroupBy(Y => Y.PK_ID_VEHICLE).Count();
                    int uniqueVeh = uniqueVehList.Where(X => X.VEH_CREATED_DATE >= startDateNew && X.VEH_CREATED_DATE <= endDateNew).GroupBy(Y => Y.PK_ID_VEHICLE).Count();
                    int uniqueVeh1 = uniqueVehList.Where(X => X.VEH_CREATED_DATE >= startDateNew && X.VEH_CREATED_DATE <= endDateNew &&
                                                        X.VEH_SCANNED_DATE >= startDateNew && X.VEH_SCANNED_DATE <= endDateNew && X.PK_ID_DIVISION == divID
                                                        && X.ACTION_INITIATED != 0).GroupBy(Y => Y.PK_ID_VEHICLE).Count();
                    int plantStock = TotalVeh - uniqueVeh1;
                    //int zeroDefectCount = zeroDefectVehs.Where(X => X.VEH_SCANNED_DATE >= startDateNew && X.VEH_SCANNED_DATE <= endDateNew).GroupBy(Y => Y.PK_ID_VEHICLE).Distinct().Count();
                    int r0Count = tmpVehR0Details.Where(x => x.GALC_RO_DATE > startDateNew && x.GALC_RO_DATE < endDateNew).GroupBy(Y=>Y.PK_ID).Count();
                    int zeroDefectCount = r0Count - withDefectVehs.Where(x => x.GALC_RO_DATE > startDateNew && x.GALC_RO_DATE < endDateNew).GroupBy(Y => Y.PK_ID_VEHICLE).Distinct().Count();
                    DateTime displayDate = dateFromFormat.AddDays(i);
                    double[] tmpArray;
                    //double[] tmpShopArray;
                    if (ip.PlantCode == "PLANT 2")
                    {
                        tmpArray = new double[457];
                    }
                    else
                    {
                        tmpArray = new double[412];
                        //tmpArray = new double[457];
                    }
                    //double[] tmpArray = new double[412];
                    double[] tmpShopArray = new double[247];
                    double[] tmpRankArray = new double[76];

                    tmpDatesList.Add(displayDate.ToString("dd-MM-yyyy"));

                    //tmpRankArray[0] = tmpShopArray[0] = tmpArray[0] = displayDate.ToString("dd-MM-yyyy");
                    tmpRankArray[0] = tmpShopArray[0] = tmpArray[0] = uniqueVeh;
                    tmpRankArray[1] = tmpShopArray[1] = tmpArray[1] = r0Count;
                    tmpRankArray[2] = tmpShopArray[2] = tmpArray[2] = TotalVeh;
                    tmpRankArray[3] = tmpShopArray[3] = tmpArray[3] = uniqueVeh1;
                    tmpRankArray[4] = tmpShopArray[4] = tmpArray[4] = plantStock;
                    tmpRankArray[5] = tmpShopArray[5] = tmpArray[5] = zeroDefectCount;
                    tmpRankArray[6] = tmpShopArray[6] = tmpArray[6] = FinalLineOverallCount - tmpOverAllDok;
                    tmpRankArray[7] = tmpShopArray[7] = tmpArray[7] = tmpOverAllDok;
                    tmpRankArray[8] = tmpShopArray[8] = tmpArray[8] = -1;

                    if (FinalLineOverallCount <= 0)
                    {
                        tmpRankArray[9] = tmpShopArray[9] = tmpArray[9] = ((tmpOverAllDok / 1) * 100);
                    }
                    if (FinalLineOverallCount > 0)
                    {
                        tmpRankArray[9] = tmpShopArray[9] = tmpArray[9] = ((tmpOverAllDok * 100 / FinalLineOverallCount));
                    }
                    tmpRankArray[10] = tmpShopArray[10] = tmpArray[10] = tmp.Where(X => X.PK_ID_DEFECT_H != null && X.PK_ID_LINE != 17 && X.DEFECT_LINE != "CS" && X.DEFECT_LINE != "EX").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count();
                    tmpRankArray[11] = tmpShopArray[11] = tmpArray[11] = tmp.Where(X => X.DPVSTATUS == "ONLINE" && X.PK_ID_LINE != 17 && X.DEFECT_LINE != "CS" && X.DEFECT_LINE != "EX").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count();
                    tmpRankArray[12] = tmpShopArray[12] = tmpArray[12] = tmp.Where(X => X.DPVSTATUS == "OFFLINE" && X.PK_ID_LINE != 17 && X.DEFECT_LINE != "CS" && X.DEFECT_LINE != "EX").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count();
                    tmpRankArray[13] = tmpShopArray[13] = tmpArray[13] = tmp.Where(X => (X.DECLARATION_TYPE == "1" || X.DECLARATION_TYPE == "2" || X.DECLARATION_TYPE == "3") && X.PK_ID_LINE != 17 && X.DEFECT_LINE != "CS" && X.DEFECT_LINE != "EX").
                    GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count();
                    tmpRankArray[14] = tmpShopArray[14] = tmpArray[14] = tmp.Where(X => X.DECLARATION_TYPE == "4" && X.PK_ID_LINE != _ppoInspectionValue && X.DEFECT_LINE != "CS" && X.DEFECT_LINE != "EX").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count();
                    tmpRankArray[15] = tmpShopArray[15] = tmpArray[15] = -1;
                    int numberCount = 16;
                    int ShopnumberCount = 16;
                    int RanknumberCount = 16;

                    int tmpOverAllDokEXP = dokExpVehicle.Where(X => X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew).GroupBy(Y => Y.PK_ID).Distinct().Count();
                    int FinalLineOverallCountExp = finalExpVehicle.Where(X => X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew).GroupBy(Y => Y.PK_ID).Distinct().Count();

                    if (ip.lineId != "ALL")
                    {
                        for (int j = 0; j < tmpLine.Count; j++)
                        {
                            if (ip.PlantCode != "PLANT 2")
                            {
                                /* if (tmpLine[j].PK_ID == 16)*/
                                if (tmpLine[j].PK_ID == _manufacturingInspectionValue)
                                {
                                    continue;
                                }
                            }
                            if (ip.lineId == tmpLine[j].PK_ID.ToString())
                            {
                                List<TB_R_VEHICLE_DETAILS> tmpLineList = new List<TB_R_VEHICLE_DETAILS>();
                                List<TB_R_VEHICLE_DETAILS> tmpLineList1 = new List<TB_R_VEHICLE_DETAILS>();
                                tmpLineList = tmp.Where(X => X.DEFECT_LINE.ToUpper() == tmpLine[j].LINE_CODE).ToList();
                                List<offVehicles> offVehiclesList1 = new List<offVehicles>();
                                offVehiclesList1 = offVehiclesList.Where(X => X.LINE_CODE == tmpLine[j].LINE_CODE).ToList();
                                //offVehiclesList1 = offVehiclesList;
                                tmpLineList1 = tmpLineList.Where(X => X.FINAL_LINE_SCAN_DATE >= startDateNew && X.FINAL_LINE_SCAN_DATE <= endDateNew).ToList();
                                //int offlineCount = tmpLineList1.Where(X => !offVehiclesList1.Any(Y => Y.PK_ID == X.PK_ID_DEFECT_H)).GroupBy(Y => Y.PK_ID_VEHICLE).Distinct().Count();
                                int offlineCount = offVehiclesList1.Where(Y => Y.SCANNED_DATE >= startDateNew && Y.SCANNED_DATE <= endDateNew).GroupBy(X => X.PK_ID).Distinct().Count();
                                List<VW_R_VEH_PR_SCAN_HIST> tmpscanList = new List<VW_R_VEH_PR_SCAN_HIST>();
                                tmpscanList = tmpScanHistory.Where(X => X.PK_ID_LINE == tmpLine[j].PK_ID && X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew && X.PK_ID_PROCESS == 0).ToList();
                                int TotalVehLineWise = tmpscanList.GroupBy(X => X.PK_ID_VEHICLE).Count();

                                /* if (tmpLine[j].PK_ID == 17)*/
                                if (tmpLine[j].PK_ID == _ppoInspectionValue)
                                {
                                    if (FinalLineOverallCountExp <= 0)
                                    {
                                        tmpArray[numberCount] = tmpArray[6] = ((tmpOverAllDokEXP / 1) * 100);

                                    }
                                    if (FinalLineOverallCountExp > 0)
                                    {
                                        tmpArray[numberCount] = tmpArray[6] = ((tmpOverAllDokEXP * 100 / FinalLineOverallCountExp));

                                    }
                                }
                                else
                                {
                                    if (FinalLineOverallCount <= 0)
                                    {
                                        tmpArray[numberCount] = (((FinalLineOverallCount - offlineCount) * 100 / 1));
                                    }
                                    if (FinalLineOverallCount > 0)
                                    {
                                        tmpArray[numberCount] = (((FinalLineOverallCount - offlineCount) * 100 / FinalLineOverallCount));
                                    }
                                }

                                int directpassCount = 0;

                                /*if (tmpLine[j].PK_ID == 6)*/
                                if (tmpLine[j].PK_ID == _functionInspectionValue)
                                {
                                    directpassCount = directPassVehFun.Where(X => X.VEH_SCANNED_DATE > startDateNew && X.VEH_SCANNED_DATE < endDateNew).GroupBy(X => X.PK_ID_VEHICLE).Count();
                                    if (TotalVehLineWise > 0)
                                    {
                                        tmpArray[numberCount + 1] = (directpassCount * 100) / TotalVehLineWise;
                                    }
                                    else
                                    {
                                        tmpArray[numberCount + 1] = (directpassCount * 100) / 1;
                                    }
                                }

                                /*if (tmpLine[j].PK_ID == 7)*/
                                if (tmpLine[j].PK_ID == _trimInspectionValue)
                                {
                                    directpassCount = directPassVehTrim.Where(X => X.VEH_SCANNED_DATE > startDateNew && X.VEH_SCANNED_DATE < endDateNew).GroupBy(X => X.PK_ID_VEHICLE).Count();
                                    if (TotalVehLineWise > 0)
                                    {
                                        tmpArray[numberCount + 1] = (directpassCount * 100) / TotalVehLineWise;
                                    }
                                    else
                                    {
                                        tmpArray[numberCount + 1] = (directpassCount * 100) / 1;
                                    }
                                }

                                /*if (tmpLine[j].PK_ID == 13)*/
                                if (tmpLine[j].PK_ID == _finalInspectionValue)
                                {
                                    directpassCount = directPassVehFinal.Where(X => X.VEH_SCANNED_DATE > startDateNew && X.VEH_SCANNED_DATE < endDateNew).GroupBy(X => X.PK_ID_VEHICLE).Count();
                                    if (TotalVehLineWise > 0)
                                    {
                                        tmpArray[numberCount + 1] = (directpassCount * 100) / TotalVehLineWise;
                                    }
                                    else
                                    {
                                        tmpArray[numberCount + 1] = (directpassCount * 100) / 1;
                                    }
                                }

                                /*if (tmpLine[j].PK_ID == 14)*/
                                if (tmpLine[j].PK_ID == _cngInspectionValue)
                                {
                                    directpassCount = directPassVehCNG.Where(X => X.VEH_SCANNED_DATE > startDateNew && X.VEH_SCANNED_DATE < endDateNew).GroupBy(X => X.PK_ID_VEHICLE).Count();
                                    if (TotalVehLineWise > 0)
                                    {
                                        tmpArray[numberCount + 1] = (directpassCount * 100) / TotalVehLineWise;
                                    }
                                    else
                                    {
                                        tmpArray[numberCount + 1] = (directpassCount * 100) / 1;
                                    }
                                }
                                tmpArray[numberCount + 2] = tmpLineList.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count();
                                tmpArray[numberCount + 3] = tmpLineList.Where(X => X.DPVSTATUS == "ONLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count();
                                tmpArray[numberCount + 4] = tmpLineList.Where(X => X.DPVSTATUS == "OFFLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count();
                                tmpArray[numberCount + 5] = tmpLineList.Where(X => X.DECLARATION_TYPE == "1" || X.DECLARATION_TYPE == "2" || X.DECLARATION_TYPE == "3").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count(); ;
                                tmpArray[numberCount + 6] = tmpLineList.Where(X => X.DECLARATION_TYPE == "4").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count(); ;
                                tmpArray[numberCount + 7] = -1;

                                numberCount = numberCount + 8;


                                if (ip.shopId != "ALL")
                                {
                                    for (int k = 0; k < tmpShop.Count; k++)
                                    {
                                        if (ip.shopId == tmpShop[k].PK_ID.ToString())
                                        {
                                            tmpArray[numberCount] = tmpLineList.Where(X => X.PK_ID_SHOP == tmpShop[k].PK_ID).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count(); ;
                                        }
                                        else
                                        {
                                            tmpArray[numberCount] = 0;
                                        }
                                        numberCount++;
                                    }
                                }
                                else
                                {
                                    for (int k = 0; k < tmpShop.Count; k++)
                                    {
                                        tmpArray[numberCount] = tmpLineList.Where(X => X.PK_ID_SHOP == tmpShop[k].PK_ID).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count(); ;
                                        numberCount++;
                                    }
                                }

                                tmpArray[numberCount] = -1;
                                numberCount++;
                                if (ip.rankId != "ALL")
                                {
                                    for (int l = 0; l < tmpRank.Count; l++)
                                    {
                                        if (ip.rankId == tmpRank[l].PK_ID.ToString())
                                        {
                                            tmpArray[numberCount] = tmpLineList.Where(X => X.PK_ID_RANK == tmpRank[l].PK_ID).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count(); ;
                                        }
                                        else
                                        {
                                            tmpArray[numberCount] = 0;
                                        }
                                        numberCount++;
                                    }

                                }
                                else
                                {
                                    for (int l = 0; l < tmpRank.Count; l++)
                                    {
                                        tmpArray[numberCount] = tmpLineList.Where(X => X.PK_ID_RANK == tmpRank[l].PK_ID).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count(); ;
                                        numberCount++;
                                    }
                                }
                                tmpArray[numberCount] = -1;
                                numberCount++;


                                int uniqueVehLineWise = tmpVehN0Details.Where(X => X.CREATED_DATE >= startDateNew && X.CREATED_DATE <= endDateNew && tmpScanHistory.Any(Y => Y.PK_ID_VEHICLE == X.PK_ID && Y.PK_ID_LINE == tmpLine[j].PK_ID && Y.ACTION_INITIATED != 0)).Count();
                                int plantStockLineWise = TotalVehLineWise - uniqueVehLineWise;

                                tmpArray[numberCount] = TotalVehLineWise;
                                numberCount++;
                                tmpArray[numberCount] = uniqueVehLineWise;
                                numberCount++;
                                tmpArray[numberCount] = plantStockLineWise;
                                numberCount++;
                                tmpArray[numberCount] = -1;
                                numberCount++;

                                tmpArray[numberCount] = tmpScanHistory.Where(X => X.PK_ID_LINE == tmpLine[j].PK_ID && X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew && X.PK_ID_PROCESS == 0).GroupBy(Y => new { Y.PK_ID_VEHICLE, Y.VEHICLE_ENTRY }).Count();
                                numberCount++;

                                List<decimal> tempValues = tmpScanHistory.Where(X => X.PK_ID_LINE == tmpLine[j].PK_ID && X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew && X.PK_ID_PROCESS == 0 && X.VEHICLE_ENTRY == 1).GroupBy(Y => Y.PK_ID_VEHICLE).Select(x => x.Key).ToList();

                                tmpArray[numberCount] = tmpScanHistory.Where(X => X.PK_ID_LINE == tmpLine[j].PK_ID && X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew && X.PK_ID_PROCESS == 0 &&
                                                        tempValues.Contains(X.PK_ID_VEHICLE)).GroupBy(Y => new { Y.PK_ID_VEHICLE, Y.VEHICLE_ENTRY }).Count();
                                numberCount++;
                                tmpArray[numberCount] = (Convert.ToInt32(tmpArray[numberCount - 2]) - Convert.ToInt32(tmpArray[numberCount - 1]));
                                numberCount++;
                                tmpArray[numberCount] = -1;
                                numberCount++;
                                if (TotalVehLineWise > 0)
                                {
                                    decimal TotalvehReinp = Math.Round(((Convert.ToInt32(tmpArray[numberCount - 4]) - TotalVehLineWise) / Convert.ToDecimal(TotalVehLineWise) * 100), 2);
                                    string[] one = TotalvehReinp.ToString().Split('.');
                                    tmpArray[numberCount] = Convert.ToDouble(one[0]);
                                    numberCount++;
                                    decimal FreshVehReinsp = Math.Round(((Convert.ToInt32(tmpArray[numberCount - 4]) - uniqueVehLineWise) / Convert.ToDecimal(TotalVehLineWise) * 100), 2);
                                    string[] two = FreshVehReinsp.ToString().Split('.');
                                    tmpArray[numberCount] = Convert.ToDouble(two[0]);
                                    numberCount++;
                                    decimal plantStockVehReInsp = Math.Round(((Convert.ToInt32(tmpArray[numberCount - 4]) - plantStockLineWise) / Convert.ToDecimal(TotalVehLineWise) * 100), 2);
                                    string[] three = plantStockVehReInsp.ToString().Split('.');
                                    tmpArray[numberCount] = Convert.ToDouble(three[0]);
                                    numberCount++;
                                }
                                else
                                {
                                    tmpArray[numberCount] = 0;
                                    numberCount++;
                                    tmpArray[numberCount] = 0;
                                    numberCount++;
                                    tmpArray[numberCount] = 0;
                                    numberCount++;
                                }



                                tmpArray[numberCount] = -1;
                                numberCount++;

                                //int lineWithDefects = withDefectVehs.Where(X => X.PK_ID_LINE == tmpLine[j].PK_ID && X.PM_PK_ID_LINE == tmpLine[j].PK_ID && X.VEH_SCANNED_DATE >= startDateNew && X.VEH_SCANNED_DATE <= endDateNew).
                                //                  Select(Y => Y.PK_ID_VEHICLE).Distinct().Count();
                                //int lineZeroDefects = TotalVehLineWise - lineWithDefects;
                                int lineWithDefects = withDefectVehs.Where(X => X.PM_PK_ID_LINE == tmpLine[j].PK_ID && X.GALC_RO_DATE >= startDateNew && X.GALC_RO_DATE <= endDateNew).Select(Y => Y.PK_ID_VEHICLE).Distinct().Count();
                                int lineZeroDefects = r0Count - lineWithDefects;
                                tmpArray[numberCount] = lineWithDefects;
                                numberCount++;
                                tmpArray[numberCount] = lineZeroDefects;
                                numberCount++;
                                tmpArray[numberCount] = -1;
                                numberCount++;

                                tmpArray[numberCount] = TotalVehLineWise - directpassCount;
                                numberCount++;

                                tmpArray[numberCount] = directpassCount;
                                numberCount++;

                                tmpArray[numberCount] = -1;
                                numberCount++;
                            }
                            else
                            {
                                tmpArray[numberCount] = 000;
                                tmpArray[numberCount + 1] = 000;
                                tmpArray[numberCount + 2] = 000;
                                tmpArray[numberCount + 3] = 000;
                                tmpArray[numberCount + 4] = 000;
                                tmpArray[numberCount + 5] = 000;
                                tmpArray[numberCount + 6] = 000;
                                tmpArray[numberCount + 7] = -1;
                                tmpArray[numberCount + 8] = 000;
                                tmpArray[numberCount + 9] = 000;
                                tmpArray[numberCount + 10] = 000;
                                tmpArray[numberCount + 11] = 000;
                                tmpArray[numberCount + 12] = 000;
                                tmpArray[numberCount + 13] = 000;
                                tmpArray[numberCount + 14] = 000;
                                tmpArray[numberCount + 15] = 000;
                                tmpArray[numberCount + 16] = 000;
                                tmpArray[numberCount + 17] = 000;
                                tmpArray[numberCount + 18] = 000;
                                tmpArray[numberCount + 19] = -1;
                                tmpArray[numberCount + 20] = 000;
                                tmpArray[numberCount + 21] = 000;
                                tmpArray[numberCount + 22] = 000;
                                tmpArray[numberCount + 23] = 000;
                                tmpArray[numberCount + 24] = 000;
                                tmpArray[numberCount + 25] = -1;
                                tmpArray[numberCount + 26] = 000;
                                tmpArray[numberCount + 27] = 000;
                                tmpArray[numberCount + 28] = 000;
                                tmpArray[numberCount + 29] = -1;
                                tmpArray[numberCount + 30] = 000;
                                tmpArray[numberCount + 31] = 000;
                                tmpArray[numberCount + 32] = 000;
                                tmpArray[numberCount + 33] = -1;
                                tmpArray[numberCount + 34] = 000;
                                tmpArray[numberCount + 35] = 000;
                                tmpArray[numberCount + 36] = 000;
                                tmpArray[numberCount + 37] = -1;
                                tmpArray[numberCount + 38] = 000;
                                tmpArray[numberCount + 39] = 000;
                                tmpArray[numberCount + 40] = -1;
                                tmpArray[numberCount + 41] = 000;
                                tmpArray[numberCount + 42] = 000;
                                tmpArray[numberCount + 43] = -1;
                                numberCount += 44;
                            }
                            //if (j == 7)
                            //{
                            //    break;
                            //}
                            if (ip.PlantCode == "PLANT 2")
                            {
                                if (j == 9)
                                {
                                    break;
                                }
                            }
                        }


                    }
                    else
                    {
                        for (int j = 0; j < tmpLine.Count; j++)
                        {
                            if (ip.PlantCode != "PLANT 2")
                            {
                                if (tmpLine[j].PK_ID == _manufacturingInspectionValue)
                                {
                                    continue;
                                }
                            }
                            List<TB_R_VEHICLE_DETAILS> tmpLineList = new List<TB_R_VEHICLE_DETAILS>();
                            List<TB_R_VEHICLE_DETAILS> tmpLineList1 = new List<TB_R_VEHICLE_DETAILS>();
                            tmpLineList = tmp.Where(X => X.DEFECT_LINE.ToUpper() == tmpLine[j].LINE_CODE).ToList();
                            List<offVehicles> offVehiclesList1 = new List<offVehicles>();
                            offVehiclesList1 = offVehiclesList;
                            offVehiclesList1 = offVehiclesList.Where(X => X.LINE_CODE == tmpLine[j].LINE_CODE).ToList();
                            tmpLineList1 = tmpLineList.Where(X => X.FINAL_LINE_SCAN_DATE >= startDateNew && X.FINAL_LINE_SCAN_DATE <= endDateNew).ToList();
                            //int offlineCount = tmpLineList1.Where(X => !offVehiclesList1.Any(Y => Y.PK_ID == X.PK_ID_DEFECT_H)).GroupBy(Y => Y.PK_ID_VEHICLE).Distinct().Count();
                            int offlineCount = offVehiclesList1.Where(Y => Y.SCANNED_DATE >= startDateNew && Y.SCANNED_DATE <= endDateNew).GroupBy(X => X.PK_ID).Distinct().Count();

                            List<VW_R_VEH_PR_SCAN_HIST> tmpscanList = new List<VW_R_VEH_PR_SCAN_HIST>();
                            tmpscanList = tmpScanHistory.Where(X => X.PK_ID_LINE == tmpLine[j].PK_ID && X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew && X.PK_ID_PROCESS == 0).ToList();
                            int TotalVehLineWise = tmpscanList.GroupBy(X => X.PK_ID_VEHICLE).Count();

                            /* if (tmpLine[j].PK_ID == 17)*/
                            if (tmpLine[j].PK_ID == _ppoInspectionValue)
                            {
                                if (FinalLineOverallCountExp <= 0)
                                {
                                    tmpArray[numberCount] = ((tmpOverAllDokEXP / 1) * 100);
                                }
                                if (FinalLineOverallCountExp > 0)
                                {
                                    tmpArray[numberCount] = ((tmpOverAllDokEXP * 100 / FinalLineOverallCountExp));
                                }
                            }
                            else
                            {
                                if (FinalLineOverallCount <= 0)
                                {
                                    tmpArray[numberCount] = (((FinalLineOverallCount - offlineCount) * 100 / 1));
                                }
                                if (FinalLineOverallCount > 0)
                                {
                                    tmpArray[numberCount] = (((FinalLineOverallCount - offlineCount) * 100 / FinalLineOverallCount));
                                }
                            }

                            int directpassCount = 0;

                            /* if (tmpLine[j].PK_ID == 6)*/
                            if (tmpLine[j].PK_ID == _functionInspectionValue)
                            {
                                directpassCount = directPassVehFun.Where(X => X.VEH_SCANNED_DATE > startDateNew && X.VEH_SCANNED_DATE < endDateNew).GroupBy(X => X.PK_ID_VEHICLE).Count();
                                if (TotalVehLineWise > 0)
                                {
                                    tmpArray[numberCount + 1] = (directpassCount * 100) / TotalVehLineWise;
                                }
                                else
                                {
                                    tmpArray[numberCount + 1] = (directpassCount * 100) / 1;
                                }
                            }

                            /* if (tmpLine[j].PK_ID == 7)*/
                            if (tmpLine[j].PK_ID == _trimInspectionValue)
                            {
                                directpassCount = directPassVehTrim.Where(X => X.VEH_SCANNED_DATE > startDateNew && X.VEH_SCANNED_DATE < endDateNew).GroupBy(X => X.PK_ID_VEHICLE).Count();
                                if (TotalVehLineWise > 0)
                                {
                                    tmpArray[numberCount + 1] = (directpassCount * 100) / TotalVehLineWise;
                                }
                                else
                                {
                                    tmpArray[numberCount + 1] = (directpassCount * 100) / 1;
                                }
                            }

                            /* if (tmpLine[j].PK_ID == 13)*/
                            if (tmpLine[j].PK_ID == _finalInspectionValue)
                            {
                                directpassCount = directPassVehFinal.Where(X => X.VEH_SCANNED_DATE > startDateNew && X.VEH_SCANNED_DATE < endDateNew).GroupBy(X => X.PK_ID_VEHICLE).Count();
                                if (TotalVehLineWise > 0)
                                {
                                    tmpArray[numberCount + 1] = (directpassCount * 100) / TotalVehLineWise;
                                }
                                else
                                {
                                    tmpArray[numberCount + 1] = (directpassCount * 100) / 1;
                                }
                            }

                            if (tmpLine[j].PK_ID == 14)
                            {
                                directpassCount = directPassVehCNG.Where(X => X.VEH_SCANNED_DATE > startDateNew && X.VEH_SCANNED_DATE < endDateNew).GroupBy(X => X.PK_ID_VEHICLE).Count();
                                if (TotalVehLineWise > 0)
                                {
                                    tmpArray[numberCount + 1] = (directpassCount * 100) / TotalVehLineWise;
                                }
                                else
                                {
                                    tmpArray[numberCount + 1] = (directpassCount * 100) / 1;
                                }
                            }

                            tmpArray[numberCount + 2] = tmpLineList.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count();

                            tmpArray[numberCount + 3] = tmpLineList.Where(X => X.DPVSTATUS == "ONLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count();

                            tmpArray[numberCount + 4] = tmpLineList.Where(X => X.DPVSTATUS == "OFFLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count();

                            tmpArray[numberCount + 5] = tmpLineList.Where(X => X.DECLARATION_TYPE == "1" || X.DECLARATION_TYPE == "2" || X.DECLARATION_TYPE == "3").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count();

                            tmpArray[numberCount + 6] = tmpLineList.Where(X => X.DECLARATION_TYPE == "4").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count();

                            tmpArray[numberCount + 7] = -1;


                            numberCount = numberCount + 8;

                            if (ip.shopId != "ALL")
                            {
                                for (int k = 0; k < tmpShop.Count; k++)
                                {
                                    if (ip.shopId == tmpShop[k].PK_ID.ToString())
                                    {
                                        tmpArray[numberCount] = tmpLineList.Where(X => X.PK_ID_SHOP == tmpShop[k].PK_ID).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count();
                                    }
                                    else
                                    {
                                        tmpArray[numberCount] = 0;
                                    }
                                    numberCount++;
                                }
                            }
                            else
                            {
                                for (int k = 0; k < tmpShop.Count; k++)
                                {

                                    tmpArray[numberCount] = tmpLineList.Where(X => X.PK_ID_SHOP == tmpShop[k].PK_ID).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count();
                                    numberCount++;

                                }
                            }
                            tmpArray[numberCount] = -1;
                            numberCount++;

                            if (ip.rankId != "ALL")
                            {
                                for (int l = 0; l < tmpRank.Count; l++)
                                {
                                    if (ip.rankId == tmpRank[l].PK_ID.ToString())
                                    {
                                        tmpArray[numberCount] = tmpLineList.Where(X => X.PK_ID_RANK == tmpRank[l].PK_ID).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count(); ;
                                    }
                                    else
                                    {
                                        tmpArray[numberCount] = 0;
                                    }
                                    numberCount++;
                                }

                            }
                            else
                            {
                                for (int l = 0; l < tmpRank.Count; l++)
                                {

                                    tmpArray[numberCount] = tmpLineList.Where(X => X.PK_ID_RANK == tmpRank[l].PK_ID).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count(); ;
                                    numberCount++;

                                }
                            }
                            tmpArray[numberCount] = -1;
                            numberCount++;






                            //int uniqueVehLineWise = tmpVehN0Details.Where(X => X.CREATED_DATE >= startDateNew && X.CREATED_DATE <= endDateNew && tmpScanHistory.Any(Y => Y.PK_ID_VEHICLE == X.PK_ID && Y.PK_ID_LINE == tmpLine[j].PK_ID && Y.ACTION_INITIATED != 0)).Count();
                            //int uniqueVehLineWise = tmpUniqueVehList.Where(X => tmpScanHistory.Any(Y => Y.PK_ID_LINE == tmpLine[j].PK_ID)).Count();
                            int uniqueVehLineWise = tmpScanHistory.Where(X => X.PK_ID_LINE == tmpLine[j].PK_ID && X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew && X.PK_ID_PROCESS == 0 && X.VEHICLE_ENTRY == 1).GroupBy(Y => Y.PK_ID_VEHICLE).Count();

                            int plantStockLineWise = TotalVehLineWise - uniqueVehLineWise;


                            tmpArray[numberCount] = TotalVehLineWise;
                            numberCount++;

                            tmpArray[numberCount] = uniqueVehLineWise;
                            numberCount++;

                            tmpArray[numberCount] = plantStockLineWise;
                            numberCount++;
                            tmpArray[numberCount] = -1;
                            numberCount++;
                            tmpArray[numberCount] = tmpScanHistory.Where(X => X.PK_ID_LINE == tmpLine[j].PK_ID && X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew && X.PK_ID_PROCESS == 0).GroupBy(Y => new { Y.PK_ID_VEHICLE, Y.VEHICLE_ENTRY }).Count();
                            numberCount++;

                            List<decimal> tempValues = tmpScanHistory.Where(X => X.PK_ID_LINE == tmpLine[j].PK_ID && X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew && X.PK_ID_PROCESS == 0 && X.VEHICLE_ENTRY == 1).GroupBy(Y => Y.PK_ID_VEHICLE).Select(x => x.Key).ToList();

                            tmpArray[numberCount] = tmpScanHistory.Where(X => X.PK_ID_LINE == tmpLine[j].PK_ID && X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew && X.PK_ID_PROCESS == 0 &&
                                                    tempValues.Contains(X.PK_ID_VEHICLE)).GroupBy(Y => new { Y.PK_ID_VEHICLE, Y.VEHICLE_ENTRY }).Count();
                            numberCount++;
                            tmpArray[numberCount] = (Convert.ToInt32(tmpArray[numberCount - 2]) - Convert.ToInt32(tmpArray[numberCount - 1]));
                            numberCount++;
                            tmpArray[numberCount] = -1;
                            numberCount++;
                            if (TotalVehLineWise > 0)
                            {
                                decimal TotalvehReinp = Math.Round(((Convert.ToInt32(tmpArray[numberCount - 4]) - TotalVehLineWise) / Convert.ToDecimal(TotalVehLineWise) * 100), 2);
                                string[] one = TotalvehReinp.ToString().Split('.');
                                tmpArray[numberCount] = Convert.ToDouble(one[0]);
                                numberCount++;
                                decimal FreshVehReinsp = Math.Round(((Convert.ToInt32(tmpArray[numberCount - 4]) - uniqueVehLineWise) / Convert.ToDecimal(TotalVehLineWise) * 100), 2);
                                string[] two = FreshVehReinsp.ToString().Split('.');
                                tmpArray[numberCount] = Convert.ToDouble(two[0]);
                                numberCount++;
                                decimal plantStockVehReInsp = Math.Round(((Convert.ToInt32(tmpArray[numberCount - 4]) - plantStockLineWise) / Convert.ToDecimal(TotalVehLineWise) * 100), 2);
                                string[] three = plantStockVehReInsp.ToString().Split('.');
                                tmpArray[numberCount] = Convert.ToDouble(three[0]);
                                numberCount++;
                            }
                            else
                            {
                                tmpArray[numberCount] = 0;
                                numberCount++;
                                tmpArray[numberCount] = 0;
                                numberCount++;
                                tmpArray[numberCount] = 0;
                                numberCount++;
                            }



                            tmpArray[numberCount] = -1;
                            numberCount++;
                            //tmpArray[numberCount] = "";
                            //numberCount++;

                            //int lineWithDefects = withDefectVehs.Where(X => X.PK_ID_LINE == tmpLine[j].PK_ID && X.PM_PK_ID_LINE == tmpLine[j].PK_ID && X.VEH_SCANNED_DATE >= startDateNew && X.VEH_SCANNED_DATE <= endDateNew).
                            //                      Select(Y => Y.PK_ID_VEHICLE).Distinct().Count();

                            //int lineZeroDefects = TotalVehLineWise - lineWithDefects;
                            int lineWithDefects = withDefectVehs.Where(X => X.PM_PK_ID_LINE == tmpLine[j].PK_ID && X.GALC_RO_DATE >= startDateNew && X.GALC_RO_DATE <= endDateNew).Select(Y => Y.PK_ID_VEHICLE).Distinct().Count();
                            int lineZeroDefects = r0Count - lineWithDefects;

                            tmpArray[numberCount] = lineWithDefects;
                            numberCount++;

                            tmpArray[numberCount] = lineZeroDefects;
                            numberCount++;

                            tmpArray[numberCount] = -1;
                            numberCount++;

                            tmpArray[numberCount] = TotalVehLineWise - directpassCount;
                            numberCount++;

                            tmpArray[numberCount] = directpassCount;
                            numberCount++;

                            tmpArray[numberCount] = -1;
                            numberCount++;

                            //if (j == 7)
                            //{
                            //    break;
                            //}
                            if (ip.PlantCode == "PLANT 2")
                            {
                                if (j == 9)
                                {
                                    break;
                                }
                            }
                            else
                            {
                                if (j == 8)
                                {
                                    break;
                                }
                            }

                        }
                        if (ip.PlantCode == "PLANT 2")
                        { tmpArray[numberCount] = -1; }

                    }

                    LineList.Add(tmpArray);

                    if (ip.shopId != "ALL")
                    {
                        for (int m = 0; m < tmpShop.Count; m++)
                        {
                            if (ip.shopId == tmpShop[m].PK_ID.ToString())
                            {
                                List<TB_R_VEHICLE_DETAILS> tmpShopList = new List<TB_R_VEHICLE_DETAILS>();
                                List<TB_R_VEHICLE_DETAILS> tmpShopList1 = new List<TB_R_VEHICLE_DETAILS>();
                                //tmpShopList = tmp.Where(X => X.PK_ID_SHOP == tmpShop[m].PK_ID && X.PK_ID_LINE != _ppoInspectionValue).ToList();
                                tmpShopList = tmp.Where(X => X.PK_ID_SHOP == tmpShop[m].PK_ID && X.PK_ID_LINE != _ppoInspectionValue && X.PK_ID_LINE != _csInspectionValue).ToList();
                                List<TB_R_VEHICLE_DETAILS> tmpFinalShopList = new List<TB_R_VEHICLE_DETAILS>();
                                tmpFinalShopList = tmpVehDefectDetails.Where(X => X.FINAL_LINE_SCAN_DATE >= startDateNew && X.FINAL_LINE_SCAN_DATE <= endDateNew
                                                   && X.PK_ID_SHOP == tmpShop[m].PK_ID).ToList();

                                List<offVehicles> offVehiclesList1 = new List<offVehicles>();
                                offVehiclesList1 = offVehiclesList.Where(X => X.PK_ID_SHOP == tmpShop[m].PK_ID).ToList();
                                //offVehiclesList1 = offVehiclesList;
                                tmpShopList1 = tmpShopList.Where(X => X.FINAL_LINE_SCAN_DATE >= startDateNew && X.FINAL_LINE_SCAN_DATE <= endDateNew).ToList();
                                //int offlineCount = tmpShopList1.Where(X => !offVehiclesList1.Any(Y => Y.PK_ID == X.PK_ID_DEFECT_H)).GroupBy(Y => Y.PK_ID_VEHICLE).Distinct().Count();
                                int offlineCount = offVehiclesList1.Where(Y => Y.SCANNED_DATE >= startDateNew && Y.SCANNED_DATE <= endDateNew).GroupBy(X => X.PK_ID).Distinct().Count();

                                if (FinalLineOverallCount <= 0)
                                {
                                    tmpShopArray[ShopnumberCount] = (((FinalLineOverallCount - offlineCount) * 100 / 1));
                                }
                                if (FinalLineOverallCount > 0)
                                {
                                    tmpShopArray[ShopnumberCount] = (((FinalLineOverallCount - offlineCount) * 100 / FinalLineOverallCount));
                                }

                                tmpShopArray[ShopnumberCount + 1] = tmpShopList.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count();
                                tmpShopArray[ShopnumberCount + 2] = tmpShopList.Where(X => X.DPVSTATUS == "ONLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count();
                                tmpShopArray[ShopnumberCount + 3] = tmpShopList.Where(X => X.DPVSTATUS == "OFFLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count();
                                tmpShopArray[ShopnumberCount + 4] = tmpShopList.Where(X => X.DECLARATION_TYPE == "1" || X.DECLARATION_TYPE == "2" || X.DECLARATION_TYPE == "3").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count(); ;
                                tmpShopArray[ShopnumberCount + 5] = tmpShopList.Where(X => X.DECLARATION_TYPE == "4").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count(); ;
                                tmpShopArray[ShopnumberCount + 6] = -1;

                                ShopnumberCount = ShopnumberCount + 7;

                                if (ip.rankId != "ALL")
                                {
                                    for (int n = 0; n < tmpRank.Count; n++)
                                    {
                                        if (ip.rankId == tmpRank[n].PK_ID.ToString())
                                        {
                                            tmpShopArray[ShopnumberCount] = tmpShopList.Where(X => X.PK_ID_RANK == tmpRank[n].PK_ID).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count(); ;
                                        }
                                        else
                                        {
                                            tmpShopArray[ShopnumberCount] = 0;
                                        }
                                        ShopnumberCount++;
                                    }
                                }
                                else
                                {
                                    for (int n = 0; n < tmpRank.Count; n++)
                                    {
                                        tmpShopArray[ShopnumberCount] = tmpShopList.Where(X => X.PK_ID_RANK == tmpRank[n].PK_ID).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count(); ;
                                        ShopnumberCount++;
                                    }
                                }

                                tmpShopArray[ShopnumberCount] = -1;
                                ShopnumberCount++;

                                shopReInsp tmpShopWiseReInspVehicle = new shopReInsp();
                                tmpShopWiseReInspVehicle = shopWiseReInspVehicle.FirstOrDefault(X => X._DATE.Date == startDateNew.Date && X.PK_ID_SHOP == tmpShop[m].PK_ID);
                                if (tmpShopWiseReInspVehicle != null)
                                {
                                    tmpShopArray[ShopnumberCount] = Convert.ToDouble(tmpShopWiseReInspVehicle.VEHICLE_PERCENTAGE);
                                    ShopnumberCount++;
                                    tmpShopArray[ShopnumberCount] = (double)tmpShopWiseReInspVehicle.VEHICLE_COUNT;
                                    ShopnumberCount++;
                                }
                                else
                                {
                                    tmpShopArray[ShopnumberCount] = 0000;
                                    ShopnumberCount++;
                                    tmpShopArray[ShopnumberCount] = 000;
                                    ShopnumberCount++;
                                }


                                tmpShopArray[ShopnumberCount] = -1;
                                ShopnumberCount++;
                                //var shopWiseDefects = tmp.Where(X => X.PK_ID_SHOP == tmpShop[m].PK_ID).GroupBy(Y => Y.PK_ID_VEHICLE).Select(group => group.First()).ToList();
                                //var ScanVehicles = tmpScanHistory.Where(X => X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew && X.PK_ID_PROCESS == 0).GroupBy(X => X.PK_ID_VEHICLE).Select(group => group.First()).ToList();
                                //int shopWiseZeroDefects = ScanVehicles.Select(X => X.PK_ID_VEHICLE).Except(shopWiseDefects.Select(Y => Y.PK_ID_VEHICLE)).Count();
                                int shopWithDefects = withDefectVehs.Where(X => X.PK_ID_SHOP == tmpShop[m].PK_ID && X.GALC_RO_DATE >= startDateNew && X.GALC_RO_DATE <= endDateNew).Select(Y => Y.PK_ID_VEHICLE).Distinct().Count();
                                int shopZeroDefects = r0Count - shopWithDefects;
                                tmpShopArray[ShopnumberCount] = shopWithDefects;
                                ShopnumberCount++;
                                tmpShopArray[ShopnumberCount] = shopZeroDefects;
                                ShopnumberCount++;
                                tmpShopArray[ShopnumberCount] = -1;
                                ShopnumberCount++;
                                tmpShopArray[ShopnumberCount] = offlineCount;
                                ShopnumberCount++;
                                tmpShopArray[ShopnumberCount] = -1;
                                ShopnumberCount++;
                            }
                            else
                            {
                                tmpShopArray[ShopnumberCount] = 0;
                                tmpShopArray[ShopnumberCount + 1] = 0;
                                tmpShopArray[ShopnumberCount + 2] = 0;
                                tmpShopArray[ShopnumberCount + 3] = 0;
                                tmpShopArray[ShopnumberCount + 4] = 0;
                                tmpShopArray[ShopnumberCount + 5] = 0;
                                tmpShopArray[ShopnumberCount + 6] = -1;
                                tmpShopArray[ShopnumberCount + 7] = 0;
                                tmpShopArray[ShopnumberCount + 8] = 0;
                                tmpShopArray[ShopnumberCount + 9] = 0;
                                tmpShopArray[ShopnumberCount + 10] = 0;
                                tmpShopArray[ShopnumberCount + 11] = 0;
                                tmpShopArray[ShopnumberCount + 12] = -1;
                                tmpShopArray[ShopnumberCount + 13] = 0;
                                tmpShopArray[ShopnumberCount + 14] = 0;
                                tmpShopArray[ShopnumberCount + 15] = -1;
                                tmpShopArray[ShopnumberCount + 16] = 0;
                                tmpShopArray[ShopnumberCount + 17] = 0;
                                tmpShopArray[ShopnumberCount + 18] = -1;
                                tmpShopArray[ShopnumberCount + 19] = 0;
                                tmpShopArray[ShopnumberCount + 20] = -1;
                                ShopnumberCount += 21;
                            }

                        }

                    }
                    else
                    {
                        var totalShopVehicles = tmpScanHistory.Where(X => X.SCANNED_DATE > startDateNew && X.SCANNED_DATE < endDateNew && X.PK_ID_PROCESS == 0)
                                                .GroupBy(X => new { X.PK_ID_VEHICLE, X.VEHICLE_ENTRY })
                                                .Where(X => X.Count() > 1).Select(X => X.Key);
                        for (int m = 0; m < tmpShop.Count; m++)
                        {


                            List<TB_R_VEHICLE_DETAILS> tmpShopList = new List<TB_R_VEHICLE_DETAILS>();
                            List<TB_R_VEHICLE_DETAILS> tmpShopList1 = new List<TB_R_VEHICLE_DETAILS>();
                            tmpShopList = tmp.Where(X => X.PK_ID_SHOP == tmpShop[m].PK_ID && X.PK_ID_LINE != _ppoInspectionValue && X.PK_ID_LINE != _csInspectionValue).ToList();


                            List<TB_R_VEHICLE_DETAILS> tmpFinalShopList = new List<TB_R_VEHICLE_DETAILS>();
                            tmpFinalShopList = tmpVehDefectDetails.Where(X => X.FINAL_LINE_SCAN_DATE >= startDateNew && X.FINAL_LINE_SCAN_DATE <= endDateNew
                                               && X.PK_ID_SHOP == tmpShop[m].PK_ID).ToList();


                            List<offVehicles> offVehiclesList1 = new List<offVehicles>();
                            offVehiclesList1 = offVehiclesList.Where(X => X.PK_ID_SHOP == tmpShop[m].PK_ID).ToList();
                            //offVehiclesList1 = offVehiclesList;
                            tmpShopList1 = tmpShopList.Where(X => X.FINAL_LINE_SCAN_DATE >= startDateNew && X.FINAL_LINE_SCAN_DATE <= endDateNew).ToList();
                            //int offlineCount = tmpShopList1.Where(X => !offVehiclesList1.Any(Y => Y.PK_ID == X.PK_ID_DEFECT_H)).GroupBy(Y => Y.PK_ID_VEHICLE).Distinct().Count();
                            int offlineCount = offVehiclesList1.Where(Y => Y.SCANNED_DATE >= startDateNew && Y.SCANNED_DATE <= endDateNew).GroupBy(X => X.PK_ID).Distinct().Count();

                            if (FinalLineOverallCount <= 0)
                            {
                                tmpShopArray[ShopnumberCount] = (((FinalLineOverallCount - offlineCount) * 100 / 1));
                            }
                            if (FinalLineOverallCount > 0)
                            {
                                tmpShopArray[ShopnumberCount] = (((FinalLineOverallCount - offlineCount) * 100 / FinalLineOverallCount));
                            }

                            tmpShopArray[ShopnumberCount + 1] = tmpShopList.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count();
                            tmpShopArray[ShopnumberCount + 2] = tmpShopList.Where(X => X.DPVSTATUS == "ONLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count();
                            tmpShopArray[ShopnumberCount + 3] = tmpShopList.Where(X => X.DPVSTATUS == "OFFLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count();
                            tmpShopArray[ShopnumberCount + 4] = tmpShopList.Where(X => X.DECLARATION_TYPE == "1" || X.DECLARATION_TYPE == "2" || X.DECLARATION_TYPE == "3").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count(); ;
                            tmpShopArray[ShopnumberCount + 5] = tmpShopList.Where(X => X.DECLARATION_TYPE == "4").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count(); ;
                            tmpShopArray[ShopnumberCount + 6] = -1;

                            ShopnumberCount = ShopnumberCount + 7;

                            if (ip.rankId != "ALL")
                            {
                                for (int n = 0; n < tmpRank.Count; n++)
                                {
                                    if (ip.rankId == tmpRank[n].PK_ID.ToString())
                                    {
                                        tmpShopArray[ShopnumberCount] = tmpShopList.Where(X => X.PK_ID_RANK == tmpRank[n].PK_ID).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count(); ;
                                    }
                                    else
                                    {
                                        tmpShopArray[ShopnumberCount] = 0;
                                    }
                                    ShopnumberCount++;
                                }
                            }
                            else
                            {
                                for (int n = 0; n < tmpRank.Count; n++)
                                {
                                    tmpShopArray[ShopnumberCount] = tmpShopList.Where(X => X.PK_ID_RANK == tmpRank[n].PK_ID).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count(); ;
                                    ShopnumberCount++;
                                }
                            }
                            tmpShopArray[ShopnumberCount] = -1;
                            ShopnumberCount++;

                            shopReInsp tmpShopWiseReInspVehicle = new shopReInsp();
                            tmpShopWiseReInspVehicle = shopWiseReInspVehicle.FirstOrDefault(X => X._DATE.Date == startDateNew.Date && X.PK_ID_SHOP == tmpShop[m].PK_ID);
                            if (tmpShopWiseReInspVehicle != null)
                            {
                                tmpShopArray[ShopnumberCount] = Convert.ToDouble(tmpShopWiseReInspVehicle.VEHICLE_PERCENTAGE);
                                ShopnumberCount++;
                                tmpShopArray[ShopnumberCount] = (double)tmpShopWiseReInspVehicle.VEHICLE_COUNT;
                                ShopnumberCount++;
                            }
                            else
                            {
                                tmpShopArray[ShopnumberCount] = 0000;
                                ShopnumberCount++;
                                tmpShopArray[ShopnumberCount] = 000;
                                ShopnumberCount++;
                            }


                            tmpShopArray[ShopnumberCount] = -1;
                            ShopnumberCount++;
                            //var shopWiseDefects = tmp.Where(X => X.PK_ID_SHOP == tmpShop[m].PK_ID).GroupBy(Y => Y.PK_ID_VEHICLE).Select(group => group.First()).ToList();
                            //var ScanVehicles = tmpScanHistory.Where(X => X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew && X.PK_ID_PROCESS == 0).GroupBy(X => X.PK_ID_VEHICLE).Select(group => group.First()).ToList();
                            //int shopWiseZeroDefects = ScanVehicles.Select(X => X.PK_ID_VEHICLE).Except(shopWiseDefects.Select(Y => Y.PK_ID_VEHICLE)).Count();
                            int shopWithDefects = withDefectVehs.Where(X => X.PK_ID_SHOP == tmpShop[m].PK_ID && X.GALC_RO_DATE >= startDateNew && X.GALC_RO_DATE <= endDateNew).Select(Y => Y.PK_ID_VEHICLE).Distinct().Count();
                            int shopZeroDefects = r0Count - shopWithDefects;
                            tmpShopArray[ShopnumberCount] = shopWithDefects;
                            ShopnumberCount++;
                            tmpShopArray[ShopnumberCount] = shopZeroDefects;
                            ShopnumberCount++;
                            tmpShopArray[ShopnumberCount] = -1;
                            ShopnumberCount++;
                            tmpShopArray[ShopnumberCount] = offlineCount;
                            ShopnumberCount++;
                            tmpShopArray[ShopnumberCount] = -1;
                            ShopnumberCount++;

                        }
                    }

                    ShopList.Add(tmpShopArray);

                    if (ip.rankId != "ALL")
                    {

                        for (int p = 0; p < tmpRank.Count; p++)
                        {
                            if (ip.rankId == tmpRank[p].PK_ID.ToString())
                            {

                                List<TB_R_VEHICLE_DETAILS> tmpRankList = new List<TB_R_VEHICLE_DETAILS>();
                                List<TB_R_VEHICLE_DETAILS> tmpRankList1 = new List<TB_R_VEHICLE_DETAILS>();
                                //tmpRankList = tmp.Where(X => X.PK_ID_RANK == tmpRank[p].PK_ID && X.PK_ID_LINE != _ppoInspectionValue).ToList();
                                tmpRankList = tmp.Where(X => X.PK_ID_RANK == tmpRank[p].PK_ID && X.PK_ID_LINE != _ppoInspectionValue && X.PK_ID_LINE != _csInspectionValue).ToList();
                                List<TB_R_VEHICLE_DETAILS> tmpFinalRankList = new List<TB_R_VEHICLE_DETAILS>();
                                tmpFinalRankList = tmpVehDefectDetails.Where(X => X.FINAL_LINE_SCAN_DATE >= startDateNew && X.FINAL_LINE_SCAN_DATE <= endDateNew
                                                   && X.PK_ID_RANK == tmpRank[p].PK_ID).ToList();

                                List<offVehicles> offVehiclesList1 = new List<offVehicles>();
                                offVehiclesList1 = offVehiclesList.Where(X => X.PK_ID_RANK == tmpRank[p].PK_ID).ToList();
                                //offVehiclesList1 = offVehiclesList;
                                tmpRankList1 = tmpRankList.Where(X => X.FINAL_LINE_SCAN_DATE >= startDateNew && X.FINAL_LINE_SCAN_DATE <= endDateNew).ToList();
                                //int offlineCount = tmpRankList1.Where(X => !offVehiclesList1.Any(Y => Y.PK_ID == X.PK_ID_DEFECT_H)).GroupBy(Y => Y.PK_ID_VEHICLE).Distinct().Count();
                                int offlineCount = offVehiclesList1.Where(Y => Y.SCANNED_DATE >= startDateNew && Y.SCANNED_DATE <= endDateNew).GroupBy(X => X.PK_ID).Distinct().Count();

                                if (FinalLineOverallCount <= 0)
                                {
                                    tmpRankArray[RanknumberCount] = (((FinalLineOverallCount - offlineCount) * 100 / 1));
                                }
                                if (FinalLineOverallCount > 0)
                                {
                                    tmpRankArray[RanknumberCount] = (((FinalLineOverallCount - offlineCount) * 100 / FinalLineOverallCount));
                                }

                                tmpRankArray[RanknumberCount + 1] = tmpRankList.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count();
                                tmpRankArray[RanknumberCount + 2] = tmpRankList.Where(X => X.DPVSTATUS == "ONLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count();
                                tmpRankArray[RanknumberCount + 3] = tmpRankList.Where(X => X.DPVSTATUS == "OFFLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count();
                                tmpRankArray[RanknumberCount + 4] = tmpRankList.Where(X => X.DECLARATION_TYPE == "1" || X.DECLARATION_TYPE == "2" || X.DECLARATION_TYPE == "3").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count(); ;
                                tmpRankArray[RanknumberCount + 5] = tmpRankList.Where(X => X.DECLARATION_TYPE == "4").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count(); ;
                                tmpRankArray[RanknumberCount + 6] = -1;

                                RanknumberCount = RanknumberCount + 7;

                                rankReInsp tmprankWiseReInspVehicle = new rankReInsp();
                                tmprankWiseReInspVehicle = rankWiseReInspVehicle.FirstOrDefault(X => X._DATE.Date == startDateNew.Date && X.PK_ID_RANK == tmpRank[p].PK_ID);
                                if (tmprankWiseReInspVehicle != null)
                                {
                                    tmpRankArray[RanknumberCount] = Convert.ToDouble(tmprankWiseReInspVehicle.VEHICLE_PERCENTAGE);
                                    RanknumberCount++;
                                    tmpRankArray[RanknumberCount] = Convert.ToDouble(tmprankWiseReInspVehicle.VEHICLE_COUNT);
                                    RanknumberCount++;
                                }
                                else
                                {
                                    tmpRankArray[RanknumberCount] = 0000;
                                    RanknumberCount++;
                                    tmpRankArray[RanknumberCount] = 000;
                                    RanknumberCount++;
                                }
                                tmpRankArray[RanknumberCount] = -1;
                                RanknumberCount++;
                                tmpRankArray[RanknumberCount] = offlineCount;
                                RanknumberCount++;
                                tmpRankArray[RanknumberCount] = -1;
                                RanknumberCount++;
                            }
                            else
                            {
                                tmpRankArray[RanknumberCount] = 0;
                                tmpRankArray[RanknumberCount + 1] = 0;
                                tmpRankArray[RanknumberCount + 2] = 0;
                                tmpRankArray[RanknumberCount + 3] = 0;
                                tmpRankArray[RanknumberCount + 4] = 0;
                                tmpRankArray[RanknumberCount + 5] = 0;
                                tmpRankArray[RanknumberCount + 6] = -1;
                                tmpRankArray[RanknumberCount + 7] = 0;
                                tmpRankArray[RanknumberCount + 8] = 0;
                                tmpRankArray[RanknumberCount + 9] = -1;
                                tmpRankArray[RanknumberCount + 10] = 0;
                                tmpRankArray[RanknumberCount + 11] = -1;
                                RanknumberCount += 12;

                            }


                        }
                    }
                    else
                    {
                        for (int p = 0; p < tmpRank.Count; p++)
                        {

                            List<TB_R_VEHICLE_DETAILS> tmpRankList = new List<TB_R_VEHICLE_DETAILS>();
                            List<TB_R_VEHICLE_DETAILS> tmpRankList1 = new List<TB_R_VEHICLE_DETAILS>();
                            tmpRankList = tmp.Where(X => X.PK_ID_RANK == tmpRank[p].PK_ID && X.PK_ID_LINE != _ppoInspectionValue && X.PK_ID_LINE != _csInspectionValue).ToList();

                            List<TB_R_VEHICLE_DETAILS> tmpFinalRankList = new List<TB_R_VEHICLE_DETAILS>();
                            tmpFinalRankList = tmpVehDefectDetails.Where(X => X.FINAL_LINE_SCAN_DATE >= startDateNew && X.FINAL_LINE_SCAN_DATE <= endDateNew
                                               && X.PK_ID_RANK == tmpRank[p].PK_ID).ToList();

                            List<offVehicles> offVehiclesList1 = new List<offVehicles>();
                            offVehiclesList1 = offVehiclesList.Where(X => X.PK_ID_RANK == tmpRank[p].PK_ID).ToList();
                            //offVehiclesList1 = offVehiclesList;
                            tmpRankList1 = tmpRankList.Where(X => X.FINAL_LINE_SCAN_DATE >= startDateNew && X.FINAL_LINE_SCAN_DATE <= endDateNew).ToList();
                            //int offlineCount = tmpRankList1.Where(X => !offVehiclesList1.Any(Y => Y.PK_ID == X.PK_ID_DEFECT_H)).GroupBy(Y => Y.PK_ID_VEHICLE).Distinct().Count();
                            int offlineCount = offVehiclesList1.Where(Y => Y.SCANNED_DATE >= startDateNew && Y.SCANNED_DATE <= endDateNew).GroupBy(X => X.PK_ID).Distinct().Count();

                            if (FinalLineOverallCount <= 0)
                            {
                                tmpRankArray[RanknumberCount] = (((FinalLineOverallCount - offlineCount) * 100 / 1));
                            }
                            if (FinalLineOverallCount > 0)
                            {
                                tmpRankArray[RanknumberCount] = (((FinalLineOverallCount - offlineCount) * 100 / FinalLineOverallCount));
                            }

                            tmpRankArray[RanknumberCount + 1] = tmpRankList.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count();
                            tmpRankArray[RanknumberCount + 2] = tmpRankList.Where(X => X.DPVSTATUS == "ONLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count();
                            tmpRankArray[RanknumberCount + 3] = tmpRankList.Where(X => X.DPVSTATUS == "OFFLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count();
                            tmpRankArray[RanknumberCount + 4] = tmpRankList.Where(X => X.DECLARATION_TYPE == "1" || X.DECLARATION_TYPE == "2" || X.DECLARATION_TYPE == "3").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count(); ;
                            tmpRankArray[RanknumberCount + 5] = tmpRankList.Where(X => X.DECLARATION_TYPE == "4").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count(); ;
                            tmpRankArray[RanknumberCount + 6] = -1;

                            RanknumberCount = RanknumberCount + 7;

                            rankReInsp tmprankWiseReInspVehicle = new rankReInsp();
                            tmprankWiseReInspVehicle = rankWiseReInspVehicle.FirstOrDefault(X => X._DATE.Date == startDateNew.Date && X.PK_ID_RANK == tmpRank[p].PK_ID);
                            if (tmprankWiseReInspVehicle != null)
                            {
                                tmpRankArray[RanknumberCount] = Convert.ToDouble(tmprankWiseReInspVehicle.VEHICLE_PERCENTAGE);
                                RanknumberCount++;
                                tmpRankArray[RanknumberCount] = Convert.ToDouble(tmprankWiseReInspVehicle.VEHICLE_COUNT);
                                RanknumberCount++;
                            }
                            else
                            {
                                tmpRankArray[RanknumberCount] = 0000;
                                RanknumberCount++;
                                tmpRankArray[RanknumberCount] = 000;
                                RanknumberCount++;
                            }
                            tmpRankArray[RanknumberCount] = -1;
                            RanknumberCount++;
                            tmpRankArray[RanknumberCount] = offlineCount;
                            RanknumberCount++;
                            tmpRankArray[RanknumberCount] = -1;
                            RanknumberCount++;

                        }
                    }

                    RankList.Add(tmpRankArray);

                    startDateNew = startDateNew.AddDays(1);

                }


            }

            if (ip.DPVNO == "DPV")
            {
                DateTime startDateInput = startDateNew;
                for (int i = 0; i <= NoOfDays; i++)
                {
                    DateTime loopDate = startDateInput.AddDays(i);
                    decimal year = Convert.ToDecimal(loopDate.Year);

                    TB_M_CALENDER_MASTER tmpCalenderNew = new TB_M_CALENDER_MASTER();
                    List<TB_M_SHIFT_TIMING_MASTER> tmpShiftTimingNew = new List<TB_M_SHIFT_TIMING_MASTER>();
                    if (ip.shift != "ALL")
                    {
                        decimal shift = Convert.ToDecimal(ip.shift);

                        tmpCalenderNew = tmpCalender.First(X => loopDate >= X.FROM_DATE && loopDate <= X.TO_DATE && X.YEAR == year && X.PK_ID_SHIFT == shift);

                        tmpShiftTimingNew = tmpShiftTming.Where(X => X.PK_ID == tmpCalenderNew.PK_ID_SHIFT_TIMING && X.SHIFT_YEAR == year).ToList();

                        if (tmpShiftTimingNew.Count > 1)
                        {
                            string tmptmrsDate = loopDate.AddDays(1).ToString("yyyy-MM-dd");
                            dateFrom = loopDate.ToString("yyyy-MM-dd") + " " + tmpShiftTimingNew[0].FROM_TIME;

                            dateTo = tmptmrsDate + " " + tmpShiftTimingNew[1].TO_TIME;
                        }
                        if (tmpShiftTimingNew.Count == 1)
                        {
                            dateFrom = loopDate.ToString("yyyy-MM-dd") + " " + tmpShiftTimingNew[0].FROM_TIME;
                            dateTo = loopDate.ToString("yyyy-MM-dd") + " " + tmpShiftTimingNew[0].TO_TIME;
                        }
                        startDateNew = Convert.ToDateTime(dateFrom);
                        endDateNew = Convert.ToDateTime(dateTo);
                    }
                    else
                    {
                        DateTime tmpnewDate = loopDate;
                        string tmptmrsDate = tmpnewDate.AddDays(1).ToString("yyyy-MM-dd");
                        dateFrom = loopDate.ToString("yyyy-MM-dd") + " " + _startTime;
                        dateTo = tmptmrsDate + " " + _endTime;

                        startDateNew = Convert.ToDateTime(dateFrom);
                        endDateNew = Convert.ToDateTime(dateTo);
                    }

                    List<TB_R_VEHICLE_DETAILS> tmp = new List<TB_R_VEHICLE_DETAILS>();

                    tmp = tmpVehDefectDetails.Where(X => X.DEFECT_CREATED_DATE > startDateNew && X.DEFECT_CREATED_DATE < endDateNew).ToList();
                    //var tmpdjoin = (from vdet in tmp join defh in tmpDefectH on vdet.PK_ID_DEFECT_H equals defh.PK_ID select vdet).ToList();
                    int tmpOverAllDok = dokVehicle.Where(X => X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew).GroupBy(Y => Y.PK_ID).Distinct().Count();
                    int FinalLineOverallCount = finalVehicle.Where(X => X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew).GroupBy(Y => Y.PK_ID).Distinct().Count();

                    int TotalVeh = tmpScanHistory.Where(X => X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew && X.ACTION_INITIATED != 0).GroupBy(Y => Y.PK_ID_VEHICLE).Distinct().Count();
                    int TotalVehForExp = tmpScanHistory.Where(X => X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew && X.PK_ID_PROCESS == 0 && X.PK_ID_LINE == _ppoInspectionValue).GroupBy(Y => Y.PK_ID_VEHICLE).Distinct().Count();
                    int uniqueVeh = uniqueVehList.Where(X => X.VEH_CREATED_DATE >= startDateNew && X.VEH_CREATED_DATE <= endDateNew).GroupBy(Y => Y.PK_ID_VEHICLE).Count();
                    int uniqueVeh1 = uniqueVehList.Where(X => X.VEH_CREATED_DATE >= startDateNew && X.VEH_CREATED_DATE <= endDateNew &&
                                                        X.VEH_SCANNED_DATE >= startDateNew && X.VEH_SCANNED_DATE <= endDateNew && X.PK_ID_DIVISION == divID
                                                        && X.ACTION_INITIATED != 0).GroupBy(Y => Y.PK_ID_VEHICLE).Count();
                    int plantStock = TotalVeh - uniqueVeh1;
                    //int zeroDefectCount = zeroDefectVehs.Where(X => X.VEH_SCANNED_DATE >= startDateNew && X.VEH_SCANNED_DATE <= endDateNew).GroupBy(Y => Y.PK_ID_VEHICLE).Distinct().Count();
                    int r0Count = tmpVehR0Details.Where(x => x.GALC_RO_DATE > startDateNew && x.GALC_RO_DATE < endDateNew).GroupBy(Y => Y.PK_ID).Count();
                    int zeroDefectCount = r0Count - withDefectVehs.Where(x => x.GALC_RO_DATE > startDateNew && x.GALC_RO_DATE < endDateNew).GroupBy(Y => Y.PK_ID_VEHICLE).Distinct().Count();
                    DateTime displayDate = dateFromFormat.AddDays(i);
                    double[] tmpArray;
                    if (ip.PlantCode == "PLANT 2")
                    {
                        tmpArray = new double[457];
                    }
                    else
                    {
                        tmpArray = new double[412];
                    }
                    double[] tmpShopArray = new double[247];
                    double[] tmpRankArray = new double[76];

                    tmpDatesList.Add(displayDate.ToString("dd-MM-yyyy"));
                    //tmpRankArray[0] = tmpShopArray[0] = tmpArray[0] = displayDate.ToString("dd-MM-yyyy");
                    //tmpRankArray[1] = tmpShopArray[1] = tmpArray[1] = tmpVehN0Details.Where(x => Convert.ToDateTime(x.CREATED_DATE) > startDateNew && Convert.ToDateTime(x.CREATED_DATE) < endDateNew
                    //                                     && tmpScanHistory.Any(Y => Y.PK_ID_VEHICLE == x.PK_ID)).Count().ToString();
                    tmpRankArray[0] = tmpShopArray[0] = tmpArray[0] = uniqueVeh;
                    tmpRankArray[1] = tmpShopArray[1] = tmpArray[1] = r0Count;
                    tmpRankArray[2] = tmpShopArray[2] = tmpArray[2] = TotalVeh;
                    tmpRankArray[3] = tmpShopArray[3] = tmpArray[3] = uniqueVeh1;
                    tmpRankArray[4] = tmpShopArray[4] = tmpArray[4] = plantStock;
                    tmpRankArray[5] = tmpShopArray[5] = tmpArray[5] = zeroDefectCount;
                    tmpRankArray[6] = tmpShopArray[6] = tmpArray[6] = FinalLineOverallCount - tmpOverAllDok;
                    tmpRankArray[7] = tmpShopArray[7] = tmpArray[7] = tmpOverAllDok;
                    tmpRankArray[8] = tmpShopArray[8] = tmpArray[8] = -1;

                    if (FinalLineOverallCount <= 0)
                    {
                        tmpRankArray[9] = tmpShopArray[9] = tmpArray[9] = ((tmpOverAllDok / 1) * 100);
                    }
                    if (FinalLineOverallCount > 0)
                    {
                        tmpRankArray[9] = tmpShopArray[9] = tmpArray[9] = ((tmpOverAllDok * 100 / FinalLineOverallCount));
                    }
                    int decimalPlaces = 2;
                    double multiplier = Math.Pow(10, decimalPlaces);
                    if (TotalVeh > 0)
                    {
                        string dpv = Math.Round((double)tmp.Where(X => X.PK_ID_DEFECT_H != null && X.PK_ID_LINE != _ppoInspectionValue && X.DEFECT_LINE != "CS" && X.DEFECT_LINE != "EX").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / TotalVeh, 3).ToString();
                        string dpvDecimal = dpv.Substring(dpv.Length - 1);
                        if (Convert.ToInt32(dpvDecimal) < 5)
                        {
                            tmpRankArray[10] = tmpShopArray[10] = tmpArray[10] = (Math.Floor(Convert.ToDouble(dpv) * multiplier) / multiplier);
                        }
                        else
                        {
                            tmpRankArray[10] = tmpShopArray[10] = tmpArray[10] = (Math.Ceiling(Convert.ToDouble(dpv) * multiplier) / multiplier);
                        }
                        string onlineDpv = Math.Round((double)tmp.Where(X => X.DPVSTATUS == "ONLINE" && X.PK_ID_LINE != _ppoInspectionValue && X.DEFECT_LINE != "CS" && X.DEFECT_LINE != "EX").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / TotalVeh, 3).ToString();
                        string onlineDecimal = onlineDpv.Substring(onlineDpv.Length - 1);
                        if (Convert.ToInt32(onlineDecimal) < 5)
                        {
                            tmpRankArray[11] = tmpShopArray[11] = tmpArray[11] = (Math.Floor(Convert.ToDouble(onlineDpv) * multiplier) / multiplier);
                        }
                        else
                        {
                            tmpRankArray[11] = tmpShopArray[11] = tmpArray[11] = (Math.Ceiling(Convert.ToDouble(onlineDpv) * multiplier) / multiplier);
                        }

                        string offlineDpv = Math.Round((double)tmp.Where(X => X.DPVSTATUS == "OFFLINE" && X.PK_ID_LINE != _ppoInspectionValue && X.DEFECT_LINE != "CS" && X.DEFECT_LINE != "EX").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / TotalVeh, 3).ToString();
                        string offlineDecimal = offlineDpv.Substring(offlineDpv.Length - 1);
                        if (Convert.ToInt32(offlineDecimal) < 5)
                        {
                            tmpRankArray[12] = tmpShopArray[12] = tmpArray[12] = (Math.Floor(Convert.ToDouble(offlineDpv) * multiplier) / multiplier);
                        }
                        else
                        {
                            tmpRankArray[12] = tmpShopArray[12] = tmpArray[12] = (Math.Ceiling(Convert.ToDouble(offlineDpv) * multiplier) / multiplier);
                        }

                        string inspDpv = Math.Round((double)tmp.Where(X => (X.DECLARATION_TYPE == "1" || X.DECLARATION_TYPE == "2" || X.DECLARATION_TYPE == "3") && X.PK_ID_LINE != _ppoInspectionValue && X.DEFECT_LINE != "CS" && X.DEFECT_LINE != "EX").
                                        GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / TotalVeh, 3).ToString();
                        string inspDecimal = inspDpv.Substring(inspDpv.Length - 1);

                        if (Convert.ToInt32(inspDecimal) < 5)
                        {
                            tmpRankArray[13] = tmpShopArray[13] = tmpArray[13] = (Math.Floor(Convert.ToDouble(inspDpv) * multiplier) / multiplier);
                        }
                        else
                        {
                            tmpRankArray[13] = tmpShopArray[13] = tmpArray[13] = (Math.Ceiling(Convert.ToDouble(inspDpv) * multiplier) / multiplier);
                        }

                        string declDpv = Math.Round((double)tmp.Where(X => X.DECLARATION_TYPE == "4" && X.PK_ID_LINE != _ppoInspectionValue && X.PK_ID_LINE != _ppoInspectionValue && X.DEFECT_LINE != "CS" && X.DEFECT_LINE != "EX").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / TotalVeh, 3).ToString();
                        string declDecimal = declDpv.Substring(declDpv.Length - 1);


                        if (Convert.ToInt32(declDecimal) < 5)
                        {
                            tmpRankArray[14] = tmpShopArray[14] = tmpArray[14] = (Math.Floor(Convert.ToDouble(declDpv) * multiplier) / multiplier);
                        }
                        else
                        {
                            tmpRankArray[14] = tmpShopArray[14] = tmpArray[14] = (Math.Ceiling(Convert.ToDouble(declDpv) * multiplier) / multiplier);
                        }
                    }
                    if (TotalVeh <= 0)
                    {
                        tmpRankArray[10] = tmpShopArray[10] = tmpArray[10] = (tmp.Where(X => X.PK_ID_DEFECT_H != null && X.PK_ID_LINE != _ppoInspectionValue && X.DEFECT_LINE != "CS" && X.DEFECT_LINE != "EX").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1);
                        tmpRankArray[11] = tmpShopArray[11] = tmpArray[11] = (tmp.Where(X => X.DPVSTATUS == "ONLINE" && X.PK_ID_LINE != _ppoInspectionValue && X.DEFECT_LINE != "CS" && X.DEFECT_LINE != "EX").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1);
                        tmpRankArray[12] = tmpShopArray[12] = tmpArray[12] = (tmp.Where(X => X.DPVSTATUS == "OFFLINE" && X.PK_ID_LINE != _ppoInspectionValue && X.DEFECT_LINE != "CS" && X.DEFECT_LINE != "EX").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1);
                        tmpRankArray[13] = tmpShopArray[13] = tmpArray[13] = tmp.Where(X => (X.DECLARATION_TYPE == "1" || X.DECLARATION_TYPE == "2" || X.DECLARATION_TYPE == "3") && X.PK_ID_LINE != _ppoInspectionValue && X.DEFECT_LINE != "CS" && X.DEFECT_LINE != "EX").
                                            GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count();
                        tmpRankArray[14] = tmpShopArray[14] = tmpArray[14] = tmp.Where(X => X.DECLARATION_TYPE == "4" && X.PK_ID_LINE != _ppoInspectionValue && X.DEFECT_LINE != "CS" && X.DEFECT_LINE != "EX").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count();
                    }
                    tmpRankArray[15] = tmpShopArray[15] = tmpArray[15] = -1;


                    int numberCount = 16;
                    int ShopnumberCount = 16;
                    int RanknumberCount = 16;

                    int tmpOverAllDokEXP = dokExpVehicle.Where(X => X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew).GroupBy(Y => Y.PK_ID).Distinct().Count();

                    int FinalLineOverallCountExp = finalExpVehicle.Where(X => X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew).GroupBy(Y => Y.PK_ID).Distinct().Count();

                    if (ip.lineId != "ALL")
                    {

                        for (int j = 0; j < tmpLine.Count; j++)
                        {
                            if (ip.PlantCode != "PLANT 2")
                            {
                                /*if (tmpLine[j].PK_ID == 16)*/
                                if (tmpLine[j].PK_ID == _manufacturingInspectionValue)
                                {
                                    continue;
                                }
                            }
                            if (ip.lineId == tmpLine[j].PK_ID.ToString())
                            {
                                List<TB_R_VEHICLE_DETAILS> tmpLineList = new List<TB_R_VEHICLE_DETAILS>();
                                List<TB_R_VEHICLE_DETAILS> tmpLineList1 = new List<TB_R_VEHICLE_DETAILS>();
                                tmpLineList = tmp.Where(X => X.DEFECT_LINE.ToUpper() == tmpLine[j].LINE_CODE).ToList();

                                List<TB_R_VEHICLE_DETAILS> tmpFinalLineList = new List<TB_R_VEHICLE_DETAILS>();
                                tmpFinalLineList = tmpVehDefectDetails.Where(X => X.FINAL_LINE_SCAN_DATE >= startDateNew && X.FINAL_LINE_SCAN_DATE <= endDateNew
                                                   && X.PK_ID_LINE == tmpLine[j].PK_ID).ToList();

                                List<offVehicles> offVehiclesList1 = new List<offVehicles>();
                                offVehiclesList1 = offVehiclesList.Where(X => X.LINE_CODE == tmpLine[j].LINE_CODE).ToList();
                                //offVehiclesList1 = offVehiclesList;
                                tmpLineList1 = tmpLineList.Where(X => X.FINAL_LINE_SCAN_DATE >= startDateNew && X.FINAL_LINE_SCAN_DATE <= endDateNew).ToList();
                                //int offlineCount = tmpLineList1.Where(X => !offVehiclesList1.Any(Y => Y.PK_ID == X.PK_ID_DEFECT_H)).GroupBy(Y => Y.PK_ID_VEHICLE).Distinct().Count();
                                int offlineCount = offVehiclesList1.Where(Y => Y.SCANNED_DATE >= startDateNew && Y.SCANNED_DATE <= endDateNew).GroupBy(X => X.PK_ID).Distinct().Count();
                                List<VW_R_VEH_PR_SCAN_HIST> tmpscanList = new List<VW_R_VEH_PR_SCAN_HIST>();
                                tmpscanList = tmpScanHistory.Where(X => X.PK_ID_LINE == tmpLine[j].PK_ID && X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew && X.PK_ID_PROCESS == 0).ToList();
                                int TotalVehLineWise = tmpscanList.GroupBy(X => X.PK_ID_VEHICLE).Count();
                                /*if (tmpLine[j].PK_ID == 17)*/
                                if (tmpLine[j].PK_ID == _ppoInspectionValue)
                                {
                                    if (FinalLineOverallCountExp <= 0)
                                    {
                                        tmpArray[numberCount] = ((tmpOverAllDokEXP / 1) * 100);

                                    }
                                    if (FinalLineOverallCountExp > 0)
                                    {
                                        tmpArray[numberCount] = ((tmpOverAllDokEXP * 100 / FinalLineOverallCountExp));

                                    }
                                }
                                else
                                {
                                    if (FinalLineOverallCount <= 0)
                                    {
                                        tmpArray[numberCount] = (((FinalLineOverallCount - offlineCount) * 100 / 1));
                                    }
                                    if (FinalLineOverallCount > 0)
                                    {
                                        tmpArray[numberCount] = (((FinalLineOverallCount - offlineCount) * 100 / FinalLineOverallCount));
                                    }
                                }

                                int directpassCount = 0;

                                /* if (tmpLine[j].PK_ID == 6)*/
                                if (tmpLine[j].PK_ID == _functionInspectionValue)
                                {
                                    directpassCount = directPassVehFun.Where(X => X.VEH_SCANNED_DATE > startDateNew && X.VEH_SCANNED_DATE < endDateNew).GroupBy(X => X.PK_ID_VEHICLE).Count();
                                    if (TotalVehLineWise > 0)
                                    {
                                        tmpArray[numberCount + 1] = (directpassCount * 100) / TotalVehLineWise;
                                    }
                                    else
                                    {
                                        tmpArray[numberCount + 1] = (directpassCount * 100) / 1;
                                    }
                                }

                                /* if (tmpLine[j].PK_ID == 7)*/
                                if (tmpLine[j].PK_ID == _trimInspectionValue)
                                {
                                    directpassCount = directPassVehTrim.Where(X => X.VEH_SCANNED_DATE > startDateNew && X.VEH_SCANNED_DATE < endDateNew).GroupBy(X => X.PK_ID_VEHICLE).Count();
                                    if (TotalVehLineWise > 0)
                                    {
                                        tmpArray[numberCount + 1] = (directpassCount * 100) / TotalVehLineWise;
                                    }
                                    else
                                    {
                                        tmpArray[numberCount + 1] = (directpassCount * 100) / 1;
                                    }
                                }

                                /*if (tmpLine[j].PK_ID == 13)*/
                                if (tmpLine[j].PK_ID == _finalInspectionValue)
                                {
                                    directpassCount = directPassVehFinal.Where(X => X.VEH_SCANNED_DATE > startDateNew && X.VEH_SCANNED_DATE < endDateNew).GroupBy(X => X.PK_ID_VEHICLE).Count();
                                    if (TotalVehLineWise > 0)
                                    {
                                        tmpArray[numberCount + 1] = (directpassCount * 100) / TotalVehLineWise;
                                    }
                                    else
                                    {
                                        tmpArray[numberCount + 1] = (directpassCount * 100) / 1;
                                    }
                                }

                                /* if (tmpLine[j].PK_ID == 14)*/
                                if (tmpLine[j].PK_ID == _cngInspectionValue)
                                {
                                    directpassCount = directPassVehCNG.Where(X => X.VEH_SCANNED_DATE > startDateNew && X.VEH_SCANNED_DATE < endDateNew).GroupBy(X => X.PK_ID_VEHICLE).Count();
                                    if (TotalVehLineWise > 0)
                                    {
                                        tmpArray[numberCount + 1] = (directpassCount * 100) / TotalVehLineWise;
                                    }
                                    else
                                    {
                                        tmpArray[numberCount + 1] = (directpassCount * 100) / 1;
                                    }
                                }
                                if (TotalVeh > 0)
                                {
                                    //string lineDpv = Math.Round(((double)(tmpLineList.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count())) / TotalVeh, 3).ToString();
                                    //string lineDpvDecimal = lineDpv.Substring(lineDpv.Length - 1);
                                    //if(Convert.ToInt32(lineDpvDecimal) < 5)
                                    //{
                                    //    tmpArray[numberCount + 1] = (Math.Floor(Convert.ToDouble(lineDpv) * multiplier) / multiplier).ToString();
                                    //}
                                    //else
                                    //{
                                    //    tmpArray[numberCount + 1] = (Math.Ceiling(Convert.ToDouble(lineDpv) * multiplier) / multiplier).ToString();
                                    //}


                                    //string onlineDpv = Math.Round(((double)(tmpLineList.Where(X => X.DPVSTATUS == "ONLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count())) / TotalVeh, 3).ToString();
                                    //string onlineDpvDecimal = onlineDpv.Substring(onlineDpv.Length - 1);
                                    //if (Convert.ToInt32(onlineDpvDecimal) < 5)
                                    //{
                                    //    tmpArray[numberCount + 2] = (Math.Floor(Convert.ToDouble(onlineDpv) * multiplier) / multiplier).ToString();
                                    //}
                                    //else
                                    //{
                                    //    tmpArray[numberCount + 2] = (Math.Ceiling(Convert.ToDouble(onlineDpv) * multiplier) / multiplier).ToString();
                                    //}
                                    //string offlineDpv = Math.Round(((double)(tmpLineList.Where(X => X.DPVSTATUS == "OFFLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count())) / TotalVeh, 3).ToString();
                                    //string offlinelineDpvDecimal = offlineDpv.Substring(offlineDpv.Length - 1);
                                    //if (Convert.ToInt32(offlinelineDpvDecimal) < 5)
                                    //{
                                    //    tmpArray[numberCount + 3] = (Math.Floor(Convert.ToDouble(offlineDpv) * multiplier) / multiplier).ToString();
                                    //}
                                    //else
                                    //{
                                    //    tmpArray[numberCount + 3] = (Math.Ceiling(Convert.ToDouble(offlineDpv) * multiplier) / multiplier).ToString();
                                    //}

                                    //string lineInspDpv = Math.Round(((double)(tmpLineList.Count(X => X.DECLARATION_TYPE == "1" || X.DECLARATION_TYPE == "2" || X.DECLARATION_TYPE == "3"))) / TotalVeh, 3).ToString();
                                    //string inspLineDpvDecimal = lineInspDpv.Substring(lineInspDpv.Length - 1);
                                    //if (Convert.ToInt32(inspLineDpvDecimal) < 5)
                                    //{
                                    //    tmpArray[numberCount + 4] = (Math.Floor(Convert.ToDouble(lineInspDpv) * multiplier) / multiplier).ToString();
                                    //}
                                    //else
                                    //{
                                    //    tmpArray[numberCount + 4] = (Math.Ceiling(Convert.ToDouble(lineInspDpv) * multiplier) / multiplier).ToString();
                                    //}
                                    //string lineDeclDpv = Math.Round(((double)(tmpLineList.Count(X => X.DECLARATION_TYPE == "4"))) / TotalVeh, 3).ToString();
                                    //string decllineDpvDecimal = lineDeclDpv.Substring(lineDeclDpv.Length - 1);
                                    //if (Convert.ToInt32(decllineDpvDecimal) < 5)
                                    //{
                                    //    tmpArray[numberCount + 5] = (Math.Floor(Convert.ToDouble(lineDeclDpv) * multiplier) / multiplier).ToString();
                                    //}
                                    //else
                                    //{
                                    //    tmpArray[numberCount + 5] = (Math.Ceiling(Convert.ToDouble(lineDeclDpv) * multiplier) / multiplier).ToString();
                                    //}
                                    /* if ((tmpLine[j].PK_ID == 17))*/ 
                                    if ((tmpLine[j].PK_ID == _ppoInspectionValue))
                                    {

                                        tmpArray[numberCount + 2] = Math.Round(((double)(tmpLineList.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count())) / TotalVehForExp, 2);
                                        tmpArray[numberCount + 3] = Math.Round(((double)(tmpLineList.Where(X => X.DPVSTATUS == "ONLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count())) / TotalVehForExp, 2);
                                        tmpArray[numberCount + 4] = Math.Round(((double)(tmpLineList.Where(X => X.DPVSTATUS == "OFFLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count())) / TotalVehForExp, 2);
                                        tmpArray[numberCount + 5] = Math.Round(( (double) (tmpLineList.Where(X => X.DECLARATION_TYPE == "1" || X.DECLARATION_TYPE == "2" || X.DECLARATION_TYPE == "3").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count()) ) / TotalVehForExp, 2);
                                        tmpArray[numberCount + 6] = Math.Round(((double)(tmpLineList.Where(X => X.DECLARATION_TYPE == "4").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count())) / TotalVehForExp, 2);
                                    }
                                    else
                                    {
                                        tmpArray[numberCount + 2] = Math.Round(((double)(tmpLineList.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count())) / TotalVeh, 2);
                                        tmpArray[numberCount + 3] = Math.Round(((double)(tmpLineList.Where(X => X.DPVSTATUS == "ONLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count())) / TotalVeh, 2);
                                        tmpArray[numberCount + 4] = Math.Round(((double)(tmpLineList.Where(X => X.DPVSTATUS == "OFFLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count())) / TotalVeh, 2);
                                        tmpArray[numberCount + 5] = Math.Round(((double)(tmpLineList.Where(X => X.DECLARATION_TYPE == "1" || X.DECLARATION_TYPE == "2" || X.DECLARATION_TYPE == "3").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count())) / TotalVeh, 2);
                                        tmpArray[numberCount + 6] = Math.Round(((double)(tmpLineList.Where(X => X.DECLARATION_TYPE == "4").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count())) / TotalVeh, 2);
                                    }
                                }
                                if (TotalVeh <= 0)
                                {
                                    tmpArray[numberCount + 2] = ((tmpLineList.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count()) / 1);
                                    tmpArray[numberCount + 3] = ((tmpLineList.Where(X => X.DPVSTATUS == "ONLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count()) / 1);
                                    tmpArray[numberCount + 4] = ((tmpLineList.Where(X => X.DPVSTATUS == "OFFLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count()) / 1);
                                    tmpArray[numberCount + 5] = ((tmpLineList.Where(X => X.DECLARATION_TYPE == "1" || X.DECLARATION_TYPE == "2" || X.DECLARATION_TYPE == "3").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count()) / 1);
                                    tmpArray[numberCount + 6] = ((tmpLineList.Where(X => X.DECLARATION_TYPE == "4").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count()) / 1);
                                }
                                tmpArray[numberCount + 7] = -1;

                                numberCount = numberCount + 8;

                                for (int k = 0; k < tmpShop.Count; k++)
                                {

                                    if (TotalVeh > 0)
                                    {
                                        if (((tmpLine[j].PK_ID == _ppoInspectionValue)))
                                        {
                                            string shopDpv = Math.Round(((double)(tmpLineList.Where(X => X.PK_ID_SHOP == tmpShop[k].PK_ID).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count())) / TotalVeh, 3).ToString();
                                            string shopDpvDecimal = shopDpv.Substring(shopDpv.Length - 1);
                                            tmpArray[numberCount] = (Convert.ToInt32(shopDpvDecimal) < 5) ? (Math.Floor(Convert.ToDouble(shopDpv) * multiplier) / multiplier) :
                                                                    (Math.Ceiling(Convert.ToDouble(shopDpv) * multiplier) / multiplier);
                                        }
                                        else
                                        {
                                            string shopDpv = Math.Round(((double)(tmpLineList.Where(X => X.PK_ID_SHOP == tmpShop[k].PK_ID).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count())) / TotalVeh, 3).ToString();
                                            string shopDpvDecimal = shopDpv.Substring(shopDpv.Length - 1);
                                            tmpArray[numberCount] = (Convert.ToInt32(shopDpvDecimal) < 5) ? (Math.Floor(Convert.ToDouble(shopDpv) * multiplier) / multiplier) :
                                                                    (Math.Ceiling(Convert.ToDouble(shopDpv) * multiplier) / multiplier);
                                        }

                                    }
                                    if (TotalVeh <= 0)
                                    {
                                        tmpArray[numberCount] = (tmpLineList.Where(X => X.PK_ID_SHOP == tmpShop[k].PK_ID).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1);
                                    }
                                    numberCount++;

                                }
                                tmpArray[numberCount] = -1;
                                numberCount++;

                                for (int l = 0; l < tmpRank.Count; l++)
                                {
                                    

                                    if (TotalVeh > 0)
                                    {
                                        
                                        if (((tmpLine[j].PK_ID == _ppoInspectionValue)))
                                        {
                                            string rankDpv = Math.Round(((double)(tmpLineList.Where(X => X.PK_ID_RANK == tmpRank[l].PK_ID).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count())) / TotalVeh, 3).ToString();
                                            string rankDpvDeciaml = rankDpv.Substring(rankDpv.Length - 1);
                                            tmpArray[numberCount] = (Convert.ToInt32(rankDpvDeciaml) < 5) ? (Math.Floor(Convert.ToDouble(rankDpv) * multiplier) / multiplier) :
                                                                    (Math.Ceiling(Convert.ToDouble(rankDpv) * multiplier) / multiplier);
                                        }
                                        else
                                        {
                                            string rankDpv = Math.Round(((double)(tmpLineList.Where(X => X.PK_ID_RANK == tmpRank[l].PK_ID).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count())) / TotalVeh, 3).ToString();
                                            string rankDpvDeciaml = rankDpv.Substring(rankDpv.Length - 1);
                                            tmpArray[numberCount] = (Convert.ToInt32(rankDpvDeciaml) < 5) ? (Math.Floor(Convert.ToDouble(rankDpv) * multiplier) / multiplier) :
                                                                    (Math.Ceiling(Convert.ToDouble(rankDpv) * multiplier) / multiplier);
                                        }
                                    }
                                    if (TotalVeh <= 0)
                                    {
                                        tmpArray[numberCount] = (tmpLineList.Where(X => X.PK_ID_RANK == tmpRank[l].PK_ID).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1);
                                    }

                                    numberCount++;
                                }
                                tmpArray[numberCount] = -1;
                                numberCount++;


                                int uniqueVehLineWise = tmpScanHistory.Where(X => X.PK_ID_LINE == tmpLine[j].PK_ID && X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew && X.PK_ID_PROCESS == 0 && X.VEHICLE_ENTRY == 1).GroupBy(Y => Y.PK_ID_VEHICLE).Count();
                                int plantStockLineWise = TotalVehLineWise - uniqueVehLineWise;

                                tmpArray[numberCount] = TotalVehLineWise;
                                numberCount++;
                                tmpArray[numberCount] = uniqueVehLineWise;
                                numberCount++;
                                tmpArray[numberCount] = plantStockLineWise;
                                numberCount++;
                                tmpArray[numberCount] = -1;
                                numberCount++;

                                tmpArray[numberCount] = tmpScanHistory.Where(X => X.PK_ID_LINE == tmpLine[j].PK_ID && X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew && X.PK_ID_PROCESS == 0).GroupBy(Y => new { Y.PK_ID_VEHICLE, Y.VEHICLE_ENTRY }).Count();
                                numberCount++;

                                List<decimal> tempValues = tmpScanHistory.Where(X => X.PK_ID_LINE == tmpLine[j].PK_ID && X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew && X.PK_ID_PROCESS == 0 && X.VEHICLE_ENTRY == 1).GroupBy(Y => Y.PK_ID_VEHICLE).Select(x => x.Key).ToList();

                                tmpArray[numberCount] = tmpScanHistory.Where(X => X.PK_ID_LINE == tmpLine[j].PK_ID && X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew && X.PK_ID_PROCESS == 0 &&
                                                        tempValues.Contains(X.PK_ID_VEHICLE)).GroupBy(Y => new { Y.PK_ID_VEHICLE, Y.VEHICLE_ENTRY }).Count();
                                numberCount++;
                                tmpArray[numberCount] = (Convert.ToInt32(tmpArray[numberCount - 2]) - Convert.ToInt32(tmpArray[numberCount - 1]));
                                numberCount++;
                                tmpArray[numberCount] = -1;
                                numberCount++;
                                if (TotalVehLineWise > 0)
                                {
                                    decimal TotalvehReinp = Math.Round(((Convert.ToInt32(tmpArray[numberCount - 4]) - TotalVehLineWise) / Convert.ToDecimal(TotalVehLineWise) * 100), 2);
                                    string[] one = TotalvehReinp.ToString().Split('.');
                                    tmpArray[numberCount] = Convert.ToDouble(one[0]);
                                    numberCount++;
                                    decimal FreshVehReinsp = Math.Round(((Convert.ToInt32(tmpArray[numberCount - 4]) - uniqueVehLineWise) / Convert.ToDecimal(TotalVehLineWise) * 100), 2);
                                    string[] two = FreshVehReinsp.ToString().Split('.');
                                    tmpArray[numberCount] = Convert.ToDouble(two[0]);
                                    numberCount++;
                                    decimal plantStockVehReInsp = Math.Round(((Convert.ToInt32(tmpArray[numberCount - 4]) - plantStockLineWise) / Convert.ToDecimal(TotalVehLineWise) * 100), 2);
                                    string[] three = plantStockVehReInsp.ToString().Split('.');
                                    tmpArray[numberCount] = Convert.ToDouble(three[0]);
                                    numberCount++;

                                }
                                else
                                {
                                    tmpArray[numberCount] = 0;
                                    numberCount++;
                                    tmpArray[numberCount] = 0;
                                    numberCount++;
                                    tmpArray[numberCount] = 0;
                                    numberCount++;
                                }
                                tmpArray[numberCount] = -1;
                                numberCount++;

                                //int lineWithDefects = withDefectVehs.Where(X => X.PK_ID_LINE == tmpLine[j].PK_ID && X.PM_PK_ID_LINE == tmpLine[j].PK_ID && X.VEH_SCANNED_DATE >= startDateNew && X.VEH_SCANNED_DATE <= endDateNew).
                                //                  Select(Y => Y.PK_ID_VEHICLE).Distinct().Count();
                                //int lineZeroDefects = TotalVehLineWise - lineWithDefects;
                                int lineWithDefects = withDefectVehs.Where(X => X.PM_PK_ID_LINE == tmpLine[j].PK_ID && X.GALC_RO_DATE >= startDateNew && X.GALC_RO_DATE <= endDateNew).Select(Y => Y.PK_ID_VEHICLE).Distinct().Count();
                                int lineZeroDefects = r0Count - lineWithDefects;
                                tmpArray[numberCount] = lineWithDefects;
                                numberCount++;
                                tmpArray[numberCount] = lineZeroDefects;
                                numberCount++;
                                tmpArray[numberCount] = -1;
                                numberCount++;

                                tmpArray[numberCount] = TotalVehLineWise - directpassCount;
                                numberCount++;

                                tmpArray[numberCount] = directpassCount;
                                numberCount++;

                                tmpArray[numberCount] = -1;
                                numberCount++;

                            }

                            else
                            {
                                tmpArray[numberCount] = 000;
                                tmpArray[numberCount + 1] = 000;
                                tmpArray[numberCount + 2] = 000;
                                tmpArray[numberCount + 3] = 000;
                                tmpArray[numberCount + 4] = 000;
                                tmpArray[numberCount + 5] = 000;
                                tmpArray[numberCount + 6] = 000;
                                tmpArray[numberCount + 7] = -1;
                                tmpArray[numberCount + 8] = 000;
                                tmpArray[numberCount + 9] = 000;
                                tmpArray[numberCount + 10] = 000;
                                tmpArray[numberCount + 11] = 000;
                                tmpArray[numberCount + 12] = 000;
                                tmpArray[numberCount + 13] = 000;
                                tmpArray[numberCount + 14] = 000;
                                tmpArray[numberCount + 15] = 000;
                                tmpArray[numberCount + 16] = 000;
                                tmpArray[numberCount + 17] = 000;
                                tmpArray[numberCount + 18] = 000;
                                tmpArray[numberCount + 19] = -1;
                                tmpArray[numberCount + 20] = 000;
                                tmpArray[numberCount + 21] = 000;
                                tmpArray[numberCount + 22] = 000;
                                tmpArray[numberCount + 23] = 000;
                                tmpArray[numberCount + 24] = 000;
                                tmpArray[numberCount + 25] = -1;
                                tmpArray[numberCount + 26] = 000;
                                tmpArray[numberCount + 27] = 000;
                                tmpArray[numberCount + 28] = 000;
                                tmpArray[numberCount + 29] = -1;
                                tmpArray[numberCount + 30] = 000;
                                tmpArray[numberCount + 31] = 000;
                                tmpArray[numberCount + 32] = 000;
                                tmpArray[numberCount + 33] = -1;
                                tmpArray[numberCount + 34] = 000;
                                tmpArray[numberCount + 35] = 000;
                                tmpArray[numberCount + 36] = 000;
                                tmpArray[numberCount + 37] = -1;
                                tmpArray[numberCount + 38] = 000;
                                tmpArray[numberCount + 39] = 000;
                                tmpArray[numberCount + 40] = -1;
                                tmpArray[numberCount + 41] = 000;
                                tmpArray[numberCount + 42] = 000;
                                tmpArray[numberCount + 43] = -1;
                                numberCount += 44;
                            }
                            //if (j == 7)
                            //{
                            //    break;
                            //}
                            if (ip.PlantCode == "PLANT 2")
                            {
                                if (j == 9)
                                {
                                    break;
                                }
                            }
                        }
                    }
                    else
                    {
                        for (int j = 0; j < tmpLine.Count; j++)
                        {
                            if (ip.PlantCode != "PLANT 2")
                            {
                                /*if (tmpLine[j].PK_ID == 16)*/
                                if (tmpLine[j].PK_ID == _manufacturingInspectionValue)
                                {
                                    continue;
                                }
                            }
                            List<TB_R_VEHICLE_DETAILS> tmpLineList = new List<TB_R_VEHICLE_DETAILS>();
                            List<TB_R_VEHICLE_DETAILS> tmpLineList1 = new List<TB_R_VEHICLE_DETAILS>();
                            tmpLineList = tmp.Where(X => X.DEFECT_LINE.ToUpper() == tmpLine[j].LINE_CODE).ToList();

                            List<TB_R_VEHICLE_DETAILS> tmpFinalLineList = new List<TB_R_VEHICLE_DETAILS>();
                            tmpFinalLineList = tmpVehDefectDetails.Where(X => X.FINAL_LINE_SCAN_DATE >= startDateNew && X.FINAL_LINE_SCAN_DATE <= endDateNew
                                               && X.PK_ID_LINE == tmpLine[j].PK_ID).ToList();

                            List<offVehicles> offVehiclesList1 = new List<offVehicles>();
                            offVehiclesList1 = offVehiclesList.Where(X => X.LINE_CODE == tmpLine[j].LINE_CODE).ToList();
                            //offVehiclesList1 = offVehiclesList;
                            tmpLineList1 = tmpLineList.Where(X => X.FINAL_LINE_SCAN_DATE >= startDateNew && X.FINAL_LINE_SCAN_DATE <= endDateNew).ToList();
                            //int offlineCount = tmpLineList1.Where(X => !offVehiclesList1.Any(Y => Y.PK_ID == X.PK_ID_DEFECT_H)).GroupBy(Y => Y.PK_ID_VEHICLE).Distinct().Count();
                            int offlineCount = offVehiclesList1.Where(Y => Y.SCANNED_DATE >= startDateNew && Y.SCANNED_DATE <= endDateNew).GroupBy(X => X.PK_ID).Distinct().Count();

                            List<VW_R_VEH_PR_SCAN_HIST> tmpscanList = new List<VW_R_VEH_PR_SCAN_HIST>();
                            tmpscanList = tmpScanHistory.Where(X => X.PK_ID_LINE == tmpLine[j].PK_ID && X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew && X.PK_ID_PROCESS == 0).ToList();
                            int TotalVehLineWise = tmpscanList.GroupBy(X => X.PK_ID_VEHICLE).Count();
                            int TotalVehLineWiseExp = tmpScanHistory.Where(X => X.PK_ID_LINE == tmpLine[j].PK_ID && X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew && X.ACTION_INITIATED != 0).GroupBy(X => X.PK_ID_VEHICLE).Distinct().Count();
                            int uniqueVehLineWise = tmpScanHistory.Where(X => X.PK_ID_LINE == tmpLine[j].PK_ID && X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew && X.PK_ID_PROCESS == 0 && X.VEHICLE_ENTRY == 1).GroupBy(Y => Y.PK_ID_VEHICLE).Count();
                            int plantStockLineWise = TotalVehLineWise - uniqueVehLineWise;

                            /* if (tmpLine[j].PK_ID == 17)*/
                            if (tmpLine[j].PK_ID == _ppoInspectionValue)
                            {
                                if (FinalLineOverallCountExp <= 0)
                                {
                                    tmpArray[numberCount] = ((tmpOverAllDokEXP / 1) * 100);

                                }
                                if (FinalLineOverallCountExp > 0)
                                {
                                    tmpArray[numberCount] = ((tmpOverAllDokEXP * 100 / FinalLineOverallCountExp));

                                }
                            }
                            else
                            {

                                if (FinalLineOverallCount <= 0)
                                {
                                    tmpArray[numberCount] = (((FinalLineOverallCount - offlineCount) * 100 / 1));
                                }
                                if (FinalLineOverallCount > 0)
                                {
                                    tmpArray[numberCount] = (((FinalLineOverallCount - offlineCount) * 100 / FinalLineOverallCount));
                                }
                            }
                            int directpassCount = 0;

                            /*if (tmpLine[j].PK_ID == 6)*/
                            if (tmpLine[j].PK_ID == _functionInspectionValue)
                            {
                                directpassCount = directPassVehFun.Where(X => X.VEH_SCANNED_DATE > startDateNew && X.VEH_SCANNED_DATE < endDateNew).GroupBy(X => X.PK_ID_VEHICLE).Count();
                                if (TotalVehLineWise > 0)
                                {
                                    tmpArray[numberCount + 1] = (directpassCount * 100) / TotalVehLineWise;
                                }
                                else
                                {
                                    tmpArray[numberCount + 1] = (directpassCount * 100) / 1;
                                }
                            }

                            /*if (tmpLine[j].PK_ID == 7)*/
                            if (tmpLine[j].PK_ID == _trimInspectionValue)
                            {
                                directpassCount = directPassVehTrim.Where(X => X.VEH_SCANNED_DATE > startDateNew && X.VEH_SCANNED_DATE < endDateNew).GroupBy(X => X.PK_ID_VEHICLE).Count();
                                if (TotalVehLineWise > 0)
                                {
                                    tmpArray[numberCount + 1] = (directpassCount * 100) / TotalVehLineWise;
                                }
                                else
                                {
                                    tmpArray[numberCount + 1] = (directpassCount * 100) / 1;
                                }
                            }

                            /* if (tmpLine[j].PK_ID == 13)*/
                            if (tmpLine[j].PK_ID == _finalInspectionValue)
                            {
                                directpassCount = directPassVehFinal.Where(X => X.VEH_SCANNED_DATE > startDateNew && X.VEH_SCANNED_DATE < endDateNew).GroupBy(X => X.PK_ID_VEHICLE).Count();
                                if (TotalVehLineWise > 0)
                                {
                                    tmpArray[numberCount + 1] = (directpassCount * 100) / TotalVehLineWise;
                                }
                                else
                                {
                                    tmpArray[numberCount + 1] = (directpassCount * 100) / 1;
                                }
                            }

                            /*if (tmpLine[j].PK_ID == 14)*/
                            if (tmpLine[j].PK_ID == _cngInspectionValue)
                            {
                                directpassCount = directPassVehCNG.Where(X => X.VEH_SCANNED_DATE > startDateNew && X.VEH_SCANNED_DATE < endDateNew).GroupBy(X => X.PK_ID_VEHICLE).Count();
                                if (TotalVehLineWise > 0)
                                {
                                    tmpArray[numberCount + 1] = (directpassCount * 100) / TotalVehLineWise;
                                }
                                else
                                {
                                    tmpArray[numberCount + 1] = (directpassCount * 100) / 1;
                                }
                            }
                            if (TotalVeh > 0)
                            {

                                if ((tmpLine[j].PK_ID == _ppoInspectionValue))
                                {

                                    tmpArray[numberCount + 2] = Math.Round(((double)(tmpLineList.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count())) / TotalVehForExp, 2);
                                    tmpArray[numberCount + 3] = Math.Round(((double)(tmpLineList.Where(X => X.DPVSTATUS == "ONLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count())) / TotalVehForExp, 2);
                                    tmpArray[numberCount + 4] = Math.Round(((double)(tmpLineList.Where(X => X.DPVSTATUS == "OFFLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count())) / TotalVehForExp, 2);
                                    tmpArray[numberCount + 5] = Math.Round(((double)(tmpLineList.Where(X => X.DECLARATION_TYPE == "1" || X.DECLARATION_TYPE == "2" || X.DECLARATION_TYPE == "3").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count())) / TotalVehForExp, 2);
                                    tmpArray[numberCount + 6] = Math.Round(((double)(tmpLineList.Where(X => X.DECLARATION_TYPE == "4").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count())) / TotalVehForExp, 2);
                                }
                                else
                                {
                                    tmpArray[numberCount + 2] = Math.Round(((double)(tmpLineList.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count())) / TotalVeh, 2);
                                    tmpArray[numberCount + 3] = Math.Round(((double)(tmpLineList.Where(X => X.DPVSTATUS == "ONLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count())) / TotalVeh, 2);
                                    tmpArray[numberCount + 4] = Math.Round(((double)(tmpLineList.Where(X => X.DPVSTATUS == "OFFLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count())) / TotalVeh, 2);
                                    tmpArray[numberCount + 5] = Math.Round(((double)(tmpLineList.Where(X => X.DECLARATION_TYPE == "1" || X.DECLARATION_TYPE == "2" || X.DECLARATION_TYPE == "3").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count())) / TotalVeh, 2);
                                    tmpArray[numberCount + 6] = Math.Round(((double)(tmpLineList.Where(X => X.DECLARATION_TYPE == "4").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count())) / TotalVeh, 2);
                                }


                            }
                            if (TotalVehLineWise <= 0)
                            {
                                tmpArray[numberCount + 2] = ((tmpLineList.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count()) / 1);
                                tmpArray[numberCount + 3] = ((tmpLineList.Where(X => X.DPVSTATUS == "ONLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count()) / 1);
                                tmpArray[numberCount + 4] = ((tmpLineList.Where(X => X.DPVSTATUS == "OFFLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count()) / 1);
                                tmpArray[numberCount + 5] = ((tmpLineList.Where(X => X.DECLARATION_TYPE == "1" || X.DECLARATION_TYPE == "2" || X.DECLARATION_TYPE == "3").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count()) / 1);
                                tmpArray[numberCount + 6] = ((tmpLineList.Where(X => X.DECLARATION_TYPE == "4").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count()) / 1);
                            }
                            tmpArray[numberCount + 7] = -1;

                            numberCount = numberCount + 8;

                            for (int k = 0; k < tmpShop.Count; k++)
                            {
                                if (TotalVehLineWise > 0)
                                {
                                    //double shopDpv = Math.Round((double)tmpLineList.Count(X => X.PK_ID_SHOP == tmpShop[k].PK_ID) / TotalVeh, 3);
                                    //tmpArray[numberCount] = (Math.Ceiling(shopDpv * multiplier) / multiplier).ToString();

                                    if (((tmpLine[j].PK_ID == _ppoInspectionValue)))
                                    {
                                        string shopDpv = Math.Round(((double)(tmpLineList.Where(X => X.PK_ID_SHOP == tmpShop[k].PK_ID).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count())) / TotalVehLineWiseExp, 3).ToString();
                                        string shopDpvDecimal = shopDpv.Substring(shopDpv.Length - 1);
                                        tmpArray[numberCount] = (Convert.ToInt32(shopDpvDecimal) < 5) ? (Math.Floor(Convert.ToDouble(shopDpv) * multiplier) / multiplier) :
                                                                (Math.Ceiling(Convert.ToDouble(shopDpv) * multiplier) / multiplier);
                                    }
                                    else
                                    {
                                        string shopDpv = Math.Round(((double)(tmpLineList.Where(X => X.PK_ID_SHOP == tmpShop[k].PK_ID).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count())) / TotalVehLineWise, 3).ToString();
                                        string shopDpvDecimal = shopDpv.Substring(shopDpv.Length - 1);
                                        tmpArray[numberCount] = (Convert.ToInt32(shopDpvDecimal) < 5) ? (Math.Floor(Convert.ToDouble(shopDpv) * multiplier) / multiplier) :
                                                                (Math.Ceiling(Convert.ToDouble(shopDpv) * multiplier) / multiplier);
                                    }



                                }
                                if (TotalVehLineWise <= 0)
                                {
                                    tmpArray[numberCount] = (tmpLineList.Where(X => X.PK_ID_SHOP == tmpShop[k].PK_ID).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1);
                                }
                                numberCount++;
                            }
                            tmpArray[numberCount] = -1;
                            numberCount++;

                            for (int l = 0; l < tmpRank.Count; l++)
                            {
                                if (TotalVehLineWise > 0)
                                {
                                    //double rankDpv = Math.Round((double)tmpLineList.Count(X => X.PK_ID_RANK == tmpRank[l].PK_ID) / TotalVeh, 3);
                                    //tmpArray[numberCount] = (Math.Ceiling(rankDpv * multiplier) / multiplier).ToString();
                                    if (((tmpLine[j].PK_ID == _ppoInspectionValue)))
                                    {
                                        string rankDpv = Math.Round(((double)(tmpLineList.Where(X => X.PK_ID_RANK == tmpRank[l].PK_ID).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count())) / TotalVehLineWiseExp, 3).ToString();
                                        string rankDpvDeciaml = rankDpv.Substring(rankDpv.Length - 1);
                                        tmpArray[numberCount] = (Convert.ToInt32(rankDpvDeciaml) < 5) ? (Math.Floor(Convert.ToDouble(rankDpv) * multiplier) / multiplier) :
                                                                (Math.Ceiling(Convert.ToDouble(rankDpv) * multiplier) / multiplier);
                                    }
                                    else
                                    {
                                        string rankDpv = Math.Round(((double)(tmpLineList.Where(X => X.PK_ID_RANK == tmpRank[l].PK_ID).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count())) / TotalVehLineWise, 3).ToString();
                                        string rankDpvDeciaml = rankDpv.Substring(rankDpv.Length - 1);
                                        tmpArray[numberCount] = (Convert.ToInt32(rankDpvDeciaml) < 5) ? (Math.Floor(Convert.ToDouble(rankDpv) * multiplier) / multiplier) :
                                                                (Math.Ceiling(Convert.ToDouble(rankDpv) * multiplier) / multiplier);
                                    }
                                }
                                if (TotalVehLineWise <= 0)
                                {
                                    tmpArray[numberCount] = (tmpLineList.Where(X => X.PK_ID_RANK == tmpRank[l].PK_ID).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1);
                                }

                                numberCount++;
                            }
                            tmpArray[numberCount] = -1;
                            numberCount++;



                            tmpArray[numberCount] = TotalVehLineWise;
                            numberCount++;
                            tmpArray[numberCount] = uniqueVehLineWise;
                            numberCount++;
                            tmpArray[numberCount] = plantStockLineWise;
                            numberCount++;
                            tmpArray[numberCount] = -1;
                            numberCount++;

                            tmpArray[numberCount] = tmpScanHistory.Where(X => X.PK_ID_LINE == tmpLine[j].PK_ID && X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew && X.PK_ID_PROCESS == 0).GroupBy(Y => new { Y.PK_ID_VEHICLE, Y.VEHICLE_ENTRY }).Count();
                            numberCount++;

                            List<decimal> tempValues = tmpScanHistory.Where(X => X.PK_ID_LINE == tmpLine[j].PK_ID && X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew && X.PK_ID_PROCESS == 0 && X.VEHICLE_ENTRY == 1).GroupBy(Y => Y.PK_ID_VEHICLE).Select(x => x.Key).ToList();

                            tmpArray[numberCount] = tmpScanHistory.Where(X => X.PK_ID_LINE == tmpLine[j].PK_ID && X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew && X.PK_ID_PROCESS == 0 &&
                                                    tempValues.Contains(X.PK_ID_VEHICLE)).GroupBy(Y => new { Y.PK_ID_VEHICLE, Y.VEHICLE_ENTRY }).Count();
                            numberCount++;
                            tmpArray[numberCount] = (Convert.ToInt32(tmpArray[numberCount - 2]) - Convert.ToInt32(tmpArray[numberCount - 1]));
                            numberCount++;
                            tmpArray[numberCount] = -1;
                            numberCount++;
                            if (TotalVehLineWise > 0)
                            {
                                decimal TotalvehReinp = Math.Round(((Convert.ToInt32(tmpArray[numberCount - 4]) - TotalVehLineWise) / Convert.ToDecimal(TotalVehLineWise) * 100), 2);
                                string[] one = TotalvehReinp.ToString().Split('.');
                                tmpArray[numberCount] = Convert.ToDouble(one[0]);
                                numberCount++;
                                decimal FreshVehReinsp = Math.Round(((Convert.ToInt32(tmpArray[numberCount - 4]) - uniqueVehLineWise) / Convert.ToDecimal(TotalVehLineWise) * 100), 2);
                                string[] two = FreshVehReinsp.ToString().Split('.');
                                tmpArray[numberCount] = Convert.ToDouble(two[0]);
                                numberCount++;
                                decimal plantStockVehReInsp = Math.Round(((Convert.ToInt32(tmpArray[numberCount - 4]) - plantStockLineWise) / Convert.ToDecimal(TotalVehLineWise) * 100), 2);
                                string[] three = plantStockVehReInsp.ToString().Split('.');
                                tmpArray[numberCount] = Convert.ToDouble(three[0]);
                                numberCount++;

                            }
                            else
                            {
                                tmpArray[numberCount] = 0;
                                numberCount++;
                                tmpArray[numberCount] = 0;
                                numberCount++;
                                tmpArray[numberCount] = 0;
                                numberCount++;
                            }

                            tmpArray[numberCount] = -1;
                            numberCount++;
                            //int lineWithDefects = withDefectVehs.Where(X => X.PK_ID_LINE == tmpLine[j].PK_ID && X.PM_PK_ID_LINE == tmpLine[j].PK_ID && X.VEH_SCANNED_DATE >= startDateNew && X.VEH_SCANNED_DATE <= endDateNew).
                            //                      Select(Y => Y.PK_ID_VEHICLE).Distinct().Count();
                            //int lineZeroDefects = TotalVehLineWise - lineWithDefects;
                            int lineWithDefects = withDefectVehs.Where(X => X.PM_PK_ID_LINE == tmpLine[j].PK_ID && X.GALC_RO_DATE >= startDateNew && X.GALC_RO_DATE <= endDateNew).Select(Y => Y.PK_ID_VEHICLE).Distinct().Count();
                            int lineZeroDefects = r0Count - lineWithDefects;
                            tmpArray[numberCount] = lineWithDefects;
                            numberCount++;
                            tmpArray[numberCount] = lineZeroDefects;
                            numberCount++;
                            tmpArray[numberCount] = -1;
                            numberCount++;

                            tmpArray[numberCount] = TotalVehLineWise - directpassCount;
                            numberCount++;

                            tmpArray[numberCount] = directpassCount;
                            numberCount++;

                            tmpArray[numberCount] = -1;
                            numberCount++;

                            //if (j == 7)
                            //{
                            //    break;
                            //}
                            if (ip.PlantCode == "PLANT 2") { 
                                if (j == 9)
                            {
                                break;
                            }
                                }
                        }
                    }

                    LineList.Add(tmpArray);

                    if (ip.shopId != "ALL")
                    {
                        for (int m = 0; m < tmpShop.Count; m++)
                        {
                            if (ip.shopId == tmpShop[m].PK_ID.ToString())
                            {
                                List<TB_R_VEHICLE_DETAILS> tmpShopList = new List<TB_R_VEHICLE_DETAILS>();
                                List<TB_R_VEHICLE_DETAILS> tmpShopList1 = new List<TB_R_VEHICLE_DETAILS>();
                                //tmpShopList = tmp.Where(X => X.PK_ID_SHOP == tmpShop[m].PK_ID && X.PK_ID_LINE != _ppoInspectionValue).ToList();
                                tmpShopList = tmp.Where(X => X.PK_ID_SHOP == tmpShop[m].PK_ID && X.PK_ID_LINE != _ppoInspectionValue && X.PK_ID_LINE != _csInspectionValue).ToList();
                                List<TB_R_VEHICLE_DETAILS> tmpFinalShopList = new List<TB_R_VEHICLE_DETAILS>();
                                tmpFinalShopList = tmpVehDefectDetails.Where(X => X.FINAL_LINE_SCAN_DATE >= startDateNew && X.FINAL_LINE_SCAN_DATE <= endDateNew
                                                   && X.PK_ID_SHOP == tmpShop[m].PK_ID).ToList();

                                List<offVehicles> offVehiclesList1 = new List<offVehicles>();
                                offVehiclesList1 = offVehiclesList.Where(X => X.PK_ID_SHOP == tmpShop[m].PK_ID).ToList();
                                //offVehiclesList1 = offVehiclesList;
                                tmpShopList1 = tmpShopList.Where(X => X.FINAL_LINE_SCAN_DATE >= startDateNew && X.FINAL_LINE_SCAN_DATE <= endDateNew).ToList();
                                //int offlineCount = tmpShopList1.Where(X => !offVehiclesList1.Any(Y => Y.PK_ID == X.PK_ID_DEFECT_H)).GroupBy(Y => Y.PK_ID_VEHICLE).Distinct().Count();
                                int offlineCount = offVehiclesList1.Where(Y => Y.SCANNED_DATE >= startDateNew && Y.SCANNED_DATE <= endDateNew).GroupBy(X => X.PK_ID).Distinct().Count();
                                if (FinalLineOverallCount <= 0)
                                {
                                    tmpShopArray[ShopnumberCount] = (((FinalLineOverallCount - offlineCount) * 100 / 1));
                                }
                                if (FinalLineOverallCount > 0)
                                {
                                    tmpShopArray[ShopnumberCount] = (((FinalLineOverallCount - offlineCount) * 100 / FinalLineOverallCount));
                                }

                                if (TotalVeh > 0)
                                {
                                    tmpShopArray[ShopnumberCount + 1] = Math.Round((double)tmpShopList.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / TotalVeh, 2);
                                    tmpShopArray[ShopnumberCount + 1] = Math.Round((double)tmpShopList.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / TotalVeh, 2);
                                    tmpShopArray[ShopnumberCount + 2] = Math.Round((double)tmpShopList.Where(X => X.DPVSTATUS == "ONLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / TotalVeh, 2);
                                    tmpShopArray[ShopnumberCount + 3] = Math.Round((double)tmpShopList.Where(X => X.DPVSTATUS == "OFFLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / TotalVeh, 2);
                                    tmpShopArray[ShopnumberCount + 4] = Math.Round((double)tmpShopList.Where(X => X.DECLARATION_TYPE == "1" || X.DECLARATION_TYPE == "2" || X.DECLARATION_TYPE == "3").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / TotalVeh, 2);
                                    tmpShopArray[ShopnumberCount + 5] = Math.Round((double)tmpShopList.Where(X => X.DECLARATION_TYPE == "4").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / TotalVeh, 2);
                                }
                                if (TotalVeh <= 0)
                                {
                                    tmpShopArray[ShopnumberCount + 1] = (tmpShopList.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1);
                                    tmpShopArray[ShopnumberCount + 1] = (tmpShopList.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1);
                                    tmpShopArray[ShopnumberCount + 2] = (tmpShopList.Where(X => X.DPVSTATUS == "ONLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1);
                                    tmpShopArray[ShopnumberCount + 3] = (tmpShopList.Where(X => X.DPVSTATUS == "OFFLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1);
                                    tmpShopArray[ShopnumberCount + 4] = (tmpShopList.Where(X => X.DECLARATION_TYPE == "1" || X.DECLARATION_TYPE == "2" || X.DECLARATION_TYPE == "3").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1);
                                    tmpShopArray[ShopnumberCount + 5] = (tmpShopList.Where(X => X.DECLARATION_TYPE == "4").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1);
                                }

                                tmpShopArray[ShopnumberCount + 6] = -1;

                                ShopnumberCount = ShopnumberCount + 7;

                                for (int n = 0; n < tmpRank.Count; n++)
                                {
                                    if (TotalVeh > 0)
                                    {
                                        tmpShopArray[ShopnumberCount] = Math.Round((double)tmpShopList.Where(X => X.PK_ID_RANK == tmpRank[n].PK_ID).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / TotalVeh, 2);
                                    }
                                    if (TotalVeh <= 0)
                                    {
                                        tmpShopArray[ShopnumberCount] = (tmpShopList.Where(X => X.PK_ID_RANK == tmpRank[n].PK_ID).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1);
                                    }
                                    ShopnumberCount++;
                                }
                                tmpShopArray[ShopnumberCount] = -1;
                                ShopnumberCount++;

                                shopReInsp tmpShopWiseReInspVehicle = new shopReInsp();
                                tmpShopWiseReInspVehicle = shopWiseReInspVehicle.FirstOrDefault(X => X._DATE.Date == startDateNew.Date && X.PK_ID_SHOP == tmpShop[m].PK_ID);
                                if (tmpShopWiseReInspVehicle != null)
                                {
                                    tmpShopArray[ShopnumberCount] = Convert.ToDouble(tmpShopWiseReInspVehicle.VEHICLE_PERCENTAGE);
                                    ShopnumberCount++;
                                    tmpShopArray[ShopnumberCount] = (double)tmpShopWiseReInspVehicle.VEHICLE_COUNT;
                                    ShopnumberCount++;
                                }
                                else
                                {
                                    tmpShopArray[ShopnumberCount] = 0000;
                                    ShopnumberCount++;
                                    tmpShopArray[ShopnumberCount] = 000;
                                    ShopnumberCount++;
                                }


                                tmpShopArray[ShopnumberCount] = -1;
                                ShopnumberCount++;
                                //var shopWiseDefects = tmp.Where(X => X.PK_ID_SHOP == tmpShop[m].PK_ID).GroupBy(Y => Y.PK_ID_VEHICLE).Select(group => group.First()).ToList();
                                //var ScanVehicles = tmpScanHistory.Where(X => X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew && X.PK_ID_PROCESS == 0).GroupBy(X => X.PK_ID_VEHICLE).Select(group => group.First()).ToList();
                                //int shopWiseZeroDefects = ScanVehicles.Select(X => X.PK_ID_VEHICLE).Except(shopWiseDefects.Select(Y => Y.PK_ID_VEHICLE)).Count();
                                int shopWithDefects = withDefectVehs.Where(X => X.PK_ID_SHOP == tmpShop[m].PK_ID && X.GALC_RO_DATE >= startDateNew && X.GALC_RO_DATE <= endDateNew).Select(Y => Y.PK_ID_VEHICLE).Distinct().Count();
                                int shopZeroDefects = r0Count - shopWithDefects;
                                tmpShopArray[ShopnumberCount] = shopWithDefects;
                                ShopnumberCount++;
                                tmpShopArray[ShopnumberCount] = shopZeroDefects;
                                ShopnumberCount++;
                                tmpShopArray[ShopnumberCount] = -1;
                                ShopnumberCount++;
                                tmpShopArray[ShopnumberCount] = offlineCount;
                                ShopnumberCount++;
                                tmpShopArray[ShopnumberCount] = -1;
                                ShopnumberCount++;
                            }
                            else
                            {
                                tmpShopArray[ShopnumberCount] = 000;
                                tmpShopArray[ShopnumberCount + 1] = 000;
                                tmpShopArray[ShopnumberCount + 2] = 000;
                                tmpShopArray[ShopnumberCount + 3] = 000;
                                tmpShopArray[ShopnumberCount + 4] = 000;
                                tmpShopArray[ShopnumberCount + 5] = 000;
                                tmpShopArray[ShopnumberCount + 6] = -1;
                                tmpShopArray[ShopnumberCount + 7] = 000;
                                tmpShopArray[ShopnumberCount + 8] = 000;
                                tmpShopArray[ShopnumberCount + 9] = 000;
                                tmpShopArray[ShopnumberCount + 10] = 000;
                                tmpShopArray[ShopnumberCount + 11] = 000;
                                tmpShopArray[ShopnumberCount + 12] = -1;
                                tmpShopArray[ShopnumberCount + 13] = 000;
                                tmpShopArray[ShopnumberCount + 14] = 000;
                                tmpShopArray[ShopnumberCount + 15] = -1;
                                tmpShopArray[ShopnumberCount + 16] = 000;
                                tmpShopArray[ShopnumberCount + 17] = 000;
                                tmpShopArray[ShopnumberCount + 18] = -1;
                                tmpShopArray[ShopnumberCount + 19] = 000;
                                tmpShopArray[ShopnumberCount + 20] = -1;
                                ShopnumberCount += 21;
                            }
                        }

                    }
                    else
                    {
                        for (int m = 0; m < tmpShop.Count; m++)
                        {
                            List<TB_R_VEHICLE_DETAILS> tmpShopList = new List<TB_R_VEHICLE_DETAILS>();
                            List<TB_R_VEHICLE_DETAILS> tmpShopList1 = new List<TB_R_VEHICLE_DETAILS>();
                            //tmpShopList = tmp.Where(X => X.PK_ID_SHOP == tmpShop[m].PK_ID && X.PK_ID_LINE != _ppoInspectionValue).ToList();
                            tmpShopList = tmp.Where(X => X.PK_ID_SHOP == tmpShop[m].PK_ID && X.PK_ID_LINE != _ppoInspectionValue && X.PK_ID_LINE != _csInspectionValue).ToList();
                            
                            List<TB_R_VEHICLE_DETAILS> tmpFinalShopList = new List<TB_R_VEHICLE_DETAILS>();
                            tmpFinalShopList = tmpVehDefectDetails.Where(X => X.FINAL_LINE_SCAN_DATE >= startDateNew && X.FINAL_LINE_SCAN_DATE <= endDateNew
                                               && X.PK_ID_SHOP == tmpShop[m].PK_ID).ToList();

                            List<offVehicles> offVehiclesList1 = new List<offVehicles>();
                            offVehiclesList1 = offVehiclesList.Where(X => X.PK_ID_SHOP == tmpShop[m].PK_ID).ToList();
                            //offVehiclesList1 = offVehiclesList;
                            tmpShopList1 = tmpShopList.Where(X => X.FINAL_LINE_SCAN_DATE >= startDateNew && X.FINAL_LINE_SCAN_DATE <= endDateNew).ToList();
                            //int offlineCount = tmpShopList1.Where(X => !offVehiclesList1.Any(Y => Y.PK_ID == X.PK_ID_DEFECT_H)).GroupBy(Y => Y.PK_ID_VEHICLE).Distinct().Count();
                            int offlineCount = offVehiclesList1.Where(Y => Y.SCANNED_DATE >= startDateNew && Y.SCANNED_DATE <= endDateNew).GroupBy(X => X.PK_ID).Distinct().Count();

                            if (FinalLineOverallCount <= 0)
                            {
                                tmpShopArray[ShopnumberCount] = (((FinalLineOverallCount - offlineCount) * 100 / 1));
                            }
                            if (FinalLineOverallCount > 0)
                            {
                                tmpShopArray[ShopnumberCount] = (((FinalLineOverallCount - offlineCount) * 100 / FinalLineOverallCount));
                            }

                            if (TotalVeh > 0)
                            {
                                tmpShopArray[ShopnumberCount + 1] = Math.Round((double)tmpShopList.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / TotalVeh, 2);
                                tmpShopArray[ShopnumberCount + 1] = Math.Round((double)tmpShopList.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / TotalVeh, 2);
                                tmpShopArray[ShopnumberCount + 2] = Math.Round((double)tmpShopList.Where(X => X.DPVSTATUS == "ONLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / TotalVeh, 2);
                                tmpShopArray[ShopnumberCount + 3] = Math.Round((double)tmpShopList.Where(X => X.DPVSTATUS == "OFFLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / TotalVeh, 2);
                                tmpShopArray[ShopnumberCount + 4] = Math.Round((double)tmpShopList.Where(X => X.DECLARATION_TYPE == "1" || X.DECLARATION_TYPE == "2" || X.DECLARATION_TYPE == "3").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / TotalVeh, 2);
                                tmpShopArray[ShopnumberCount + 5] = Math.Round((double)tmpShopList.Where(X => X.DECLARATION_TYPE == "4").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / TotalVeh, 2);
                            }
                            if (TotalVeh <= 0)
                            {
                                tmpShopArray[ShopnumberCount + 1] = (tmpShopList.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1);
                                tmpShopArray[ShopnumberCount + 1] = (tmpShopList.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1);
                                tmpShopArray[ShopnumberCount + 2] = (tmpShopList.Where(X => X.DPVSTATUS == "ONLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1);
                                tmpShopArray[ShopnumberCount + 3] = (tmpShopList.Where(X => X.DPVSTATUS == "OFFLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1);
                                tmpShopArray[ShopnumberCount + 4] = (tmpShopList.Where(X => X.DECLARATION_TYPE == "1" || X.DECLARATION_TYPE == "2" || X.DECLARATION_TYPE == "3").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1);
                                tmpShopArray[ShopnumberCount + 5] = (tmpShopList.Where(X => X.DECLARATION_TYPE == "4").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1);
                            }

                            tmpShopArray[ShopnumberCount + 6] = -1;

                            ShopnumberCount = ShopnumberCount + 7;

                            for (int n = 0; n < tmpRank.Count; n++)
                            {
                                if (TotalVeh > 0)
                                {
                                    tmpShopArray[ShopnumberCount] = Math.Round((double)tmpShopList.Where(X => X.PK_ID_RANK == tmpRank[n].PK_ID).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / TotalVeh, 2);
                                }
                                if (TotalVeh <= 0)
                                {
                                    tmpShopArray[ShopnumberCount] = (tmpShopList.Where(X => X.PK_ID_RANK == tmpRank[n].PK_ID).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1);
                                }
                                ShopnumberCount++;
                            }
                            tmpShopArray[ShopnumberCount] = -1;
                            ShopnumberCount++;

                            shopReInsp tmpShopWiseReInspVehicle = new shopReInsp();
                            tmpShopWiseReInspVehicle = shopWiseReInspVehicle.FirstOrDefault(X => X._DATE.Date == startDateNew.Date && X.PK_ID_SHOP == tmpShop[m].PK_ID);
                            if (tmpShopWiseReInspVehicle != null)
                            {
                                tmpShopArray[ShopnumberCount] = Convert.ToDouble(tmpShopWiseReInspVehicle.VEHICLE_PERCENTAGE);
                                ShopnumberCount++;
                                tmpShopArray[ShopnumberCount] = (double)tmpShopWiseReInspVehicle.VEHICLE_COUNT;
                                ShopnumberCount++;
                            }
                            else
                            {
                                tmpShopArray[ShopnumberCount] = 0000;
                                ShopnumberCount++;
                                tmpShopArray[ShopnumberCount] = 000;
                                ShopnumberCount++;
                            }


                            tmpShopArray[ShopnumberCount] = -1;
                            ShopnumberCount++;
                            //var shopWiseDefects = tmp.Where(X => X.PK_ID_SHOP == tmpShop[m].PK_ID).GroupBy(Y => Y.PK_ID_VEHICLE).Select(group => group.First()).ToList();
                            //var ScanVehicles = tmpScanHistory.Where(X => X.SCANNED_DATE >= startDateNew && X.SCANNED_DATE <= endDateNew && X.PK_ID_PROCESS == 0).GroupBy(X => X.PK_ID_VEHICLE).Select(group => group.First()).ToList();
                            //int shopWiseZeroDefects = ScanVehicles.Select(X => X.PK_ID_VEHICLE).Except(shopWiseDefects.Select(Y => Y.PK_ID_VEHICLE)).Count();
                            int shopWithDefects = withDefectVehs.Where(X => X.PK_ID_SHOP == tmpShop[m].PK_ID && X.GALC_RO_DATE >= startDateNew && X.GALC_RO_DATE <= endDateNew).Select(Y => Y.PK_ID_VEHICLE).Distinct().Count();
                            int shopZeroDefects = r0Count - shopWithDefects;
                            tmpShopArray[ShopnumberCount] = shopWithDefects;
                            ShopnumberCount++;
                            tmpShopArray[ShopnumberCount] = shopZeroDefects;
                            ShopnumberCount++;
                            tmpShopArray[ShopnumberCount] = -1;
                            ShopnumberCount++;
                            tmpShopArray[ShopnumberCount] = offlineCount;
                            ShopnumberCount++;
                            tmpShopArray[ShopnumberCount] = -1;
                            ShopnumberCount++;
                        }
                    }

                    ShopList.Add(tmpShopArray);

                    if (ip.rankId != "ALL")
                    {
                        for (int p = 0; p < tmpRank.Count; p++)
                        {
                            if (ip.rankId == tmpRank[p].PK_ID.ToString())
                            {
                                List<TB_R_VEHICLE_DETAILS> tmpRankList = new List<TB_R_VEHICLE_DETAILS>();
                                List<TB_R_VEHICLE_DETAILS> tmpRankList1 = new List<TB_R_VEHICLE_DETAILS>();
                                //tmpRankList = tmp.Where(X => X.PK_ID_RANK == tmpRank[p].PK_ID && X.PK_ID_LINE != _ppoInspectionValue).ToList();
                                tmpRankList = tmp.Where(X => X.PK_ID_RANK == tmpRank[p].PK_ID && X.PK_ID_LINE != _ppoInspectionValue && X.PK_ID_LINE != _csInspectionValue).ToList();
                                List<TB_R_VEHICLE_DETAILS> tmpFinalRankList = new List<TB_R_VEHICLE_DETAILS>();
                                tmpFinalRankList = tmpVehDefectDetails.Where(X => X.FINAL_LINE_SCAN_DATE >= startDateNew && X.FINAL_LINE_SCAN_DATE <= endDateNew
                                                   && X.PK_ID_RANK == tmpRank[p].PK_ID).ToList();

                                List<offVehicles> offVehiclesList1 = new List<offVehicles>();
                                offVehiclesList1 = offVehiclesList.Where(X => X.PK_ID_RANK == tmpRank[p].PK_ID).ToList();
                                //offVehiclesList1 = offVehiclesList;
                                tmpRankList1 = tmpRankList.Where(X => X.FINAL_LINE_SCAN_DATE >= startDateNew && X.FINAL_LINE_SCAN_DATE <= endDateNew).ToList();
                                //int offlineCount = tmpRankList1.Where(X => !offVehiclesList1.Any(Y => Y.PK_ID == X.PK_ID_DEFECT_H)).GroupBy(Y => Y.PK_ID_VEHICLE).Distinct().Count();
                                int offlineCount = offVehiclesList1.Where(Y => Y.SCANNED_DATE >= startDateNew && Y.SCANNED_DATE <= endDateNew).GroupBy(X => X.PK_ID).Distinct().Count();
                                if (FinalLineOverallCount <= 0)
                                {
                                    tmpRankArray[RanknumberCount] = (((FinalLineOverallCount - offlineCount) * 100 / 1));
                                }
                                if (FinalLineOverallCount > 0)
                                {
                                    tmpRankArray[RanknumberCount] = (((FinalLineOverallCount - offlineCount) * 100 / FinalLineOverallCount));
                                }

                                if (TotalVeh > 0)
                                {
                                    tmpRankArray[RanknumberCount + 1] = Math.Round((double)tmpRankList.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / TotalVeh, 2);
                                    tmpRankArray[RanknumberCount + 2] = Math.Round((double)tmpRankList.Where(X => X.DPVSTATUS == "ONLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / TotalVeh, 2);
                                    tmpRankArray[RanknumberCount + 3] = Math.Round((double)tmpRankList.Where(X => X.DPVSTATUS == "OFFLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / TotalVeh, 2);
                                    tmpRankArray[RanknumberCount + 4] = Math.Round((double)tmpRankList.Where(X => X.DECLARATION_TYPE == "1" || X.DECLARATION_TYPE == "2" || X.DECLARATION_TYPE == "3").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / TotalVeh, 2);
                                    tmpRankArray[RanknumberCount + 5] = Math.Round((double)tmpRankList.Where(X => X.DECLARATION_TYPE == "4").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / TotalVeh, 2);
                                }
                                if (TotalVeh <= 0)
                                {
                                    tmpRankArray[RanknumberCount + 1] = (tmpRankList.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1);
                                    tmpRankArray[RanknumberCount + 2] = (tmpRankList.Where(X => X.DPVSTATUS == "ONLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1);
                                    tmpRankArray[RanknumberCount + 3] = (tmpRankList.Where(X => X.DPVSTATUS == "OFFLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1);
                                    tmpRankArray[RanknumberCount + 4] = (tmpRankList.Where(X => X.DECLARATION_TYPE == "1" || X.DECLARATION_TYPE == "2" || X.DECLARATION_TYPE == "3").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1);
                                    tmpRankArray[RanknumberCount + 5] = (tmpRankList.Where(X => X.DECLARATION_TYPE == "4").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1);
                                }
                                tmpRankArray[RanknumberCount + 6] = -1;

                                RanknumberCount = RanknumberCount + 7;

                                rankReInsp tmprankWiseReInspVehicle = new rankReInsp();
                                tmprankWiseReInspVehicle = rankWiseReInspVehicle.FirstOrDefault(X => X._DATE.Date == startDateNew.Date && X.PK_ID_RANK == tmpRank[p].PK_ID);
                                if (tmprankWiseReInspVehicle != null)
                                {
                                    tmpRankArray[RanknumberCount] = Convert.ToDouble(tmprankWiseReInspVehicle.VEHICLE_PERCENTAGE);
                                    RanknumberCount++;
                                    tmpRankArray[RanknumberCount] = Convert.ToDouble(tmprankWiseReInspVehicle.VEHICLE_COUNT);
                                    RanknumberCount++;
                                }
                                else
                                {
                                    tmpRankArray[RanknumberCount] = 0000;
                                    RanknumberCount++;
                                    tmpRankArray[RanknumberCount] = 000;
                                    RanknumberCount++;
                                }
                                tmpRankArray[RanknumberCount] = -1;
                                RanknumberCount++;
                                tmpRankArray[RanknumberCount] = offlineCount;
                                RanknumberCount++;
                                tmpRankArray[RanknumberCount] = -1;
                                RanknumberCount++;
                            }
                            else
                            {
                                tmpRankArray[RanknumberCount] = 000;
                                tmpRankArray[RanknumberCount + 1] = 000;
                                tmpRankArray[RanknumberCount + 2] = 000;
                                tmpRankArray[RanknumberCount + 3] = 000;
                                tmpRankArray[RanknumberCount + 4] = 000;
                                tmpRankArray[RanknumberCount + 5] = 000;
                                tmpRankArray[RanknumberCount + 6] = -1;
                                tmpRankArray[RanknumberCount + 7] = 000;
                                tmpRankArray[RanknumberCount + 8] = 000;
                                tmpRankArray[RanknumberCount + 9] = -1;
                                tmpRankArray[RanknumberCount + 10] = 000;
                                tmpRankArray[RanknumberCount + 11] = -1;
                                RanknumberCount += 12;
                            }

                        }
                    }
                    else
                    {
                        for (int p = 0; p < tmpRank.Count; p++)
                        {
                            List<TB_R_VEHICLE_DETAILS> tmpRankList = new List<TB_R_VEHICLE_DETAILS>();
                            List<TB_R_VEHICLE_DETAILS> tmpRankList1 = new List<TB_R_VEHICLE_DETAILS>();
                            //tmpRankList = tmp.Where(X => X.PK_ID_RANK == tmpRank[p].PK_ID && X.PK_ID_LINE != _ppoInspectionValue).ToList();
                            tmpRankList = tmp.Where(X => X.PK_ID_RANK == tmpRank[p].PK_ID && X.PK_ID_LINE != _ppoInspectionValue && X.PK_ID_LINE != _csInspectionValue).ToList();
                            List<TB_R_VEHICLE_DETAILS> tmpFinalRankList = new List<TB_R_VEHICLE_DETAILS>();
                            tmpFinalRankList = tmpVehDefectDetails.Where(X => X.FINAL_LINE_SCAN_DATE >= startDateNew && X.FINAL_LINE_SCAN_DATE <= endDateNew
                                               && X.PK_ID_RANK == tmpRank[p].PK_ID).ToList();

                            List<offVehicles> offVehiclesList1 = new List<offVehicles>();
                            offVehiclesList1 = offVehiclesList.Where(X => X.PK_ID_RANK == tmpRank[p].PK_ID).ToList();
                            //offVehiclesList1 = offVehiclesList;
                            tmpRankList1 = tmpRankList.Where(X => X.FINAL_LINE_SCAN_DATE >= startDateNew && X.FINAL_LINE_SCAN_DATE <= endDateNew).ToList();
                            //int offlineCount = tmpRankList1.Where(X => !offVehiclesList1.Any(Y => Y.PK_ID == X.PK_ID_DEFECT_H)).GroupBy(Y => Y.PK_ID_VEHICLE).Distinct().Count();
                            int offlineCount = offVehiclesList1.Where(Y => Y.SCANNED_DATE >= startDateNew && Y.SCANNED_DATE <= endDateNew).GroupBy(X => X.PK_ID).Distinct().Count();
                            if (FinalLineOverallCount <= 0)
                            {
                                tmpRankArray[RanknumberCount] = (((FinalLineOverallCount - offlineCount) * 100 / 1));
                            }
                            if (FinalLineOverallCount > 0)
                            {
                                tmpRankArray[RanknumberCount] = (((FinalLineOverallCount - offlineCount) * 100 / FinalLineOverallCount));
                            }

                            if (TotalVeh > 0)
                            {
                                tmpRankArray[RanknumberCount + 1] = Math.Round((double)tmpRankList.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / TotalVeh, 2);
                                tmpRankArray[RanknumberCount + 2] = Math.Round((double)tmpRankList.Where(X => X.DPVSTATUS == "ONLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / TotalVeh, 2);
                                tmpRankArray[RanknumberCount + 3] = Math.Round((double)tmpRankList.Where(X => X.DPVSTATUS == "OFFLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / TotalVeh, 2);
                                tmpRankArray[RanknumberCount + 4] = Math.Round((double)tmpRankList.Where(X => X.DECLARATION_TYPE == "1" || X.DECLARATION_TYPE == "2" || X.DECLARATION_TYPE == "3").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / TotalVeh, 2);
                                tmpRankArray[RanknumberCount + 5] = Math.Round((double)tmpRankList.Where(X => X.DECLARATION_TYPE == "4").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / TotalVeh, 2);
                            }
                            if (TotalVeh <= 0)
                            {
                                tmpRankArray[RanknumberCount + 1] = (tmpRankList.Where(X => X.PK_ID_DEFECT_H != null).GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1);
                                tmpRankArray[RanknumberCount + 2] = (tmpRankList.Where(X => X.DPVSTATUS == "ONLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1);
                                tmpRankArray[RanknumberCount + 3] = (tmpRankList.Where(X => X.DPVSTATUS == "OFFLINE").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1);
                                tmpRankArray[RanknumberCount + 4] = (tmpRankList.Where(X => X.DECLARATION_TYPE == "1" || X.DECLARATION_TYPE == "2" || X.DECLARATION_TYPE == "3").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1);
                                tmpRankArray[RanknumberCount + 5] = (tmpRankList.Where(X => X.DECLARATION_TYPE == "4").GroupBy(Y => Y.PK_ID_DEFECT_H).Distinct().Count() / 1);
                            }
                            tmpRankArray[RanknumberCount + 6] = -1;

                            RanknumberCount = RanknumberCount + 7;

                            rankReInsp tmprankWiseReInspVehicle = new rankReInsp();
                            tmprankWiseReInspVehicle = rankWiseReInspVehicle.FirstOrDefault(X => X._DATE.Date == startDateNew.Date && X.PK_ID_RANK == tmpRank[p].PK_ID);
                            if (tmprankWiseReInspVehicle != null)
                            {
                                tmpRankArray[RanknumberCount] = Convert.ToDouble(tmprankWiseReInspVehicle.VEHICLE_PERCENTAGE);
                                RanknumberCount++;
                                tmpRankArray[RanknumberCount] = Convert.ToDouble(tmprankWiseReInspVehicle.VEHICLE_COUNT);
                                RanknumberCount++;
                            }
                            else
                            {
                                tmpRankArray[RanknumberCount] = 0000;
                                RanknumberCount++;
                                tmpRankArray[RanknumberCount] = 000;
                                RanknumberCount++;
                            }
                            tmpRankArray[RanknumberCount] = -1;
                            RanknumberCount++;
                            tmpRankArray[RanknumberCount] = offlineCount;
                            RanknumberCount++;
                            tmpRankArray[RanknumberCount] = -1;
                            RanknumberCount++;
                        }
                    }


                    RankList.Add(tmpRankArray);

                    startDateNew = startDateNew.AddDays(1);


                }
            }

            string[] tmpDatesArray = tmpDatesList.ToArray();
            //tmpDatesList
            dates.Add(tmpDatesArray);

            op.sampleList1 = LineList;
            op.sampleShopList = ShopList;
            op.sampleRankList = RankList;
            op.dateList = dates;
            return rc;
        }
    }

    public class vehicles
    {
        public string PK_ID { get; set; }
        public DateTime SCANNED_DATE { get; set; }

        public vehicles()
        {
            PK_ID = string.Empty;
        }
    }

    public class offVehicles
    {
        public decimal PK_ID { get; set; }
        public string LINE_CODE { get; set; }
        public decimal PK_ID_SHOP { get; set; }
        public decimal PK_ID_RANK { get; set; }
        public DateTime SCANNED_DATE { get; set; }

        public offVehicles()
        {
            LINE_CODE = string.Empty;
        }
    }

    public class shitTiming
    {
        public string YEAR { get; set; }
        public string WEEK_NO { get; set; }
        public DateTime FROM_DATE { get; set; }
        public DateTime TO_DATE { get; set; }
        public decimal PK_ID_SHIFT_TIMING { get; set; }
        public decimal PK_ID_SHIFT { get; set; }
        public string FROM_TIME { get; set; }
        public string TO_TIME { get; set; }
        public string SHIFT_YEAR { get; set; }

        public shitTiming()
        {
            YEAR = string.Empty;
            WEEK_NO = string.Empty;
            FROM_TIME = string.Empty;
            TO_TIME = string.Empty;
            SHIFT_YEAR = string.Empty;
        }
    }

    public class uniqueVeh
    {
        public decimal PK_ID_VEHICLE { get; set; }
        public decimal PK_ID_LINE { get; set; }
        public DateTime VEH_CREATED_DATE { get; set; }

        public decimal ACTION_INITIATED { get; set; }
        public DateTime VEH_SCANNED_DATE { get; set; }

        public decimal PK_ID_DIVISION { get; set; }
        public uniqueVeh()
        {
        }
    }

    public class withDefectVeh
    {
        public decimal PK_ID_VEHICLE { get; set; }
        public decimal PK_ID_LINE { get; set; }
        public decimal PM_PK_ID_LINE { get; set; }
        public DateTime VEH_SCANNED_DATE { get; set; }
        public decimal PK_ID_SHOP { get; set; }

        public DateTime GALC_RO_DATE { get; set; }
        public withDefectVeh()
        {
        }
    }

    public class zeroDefectVeh
    {
        public decimal PK_ID_VEHICLE { get; set; }
        public decimal PK_ID_LINE { get; set; }
        public DateTime VEH_SCANNED_DATE { get; set; }

        public zeroDefectVeh()
        {
        }
    }

    public class shopReInsp
    {
        public DateTime _DATE { get; set; }
        public decimal PK_ID_SHOP { get; set; }
        public string SHOP_NAME { get; set; }
        public decimal VEHICLE_COUNT { get; set; }
        public string VEHICLE_PERCENTAGE { get; set; }

        public shopReInsp()
        {
        }
    }

    public class rankReInsp
    {
        public DateTime _DATE { get; set; }
        public decimal PK_ID_RANK { get; set; }
        public string RANK_NAME { get; set; }
        public decimal VEHICLE_COUNT { get; set; }
        public string VEHICLE_PERCENTAGE { get; set; }

        public rankReInsp()
        {
        }
    }


}
