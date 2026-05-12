using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.TransactionDataDump;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System;
using System.Drawing;
using System.IO;
using System.Globalization;
using VDEM.Lib.Interface;
using Microsoft.Extensions.Configuration;
using DocumentFormat.OpenXml.Drawing;

namespace VDEM.Lib.BusinessLogic.TransactionDataDump
{
    public class GetTransactionDataDumpListBL : BusinessLogicBC
    {

        private int _ppoInspectionValue;
        private int _finalInspectionValue;
        private int _repairOfflineId;
        private int _kakuInspectionValue;
        private int _csInspectionValue;
        private int _cngInspectionValue;
        private int _rclInspectionValue;
        private int _functionInspectionValue;
        private int _trimInspectionValue;
        private int _manufacturingInspectionvalue;
        private string _startTime_2022;
        private string _endTime_2022;
        public GetTransactionDataDumpListBL(ref DBConnection dbco)
        {
            dbc = dbco;

        }
        public void Initialize(TransactionDataDumpIP ip)
        {
            _ppoInspectionValue = ip.PPOInspection;
            _cngInspectionValue = ip.CngInspection;
            _rclInspectionValue = ip.RclInspection;
            _finalInspectionValue = ip.FinalInspection;
            _repairOfflineId = ip.OfflineInspection;
            _kakuInspectionValue = ip.KakuInspection;
            _functionInspectionValue = ip.FunctionInspection;
            _trimInspectionValue = ip.TrimInspection;
            _manufacturingInspectionvalue = ip.ManufacturingLine;
            _startTime_2022 = ip.StartTime_2022;
            _endTime_2022 = ip.EndTime_2022;
        }

        /// <summary>
        /// Business logic to fetch transaction data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing transaction data</returns>
        public int GetTransactionDataDumpList(ref TransactionDataDumpIP ip, ref TransactionDataDumpOP op)
        {
            Initialize(ip);
            log.Info("GetTransactionDataDumpList method started " + DateTime.Now);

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

            List<TB_M_DIVISION_MASTER> tmpDivision = new List<TB_M_DIVISION_MASTER>();
            whereCondition = " Where PK_ID > 0 ";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDivision);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }


            log.Info("line master festching completed " + DateTime.Now);

            decimal departID = tmpLine.FirstOrDefault(x => x.PK_ID != _manufacturingInspectionvalue).PK_ID_DEPT;
            List<TB_M_USER_DEPT_MASTER> tmp_user_dept = new List<TB_M_USER_DEPT_MASTER>();
            whereCondition = "  Where PK_ID =" + departID;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmp_user_dept);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            decimal divisionID = tmpLine.FirstOrDefault(x => x.PK_ID != _manufacturingInspectionvalue).PK_ID_DIVISION;
            List<TB_M_DIVISION_MASTER> tmp_user_div = new List<TB_M_DIVISION_MASTER>();
            whereCondition = "  Where PK_ID =" + divisionID;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmp_user_div);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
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

                    tmp.FROM_DATE = Convert.ToDateTime(row["FROM_DATE"]);
                    tmp.TO_DATE = Convert.ToDateTime(row["TO_DATE"]);
                    tmp.PK_ID_SHIFT_TIMING = row["PK_ID_SHIFT_TIMING"].ToString();
                    tmp.PK_ID_SHIFT = row["PK_ID_SHIFT"].ToString();
                    tmp.SHIFT_NAME = row["SHIFT_NAME"].ToString();

                    tmpCalenderList.Add(tmp);
                }
            }

            string currentDate = DateTime.Now.ToString("yyyy-MM-dd");
            string currentTime = DateTime.Now.ToString("HH:mm");

            log.Info("tmpShiftTiming fetching started " + DateTime.Now);
            string @wherecondition = string.Empty;
            string @wherecondition1 = string.Empty;
            string shiftName = string.Empty;
            string divisionName = string.Empty;
            if (ip.shift != "ALL")
            {
                shiftName = ip.shift;
                @wherecondition = $"Where SHIFT_NAME = '{shiftName}'";
            }
            /* else if (ip.division != "ALL")
             {
                 shiftName = ip.shift;
                 @wherecondition1 = $"Where DIVISION_NAME = '{divisionName}'";
             }*/
            //else
            //{
            //    @wherecondition = "WHERE PK_ID<>0";
            //}

            DateTime DateFFromDate = new DateTime();
            DateTime.TryParse(ip.fromdate, out DateFFromDate);
            int yearOfFromDate = DateFFromDate.Year;

            DataTable tmpShiftTiming = new DataTable();
            string SqlQueryForShiftTiming = @"select CM.PK_ID_SHIFT_TIMING,STM.FROM_TIME,STM.TO_TIME from TB_M_CALENDER_MASTER CM 
                        left join TB_M_SHIFT_TIMING_MASTER STM on STM.PK_ID = CM.PK_ID_SHIFT_TIMING
                        where '" + ip.fromdate +
                        " 00:00:00.000' BETWEEN CM.FROM_DATE AND CM.TO_DATE and '" +
                        ip.todate +
                        " 23:59:59.000' BETWEEN CM.FROM_DATE AND CM.TO_DATE and STM.SHIFT_YEAR = " + yearOfFromDate + " AND CM.PK_ID_SHIFT in (select PK_ID from TB_M_SHIFT_MASTER " + @wherecondition + " )";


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
                /*dateFrom = ip.fromdate + " 03:00:00";
                dateTo = tmrsDate + " 02:59:50";*/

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

            log.Info("tmpDefectsForLine fetching started " + DateTime.Now);
            string tmpVinPkId = string.Empty;
            DataTable tmpDefectsForLine = new DataTable();
            string SqlQuery = @"select * INTO #TMP_R_VEH_DEFECT_H from VW_R_VEH_DEFECT_H VDH
                                WHERE VDH.CREATED_DATE >= '" + dateFrom + "'and VDH.CREATED_DATE <= '" + dateTo + @"' and DECLARATION_TYPE in(1, 2, 3, 4,7,9)
                                select* INTO #TMP_R_VEHICLE from VW_R_VEHICLE WHERE PK_ID IN(select DISTINCT PK_ID_VEHICLE FROM #TMP_R_VEH_DEFECT_H)
                                SELECT* INTO #TMP_R_VEH_PR_SCAN_HIST FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE IN(select PK_ID FROM #TMP_R_VEHICLE)
                                SELECT* INTO #TMP_R_VEH_DEFECT_D FROM VW_R_VEH_DEFECT_D WHERE PK_ID_VEH_DEFECT IN(SELECT PK_ID FROM #TMP_R_VEH_DEFECT_H)
                                select CASE DECLARATION_TYPE WHEN 1 THEN AM.AREA_MAIN_NAME WHEN 2 THEN AM1.AREA_MAIN_NAME
                                WHEN 3 THEN VDH.VEHICLE_AREA WHEN 4 THEN VDH.VEHICLE_AREA END AS AREA_MAIN,
                                VDH.PK_ID,VEH.PK_ID as VEH_PK_ID,VEH.VIN,VEH.BODY_NO,VDH.CREATED_BY,VDH.CREATED_DATE,VDH.UPDATE_DATE,VDH.INSPECTION_DEPT,DIM.DIVISION_NAME,LM.LINE_NAME,
                                PM.PROCESS_NAME,VDH.DEFECT_NO,VWH.DEFECT_NO as QG_CONVERTED_DEFECT,SUBSTRING(VDH.DEFECT_NO, 1, 2) as DEFECT_REGISTERED_LINE,VDH.VEHICLE_AREA,
                                PK_ID_SPEC_CHECK_ITEM_MAP,VDH.VEHICLE_ENTRY,VDH.INSPECTION_CHECK_ITEM,
                                --CASE WHEN SCMM.PART_SCAN_FLAG=1 THEN VDH.DEFECT_DESCRIPTION
								--ELSE VDH.ABNORMILITY_CONDITION END AS ABNORMILITY_CONDITION,
                                CASE WHEN SCMM.PART_SCAN_FLAG=0 
                                             THEN
                                              CASE ISNULL(SPEC_DETAILS.AB_CONDITION , '') 
                                              WHEN '' THEN VDH.ABNORMILITY_CONDITION 
                                              ELSE CONCAT(VDH.ABNORMILITY_CONDITION,' (' , SPEC_DETAILS.AB_CONDITION ,')') END
                                             ELSE CASE  WHEN ISNULL(SPEC_DETAILS.AB_CONDITION, '') = '' THEN VDH.ABNORMILITY_CONDITION 
											 ELSE CASE	WHEN VDH.DEFECT_DESCRIPTION NOT LIKE '%Group Validation%' THEN 
												CONCAT(SUBSTRING(VDH.DEFECT_DESCRIPTION, CHARINDEX(':', VDH.DEFECT_DESCRIPTION) + 1, LEN(VDH.DEFECT_DESCRIPTION)), ' (',SPEC_DETAILS.AB_CONDITION,')')
												ELSE CONCAT(LEFT(VDH.DEFECT_DESCRIPTION, CHARINDEX(',', VDH.DEFECT_DESCRIPTION + ',') - 1),'(GRP.VAL Mismatch)')
												END 
										    END END AS ABNORMILITY_CONDITION,
                                VDH.ACTUAL_VALUE,VDH.DEFECT_RANK,
                                VDH.DEFECT_RESP_SHOP,VDH.DEFECT_CATAGORY,DEFECT_DETAILS.CREATED_BY as RE_CREATED_BY,
                                DEFECT_DETAILS.CREATED_DATE as RE_CREATED_DATE,LMD.LINE_NAME as LINE_NAME_D,vdh.DECLARATION_TYPE,
                                CONCAT(CHECK_CON.MIN_TOLERANCE_VALUE, '-', CHECK_CON.MAX_TOLERANCE_VALUE
                                , ' ', UOM.UOM_NAME) as CHECK_ITEM_STD_CON, 
                                --SCS.SPEC_CONDITION AS SPEC_ITEM_STD_CON 
                                CASE WHEN SCMM.PART_SCAN_FLAG=1 AND VDH.DEFECT_DESCRIPTION LIKE '%Group Validation%'
                                THEN
                                SUBSTRING(VDH.DEFECT_DESCRIPTION, CHARINDEX(':', VDH.DEFECT_DESCRIPTION) + 1, LEN(VDH.DEFECT_DESCRIPTION) - CHARINDEX(':', VDH.DEFECT_DESCRIPTION))
								ELSE
								SCS.SPEC_CONDITION END AS SPEC_ITEM_STD_CON 
                                ,VDH.IS_CLOSED,
                                VEH.KAKU_STATUS
                                ,DEFECT_DETAILS1.REINSPECTION_DECISION,DEFECT_DETAILS.REINSPECTION_DECISION as DEFECT_STATUS_D,VDH.DEFECT_DESCRIPTION,
                                VEH.SUFFIX_CD,VEH.MANUAL_CD,VEH.COLOR_CD,VDH.VEHICLE_ZONE,
                                VEH.PAINT,VEH.ADM,VEH.TOE,VEH.S_T,VEH.DRUM,VEH.BRAKE,VEH.VEHICLE_ID,VEH.OPT1,VEH.OPT2,VDH.DEFECT_PHOTO_PATH
                                ,VDH.IS_REOCCURED,DEFECT_DETAILS1.CREATED_BY as OFF_CREATED_BY,DEFECT_DETAILS1.CREATED_DATE AS OFF_CREATED_DATE
                                , DEFECT_DETAILS1.DEFECT_RESP_SHOP AS OFF_DEFECT_RESP_SHOP,LM_OF.LINE_NAME AS OFF_LINE_NAME,DRM.DEFECT_RESP_SHOP_NAME
                                ,DEFECT_DETAILS.REPAIRED_BY,VEH.CREATED_DATE as VEH_CREATED_DATE,VEH.GALC_RO_DATE,DEFECT_DETAILS.PK_ID_VEH_DEFECT,
                                BDRM.DEFECT_RANK_NAME as CHECKITEM_BASE_DEFECT_RANK,BDREM.DEFECT_RESP_SHOP_NAME as CHECKITEM_BASE_DEFECT_RESP,
                                BDRMFS.DEFECT_RANK_NAME as SPECCHECKITEM_BASE_DEFECT_RANK,BDREMFS.DEFECT_RESP_SHOP_NAME as SPECCHECKITEM_BASE_DEFECT_RESP,
                                VEH.UPDATE_ON,BM.BRAND_NAME,VEH.VEHICLE_INFO_CODE,
                                FINAL_LINE_SCAN_DTLS.SCANNED_DATE as FINAL_LINE_DATE,FINAL_LINE_SCAN_DTLS.PK_ID_LINE as FINAL_LINE_PK_ID_LINE,
                                NEXT_SCAN_AFTER_FINAL.SCANNED_DATE as NEXT_LINE_DATE,NEXT_SCAN_AFTER_FINAL.PK_ID_LINE as NEXT_LINE_PK_ID_LINE,
                                NEXT_SCAN_AFTER_KAKU.SCANNED_DATE as KAKU_LINE_DATE,NEXT_SCAN_AFTER_KAKU.PK_ID_LINE as KAKU_LINE_PK_ID_LINE, 
                                NEXT_SCAN_AFTER_FINAL_FOR_DOK.SCANNED_DATE as NEXT_LINE_DATE_FOR_DOK,NEXT_SCAN_AFTER_FINAL_FOR_DOK.PK_ID_LINE as NEXT_LINE_PK_ID_LINE_FOR_DOK,
                                NEXT_SCAN_AFTER_KAKU_FOR_DOK.SCANNED_DATE as KAKU_LINE_DATE_FOR_DOK,NEXT_SCAN_AFTER_KAKU_FOR_DOK.PK_ID_LINE as KAKU_LINE_PK_ID_LINE_FOR_DOK,
                                CASE
                                        WHEN DECLARATION_TYPE =1 then PM1.PROCESS_NAME
                                        WHEN DECLARATION_TYPE=2 then PM2.PROCESS_NAME
                                        else PM3.PROCESS_NAME
                                        END AS MANUFACTURING_PROCESS,
                                      CASE
                                        when DECLARATION_TYPE =1 then LM1.LINE_NAME
                                        WHEN DECLARATION_TYPE=2 then LM2.LINE_NAME
                                        ELSE LM3.LINE_NAME
                                        END AS MANUFACTURING_LINE,
                                SCS.AB_CONDITION,
                                FINAL_LINE_SCAN_DTLS_EXP.SCANNED_DATE as FINAL_LINE_DATE_EXP,FINAL_LINE_SCAN_DTLS_EXP.PK_ID_LINE as FINAL_LINE_PK_ID_LINE_EXP,
                                NEXT_SCAN_AFTER_FINAL_FOR_DOK_EXP.SCANNED_DATE as NEXT_LINE_DATE_FOR_DOK_EXP,NEXT_SCAN_AFTER_FINAL_FOR_DOK_EXP.PK_ID_LINE as NEXT_LINE_PK_ID_LINE_FOR_DOK_EXP,
                                NEXT_SCAN_AFTER_KAKU_FOR_DOK_EXP.SCANNED_DATE as KAKU_LINE_DATE_FOR_DOK_EXP,NEXT_SCAN_AFTER_KAKU_FOR_DOK_EXP.PK_ID_LINE as KAKU_LINE_PK_ID_LINE_FOR_DOK_EXP,
                                DRMN.DEFECT_RANK_NAME as DEFECT_RANK_NAME_D,DEFECT_DETAILS.ACTUAL_VALUE as ACTUAL_VALUE_D,DEFECT_DETAILS.REMARKS,UOM.UOM_NAME,
                                DEFECT_D_ACTUAL_VALUE.ACTUAL_VALUE AS DEFECT_D_ACTUAL_VALUE,VEH.EXPORT_STATUS,VEH.EXPORT_UPDATE,OFFLINE_LINE_SCAN_DTLS.SCANNED_DATE as OFF_SCANNED_DATE, RQ.STANDARD_CONDITION as QHoldStdCondition 
                                from #TMP_R_VEH_DEFECT_H VDH 
                                left join #TMP_R_VEHICLE VEH on VEH.PK_ID = VDH.PK_ID_VEHICLE 
                                left join TB_M_PROCESS_MASTER PM on PM.PK_ID = VDH.PK_ID_PROCESS 
                                left join TB_M_LINE_MASTER LM on LM.PK_ID = PM.PK_ID_LINE 
                                left join TB_M_DIVISION_MASTER DIM on DIM.PK_ID = PM.PK_ID_DIVISION
                                left join TB_M_CHKITEM_GR_ABNORML_CON_MAP CGACM ON CGACM.PK_ID = VDH.PK_ID_CHEKITEM_GR_ABR_CON 
                                OUTER APPLY(
                                select * from TB_M_CHKITEM_GR_ABNORML_CON_MAP where 
                                PK_ID = VDH.PK_ID_CHEKITEM_GR_ABR_CON and IS_QUANTIFY_STANDARD = 1)CHECK_CON 
                                left join TB_M_UOM_MASTER UOM on UOM.PK_ID = CGACM.PK_ID_UOM 
                                left join TB_M_SPEC_CHECKLIST_MAPPING SCM on VDH.PK_ID_SPEC_CHECK_ITEM_MAP = SCM.PK_ID 
                                left join TB_M_SPEC_CONDITION SCS on SCM.PK_ID_STANDARD_SPEC = SCS.PK_ID 
                                left join TB_M_SPEC_CONDITION SC on SC.PK_ID = VDH.PK_ID_SELECTED_SPEC_CON 
                                LEFT JOIN TB_M_INSP_CHECKITEM IC ON IC.PK_ID = VDH.PK_ID_CHECKITEM AND DECLARATION_TYPE = 1 
                                LEFT JOIN TB_M_SPEC_CHECKLIST_MASTER SCMM ON SCMM.PK_ID = VDH.PK_ID_CHECKITEM AND DECLARATION_TYPE = 2
                                left join TB_M_PROCESS_MASTER PM1 on PM1.PK_ID = CGACM.PK_ID_PROBLEM_SRC
                                left join TB_M_LINE_MASTER LM1 on LM1.PK_ID = PM1.PK_ID_LINE
                                left join TB_M_PROCESS_MASTER PM2 on PM2.PK_ID = SC.PK_ID_PROBLEM_SRC
                                left join TB_M_LINE_MASTER LM2 on LM2.PK_ID = PM2.PK_ID_LINE
                                left join TB_M_PROCESS_MASTER PM3 on PM3.PK_ID = VDH.PK_ID_DEFECT_RESP_PROCESS
                                left join TB_M_LINE_MASTER LM3 on LM3.PK_ID = VDH.PK_ID_DEFECT_RESP_LINE
                                LEFT JOIN TB_M_AREA_MAIN AM ON AM.PK_ID = IC.PK_ID_AREA_MAIN 
                                LEFT JOIN TB_M_AREA_MAIN AM1 ON AM1.PK_ID = SCMM.PK_ID_AREA_MAIN 
                                OUTER APPLY(
                                SELECT DEFECT_NO FROM VW_R_VEH_DEFECT_H where PK_ID = VDH.PK_ID_DEFECT_REF AND VDH.PK_ID_DEFECT_REF is not null and VDH.PK_ID_DEFECT_REF<>0) VWH
                                OUTER APPLY(
                                select top 1 PK_ID_VEH_DEFECT,CREATED_BY,CREATED_DATE,PK_ID_LINE,REINSPECTION_DECISION,PK_ID_RESP_SHOP,
                                REPAIRED_BY,PK_ID_RANK,ACTUAL_VALUE,REMARKS from #TMP_R_VEH_DEFECT_D where 
                                PK_ID_VEH_DEFECT = VDH.PK_ID order by PK_ID desc)DEFECT_DETAILS 
                                OUTER APPLY(
                                select top 1 ACTUAL_VALUE from #TMP_R_VEH_DEFECT_D where 
                                PK_ID_VEH_DEFECT = VDH.PK_ID AND ACTUAL_VALUE IS NOT NULL order by PK_ID desc)DEFECT_D_ACTUAL_VALUE 
                                LEFT JOIN TB_M_LINE_MASTER LMD ON LMD.PK_ID = DEFECT_DETAILS.PK_ID_LINE 
                                LEFT JOIN TB_M_DEFECT_RANK_MASTER BDRM on BDRM.PK_ID = CGACM.PK_ID_DEFECT_RANK 
                                LEFT JOIN TB_M_DEFECT_RESP_MASTER BDREM on BDREM.PK_ID = CGACM.PK_ID_DEFECT_RESPONSIBILITY 
                                LEFT JOIN TB_M_DEFECT_RANK_MASTER BDRMFS on BDRMFS.PK_ID = SCMM.PK_ID_DEFECT_RANK 
                                LEFT JOIN TB_M_DEFECT_RESP_MASTER BDREMFS on BDREMFS.PK_ID = SCMM.PK_ID_DEFECT_RESPONSIBILITY 
                                LEFT JOIN TB_M_DEFECT_RESP_MASTER DRM ON DRM.PK_ID = DEFECT_DETAILS.PK_ID_RESP_SHOP 
                                LEFT JOIN TB_M_DEFECT_RANK_MASTER DRMN ON DRMN.PK_ID = DEFECT_DETAILS.PK_ID_RANK  
                                left join TB_M_KATASHIKI_MASTER KM1 ON REPLACE(KM1.KATASHIKI_CD, '-', '') = REPLACE(VEH.MODEL_CD, '-', '')
                                left join TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = VEH.SUFFIX_CD  and SM.PK_ID_KATASHIKI = KM1.PK_ID
                                left join TB_M_BRAND_NAME BM on BM.PK_ID = SM.PK_ID_BRAND_NAME 
                                OUTER APPLY(
                                SELECT TOP 1 PK_ID_PROCESS FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE 
                                AND PK_ID_PROCESS = 0 AND SCANNED_DATE > VDH.CREATED_DATE ORDER BY PK_ID ASC
                                )LINE_ENDSCAN_STATUS 
                                OUTER APPLY(
                                select top 1 REINSPECTION_DECISION, PK_ID, CREATED_BY, CREATED_DATE, DEFECT_RESP_SHOP, PK_ID_LINE 
                                from #TMP_R_VEH_DEFECT_D where 
                                PK_ID_VEH_DEFECT = VDH.PK_ID and REINSPECTION_DECISION = 'Repair Offline')DEFECT_DETAILS1 
                                LEFT JOIN TB_M_LINE_MASTER LM_OF ON DEFECT_DETAILS1.PK_ID_LINE = LM_OF.PK_ID 
                                
                                /*OUTER APPLY(
                                SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND PK_ID_LINE = 13 ORDER BY PK_ID ASC 
                                ) 
                                FINAL_LINE_SCAN_DTLS 
                                OUTER APPLY(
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
                                SCANNED_DATE > NEXT_SCAN_AFTER_FINAL.SCANNED_DATE AND PK_ID_LINE <> 10 ORDER BY PK_ID ASC
                                )
                                NEXT_SCAN_AFTER_KAKU 
                                OUTER APPLY(
                                SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND 
                                SCANNED_DATE > FINAL_LINE_SCAN_DTLS.SCANNED_DATE AND PK_ID_LINE <> 13 AND PK_ID_LINE <> 3 ORDER BY PK_ID ASC
                                )
                                NEXT_SCAN_AFTER_FINAL_FOR_DOK 
                                OUTER APPLY(SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND 
                                SCANNED_DATE > FINAL_LINE_SCAN_DTLS_EXP.SCANNED_DATE AND PK_ID_LINE <> 17 AND PK_ID_LINE <> 3 ORDER BY PK_ID ASC)
                                NEXT_SCAN_AFTER_FINAL_FOR_DOK_EXP */

                                OUTER APPLY(
                                SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND PK_ID_LINE = " + _finalInspectionValue + @" ORDER BY PK_ID ASC 
                                ) 
                                FINAL_LINE_SCAN_DTLS 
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
                                SCANNED_DATE > NEXT_SCAN_AFTER_FINAL.SCANNED_DATE AND PK_ID_LINE <> " + _kakuInspectionValue + @" ORDER BY PK_ID ASC
                                )
                                NEXT_SCAN_AFTER_KAKU 
                                OUTER APPLY(
                                SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND 
                                SCANNED_DATE > FINAL_LINE_SCAN_DTLS.SCANNED_DATE AND PK_ID_LINE <> " + _finalInspectionValue + @" AND PK_ID_LINE <> " + _csInspectionValue + @" ORDER BY PK_ID ASC
                                )
                                NEXT_SCAN_AFTER_FINAL_FOR_DOK 
                                OUTER APPLY(SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND 
                                SCANNED_DATE > FINAL_LINE_SCAN_DTLS_EXP.SCANNED_DATE AND PK_ID_LINE <> " + _ppoInspectionValue + @" AND PK_ID_LINE <> " + _csInspectionValue + @" ORDER BY PK_ID ASC)
                                NEXT_SCAN_AFTER_FINAL_FOR_DOK_EXP

                                /*OUTER APPLY(
                                SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND 
                                SCANNED_DATE > NEXT_SCAN_AFTER_FINAL.SCANNED_DATE AND PK_ID_LINE <> " + _kakuInspectionValue + @" AND PK_ID_LINE <> " + _csInspectionValue + @" and PK_ID_LINE <> " + _ppoInspectionValue + @" ORDER BY PK_ID ASC
                                )*/
                                
                                OUTER APPLY(
                                SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND 
                                SCANNED_DATE > NEXT_SCAN_AFTER_FINAL.SCANNED_DATE AND PK_ID_LINE <> " + _kakuInspectionValue + @" AND PK_ID_LINE <> " + _csInspectionValue + @" and PK_ID_LINE <> " + _ppoInspectionValue + @" ORDER BY PK_ID ASC
                                )
                                NEXT_SCAN_AFTER_KAKU_FOR_DOK 
                                /*OUTER APPLY(SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND 
                                SCANNED_DATE > NEXT_SCAN_AFTER_FINAL_FOR_DOK_EXP.SCANNED_DATE AND PK_ID_LINE <> " + _kakuInspectionValue + @" AND PK_ID_LINE <> " + _csInspectionValue + @" ORDER BY PK_ID ASC)
                                NEXT_SCAN_AFTER_KAKU_FOR_DOK_EXP*/

                                OUTER APPLY(SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND 
                                SCANNED_DATE > NEXT_SCAN_AFTER_FINAL_FOR_DOK_EXP.SCANNED_DATE AND PK_ID_LINE <> " + _kakuInspectionValue + @" AND PK_ID_LINE <> " + _csInspectionValue + @" ORDER BY PK_ID ASC)
                                NEXT_SCAN_AFTER_KAKU_FOR_DOK_EXP
                                   
                                /*OUTER APPLY(
                                SELECT TOP 1 SCANNED_DATE FROM TB_R0_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND PK_ID_LINE = 12 AND SCANNED_DATE 
                                < FINAL_LINE_SCAN_DTLS.SCANNED_DATE
                                )*/

                                OUTER APPLY(
                                SELECT TOP 1 SCANNED_DATE FROM TB_R0_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND PK_ID_LINE = " + _repairOfflineId + @" AND SCANNED_DATE 
                                < FINAL_LINE_SCAN_DTLS.SCANNED_DATE
                                )
                                OFFLINE_LINE_SCAN_DTLS
                                OUTER APPLY(
                                SELECT TOP 1 SC.AB_CONDITION,SCM.PART_SCAN_FLAG FROM TB_M_SPEC_CONDITION SC
                                JOIN TB_M_SPEC_CHECKLIST_MASTER SCM on SCM.PK_ID = SC.PK_ID_SPEC_CHECKITEM
                                WHERE SC.PK_ID = VDH.PK_ID_CONDITION AND VDH.DECLARATION_TYPE = 2
                                )
								SPEC_DETAILS
                                LEFT JOIN TB_M_REASON_QHOLD RQ on RQ.PK_ID = VDH.PK_ID_QHOLD_NO
                                where VDH.PK_ID_VEHICLE IN(SELECT DISTINCT PK_ID_VEHICLE 
                                FROM #TMP_R_VEH_PR_SCAN_HIST WHERE (PK_ID_LINE = LM.PK_ID AND PK_ID_VEHICLE = VEH.PK_ID AND PK_ID_PROCESS = 0) 
                                or(LM.IS_MANDATORY = 0 AND LINE_ENDSCAN_STATUS.PK_ID_PROCESS = 0)) ";

            //if (ip.shift != "ALL")
            //{
            //    SqlQuery = SqlQuery + "and VDH.DEFECT_NO like '%-" + ip.shift + "-%'";
            //}

            if (ip.division != "ALL")
            {
                SqlQuery = SqlQuery + " AND VDH.PK_ID_DIVISION = " + ip.division + " ";
            }


            SqlQuery = SqlQuery + " order by VEH.VIN " +
                "DROP TABLE #TMP_R_VEH_DEFECT_H " +
                "DROP TABLE #TMP_R_VEHICLE " +
                "DROP TABLE #TMP_R_VEH_PR_SCAN_HIST " +
                "DROP TABLE #TMP_R_VEH_DEFECT_D ";

            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpDefectsForLine);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            log.Info("tmpDefectsForLine fetching Completed " + DateTime.Now);
            log.Info("tmpDefectsForLine assigning started " + DateTime.Now);
            var reInspectionShiftName = string.Empty;
            var r0ShiftName = string.Empty;
            List<transactiondata> transactionList = new List<transactiondata>();
            if (tmpDefectsForLine.Rows != null && tmpDefectsForLine.Rows.Count > 0)
            {
                foreach (DataRow row in tmpDefectsForLine.Rows)
                {
                    decimal declarationType = (decimal)row["DECLARATION_TYPE"];
                    String defectRegNo = row["DEFECT_NO"].ToString().Substring(0, 2);
                    bool isExpVeh = false;

                    string inspectedTime = row["CREATED_DATE"].ToString();
                    string vehN0Date = row["VEH_CREATED_DATE"].ToString();

                    transactiondata tmpkt = new transactiondata();
                    tmpkt.VIN = row["VIN"].ToString();
                    tmpkt.BODY_NO = row["BODY_NO"].ToString();
                    tmpkt.INSPECTED_USER_ID = row["CREATED_BY"].ToString();
                    if (!string.IsNullOrEmpty(row["CREATED_DATE"].ToString()))
                    {
                        tmpkt.INSPECTED_TIME = Convert.ToDateTime(row["CREATED_DATE"]);
                    }
                    tmpkt.INSPECTED_DIVISION = row["DIVISION_NAME"].ToString();
                    tmpkt.INSPECTED_DEPT = row["INSPECTION_DEPT"].ToString();
                    tmpkt.INSPECTED_LINE = row["LINE_NAME"].ToString();
                    tmpkt.INSPECTED_PROCESS = row["PROCESS_NAME"].ToString();
                    tmpkt.DEFECT_REG_NO = row["DEFECT_NO"].ToString();
                    tmpkt.QG_CONVERTED_DEFECT_NO = row["QG_CONVERTED_DEFECT"].ToString();
                    tmpkt.DEFECT_REG_LINE = row["DEFECT_REGISTERED_LINE"].ToString();
                    tmpkt.VEHICLE_AREA = row["AREA_MAIN"].ToString();
                    tmpkt.VEHICLE_ENTRY_COUNT = row["VEHICLE_ENTRY"].ToString();
                    tmpkt.INSP_CHECK_ITEM = row["INSPECTION_CHECK_ITEM"].ToString();
                    tmpkt.ABNORMAL_CONDITION = row["ABNORMILITY_CONDITION"].ToString();
                    
                    if (!string.IsNullOrEmpty(row["DEFECT_D_ACTUAL_VALUE"].ToString()))
                    {
                        tmpkt.ACTUAL_VALUE = row["DEFECT_D_ACTUAL_VALUE"].ToString();
                    }
                    else
                    {
                        tmpkt.ACTUAL_VALUE = row["ACTUAL_VALUE"].ToString();
                    }
                    tmpkt.UNITS = row["UOM_NAME"].ToString();
                    tmpkt.DEFECT_PHOTO_PATH = row["DEFECT_PHOTO_PATH"].ToString();
                    tmpkt.CURRENT_DEFECT_RANK = row["DEFECT_RANK_NAME_D"].ToString();
                    tmpkt.CURRENT_DEFECT_RESP = row["DEFECT_RESP_SHOP_NAME"].ToString();
                    tmpkt.DEFECT_CATEGORY = row["DEFECT_CATAGORY"].ToString();
                    tmpkt.DEFECT_OFFLINE_REPAIR = row["REINSPECTION_DECISION"].ToString();
                    tmpkt.OFFLINE_REPAIR_USER_ID = row["OFF_CREATED_BY"].ToString();
                    tmpkt.OFFLINE_REPAIR_TIME = row["OFF_CREATED_DATE"].ToString();
                    tmpkt.OFFLINE_REPAIR_LINE = row["OFF_LINE_NAME"].ToString();
                    tmpkt.INSP_DECISSION = row["DEFECT_STATUS_D"].ToString();
                    if ((tmpkt.INSP_DECISSION.ToUpper() == "CONFIRMED OK") || (tmpkt.INSP_DECISSION.ToUpper() == "NOT A DEFECT"))
                    {
                        tmpkt.RE_INSPECTED_USER_ID = row["RE_CREATED_BY"].ToString();
                        if (!string.IsNullOrEmpty(row["RE_CREATED_DATE"].ToString()))
                        {
                            tmpkt.RE_INSPECTED_TIME = Convert.ToDateTime(row["RE_CREATED_DATE"]);
                        }
                        tmpkt.RE_INSPECTED_LINE = row["LINE_NAME_D"].ToString();
                    }
                    tmpkt.REPAIRED_BY = row["REPAIRED_BY"].ToString();
                    tmpkt.VDEM_KAKU_STATUS = row["KAKU_STATUS"].ToString();
                    tmpkt.VEH_SUFFIX = row["MANUAL_CD"].ToString() != "#" && row["MANUAL_CD"] != null ? row["SUFFIX_CD"].ToString() + row["MANUAL_CD"].ToString() : row["SUFFIX_CD"].ToString();
                    tmpkt.VEH_COLOR = row["COLOR_CD"].ToString();
                    tmpkt.VEH_ZONE = row["VEHICLE_ZONE"].ToString();
                    tmpkt.QR_CODE_STRING = row["VEHICLE_INFO_CODE"].ToString();
                    tmpkt.IS_REOCCURED = row["IS_REOCCURED"].ToString();
                    tmpkt.DEFECT_STATUS = row["IS_CLOSED"].ToString();
                    tmpkt.REMARKS = row["REMARKS"].ToString();
                    if (!string.IsNullOrEmpty(row["UPDATE_DATE"].ToString()))
                    {
                        tmpkt.UPDATED_DATE = Convert.ToDateTime(row["UPDATE_DATE"]);
                    }
                    if (!string.IsNullOrEmpty(row["VEH_CREATED_DATE"].ToString()))
                    {
                        tmpkt.VEH_N0_DATE = Convert.ToDateTime(row["VEH_CREATED_DATE"]);
                    }
                    if (!string.IsNullOrEmpty(row["UPDATE_ON"].ToString()))
                    {
                        tmpkt.VEH_UPDATE_ON = Convert.ToDateTime(row["UPDATE_ON"].ToString());
                    }

                    tmpkt.VEH_PK_ID = row["VEH_PK_ID"].ToString();
                    tmpkt.MFG_LINE = row["MANUFACTURING_LINE"].ToString();
                    tmpkt.MFG_PROCESS = row["MANUFACTURING_PROCESS"].ToString();
                    if (!string.IsNullOrEmpty(row["GALC_RO_DATE"].ToString()))
                    {
                        tmpkt.VEH_R0_DATE = Convert.ToDateTime(row["GALC_RO_DATE"]);
                    }
                    tmpkt.PK_ID_VEH_DEFECT = row["PK_ID_VEH_DEFECT"].ToString();
                    if (declarationType == 1)
                    {
                        tmpkt.STANDARD_CONDITION = row["CHECK_ITEM_STD_CON"].ToString();
                        tmpkt.DEFECT_REGISTRATION_TYPE = "Area Inspection";
                        tmpkt.BASE_DEFECT_RANK = row["CHECKITEM_BASE_DEFECT_RANK"].ToString();
                        tmpkt.BASE_DEFECT_RESP = row["CHECKITEM_BASE_DEFECT_RESP"].ToString();
                    }
                    if (declarationType == 2)
                    {
                        tmpkt.STANDARD_CONDITION = row["SPEC_ITEM_STD_CON"].ToString();
                        tmpkt.DEFECT_REGISTRATION_TYPE = "Spec Inspection";
                        tmpkt.BASE_DEFECT_RANK = row["SPECCHECKITEM_BASE_DEFECT_RANK"].ToString();
                        tmpkt.BASE_DEFECT_RESP = row["SPECCHECKITEM_BASE_DEFECT_RESP"].ToString();
                    }
                    if (declarationType == 3)
                    {
                        tmpkt.DEFECT_REGISTRATION_TYPE = "Added Defect";
                        tmpkt.BASE_DEFECT_RANK = row["DEFECT_RANK"].ToString();
                        tmpkt.BASE_DEFECT_RESP = row["DEFECT_RESP_SHOP"].ToString();
                    }
                    if (declarationType == 4)
                    {
                        tmpkt.DEFECT_REGISTRATION_TYPE = "Declared Defect";
                        tmpkt.BASE_DEFECT_RANK = row["DEFECT_RANK"].ToString();
                        tmpkt.BASE_DEFECT_RESP = row["DEFECT_RESP_SHOP"].ToString();
                    }
                    if (declarationType == 7)
                    {
                        tmpkt.STANDARD_CONDITION = row["QHoldStdCondition"].ToString(); 
                        tmpkt.DEFECT_REGISTRATION_TYPE = "QHold Defect";
                        tmpkt.BASE_DEFECT_RANK = row["DEFECT_RANK"].ToString();
                        tmpkt.BASE_DEFECT_RESP = row["DEFECT_RESP_SHOP"].ToString();
                    }
                    if (tmpkt.DEFECT_STATUS == "True")
                    {
                        tmpkt.DEFECT_STATUS = "CLOSED";
                    }
                    if (tmpkt.DEFECT_STATUS == "False")
                    {
                        tmpkt.DEFECT_STATUS = "OPEN";
                    }
                    if (tmpkt.VDEM_KAKU_STATUS == "True")
                    {
                        tmpkt.VDEM_KAKU_STATUS = "YES";
                    }
                    if (tmpkt.VDEM_KAKU_STATUS == "False")
                    {
                        tmpkt.VDEM_KAKU_STATUS = "NO";

                    }
                    if ((declarationType == 3) || (declarationType == 4) || (declarationType == 7))
                    {
                        tmpkt.INSP_CHECK_ITEM = row["DEFECT_DESCRIPTION"].ToString();
                    }
                    if (string.IsNullOrEmpty(tmpkt.INSPECTED_DEPT))
                    {
                        tmpkt.INSPECTED_DEPT = tmp_user_dept[0].USER_DEPARTMENT_NAME;
                    }
                    if (string.IsNullOrEmpty(tmpkt.INSPECTED_DIVISION))
                    {
                        tmpkt.INSPECTED_DIVISION = tmp_user_div[0].DIVISION_NAME;
                    }


                    if (tmpkt.INSP_DECISSION == "Advance Ok")
                    {
                        tmpkt.INSP_DECISSION = "Inspection in Progress";
                    }

                    string linecode = row["DEFECT_REGISTERED_LINE"].ToString();
                    TB_M_LINE_MASTER tmp = new TB_M_LINE_MASTER();


                    tmp = tmpLine.SingleOrDefault(s => s.LINE_CODE.ToUpper() == linecode.ToUpper());
                    if (tmp != null)
                    {
                        tmpkt.DEFECT_REG_LINE = tmp.LINE_NAME;
                    }

                    if (tmpkt.DEFECT_STATUS == "CLOSED" && (tmpkt.INSP_DECISSION == "Confirmed Ok" || tmpkt.INSP_DECISSION == "Not a Defect"))
                    {
                        if (!string.IsNullOrEmpty(inspectedTime) && tmpkt.UPDATED_DATE != null)
                        {
                            DateTime createdDate = DateTime.Parse(inspectedTime);
                            //DateTime updatedDate = DateTime.Parse(tmpkt.UPDATED_DATE);
                            //tmpkt.DEFECT_CORRECTION_TIME_IN_DAYS = (updatedDate - createdDate).Days.ToString();

                            double ts = (tmpkt.UPDATED_DATE - createdDate).TotalHours;
                            string roundedValue = Math.Round((ts / 24), 2).ToString();
                            string[] num = roundedValue.Split(".");
                            double decimalNo = Convert.ToDouble(num[num.Length - 1]);
                            if (decimalNo <= 50)
                            {
                                tmpkt.DEFECT_CORRECTION_TIME_IN_DAYS = num[0];
                            }
                            else
                            {
                                tmpkt.DEFECT_CORRECTION_TIME_IN_DAYS = num[0] + ".5";

                            }

                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(inspectedTime) && tmpkt.RE_INSPECTED_TIME != null)
                            {
                                DateTime createdDate = DateTime.Parse(inspectedTime);
                                //DateTime reInspectedDate = DateTime.Parse(tmpkt.RE_INSPECTED_TIME);
                                //tmpkt.DEFECT_CORRECTION_TIME_IN_DAYS = (reInspectedDate - createdDate).Days.ToString();

                                double ts = (tmpkt.RE_INSPECTED_TIME - createdDate).TotalHours;
                                string roundedValue = Math.Round((ts / 24), 2).ToString();
                                string[] num = roundedValue.Split(".");
                                double decimalNo = Convert.ToDouble(num[num.Length - 1]);
                                if (decimalNo <= 50)
                                {
                                    tmpkt.DEFECT_CORRECTION_TIME_IN_DAYS = num[0];
                                }
                                else
                                {
                                    tmpkt.DEFECT_CORRECTION_TIME_IN_DAYS = num[0] + ".5";

                                }
                            }
                        }

                    }

                    if (tmpkt.VEH_R0_DATE == null)
                    {
                        DateTime today = DateTime.Now;
                        if (!string.IsNullOrEmpty(vehN0Date))
                        {
                            DateTime N0Date = DateTime.Parse(vehN0Date);
                            double ts = (today - N0Date).TotalHours;
                            string roundedValue = Math.Round((ts / 24), 2).ToString();
                            string[] num = roundedValue.Split(".");
                            double decimalNo = Convert.ToDouble(num[num.Length - 1]);
                            if (decimalNo <= 50)
                            {
                                tmpkt.VEH_DELAY_IN_DAYS = num[0];
                            }
                            else
                            {
                                tmpkt.VEH_DELAY_IN_DAYS = num[0] + ".5";

                            }
                        }
                    }

                    //tmpkt.DOK_STATUS = "NOT DOK";
                    string[] imageSplit = tmpkt.DEFECT_PHOTO_PATH.Split('\\');
                    int imageIndex = imageSplit.Length - 1;
                    tmpkt.DEFECT_PHOTO_PATH = imageSplit[imageIndex];
                    tmpkt.VEH_BRAND = row["BRAND_NAME"].ToString();

                    if (tmpkt.RE_INSPECTED_TIME != null)
                    {
                        TimeSpan reInspectedTime = tmpkt.RE_INSPECTED_TIME.TimeOfDay;

                        List<shiftTiming> shiftTiming = new List<shiftTiming>();
                        shiftTiming = tmpShiftTimingMasterList.Where(x => x.FROM_TIME < reInspectedTime && x.TO_TIME > reInspectedTime).ToList();

                        if (shiftTiming.Count > 0)
                        {
                            reInspectionShiftName = tmpCalenderList.SingleOrDefault(x => x.FROM_DATE < tmpkt.RE_INSPECTED_TIME
                                                && x.TO_DATE > tmpkt.RE_INSPECTED_TIME
                                                && x.PK_ID_SHIFT_TIMING == shiftTiming[0].PK_ID).SHIFT_NAME;

                            tmpkt.RE_INSPECTED_SHIFT = reInspectionShiftName;
                        }
                    }

                    if (tmpkt.VEH_R0_DATE != null)
                    {
                        TimeSpan r0Time = tmpkt.VEH_R0_DATE.TimeOfDay;

                        List<shiftTiming> shiftTiming = new List<shiftTiming>();
                        shiftTiming = tmpShiftTimingMasterList.Where(x => x.FROM_TIME < r0Time && x.TO_TIME > r0Time).ToList();

                        if (shiftTiming.Count > 0)
                        {
                            r0ShiftName = tmpCalenderList.SingleOrDefault(x => x.FROM_DATE < tmpkt.VEH_R0_DATE
                                                && x.TO_DATE > tmpkt.VEH_R0_DATE
                                                && x.PK_ID_SHIFT_TIMING == shiftTiming[0].PK_ID).SHIFT_NAME;

                            tmpkt.VEH_R0_SHIFT = r0ShiftName;

                        }
                    }

                    DateTime? resultDate = null;
                    DateTime? nextScanDate = null;
                    string nextScanLine = string.Empty;
                    string kakuScanLine = null;
                    DateTime? kakuScanDate = null;

                    DateTime? nextScanDateForDok = null;
                    string nextScanLineForDok = null;
                    string kakuScanLineForDok = null;
                    DateTime? kakuScanDateForDok = null;

                    DateTime? resultDateExp = null;
                    DateTime? nextScanDateForDokExp = null;
                    string nextScanLineForDokExp = null;
                    string kakuScanLineForDokExp = null;
                    DateTime? kakuScanDateForDokExp = null;

                    DateTime? offlineScannedDate = null;


                    if (!string.IsNullOrEmpty(row["FINAL_LINE_DATE"].ToString()))
                    {
                        resultDate = Convert.ToDateTime(row["FINAL_LINE_DATE"]);
                    }
                    if (!string.IsNullOrEmpty(row["FINAL_LINE_DATE_EXP"].ToString()))
                    {
                        resultDateExp = Convert.ToDateTime(row["FINAL_LINE_DATE_EXP"]);
                    }
                    if (!string.IsNullOrEmpty(row["NEXT_LINE_DATE"].ToString()))
                    {
                        nextScanDate = Convert.ToDateTime(row["NEXT_LINE_DATE"]);
                    }

                    nextScanLine = row["NEXT_LINE_PK_ID_LINE"].ToString();
                    kakuScanLine = row["KAKU_LINE_PK_ID_LINE"].ToString();

                    if (!string.IsNullOrEmpty(row["KAKU_LINE_DATE"].ToString()))
                    {
                        kakuScanDate = Convert.ToDateTime(row["KAKU_LINE_DATE"]);
                    }
                    if (!string.IsNullOrEmpty(row["NEXT_LINE_DATE_FOR_DOK"].ToString()))
                    {
                        nextScanDateForDok = Convert.ToDateTime(row["NEXT_LINE_DATE_FOR_DOK"]);
                    }
                    if (!string.IsNullOrEmpty(row["NEXT_LINE_DATE_FOR_DOK_EXP"].ToString()))
                    {
                        nextScanDateForDokExp = Convert.ToDateTime(row["NEXT_LINE_DATE_FOR_DOK_EXP"]);
                    }

                    if (!string.IsNullOrEmpty(row["NEXT_LINE_PK_ID_LINE_FOR_DOK"].ToString()))
                    {
                        nextScanLineForDok = row["NEXT_LINE_PK_ID_LINE_FOR_DOK"].ToString();
                    }
                    if (!string.IsNullOrEmpty(row["NEXT_LINE_PK_ID_LINE_FOR_DOK_EXP"].ToString()))
                    {
                        nextScanLineForDokExp = row["NEXT_LINE_PK_ID_LINE_FOR_DOK_EXP"].ToString();
                    }
                    if (!string.IsNullOrEmpty(row["KAKU_LINE_PK_ID_LINE_FOR_DOK"].ToString()))
                    {
                        kakuScanLineForDok = row["KAKU_LINE_PK_ID_LINE_FOR_DOK"].ToString();
                    }
                    if (!string.IsNullOrEmpty(row["KAKU_LINE_PK_ID_LINE_FOR_DOK_EXP"].ToString()))
                    {
                        kakuScanLineForDokExp = row["KAKU_LINE_PK_ID_LINE_FOR_DOK_EXP"].ToString();
                    }

                    //nextScanLineForDok = row["NEXT_LINE_PK_ID_LINE_FOR_DOK"].ToString();
                    //kakuScanLineForDok = row["KAKU_LINE_PK_ID_LINE_FOR_DOK"].ToString();

                    if (!string.IsNullOrEmpty(row["KAKU_LINE_DATE_FOR_DOK"].ToString()))
                    {
                        kakuScanDateForDok = Convert.ToDateTime(row["KAKU_LINE_DATE_FOR_DOK"]);
                    }
                    if (!string.IsNullOrEmpty(row["KAKU_LINE_DATE_FOR_DOK_EXP"].ToString()))
                    {
                        kakuScanDateForDokExp = Convert.ToDateTime(row["KAKU_LINE_DATE_FOR_DOK_EXP"]);
                    }


                    if (resultDate != null)
                    {

                        if (nextScanDate == null)
                        {
                            nextScanDate = DateTime.Now;
                            nextScanLine = "10";
                        }

                        if (kakuScanDate == null)
                        {
                            kakuScanDate = DateTime.Now;
                        }

                    }
                    if (!string.IsNullOrEmpty(row["OFF_SCANNED_DATE"].ToString()))
                    {
                        offlineScannedDate = Convert.ToDateTime(row["OFF_SCANNED_DATE"]);
                    }

                    if (tmpkt.DEFECT_STATUS == "CLOSED")
                    {
                        if (tmpkt.UPDATED_DATE != null && resultDate != null)
                        {
                            if (tmpkt.UPDATED_DATE < resultDate)
                            {
                                tmpkt.INSPECTION_DPV_TYPE = "Online DPV";
                            }
                            else if (tmpkt.UPDATED_DATE < nextScanDate)
                            {
                                tmpkt.INSPECTION_DPV_TYPE = "Online DPV";
                            }
                            else if (nextScanLine == "10" && tmpkt.UPDATED_DATE
                                 < kakuScanDate)
                            {
                                tmpkt.INSPECTION_DPV_TYPE = "Online DPV";
                            }
                            else
                            {
                                tmpkt.INSPECTION_DPV_TYPE = "Offline DPV";
                            }
                        }
                        else
                        {
                            tmpkt.INSPECTION_DPV_TYPE = "Online DPV";
                        }
                    }
                    else
                    {
                        tmpkt.INSPECTION_DPV_TYPE = "Offline DPV";
                    }

                    if (tmpkt.INSP_DECISSION == "Not a Defect" ||
                       (tmpkt.INSP_DECISSION != "Repair Offline" && tmpkt.IS_REOCCURED == "True"))
                    {
                        tmpkt.INSPECTION_DPV_TYPE = "";
                    }

                    if (resultDate != null)
                    {
                        tmpkt.PLANT_DOK_STATUS = "Not DOK";
                    }


                    DateTime? ExportUpdate = null;

                    if (!string.IsNullOrEmpty(row["EXPORT_UPDATE"].ToString()))
                    {
                        ExportUpdate = Convert.ToDateTime(row["EXPORT_UPDATE"]);
                    }

                    var ExportStatus = row["EXPORT_STATUS"].ToString() == "False" ? false : true;

                    if (offlineScannedDate != null)
                    {
                        tmpkt.PLANT_DOK_STATUS = "Not DOK";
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
                                        isKakuDone = ExportStatus == true ? true : tmpkt.VDEM_KAKU_STATUS == "YES" ? true : false;
                                    }
                                    else
                                    {
                                        if (ExportUpdate != null)
                                        {
                                            isKakuDone = kakuScanDateForDok > ExportUpdate && ExportStatus == true ? true : false;
                                        }
                                        else if (tmpkt.VEH_UPDATE_ON != null)
                                        {
                                            isKakuDone = kakuScanDateForDok > tmpkt.VEH_UPDATE_ON && tmpkt.VDEM_KAKU_STATUS == "YES" ? true : false;
                                        }
                                    }

                                    if (isKakuDone == true)
                                    {
                                        tmpkt.PLANT_DOK_STATUS = "DOK";
                                    }
                                }
                            }
                        }
                    }
                    isExpVeh = Suffixes.Any(x => x == tmpkt.VEH_SUFFIX);

                    if ((defectRegNo == "EX" || defectRegNo == "PP" || isExpVeh == true) && resultDateExp != null)
                    {
                        tmpkt.EXPORT_DOK_STATUS = tmpkt.PPO_DOK_STATUS = "Not DOK";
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
                                    isKakuDone = tmpkt.VDEM_KAKU_STATUS == "YES" ? true : false;
                                }
                                else
                                {
                                    if (tmpkt.VEH_UPDATE_ON != null)
                                    {
                                        isKakuDone = kakuScanDateForDokExp > tmpkt.VEH_UPDATE_ON
                                    && tmpkt.VDEM_KAKU_STATUS == "YES" ? true : false;
                                    }
                                }

                                if (isKakuDone == true)
                                {
                                    tmpkt.EXPORT_DOK_STATUS = tmpkt.PPO_DOK_STATUS = "DOK";

                                }
                            }
                        }
                    }

                    if ((defectRegNo == "EX" || defectRegNo == "PP" || isExpVeh == true) && offlineScannedDate != null)
                    {
                        tmpkt.EXPORT_DOK_STATUS = tmpkt.PPO_DOK_STATUS = "Not DOK";
                    }

                    transactionList.Add(tmpkt);

                    tmpVinPkId += row["VEH_PK_ID"].ToString() + ",";

                }
            }

            log.Info("tmpDefectsForLine fetching and assigining completed " + DateTime.Now);

            transactionList.RemoveAll(x => x.PK_ID_VEH_DEFECT == "");

            if (!string.IsNullOrEmpty(tmpVinPkId))
            {
                tmpVinPkId = tmpVinPkId.Remove(tmpVinPkId.Length - 1);
            }


            log.Info("tmpScanList fetching started " + DateTime.Now);
            List<scanHistory> tmpScan = new List<scanHistory>();
            List<scanHistory> offlineInspectionList = new List<scanHistory>();
            if (!string.IsNullOrEmpty(tmpVinPkId))
            {
                DataTable tmpScanList = new DataTable();
                string SqlQuery4 = @"select VSH.PK_ID,VSH.PK_ID_VEHICLE,VSH.PK_ID_PROCESS,VSH.SCANNED_DATE,VSH.VEHICLE_ENTRY,
                                VSH.ACTION_INITIATED,VSH.LINE_CODE,VSH.PK_ID_LINE,VEH.VIN,LM.LINE_NAME,DIM.DIVISION_NAME,VSH.SCANNED_BY,UDM.USER_DEPARTMENT_NAME from VW_R_VEH_PR_SCAN_HIST VSH
                                left join VW_R_VEHICLE VEH on VEH.PK_ID = VSH.PK_ID_VEHICLE
                                left join TB_M_LINE_MASTER LM on LM.PK_ID = VSH.PK_ID_LINE
                                left join TB_M_DIVISION_MASTER DIM on DIM.PK_ID = VSH.PK_ID_DIVISION
                                left join TB_M_USER_DEPT_MASTER UDM on UDM.PK_ID = LM.PK_ID_DEPT
                                 where VSH.PK_ID_VEHICLE in (" + tmpVinPkId + ") ";

                if (ip.division != "ALL")
                {
                    SqlQuery4 += " and DIM.PK_ID = " + ip.division;
                }

                SqlQuery4 += " order by VSH.SCANNED_DATE";

                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery4, ref tmpScanList);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }


                if (tmpScanList.Rows != null && tmpScanList.Rows.Count > 0)
                {
                    foreach (DataRow row in tmpScanList.Rows)
                    {
                        scanHistory tmp = new scanHistory();

                        tmp.PK_ID = row["PK_ID"].ToString();
                        tmp.PK_ID_VEHICLE = row["PK_ID_VEHICLE"].ToString();
                        tmp.PK_ID_PROCESS = row["PK_ID_PROCESS"].ToString();
                        tmp.SCANNED_DATE = Convert.ToDateTime(row["SCANNED_DATE"]);
                        tmp.VEHICLE_ENTRY = row["VEHICLE_ENTRY"].ToString();
                        tmp.ACTION_INITIATED = row["ACTION_INITIATED"].ToString();
                        tmp.LINE_CODE = row["LINE_CODE"].ToString();
                        tmp.PK_ID_LINE = row["PK_ID_LINE"].ToString();
                        tmp.VIN = row["VIN"].ToString();
                        tmp.LineName = row["LINE_NAME"].ToString();
                        tmp.DivisionName = row["DIVISION_NAME"].ToString();
                        tmp.DeptName = row["USER_DEPARTMENT_NAME"].ToString();
                        tmp.ScannedBy = row["SCANNED_BY"].ToString();

                        tmpScan.Add(tmp);
                    }
                }
                tmpScan = tmpScan.OrderBy(x => x.SCANNED_DATE).ToList();
                List<scanHistory> finalInspectionList = new List<scanHistory>();

                finalInspectionList = tmpScan.Where(x => x.PK_ID_LINE == Convert.ToString(_finalInspectionValue)).ToList();

                offlineInspectionList = tmpScan.Where(x => x.PK_ID_LINE == Convert.ToString(_repairOfflineId)).ToList();

                log.Info("tmpScanList fetching completed " + DateTime.Now);

                log.Info("Online,offline DPV assigning started " + DateTime.Now);
                tmpScanList.Clear();
            }

            log.Info("Online,offline DPV assigning completed " + DateTime.Now);

            log.Info("tmpcalender fetching started " + DateTime.Now);

            DataTable tmpCalender = new DataTable();
            if (ip.shift != "ALL")
            {
                string SqlQuery1 = @"select CM.PK_ID_SHIFT_TIMING,STM.FROM_TIME,STM.TO_TIME from TB_M_CALENDER_MASTER CM 
                        left join TB_M_SHIFT_TIMING_MASTER STM on STM.PK_ID = CM.PK_ID_SHIFT_TIMING
                        where '" + fromDate +
                        " 00:00:00.000' BETWEEN CM.FROM_DATE AND CM.TO_DATE and '" +
                        todate +
                        " 23:59:59.000' BETWEEN CM.FROM_DATE AND CM.TO_DATE and STM.SHIFT_YEAR = " + yearOfFromDate + " AND  CM.PK_ID_SHIFT in (select PK_ID from TB_M_SHIFT_MASTER where SHIFT_NAME = '" + ip.shift + "')";

                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery1, ref tmpCalender);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                if (tmpCalender.Rows != null && tmpCalender.Rows.Count == 1)
                {
                    fromTime = tmpCalender.Rows[0]["FROM_TIME"].ToString();
                    toTime = tmpCalender.Rows[0]["TO_TIME"].ToString();
                }
                if (tmpCalender.Rows != null && tmpCalender.Rows.Count > 1)
                {
                    int rowCount = tmpCalender.Rows.Count;
                    fromTime = tmpCalender.Rows[0]["FROM_TIME"].ToString();
                    toTime = tmpCalender.Rows[rowCount - 1]["TO_TIME"].ToString();

                }
                if (tmpCalender.Rows == null || tmpCalender.Rows.Count == 0)

                {

                    DateTime newDate = DateTime.Parse(ip.todate);

                    string tmrsDate = newDate.AddDays(1).ToString("yyyy-MM-dd");

                    /*dateFrom = ip.fromdate + " 03:00:00";

                    dateTo = tmrsDate + " 02:59:50";*/



                    fromTime = ip.fromdate + " " + _startTime_2022;

                    toTime = tmrsDate + " " + _endTime_2022;

                }

            }

            tmpCalender.Clear();

            log.Info("tmpcalender fetching and assigning completed " + DateTime.Now);

            List<TB_M_LINE_MASTER> tmpMandatoryLine = new List<TB_M_LINE_MASTER>();
            tmpMandatoryLine = tmpLine.ToList();
            List<transactiondata> transactionListOfDefectH = new List<transactiondata>();
            if (!string.IsNullOrEmpty(tmpVinPkId))
            {
                DataTable tmpDefectH = new DataTable();
                string SqlQueryForDefectH = @"select VEH.VIN,VEH.CREATED_DATE,VEH.GALC_RO_DATE,SUBSTRING(VDH.DEFECT_NO,1,2) as DEFECT_REGISTERED_LINE,* 
                                            from VW_R_VEH_DEFECT_H VDH
                                            left join VW_R_VEHICLE VEH on VEH.PK_ID = VDH.PK_ID_VEHICLE
                                            where VDH.PK_ID_VEHICLE  in (" + tmpVinPkId + ") order by VEH.VIN";

                rc = dbc.ExecuteSql(ref errorMessage, SqlQueryForDefectH, ref tmpDefectH);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }


                if (tmpDefectH.Rows != null && tmpDefectH.Rows.Count > 0)
                {
                    foreach (DataRow row in tmpDefectsForLine.Rows)
                    {
                        transactiondata tmp = new transactiondata();
                        tmp.VIN = row["VIN"].ToString();
                        tmp.VEHICLE_ENTRY_COUNT = row["VEHICLE_ENTRY"].ToString();
                        if (!string.IsNullOrEmpty(row["CREATED_DATE"].ToString()))
                        {
                            tmp.VEH_N0_DATE = Convert.ToDateTime(row["CREATED_DATE"]);
                        }

                        if (!string.IsNullOrEmpty(row["GALC_RO_DATE"].ToString()))
                        {
                            tmp.VEH_R0_DATE = Convert.ToDateTime(row["GALC_RO_DATE"]);
                        }


                        string linecode = row["DEFECT_REGISTERED_LINE"].ToString();
                        TB_M_LINE_MASTER tmpLineName = new TB_M_LINE_MASTER();

                        tmpLineName = tmpLine.SingleOrDefault(s => s.LINE_CODE.ToUpper() == linecode.ToUpper());
                        if (tmp != null && tmpLineName != null)
                        {
                            tmp.DEFECT_REG_LINE = tmpLineName.LINE_NAME;
                        }
                        transactionListOfDefectH.Add(tmp);
                    }
                }

                tmpDefectH.Clear();
                tmpDefectsForLine.Clear();

            }


            List<transactiondata> transactionListDistinct1 = new List<transactiondata>();
            transactionListDistinct1 = transactionList.GroupBy(x => x.VIN).Select(y => y.First()).ToList();

            List<transactiondata> zeroDefectList = new List<transactiondata>();
            log.Info("Zero defects assiging for defect vehicles started " + DateTime.Now);
            for (int i = 0; i < transactionListDistinct1.Count; i++)
            {
                List<scanHistory> scanHistoryForLine = new List<scanHistory>();
                scanHistoryForLine = tmpScan.Where(x => x.VIN == transactionListDistinct1[i].VIN && x.PK_ID_PROCESS == "0").ToList();

                List<transactiondata> transactionListDistinct = new List<transactiondata>();
                transactionListDistinct = transactionListOfDefectH.Where(x => x.VIN == transactionListDistinct1[i].VIN).ToList();

                if (scanHistoryForLine.Count > 0)
                {
                    List<transactiondata> zeroDefectList1 = new List<transactiondata>();
                    for (int j = 0; j < scanHistoryForLine.Count; j++)
                    {
                        string lineName = string.Empty;
                        string entryCount = string.Empty;
                        bool present = false;
                        bool isAdded = false;
                        for (int k = 0; k < transactionListDistinct.Count; k++)
                        {

                            if (scanHistoryForLine[j].LineName.ToUpper() == transactionListDistinct[k].DEFECT_REG_LINE.ToUpper() &&
                                scanHistoryForLine[j].VEHICLE_ENTRY == transactionListDistinct[k].VEHICLE_ENTRY_COUNT)
                            {
                                present = true;
                            }
                            if (k == transactionListDistinct.Count - 1)
                            {
                                lineName = scanHistoryForLine[j].LineName;
                                entryCount = scanHistoryForLine[j].VEHICLE_ENTRY;
                            }

                            zeroDefectList1 = zeroDefectList.Where(x => x.VIN == transactionListDistinct1[i].VIN && x.INSPECTED_LINE.ToUpper() == scanHistoryForLine[j].LineName.ToUpper() &&
                                                x.VEHICLE_ENTRY_COUNT == scanHistoryForLine[j].VEHICLE_ENTRY).ToList();
                        }

                        zeroDefectList1 = zeroDefectList.Where(x => x.VIN == transactionListDistinct1[i].VIN).ToList();
                        for (int l = 0; l < zeroDefectList1.Count; l++)
                        {
                            if (zeroDefectList1[l].INSPECTED_LINE == lineName && zeroDefectList1[l].VEHICLE_ENTRY_COUNT == entryCount)
                            {
                                isAdded = true;
                            }
                        }

                        if (isAdded == false && present == false)
                        {

                            transactiondata newTransaction = new transactiondata();

                            newTransaction.VIN = transactionListDistinct1[i].VIN;
                            newTransaction.BODY_NO = transactionListDistinct1[i].BODY_NO;
                            newTransaction.VEH_SUFFIX = transactionListDistinct1[i].VEH_SUFFIX;
                            newTransaction.VEH_COLOR = transactionListDistinct1[i].VEH_COLOR;
                            newTransaction.VEH_BRAND = transactionListDistinct1[i].VEH_BRAND;
                            newTransaction.QR_CODE_STRING = transactionListDistinct1[i].QR_CODE_STRING;
                            newTransaction.VEH_N0_DATE = transactionListDistinct1[i].VEH_N0_DATE;
                            newTransaction.VEH_R0_DATE = transactionListDistinct1[i].VEH_R0_DATE;
                            newTransaction.VEH_UPDATE_ON = transactionListDistinct1[i].VEH_UPDATE_ON;
                            newTransaction.VDEM_KAKU_STATUS = transactionListDistinct1[i].VDEM_KAKU_STATUS;
                            newTransaction.INSPECTED_USER_ID = scanHistoryForLine[j].ScannedBy;
                            newTransaction.INSPECTED_TIME = scanHistoryForLine[j].SCANNED_DATE;
                            newTransaction.INSPECTED_LINE = scanHistoryForLine[j].LineName;
                            newTransaction.VEHICLE_ENTRY_COUNT = scanHistoryForLine[j].VEHICLE_ENTRY;
                            newTransaction.INSP_DECISSION = "Zero Defect";
                            newTransaction.INSPECTED_DEPT = scanHistoryForLine[j].DeptName;
                            newTransaction.INSPECTED_DIVISION = scanHistoryForLine[j].DivisionName;
                            newTransaction.VEH_PK_ID = transactionListDistinct1[i].VEH_PK_ID;
                            newTransaction.VEH_DELAY_IN_DAYS = transactionListDistinct1[i].VEH_DELAY_IN_DAYS;
                            newTransaction.PLANT_DOK_STATUS = transactionListDistinct1[i].PLANT_DOK_STATUS;
                            newTransaction.PPO_DOK_STATUS = newTransaction.EXPORT_DOK_STATUS = transactionListDistinct1[i].PPO_DOK_STATUS;
                            newTransaction.INSPECTION_DPV_TYPE = transactionListDistinct1[i].INSPECTION_DPV_TYPE;

                            if (newTransaction.VEH_R0_DATE != null)
                            {
                                TimeSpan r0Time = newTransaction.VEH_R0_DATE.TimeOfDay;

                                List<shiftTiming> shiftTiming = new List<shiftTiming>();
                                shiftTiming = tmpShiftTimingMasterList.Where(x => x.FROM_TIME < r0Time && x.TO_TIME > r0Time).ToList();

                                if (shiftTiming.Count > 0)
                                {
                                    r0ShiftName = tmpCalenderList.SingleOrDefault(x => x.FROM_DATE < newTransaction.VEH_R0_DATE
                                                        && x.TO_DATE > newTransaction.VEH_R0_DATE
                                                        && x.PK_ID_SHIFT_TIMING == shiftTiming[0].PK_ID).SHIFT_NAME;

                                    newTransaction.VEH_R0_SHIFT = r0ShiftName;
                                }
                            }


                            zeroDefectList.Add(newTransaction);
                        }

                    }
                }
            }
            transactionList.AddRange(zeroDefectList);
            log.Info("Zero defects assiging for defect vehicles completed" + DateTime.Now);
            log.Info("tmpDefectsForLine1 fetching started " + DateTime.Now);

            transactionList = transactionList.OrderBy(x => x.VIN).ToList();




            string SqlQuery2 = string.Empty;
            DataTable tmpDefectsForLine1 = new DataTable();
            SqlQuery2 = @"select * INTO #TMP_R_VEH_DEFECT_H from VW_R_VEH_DEFECT_H VDH
                        WHERE VDH.CREATED_DATE >= '" + dateFrom + "'and VDH.CREATED_DATE <= '" + dateTo + @"' and DECLARATION_TYPE in(1, 2, 3, 4,7,9)
                        select* INTO #TMP_R_VEHICLE from VW_R_VEHICLE WHERE PK_ID IN(select DISTINCT PK_ID_VEHICLE FROM #TMP_R_VEH_DEFECT_H)
                        SELECT* INTO #TMP_R_VEH_PR_SCAN_HIST FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE IN(select PK_ID FROM #TMP_R_VEHICLE)
                        SELECT* INTO #TMP_R_VEH_DEFECT_D FROM VW_R_VEH_DEFECT_D WHERE PK_ID_VEH_DEFECT IN(SELECT PK_ID FROM #TMP_R_VEH_DEFECT_H)

                        select VDH.PK_ID_VEHICLE into #TMP_PK_ID_VEHICLE from #TMP_R_VEH_DEFECT_H VDH 
                        left join #TMP_R_VEHICLE VEH on VEH.PK_ID = VDH.PK_ID_VEHICLE 
                        left join TB_M_PROCESS_MASTER PM on PM.PK_ID = VDH.PK_ID_PROCESS 
                        left join TB_M_LINE_MASTER LM on LM.PK_ID = PM.PK_ID_LINE 
                        OUTER APPLY(select top 1 PK_ID_VEH_DEFECT,CREATED_BY,CREATED_DATE,PK_ID_LINE,REINSPECTION_DECISION,PK_ID_RESP_SHOP,REPAIRED_BY 
                        from #TMP_R_VEH_DEFECT_D where PK_ID_VEH_DEFECT = VDH.PK_ID order by PK_ID desc)
                        DEFECT_DETAILS 
                        OUTER APPLY(SELECT TOP 1 PK_ID_PROCESS FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 
                        AND SCANNED_DATE > VDH.CREATED_DATE ORDER BY PK_ID ASC)
                        LINE_ENDSCAN_STATUS 
                        OUTER APPLY(select top 1 REINSPECTION_DECISION, PK_ID, CREATED_BY, CREATED_DATE, DEFECT_RESP_SHOP, PK_ID_LINE from #TMP_R_VEH_DEFECT_D 
                        where PK_ID_VEH_DEFECT = VDH.PK_ID and REINSPECTION_DECISION = 'Repair Offline')
                        DEFECT_DETAILS1 
                        LEFT JOIN TB_M_LINE_MASTER LM_OF ON DEFECT_DETAILS1.PK_ID_LINE = LM_OF.PK_ID 
                        where VDH.PK_ID_VEHICLE IN(SELECT DISTINCT PK_ID_VEHICLE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE (PK_ID_LINE = LM.PK_ID AND 
                        PK_ID_VEHICLE = VEH.PK_ID AND PK_ID_PROCESS = 0) or(LM.IS_MANDATORY = 0 AND LINE_ENDSCAN_STATUS.PK_ID_PROCESS = 0))  and
                        DEFECT_DETAILS.PK_ID_VEH_DEFECT is not null
                        order by VEH.VIN 

                        select PK_ID_VEHICLE into #TMP_R_VEH_PR_SCAN_HIST2 FROM VW_R_VEH_PR_SCAN_HIST  where SCANNED_DATE >= '" + dateFrom + "' and " +
                        "SCANNED_DATE <= '" + dateTo + @"' and PK_ID_VEHICLE not in (select DISTINCT PK_ID_VEHICLE FROM #TMP_PK_ID_VEHICLE) and ACTION_INITIATED <> 0

                        select * into #TMP_R_VEH_PR_SCAN_HIST1 FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE IN (select PK_ID_VEHICLE FROM #TMP_R_VEH_PR_SCAN_HIST2) 

                        select* into #TMP_R_VEHICLE1 from VW_R_VEHICLE where PK_ID in 
                        (select distinct PK_ID_VEHICLE from #TMP_R_VEH_PR_SCAN_HIST1) 
                        SELECT distinct VEH.VIN,VEH.BODY_NO,VSH.SCANNED_BY,VSH.SCANNED_DATE, LM.LINE_NAME,PM.PROCESS_NAME,DIM.DIVISION_NAME,DM.USER_DEPARTMENT_NAME,
                        VEH.SUFFIX_CD,VEH.MANUAL_CD,VEH.CREATED_DATE,VEH.GALC_RO_DATE, VEH.COLOR_CD,VEH.PAINT,VEH.ADM,VEH.TOE,VEH.S_T,VEH.DRUM,
                        VEH.BRAKE,VEH.VEHICLE_ID,VEH.OPT1, VEH.OPT2,VEH.UPDATE_ON,VEH.KAKU_STATUS,VSH.PK_ID as SCAN_PKID,VSH.PK_ID_VEHICLE,
                        VSH.PK_ID_PROCESS,VSH.VEHICLE_ENTRY, VSH.ACTION_INITIATED,VSH.LINE_CODE,VSH.PK_ID_LINE,VEH.VEHICLE_INFO_CODE, 
                        FINAL_LINE_SCAN_DTLS.SCANNED_DATE as FINAL_LINE_DATE,FINAL_LINE_SCAN_DTLS.PK_ID_LINE as FINAL_LINE_PK_ID_LINE, 
                        NEXT_SCAN_AFTER_FINAL.SCANNED_DATE as NEXT_LINE_DATE,NEXT_SCAN_AFTER_FINAL.PK_ID_LINE as NEXT_LINE_PK_ID_LINE, 
                        NEXT_SCAN_AFTER_KAKU.SCANNED_DATE as KAKU_LINE_DATE,NEXT_SCAN_AFTER_KAKU.PK_ID_LINE as KAKU_LINE_PK_ID_LINE,BM.BRAND_NAME,
                        FINAL_LINE_SCAN_DTLS_EXP.SCANNED_DATE as FINAL_LINE_DATE_EXP,FINAL_LINE_SCAN_DTLS_EXP.PK_ID_LINE as FINAL_LINE_PK_ID_LINE_EXP,
                        NEXT_SCAN_AFTER_FINAL_EXP.SCANNED_DATE as NEXT_LINE_DATE_EXP,NEXT_SCAN_AFTER_FINAL_EXP.PK_ID_LINE as NEXT_LINE_PK_ID_LINE_EXP,
                        NEXT_SCAN_AFTER_KAKU_EXP.SCANNED_DATE as KAKU_LINE_DATE_EXP,NEXT_SCAN_AFTER_KAKU_EXP.PK_ID_LINE as KAKU_LINE_PK_ID_LINE_EXP,
                        VEH.EXPORT_STATUS,VEH.EXPORT_UPDATE,OFFLINE_LINE_SCAN_DTLS.SCANNED_DATE as OFF_SCANNED_DATE  
                        FROM 
                        #TMP_R_VEH_PR_SCAN_HIST1 VSH 
                        left join #TMP_R_VEHICLE1 VEH on VSH.PK_ID_VEHICLE = VEH.PK_ID  
                        left join TB_M_DIVISION_MASTER DIM on DIM.PK_ID = VSH.PK_ID_DIVISION 
                        left join TB_M_LINE_MASTER LM on LM.PK_ID = VSH.PK_ID_LINE 
                        left join TB_M_PROCESS_MASTER PM on PM.PK_ID = VSH.PK_ID_PROCESS 
                        left join TB_M_USER_DEPT_MASTER DM on DM.PK_ID = LM.PK_ID_DEPT 
                        left join TB_M_KATASHIKI_MASTER KM1 ON REPLACE(KM1.KATASHIKI_CD, '-', '') = REPLACE(VEH.MODEL_CD, '-', '')
                        left join TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = VEH.SUFFIX_CD  and SM.PK_ID_KATASHIKI = KM1.PK_ID 
                        left join TB_M_BRAND_NAME BM on BM.PK_ID = SM.PK_ID_BRAND_NAME 
                        /*OUTER APPLY( SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST1 WHERE PK_ID_VEHICLE = VEH.PK_ID AND 
                        PK_ID_PROCESS = 0  AND PK_ID_LINE = 13 ORDER BY PK_ID ASC )*/ 

                        OUTER APPLY( SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST1 WHERE PK_ID_VEHICLE = VEH.PK_ID AND 
                        PK_ID_PROCESS = 0  AND PK_ID_LINE = " + _finalInspectionValue + @" ORDER BY PK_ID ASC ) 
                        FINAL_LINE_SCAN_DTLS 
                        /*OUTER APPLY (
                        SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST1 WHERE PK_ID_VEHICLE = VEH.PK_ID AND 
                        PK_ID_PROCESS = 0 AND PK_ID_LINE = 17 ORDER BY PK_ID ASC
                        )FINAL_LINE_SCAN_DTLS_EXP*/
                        
                        OUTER APPLY (
                        SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST1 WHERE PK_ID_VEHICLE = VEH.PK_ID AND 
                        PK_ID_PROCESS = 0 AND PK_ID_LINE = " + _ppoInspectionValue + @" ORDER BY PK_ID ASC
                        )FINAL_LINE_SCAN_DTLS_EXP

                        
                        /*OUTER APPLY( SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST1 WHERE PK_ID_VEHICLE = VEH.PK_ID AND  
                        SCANNED_DATE > FINAL_LINE_SCAN_DTLS.SCANNED_DATE AND PK_ID_LINE <> 13 AND PK_ID_LINE <> 3 ORDER BY PK_ID ASC ) 
                        NEXT_SCAN_AFTER_FINAL
                        OUTER APPLY(SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST1 WHERE PK_ID_VEHICLE = VEH.PK_ID AND 
                        SCANNED_DATE > FINAL_LINE_SCAN_DTLS_EXP.SCANNED_DATE AND PK_ID_LINE <> 17 AND PK_ID_LINE <> 3 ORDER BY PK_ID ASC)
                        NEXT_SCAN_AFTER_FINAL_EXP
                        OUTER APPLY( SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST1 WHERE PK_ID_VEHICLE = VEH.PK_ID AND  
                        SCANNED_DATE > NEXT_SCAN_AFTER_FINAL.SCANNED_DATE AND PK_ID_LINE <> 10 AND PK_ID_LINE <> 3 and PK_ID_LINE <> 17 ORDER BY PK_ID ASC ) 
                        NEXT_SCAN_AFTER_KAKU 
                        OUTER APPLY(SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VEH.PK_ID AND 
                        SCANNED_DATE > NEXT_SCAN_AFTER_FINAL.SCANNED_DATE AND PK_ID_LINE <> 10 AND PK_ID_LINE <> 3 ORDER BY PK_ID ASC)
                        NEXT_SCAN_AFTER_KAKU_EXP
                        OUTER APPLY(
                        SELECT TOP 1 SCANNED_DATE FROM TB_R0_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VEH.PK_ID AND PK_ID_LINE = 12 AND 
                        SCANNED_DATE < FINAL_LINE_SCAN_DTLS.SCANNED_DATE
                        )
                        OFFLINE_LINE_SCAN_DTLS
                        */

                        OUTER APPLY( SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST1 WHERE PK_ID_VEHICLE = VEH.PK_ID AND  
                        SCANNED_DATE > FINAL_LINE_SCAN_DTLS.SCANNED_DATE AND PK_ID_LINE <>  " + _finalInspectionValue + @" AND PK_ID_LINE <> " + _csInspectionValue + @" ORDER BY PK_ID ASC ) 
                        NEXT_SCAN_AFTER_FINAL
                        OUTER APPLY(SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST1 WHERE PK_ID_VEHICLE = VEH.PK_ID AND 
                        SCANNED_DATE > FINAL_LINE_SCAN_DTLS_EXP.SCANNED_DATE AND PK_ID_LINE <>  " + _ppoInspectionValue + @" AND PK_ID_LINE <>  " + _csInspectionValue + @" ORDER BY PK_ID ASC)
                        NEXT_SCAN_AFTER_FINAL_EXP
                        OUTER APPLY( SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST1 WHERE PK_ID_VEHICLE = VEH.PK_ID AND  
                        SCANNED_DATE > NEXT_SCAN_AFTER_FINAL.SCANNED_DATE AND PK_ID_LINE <>  " + _kakuInspectionValue + @" AND PK_ID_LINE <> " + _csInspectionValue + @"and PK_ID_LINE <>  " + _ppoInspectionValue + @" ORDER BY PK_ID ASC ) 
                        NEXT_SCAN_AFTER_KAKU 
                        OUTER APPLY(SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VEH.PK_ID AND 
                        SCANNED_DATE > NEXT_SCAN_AFTER_FINAL.SCANNED_DATE AND PK_ID_LINE <> " + _kakuInspectionValue + @" AND PK_ID_LINE <>  " + _csInspectionValue + @" ORDER BY PK_ID ASC)
                        NEXT_SCAN_AFTER_KAKU_EXP
                        /*OUTER APPLY(
                        SELECT TOP 1 SCANNED_DATE FROM TB_R0_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VEH.PK_ID AND PK_ID_LINE = 12 AND 
                        SCANNED_DATE < FINAL_LINE_SCAN_DTLS.SCANNED_DATE
                        )
                        OFFLINE_LINE_SCAN_DTLS*/

                        OUTER APPLY(
                        SELECT TOP 1 SCANNED_DATE FROM TB_R0_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VEH.PK_ID AND PK_ID_LINE = " + _repairOfflineId + @" AND 
                        SCANNED_DATE < FINAL_LINE_SCAN_DTLS.SCANNED_DATE
                        )
                        OFFLINE_LINE_SCAN_DTLS


                        where VSH.ACTION_INITIATED <> 0  

                        ";
            if (ip.division != "ALL")
            {
                SqlQuery2 += " AND VSH.PK_ID_DIVISION = " + ip.division + " ";
            }

            // Adding statements before dropping tables
            SqlQuery2 += @"
order by VIN
    IF OBJECT_ID('tempdb..#TMP_R_VEH_DEFECT_H') IS NOT NULL DROP TABLE #TMP_R_VEH_DEFECT_H;
    IF OBJECT_ID('tempdb..#TMP_R_VEHICLE') IS NOT NULL DROP TABLE #TMP_R_VEHICLE;
    IF OBJECT_ID('tempdb..#TMP_R_VEHICLE1') IS NOT NULL DROP TABLE #TMP_R_VEHICLE1;
    IF OBJECT_ID('tempdb..#TMP_R_VEH_PR_SCAN_HIST') IS NOT NULL DROP TABLE #TMP_R_VEH_PR_SCAN_HIST;
    IF OBJECT_ID('tempdb..#TMP_R_VEH_PR_SCAN_HIST1') IS NOT NULL DROP TABLE #TMP_R_VEH_PR_SCAN_HIST1;
    IF OBJECT_ID('tempdb..#TMP_R_VEH_DEFECT_D') IS NOT NULL DROP TABLE #TMP_R_VEH_DEFECT_D;
    IF OBJECT_ID('tempdb..#TMP_PK_ID_VEHICLE') IS NOT NULL DROP TABLE #TMP_PK_ID_VEHICLE;
";

            //if (ip.division != "ALL")
            //{
            //    SqlQuery = SqlQuery + " AND VDH.PK_ID_DIVISION = " + ip.division + " ";
            //}
            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery2, ref tmpDefectsForLine1);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            List<transactiondata> tmpList = new List<transactiondata>();
            if (tmpDefectsForLine1.Rows != null && tmpDefectsForLine1.Rows.Count > 0)
            {
                //List<transactiondata> tmpList = new List<transactiondata>();
                List<transactiondata> tmpLis1 = new List<transactiondata>();
                foreach (DataRow row in tmpDefectsForLine1.Rows)
                {
                    transactiondata tmpkt = new transactiondata();
                    if (!string.IsNullOrEmpty(row["SCANNED_BY"].ToString()) || !string.IsNullOrEmpty(row["SCANNED_DATE"].ToString()))
                    {
                        bool isExpVeh = false;
                        string inspectedTime = row["SCANNED_DATE"].ToString();
                        string vehN0Date = row["CREATED_DATE"].ToString();

                        tmpkt.VIN = row["VIN"].ToString();
                        tmpkt.BODY_NO = row["BODY_NO"].ToString();
                        tmpkt.INSPECTED_USER_ID = row["SCANNED_BY"].ToString();
                        if (!string.IsNullOrEmpty(row["SCANNED_DATE"].ToString()))
                        {
                            tmpkt.INSPECTED_TIME = Convert.ToDateTime(row["SCANNED_DATE"]);
                        }
                        tmpkt.INSPECTED_DIVISION = row["DIVISION_NAME"].ToString();
                        tmpkt.INSPECTED_DEPT = row["USER_DEPARTMENT_NAME"].ToString();
                        tmpkt.INSPECTED_LINE = row["LINE_NAME"].ToString();
                        tmpkt.INSPECTED_PROCESS = row["PROCESS_NAME"].ToString();
                        tmpkt.INSP_DECISSION = "Zero Defect";
                        tmpkt.VEH_SUFFIX = row["MANUAL_CD"].ToString() != "#" && row["MANUAL_CD"] != null ? row["SUFFIX_CD"].ToString() + row["MANUAL_CD"].ToString() : row["SUFFIX_CD"].ToString();
                        tmpkt.VEHICLE_ENTRY_COUNT = row["VEHICLE_ENTRY"].ToString();
                        isExpVeh = Suffixes.Any(x => x == tmpkt.VEH_SUFFIX);

                        if (!string.IsNullOrEmpty(row["CREATED_DATE"].ToString()))
                        {
                            tmpkt.VEH_N0_DATE = Convert.ToDateTime(row["CREATED_DATE"]);
                        }

                        if (!string.IsNullOrEmpty(row["GALC_RO_DATE"].ToString()))
                        {
                            tmpkt.VEH_R0_DATE = Convert.ToDateTime(row["GALC_RO_DATE"]);
                        }

                        tmpkt.VEH_COLOR = row["COLOR_CD"].ToString();
                        if (!string.IsNullOrEmpty(row["UPDATE_ON"].ToString()))
                        {
                            tmpkt.VEH_UPDATE_ON = Convert.ToDateTime(row["UPDATE_ON"].ToString());
                        }

                        tmpkt.VDEM_KAKU_STATUS = row["KAKU_STATUS"].ToString();
                        tmpkt.VEH_BRAND = row["BRAND_NAME"].ToString();
                        tmpkt.VEH_PK_ID = row["PK_ID_VEHICLE"].ToString();
                        if (tmpkt.VDEM_KAKU_STATUS == "True")
                        {
                            tmpkt.VDEM_KAKU_STATUS = "YES";
                        }
                        if (tmpkt.VDEM_KAKU_STATUS == "False")
                        {
                            tmpkt.VDEM_KAKU_STATUS = "NO";
                        }
                        tmpkt.QR_CODE_STRING = row["VEHICLE_INFO_CODE"].ToString();
                        tmpkt.PK_ID_PROCESS = row["PK_ID_PROCESS"].ToString();

                        if (tmpkt.RE_INSPECTED_TIME != null)
                        {
                            TimeSpan reInspectedTime = tmpkt.RE_INSPECTED_TIME.TimeOfDay;

                            List<shiftTiming> shiftTiming = new List<shiftTiming>();
                            shiftTiming = tmpShiftTimingMasterList.Where(x => x.FROM_TIME < reInspectedTime && x.TO_TIME > reInspectedTime).ToList();

                            if (shiftTiming.Count > 0)
                            {
                                reInspectionShiftName = tmpCalenderList.SingleOrDefault(x => x.FROM_DATE < tmpkt.RE_INSPECTED_TIME
                                                    && x.TO_DATE > tmpkt.RE_INSPECTED_TIME
                                                    && x.PK_ID_SHIFT_TIMING == shiftTiming[0].PK_ID).SHIFT_NAME;

                                tmpkt.RE_INSPECTED_SHIFT = reInspectionShiftName;
                            }
                        }

                        if (tmpkt.VEH_R0_DATE != null)
                        {
                            TimeSpan r0Time = tmpkt.VEH_R0_DATE.TimeOfDay;

                            List<shiftTiming> shiftTiming = new List<shiftTiming>();
                            shiftTiming = tmpShiftTimingMasterList.Where(x => x.FROM_TIME < r0Time && x.TO_TIME > r0Time).ToList();

                            if (shiftTiming.Count > 0)
                            {
                                r0ShiftName = tmpCalenderList.SingleOrDefault(x => x.FROM_DATE < tmpkt.VEH_R0_DATE
                                                    && x.TO_DATE > tmpkt.VEH_R0_DATE
                                                    && x.PK_ID_SHIFT_TIMING == shiftTiming[0].PK_ID).SHIFT_NAME;

                                tmpkt.VEH_R0_SHIFT = r0ShiftName;
                            }
                        }

                        DateTime? resultDate = null;
                        DateTime? nextScanDate = null;
                        DateTime? kakuScanDate = null;
                        DateTime? resultDateExp = null;
                        DateTime? nextScanDateExp = null;
                        DateTime? kakuScanDateExp = null;
                        DateTime? offlineScannedDate = null;
                        string nextScanLine = null;
                        string nextScanLineExp = null;
                        string kakuScanLine = null;
                        string kakuScanLineExp = null;
                        if (!string.IsNullOrEmpty(row["FINAL_LINE_DATE_EXP"].ToString()))
                        {
                            resultDateExp = Convert.ToDateTime(row["FINAL_LINE_DATE_EXP"]);
                        }
                        if (!string.IsNullOrEmpty(row["FINAL_LINE_DATE"].ToString()))
                        {
                            resultDate = Convert.ToDateTime(row["FINAL_LINE_DATE"]);
                        }
                        if (!string.IsNullOrEmpty(row["NEXT_LINE_DATE_EXP"].ToString()))
                        {
                            nextScanDateExp = Convert.ToDateTime(row["NEXT_LINE_DATE_EXP"]);
                        }
                        if (!string.IsNullOrEmpty(row["NEXT_LINE_DATE"].ToString()))
                        {
                            nextScanDate = Convert.ToDateTime(row["NEXT_LINE_DATE"]);
                        }
                        if (!string.IsNullOrEmpty(row["KAKU_LINE_DATE_EXP"].ToString()))
                        {
                            kakuScanDateExp = Convert.ToDateTime(row["KAKU_LINE_DATE_EXP"]);
                        }
                        if (!string.IsNullOrEmpty(row["KAKU_LINE_DATE"].ToString()))
                        {
                            kakuScanDate = Convert.ToDateTime(row["KAKU_LINE_DATE"]);
                        }
                        if (!string.IsNullOrEmpty(row["NEXT_LINE_PK_ID_LINE_EXP"].ToString()))
                        {
                            nextScanLineExp = row["NEXT_LINE_PK_ID_LINE_EXP"].ToString();
                        }
                        if (!string.IsNullOrEmpty(row["NEXT_LINE_PK_ID_LINE"].ToString()))
                        {
                            nextScanLine = row["NEXT_LINE_PK_ID_LINE"].ToString();
                        }
                        if (!string.IsNullOrEmpty(row["KAKU_LINE_PK_ID_LINE_EXP"].ToString()))
                        {
                            kakuScanLineExp = row["KAKU_LINE_PK_ID_LINE_EXP"].ToString();
                        }
                        if (!string.IsNullOrEmpty(row["KAKU_LINE_PK_ID_LINE"].ToString()))
                        {
                            kakuScanLine = row["KAKU_LINE_PK_ID_LINE"].ToString();
                        }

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

                        if (resultDate != null)
                        {
                            tmpkt.PLANT_DOK_STATUS = "Not DOK";
                        }

                        if (offlineScannedDate != null)
                        {
                            tmpkt.PLANT_DOK_STATUS = "Not DOK";
                        }
                        else
                        {
                            if (resultDate != null && resultDate >= startDate &&
                                       resultDate <= endDate)
                            {
                                if (nextScanDate != null)
                                {
                                    if (nextScanLine == Convert.ToString(_kakuInspectionValue) || nextScanLine == Convert.ToString(_ppoInspectionValue))
                                    {
                                        bool? isKakuDone = false;

                                        if (kakuScanDate == null)
                                        {
                                            isKakuDone = ExportStatus == true ? true : tmpkt.VDEM_KAKU_STATUS == "YES" ? true : false;
                                        }
                                        else
                                        {
                                            if (ExportUpdate != null)
                                            {
                                                isKakuDone = kakuScanDate > ExportUpdate && ExportStatus == true ? true : false;
                                            }
                                            else if (tmpkt.VEH_UPDATE_ON != null)
                                            {
                                                isKakuDone = kakuScanDate > tmpkt.VEH_UPDATE_ON
                                            && tmpkt.VDEM_KAKU_STATUS == "YES" ? true : false;
                                            }
                                        }

                                        if (isKakuDone == true)
                                        {
                                            tmpkt.PLANT_DOK_STATUS = "DOK";
                                        }
                                    }
                                }
                            }
                        }

                        if (isExpVeh == true && resultDateExp != null)
                        {
                            tmpkt.EXPORT_DOK_STATUS = tmpkt.PPO_DOK_STATUS = "Not DOK";
                        }

                        if (resultDateExp != null && resultDateExp >= startDate &&
                                   resultDateExp <= endDate)
                        {
                            if (nextScanDateExp != null)
                            {
                                if (nextScanLineExp == "10")
                                {
                                    bool? isKakuDone = false;

                                    if (kakuScanDateExp == null)
                                    {
                                        isKakuDone = tmpkt.VDEM_KAKU_STATUS == "YES" ? true : false;
                                    }
                                    else
                                    {
                                        if (tmpkt.VEH_UPDATE_ON != null)
                                        {
                                            isKakuDone = kakuScanDateExp > tmpkt.VEH_UPDATE_ON
                                        && tmpkt.VDEM_KAKU_STATUS == "YES" ? true : false;
                                        }
                                    }

                                    if (isKakuDone == true)
                                    {
                                        tmpkt.EXPORT_DOK_STATUS = tmpkt.PPO_DOK_STATUS = "DOK";
                                    }
                                }
                            }
                        }
                        if (isExpVeh == true && offlineScannedDate != null)
                        {
                            tmpkt.EXPORT_DOK_STATUS = tmpkt.PPO_DOK_STATUS = "Not DOK";
                        }

                        if (tmpkt.VEH_R0_DATE == null)
                        {
                            DateTime today = DateTime.Now;
                            if (!string.IsNullOrEmpty(vehN0Date))
                            {
                                DateTime N0Date = DateTime.Parse(vehN0Date);
                                double ts = (today - N0Date).TotalHours;
                                string roundedValue = Math.Round((ts / 24), 2).ToString();
                                string[] num = roundedValue.Split(".");
                                double decimalNo = Convert.ToDouble(num[num.Length - 1]);
                                if (decimalNo <= 50)
                                {
                                    tmpkt.VEH_DELAY_IN_DAYS = num[0];
                                }
                                else
                                {
                                    tmpkt.VEH_DELAY_IN_DAYS = num[0] + ".5";

                                }
                            }
                        }

                        tmpList.Add(tmpkt);
                    }

                }
                tmpDefectsForLine1.Clear();
                log.Info("tmpDefectsForLine1 fetching and assigning completed " + DateTime.Now);


                log.Info("assigning inspected time started " + DateTime.Now);



                List<transactiondata> dummyTmpList = new List<transactiondata>();
                List<transactiondata> dummyTmpList1 = new List<transactiondata>();
                dummyTmpList = tmpList;
                //HashSet<string> vinNo = new HashSet<string>(tmpVehListForZero.Select(X => X.VIN));
                //dummyTmpList1 = dummyTmpList.GroupBy(z => z.INSPECTED_LINE).Select(a => a.FirstOrDefault()).ToList();

                dummyTmpList1 = dummyTmpList.GroupBy(X => new { X.VIN, X.INSPECTED_LINE, X.VEHICLE_ENTRY_COUNT }).Select(Y => Y.OrderBy(a => a.INSPECTED_TIME).
                FirstOrDefault(x => x.PK_ID_PROCESS == "0")).ToList();
                dummyTmpList1 = dummyTmpList1.Where(x => x != null).ToList();
                transactionList.AddRange(dummyTmpList1);


                log.Info("assigning inspected time completed " + DateTime.Now);

            }



            List<vehiclescanDetails> finalScanHistoryList = new List<vehiclescanDetails>();
            List<transactiondata> vinList = new List<transactiondata>();
            vinList = transactionList.GroupBy(x => x.VIN).Select(x => x.FirstOrDefault()).ToList();
            List<string> tmpVinList = new List<string>();
            tmpVinList = transactionList.Select(x => x.VEH_PK_ID).Distinct().ToList();
            string vinNumbers = string.Empty;
            string vinPkID = string.Empty;
            for (int i = 0; i < tmpVinList.Count; i++)
            {
                if (i == tmpVinList.Count - 1)
                {
                    vinNumbers += "'" + tmpVinList[i] + "'";
                }
                else
                {
                    vinNumbers += "'" + tmpVinList[i] + "',";
                }

            }


            log.Info("tmpVehScan fetching started " + DateTime.Now);
            #region ScanHistoryRequired
            //Will be executed only if scan history is enabled in UI
            
            if (!string.IsNullOrEmpty(vinNumbers))
            {
                if (ip.ScanHistoryPageRequired == true)
                {
                    string SqlQuery3 = string.Empty;
                    DataTable tmpVehScan = new DataTable();

                    SqlQuery3 = @"select VEH.VIN,VEH.BODY_NO,VEH.SUFFIX_CD,VEH.MANUAL_CD,VEH.COLOR_CD,VSH.SCANNED_DATE,VSH.PK_ID_LINE
                            , VSH.VEHICLE_ENTRY,LM.LINE_NAME,DIM.DIVISION_NAME,VSH.LINE_CODE,VEH.CREATED_DATE,VEH.KAKU_STATUS,VEH.PAINT,
                            VEH.ADM,VEH.TOE,VEH.S_T,VEH.DRUM,VEH.BRAKE,VEH.VEHICLE_ID,VEH.OPT1,VEH.OPT2,VEH.UPDATE_ON,
                            VEH.GALC_RO_DATE,VEH.KAKU_STATUS as R0KAKU_STATUS,VSH.PK_ID,VSH.PK_ID_VEHICLE,VSH.PK_ID_PROCESS,
                            VSH.ACTION_INITIATED,VSH.SCANNED_BY,VEH.VEHICLE_INFO_CODE from VW_R_VEHICLE VEH 
                            left join VW_R_VEH_PR_SCAN_HIST VSH on VEH.PK_ID = VSH.PK_ID_VEHICLE
                            left join TB_M_LINE_MASTER LM on VSH.PK_ID_LINE = LM.PK_ID
                            left join TB_M_DIVISION_MASTER DIM on VSH.PK_ID_DIVISION = DIM.PK_ID
                            where VEH.PK_ID in ( " + vinNumbers + ") order by VEH.VIN";

                    rc = dbc.ExecuteSql(ref errorMessage, SqlQuery3, ref tmpVehScan);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    List<vehScanHistory> vehicleScanData = new List<vehScanHistory>();
                    if (tmpVehScan.Rows != null && tmpVehScan.Rows.Count > 0)
                    {
                        foreach (DataRow row in tmpVehScan.Rows)
                        {
                            vehScanHistory tmpkt = new vehScanHistory();
                            tmpkt.VIN = row["VIN"].ToString();
                            tmpkt.BODY_NO = row["BODY_NO"].ToString();
                            tmpkt.VEH_SUFFIX = row["MANUAL_CD"].ToString() != "#" && row["MANUAL_CD"] != null ? row["SUFFIX_CD"].ToString() + row["MANUAL_CD"].ToString() : row["SUFFIX_CD"].ToString(); ;
                            tmpkt.VEH_COLOR = row["COLOR_CD"].ToString();
                            tmpkt.SCANNED_DATE = row["SCANNED_DATE"].ToString();
                            tmpkt.PK_ID_LINE = row["PK_ID_LINE"].ToString();
                            tmpkt.LINE_NAME = row["LINE_NAME"].ToString();
                            tmpkt.DIVISION_NAME = row["DIVISION_NAME"].ToString();
                            tmpkt.LINE_CODE = row["LINE_CODE"].ToString();
                            tmpkt.VEHICLE_ENTRY_COUNT = row["VEHICLE_ENTRY"].ToString();
                            tmpkt.GALC_N0_SCAN = row["CREATED_DATE"].ToString();
                            tmpkt.VDEM_KAKU_STATUS = row["KAKU_STATUS"].ToString();
                            if (tmpkt.VDEM_KAKU_STATUS == "True")
                            {
                                tmpkt.VDEM_KAKU_STATUS = "YES";
                            }
                            if (tmpkt.VDEM_KAKU_STATUS == "False")
                            {
                                tmpkt.VDEM_KAKU_STATUS = "NO";
                            }
                            tmpkt.KAKU_INSPECTION = row["UPDATE_ON"].ToString();
                            tmpkt.GALC_R0_SCAN = row["GALC_RO_DATE"].ToString();
                            tmpkt.GALC_R0_KAKU_STATUS = row["R0KAKU_STATUS"].ToString();
                            if (tmpkt.GALC_R0_KAKU_STATUS == "True")
                            {
                                tmpkt.GALC_R0_KAKU_STATUS = "YES";
                            }
                            if (tmpkt.GALC_R0_KAKU_STATUS == "False")
                            {
                                tmpkt.GALC_R0_KAKU_STATUS = "NO";
                            }

                            tmpkt.QR_CODE_STRING = row["VEHICLE_INFO_CODE"].ToString();
                            vehicleScanData.Add(tmpkt);

                        }
                    }
                    tmpVehScan.Clear();
                    log.Info("tmpVehScan fetching and assigning completed " + DateTime.Now);

                    var scanGroupByVin = vehicleScanData.Select(x => x.VIN).Distinct();

                    log.Info("line wise data assigning started " + DateTime.Now);

                    List<vehScanHistory> fetchVinDetails = new List<vehScanHistory>();
                    List<string> distinctEntryCount = new List<string>();
                    foreach (string VIN in scanGroupByVin)
                    {

                        fetchVinDetails = vehicleScanData.Where(x => x.VIN == VIN).ToList();
                        distinctEntryCount = fetchVinDetails.Select(x => x.VEHICLE_ENTRY_COUNT).Distinct().OrderBy(x => x).ToList();
                        foreach (string vehEntryCount in distinctEntryCount)
                        {
                            vehiclescanDetails tmp = new vehiclescanDetails();

                            var entrywiseVehicleData = fetchVinDetails.Where(x => x.VEHICLE_ENTRY_COUNT == vehEntryCount);

                            /*   var groupByTrim = entrywiseVehicleData.Where(x => x.PK_ID_LINE == "7");*/
                            var groupByTrim = entrywiseVehicleData.Where(x => x.PK_ID_LINE == _trimInspectionValue.ToString());
                            groupByTrim = groupByTrim.OrderByDescending(x => x.SCANNED_DATE);
                            var trimScannedTime = groupByTrim.FirstOrDefault();

                            /*var groupByXpressBay = entrywiseVehicleData.Where(x => x.PK_ID_LINE == "11");*/
                            var groupByXpressBay = entrywiseVehicleData.Where(x => x.PK_ID_LINE == "11");
                            groupByXpressBay = groupByXpressBay.OrderByDescending(x => x.SCANNED_DATE);
                            var XpressScannedTime = groupByXpressBay.FirstOrDefault();

                            /*var groupByCng = entrywiseVehicleData.Where(x => x.PK_ID_LINE == "14");*/
                            /*var groupByCng = entrywiseVehicleData.Where(x => x.PK_ID_LINE == "14");*/
                            var groupByCng = entrywiseVehicleData.Where(x => x.PK_ID_LINE == _cngInspectionValue.ToString());
                            groupByCng = groupByCng.OrderByDescending(x => x.SCANNED_DATE);
                            var CngScannedTime = groupByCng.FirstOrDefault();

                            /* var groupByFun1 = entrywiseVehicleData.Where(x => x.PK_ID_LINE == "6" && x.LINE_CODE == "FN1");*/
                            var groupByFun1 = entrywiseVehicleData.Where(x => x.PK_ID_LINE == _functionInspectionValue.ToString() && x.LINE_CODE == "FN1");
                            groupByFun1 = groupByFun1.OrderByDescending(x => x.SCANNED_DATE);
                            var Fun1ScannedTime = groupByFun1.FirstOrDefault();

                            //var groupByFun2 = entrywiseVehicleData.Where(x => x.PK_ID_LINE == "6" && x.LINE_CODE == "FN2");
                            var groupByFun2 = entrywiseVehicleData.Where(x => x.PK_ID_LINE == _functionInspectionValue.ToString() && x.LINE_CODE == "FN2");
                            groupByFun2 = groupByFun2.OrderByDescending(x => x.SCANNED_DATE);
                            var Fun2ScannedTime = groupByFun2.FirstOrDefault();

                            /*var groupByRcl1 = entrywiseVehicleData.Where(x => x.PK_ID_LINE == "15" && x.LINE_CODE == "RC1");*/
                            var groupByRcl1 = entrywiseVehicleData.Where(x => x.PK_ID_LINE == _rclInspectionValue.ToString() && x.LINE_CODE == "RC1");
                            groupByRcl1 = groupByRcl1.OrderByDescending(x => x.SCANNED_DATE);
                            var Rcl1ScannedTime = groupByRcl1.FirstOrDefault();

                            /*var groupByRcl2 = entrywiseVehicleData.Where(x => x.PK_ID_LINE == "15" && x.LINE_CODE == "RC2");*/
                            var groupByRcl2 = entrywiseVehicleData.Where(x => x.PK_ID_LINE == _rclInspectionValue.ToString() && x.LINE_CODE == "RC2");
                            groupByRcl2 = groupByRcl2.OrderByDescending(x => x.SCANNED_DATE);
                            var Rcl2ScannedTime = groupByRcl2.FirstOrDefault();

                            //var groupByFinal = entrywiseVehicleData.Where(x => x.PK_ID_LINE == "13");
                            var groupByFinal = entrywiseVehicleData.Where(x => x.PK_ID_LINE == _finalInspectionValue.ToString());
                            groupByFinal = groupByFinal.OrderByDescending(x => x.SCANNED_DATE);
                            var FinalScannedTime = groupByFinal.FirstOrDefault();

                            //var groupByCsi = entrywiseVehicleData.Where(x => x.PK_ID_LINE == "3");
                            var groupByCsi = entrywiseVehicleData.Where(x => x.PK_ID_LINE == _csInspectionValue.ToString());
                            groupByCsi = groupByCsi.OrderByDescending(x => x.SCANNED_DATE);
                            var CsiScannedTime = groupByCsi.FirstOrDefault();

                            /*var groupByOffline = entrywiseVehicleData.Where(x => x.PK_ID_LINE == "12");*/
                            var groupByOffline = entrywiseVehicleData.Where(x => x.PK_ID_LINE == _repairOfflineId.ToString());
                            groupByOffline = groupByOffline.OrderByDescending(x => x.SCANNED_DATE);
                            var OffScannedTime = groupByOffline.FirstOrDefault();

                            //var groupByExport = entrywiseVehicleData.Where(x => x.PK_ID_LINE == "17");
                            var groupByExport = entrywiseVehicleData.Where(x => x.PK_ID_LINE == _ppoInspectionValue.ToString());
                            groupByExport = groupByExport.OrderByDescending(x => x.SCANNED_DATE);
                            var ExpScannedTime = groupByExport.FirstOrDefault();

                            tmp.VIN = entrywiseVehicleData.First().VIN;
                            tmp.BODY_NO = entrywiseVehicleData.First().BODY_NO;
                            tmp.VEH_SUFFIX = entrywiseVehicleData.First().VEH_SUFFIX;
                            tmp.VEH_COLOR = entrywiseVehicleData.First().VEH_COLOR;
                            tmp.VEHICLE_ENTRY_COUNT = vehEntryCount;
                            tmp.GALC_N0_SCAN = entrywiseVehicleData.First().GALC_N0_SCAN;
                            if (trimScannedTime != null)
                            {
                                tmp.TRIM_INSPECTION = trimScannedTime.SCANNED_DATE.ToString();
                            }
                            if (XpressScannedTime != null)
                            {
                                tmp.XPRESS_BAY = XpressScannedTime.SCANNED_DATE.ToString();
                            }
                            if (CngScannedTime != null)
                            {
                                tmp.CNG_INSPECTION = CngScannedTime.SCANNED_DATE.ToString();
                            }
                            if (Fun1ScannedTime != null)
                            {
                                tmp.FUNCTION_INSPECTION1 = Fun1ScannedTime.SCANNED_DATE.ToString();
                            }
                            if (Fun2ScannedTime != null)
                            {
                                tmp.FUNCTION_INSPECTION2 = Fun2ScannedTime.SCANNED_DATE.ToString();
                            }
                            if (Rcl1ScannedTime != null)
                            {
                                tmp.RCL1 = Rcl1ScannedTime.SCANNED_DATE.ToString();
                            }
                            if (Rcl2ScannedTime != null)
                            {
                                tmp.RCL2 = Rcl2ScannedTime.SCANNED_DATE.ToString();
                            }
                            if (FinalScannedTime != null)
                            {
                                tmp.FINAL_INSPECTION = FinalScannedTime.SCANNED_DATE.ToString();
                            }
                            if (CsiScannedTime != null)
                            {
                                tmp.CS_INSPECTION = CsiScannedTime.SCANNED_DATE.ToString();
                            }
                            if (OffScannedTime != null)
                            {
                                tmp.OFFLINE_INSPECTION = OffScannedTime.SCANNED_DATE.ToString();
                            }
                            if (ExpScannedTime != null)
                            {
                                tmp.EXPORT_INSPECTION = ExpScannedTime.SCANNED_DATE.ToString();
                            }
                            tmp.VDEM_KAKU_STATUS = entrywiseVehicleData.First().VDEM_KAKU_STATUS;
                            if (tmp.VDEM_KAKU_STATUS == "True")
                            {
                                tmp.VDEM_KAKU_STATUS = "YES";
                            }
                            if (tmp.VDEM_KAKU_STATUS == "False")
                            {
                                tmp.VDEM_KAKU_STATUS = "NO";
                            }
                            tmp.QR_CODE_STRING = entrywiseVehicleData.First().QR_CODE_STRING;
                            tmp.KAKU_INSPECTION = entrywiseVehicleData.First().KAKU_INSPECTION;
                            tmp.GALC_R0_SCAN = entrywiseVehicleData.First().GALC_R0_SCAN;
                            tmp.GALC_R0_KAKU_STATUS = entrywiseVehicleData.First().GALC_R0_KAKU_STATUS;

                            finalScanHistoryList.Add(tmp);
                        }
                    }

                }
            }
            log.Info("line wise data assigning completed " + DateTime.Now);
            #endregion

            #region ImageRequiredRegion
            //Will be executed only if Image Required is enabled in UI

            string time = System.DateTime.Now.ToString("yyyyMMddHHmmssfff");
            string filePath = ip.ImagePath + "TransactionDefectImages_" + time;
            if (ip.ImageRequired == true)
            {
                DirectoryInfo di = Directory.CreateDirectory(filePath);

                for (int i = 0; i < transactionList.Count; i++)
                {
                    string fileToCopy = ip.ImagePathPrefix + transactionList[i].DEFECT_PHOTO_PATH;
                    string destinationDirectory = filePath + "\\";
                    string[] imageSplit = fileToCopy.Split('\\');
                    int imageIndex = imageSplit.Length - 1;
                    string existCheck = destinationDirectory + imageSplit[imageIndex];

                    if (!string.IsNullOrEmpty(transactionList[i].DEFECT_PHOTO_PATH))
                    {
                        bool imagePresent = File.Exists(fileToCopy);
                        if (imagePresent == true)
                        {
                            bool isExist = File.Exists(existCheck);
                            if (isExist == false)
                            {
                                File.Copy(fileToCopy, destinationDirectory + System.IO.Path.GetFileName(fileToCopy));
                            }
                        }

                    }
                }
            }
            #endregion

            List<transactiondata> transactionListForReOccured = new List<transactiondata>();

            transactionListForReOccured = transactionList.Where(x => x.IS_REOCCURED == "True").ToList();

            for (int i = 0; i < transactionListForReOccured.Count; i++)
            {
                transactiondata tmp = new transactiondata();

                tmp = transactionList.FirstOrDefault(x => x.VIN == transactionListForReOccured[i].VIN && x.INSP_CHECK_ITEM == transactionListForReOccured[i].INSP_CHECK_ITEM
                                        && x.IS_REOCCURED == "False");

                if (tmp != null)
                {
                    transactionList.FirstOrDefault(x => x.VIN == transactionListForReOccured[i].VIN && x.INSP_CHECK_ITEM == transactionListForReOccured[i].INSP_CHECK_ITEM
                                        && x.IS_REOCCURED == "True").INSP_DECISSION = "Defect reoccured in vehicle entry " + tmp.VEHICLE_ENTRY_COUNT;
                }
                else
                {
                    transactionList.FirstOrDefault(x => x.VIN == transactionListForReOccured[i].VIN && x.INSP_CHECK_ITEM == transactionListForReOccured[i].INSP_CHECK_ITEM
                                        && x.IS_REOCCURED == "True").INSP_DECISSION = "Defect reoccured ";
                }

            }

            if (ip.ImageRequired == true)
            {
                System.IO.Compression.ZipFile.CreateFromDirectory(filePath, filePath + ".zip");
                op.filePath = "\\VDEM\\VDEMImages\\BulkImages\\TransactionDefectImages_" + time + ".zip";
            }

            for (int i = 0; i < transactionList.Count; i++)
            {
                scanHistory offlineTmpTime = new scanHistory();
                offlineTmpTime = offlineInspectionList.Where(X => X.PK_ID_VEHICLE == transactionList[i].VEH_PK_ID && X.SCANNED_DATE > transactionList[i].INSPECTED_TIME &&
                                    X.SCANNED_DATE < transactionList[i].UPDATED_DATE).FirstOrDefault();

                if (offlineTmpTime != null || transactionList[i].DEFECT_REG_LINE == "Offline Inspection")
                {
                    transactionList[i].INSPECTION_DPV_TYPE = "Offline DPV";
                }
                if (transactionList[i].INSP_DECISSION == "Not a Defect" || transactionList[i].INSP_DECISSION == "RE-INSPECTION COMPLETE" ||
                      transactionList[i].INSP_DECISSION == "Zero Defect" ||
                         (transactionList[i].INSP_DECISSION != "Repair Offline" && transactionList[i].IS_REOCCURED == "True"))
                {
                    transactionList[i].INSPECTION_DPV_TYPE = "";
                }
            }

            log.Info("method completed " + DateTime.Now);
            op.vehScanList = finalScanHistoryList;
            op.transaction = transactionList;

            return rc;
        }

    }
}
