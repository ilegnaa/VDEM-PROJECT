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
using System.Transactions;
using static VDEM.Lib.Database.Enumerators.Enumerators.VehicleInspection;
using Microsoft.Extensions.Configuration;
using System.Configuration;
using DocumentFormat.OpenXml.Drawing;

namespace VDEM.Lib.BusinessLogic.TransactionDataDump
{
   
    public class GetPlantStockDataBL : BusinessLogicBC
    {
        private  int _ppoInspectionValue;
        private  int _finalInspectionValue;
        private  int _repairOfflineId;
        private  int _kakuInspectionValue;
        private int _manufacturingInspectionvalue;
        private  int _csInspectionValue;
        private string _startTime;
        private string _endTime;
        public GetPlantStockDataBL(ref DBConnection dbco)
        {
            dbc = dbco;
           
        }

        public void Initialize(GetPlantStockDataIP ip)
        {
            _ppoInspectionValue = ip.PPOInspection;
            _finalInspectionValue = ip.FinalInspection;
            _repairOfflineId = ip.OfflineInspection;
            _kakuInspectionValue = ip.KakuInspection;
            _manufacturingInspectionvalue = ip.ManufacturingLine;
            _startTime = ip.StartTime;
            _endTime = ip.EndTime;
        }
        /// <summary>
        /// Business logic to fetch transaction data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing transaction data</returns>
        public int GetPlantStockData(ref GetPlantStockDataIP ip, ref GetPlantStockDataOP op)
        {
            Initialize(ip);
            string dateFrom = DateTime.Now.ToShortDateString() + " 00:00:00";   //DateTime.Now.ToString("dd-MM-yyyy")+" 00:00:00";
            string dateTo = DateTime.Now.ToShortDateString() + " 23:59:59";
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
            DataTable tmpShiftTimingMaster = new DataTable();
            string SqlQueryForShiftTimingMaster = @"select * from TB_M_SHIFT_TIMING_MASTER WHERE SHIFT_YEAR = YEAR(GETDATE())";
            rc = dbc.ExecuteSql(ref errorMessage, SqlQueryForShiftTimingMaster, ref tmpShiftTimingMaster);
            Console.WriteLine(_finalInspectionValue);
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

            TB_M_LINE_SFX_MAP tmpLineSfxMap = new TB_M_LINE_SFX_MAP();
            //wwhereCondition = "where PK_ID_LINE = 17 " ;hereCondition = " where PK_ID_LINE = 17";
            whereCondition = "where PK_ID_LINE = "+ _ppoInspectionValue ;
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
                                select* INTO #TMP_R_VEHICLE from VW_R_VEHICLE WHERE PK_ID IN(select DISTINCT PK_ID_VEHICLE FROM #TMP_R_VEH_DEFECT_H)
                                and CREATED_DATE is not null and GALC_RO_DATE is null
                                SELECT* INTO #TMP_R_VEH_PR_SCAN_HIST FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE IN(select PK_ID FROM #TMP_R_VEHICLE)
                                SELECT* INTO #TMP_R_VEH_DEFECT_D FROM VW_R_VEH_DEFECT_D WHERE PK_ID_VEH_DEFECT IN(SELECT PK_ID FROM #TMP_R_VEH_DEFECT_H)
                                select CASE DECLARATION_TYPE WHEN 1 THEN AM.AREA_MAIN_NAME WHEN 2 THEN AM1.AREA_MAIN_NAME 
                                WHEN 3 THEN VDH.VEHICLE_AREA WHEN 4 THEN VDH.VEHICLE_AREA END AS AREA_MAIN,
                                VDH.PK_ID,VEH.PK_ID as VEH_PK_ID,VEH.VIN,VEH.BODY_NO,VDH.CREATED_BY,VDH.CREATED_DATE,VDH.UPDATE_DATE,VDH.INSPECTION_DEPT,LM.LINE_NAME,
                                PM.PROCESS_NAME,VDH.DEFECT_NO,VWH.DEFECT_NO as QG_CONVERTED_DEFECT,SUBSTRING(VDH.DEFECT_NO, 1, 2) as DEFECT_REGISTERED_LINE,VDH.VEHICLE_AREA,
                                PK_ID_SPEC_CHECK_ITEM_MAP,VDH.VEHICLE_ENTRY,VDH.INSPECTION_CHECK_ITEM,VDH.ABNORMILITY_CONDITION,VDH.ACTUAL_VALUE,VDH.DEFECT_RANK,
                                VDH.DEFECT_RESP_SHOP,VDH.DEFECT_CATAGORY,DEFECT_DETAILS.CREATED_BY as RE_CREATED_BY,
                                DEFECT_DETAILS.CREATED_DATE as RE_CREATED_DATE,LMD.LINE_NAME as LINE_NAME_D,vdh.DECLARATION_TYPE,
                                CONCAT(CHECK_CON.MIN_TOLERANCE_VALUE, '-', CHECK_CON.MAX_TOLERANCE_VALUE
                                , ' ', UOM.UOM_NAME) as CHECK_ITEM_STD_CON, SCS.SPEC_CONDITION AS SPEC_ITEM_STD_CON ,VDH.IS_CLOSED,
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
                                VEHICLE_LOCATION.LINE_CODE as VEHICLE_LOCATION_LINE_CODE, VEHICLE_LOCATION.VEHICLE_ENTRY as VEHICLE_LOCATION_VEHICLE_ENTRY,
                                VEHICLE_LOCATION.PK_ID_LINE as VEHICLE_LOCATION_PK_ID_LINE,
                                FINAL_LINE_SCAN_DTLS_EXP.SCANNED_DATE as FINAL_LINE_DATE_EXP,FINAL_LINE_SCAN_DTLS_EXP.PK_ID_LINE as FINAL_LINE_PK_ID_LINE_EXP,
                                NEXT_SCAN_AFTER_FINAL_FOR_DOK_EXP.SCANNED_DATE as NEXT_LINE_DATE_FOR_DOK_EXP,NEXT_SCAN_AFTER_FINAL_FOR_DOK_EXP.PK_ID_LINE as NEXT_LINE_PK_ID_LINE_FOR_DOK_EXP,
                                NEXT_SCAN_AFTER_KAKU_FOR_DOK_EXP.SCANNED_DATE as KAKU_LINE_DATE_FOR_DOK_EXP,NEXT_SCAN_AFTER_KAKU_FOR_DOK_EXP.PK_ID_LINE as KAKU_LINE_PK_ID_LINE_FOR_DOK_EXP,
                                VEH.EXPORT_STATUS,VEH.EXPORT_UPDATE,LT.LOCATION_NAME,VEH.BAY_NO,OFFLINE_LINE_SCAN_DTLS.SCANNED_DATE as OFF_SCANNED_DATE
                                from #TMP_R_VEH_DEFECT_H VDH
                                left join #TMP_R_VEHICLE VEH on VEH.PK_ID = VDH.PK_ID_VEHICLE
                                left join TB_M_PROCESS_MASTER PM on PM.PK_ID = VDH.PK_ID_PROCESS
                                left join TB_M_LINE_MASTER LM on LM.PK_ID = PM.PK_ID_LINE
                                left join TB_M_CHKITEM_GR_ABNORML_CON_MAP CGACM ON CGACM.PK_ID = VDH.PK_ID_CHEKITEM_GR_ABR_CON
                                OUTER APPLY(
                                SELECT DEFECT_NO FROM VW_R_VEH_DEFECT_H where PK_ID = VDH.PK_ID_DEFECT_REF AND VDH.PK_ID_DEFECT_REF is not null and VDH.PK_ID_DEFECT_REF<>0) VWH
                                OUTER APPLY(
                                select * from TB_M_CHKITEM_GR_ABNORML_CON_MAP where 
                                PK_ID = VDH.PK_ID_CHEKITEM_GR_ABR_CON and IS_QUANTIFY_STANDARD = 1)CHECK_CON 
                                left join TB_M_UOM_MASTER UOM on UOM.PK_ID = CGACM.PK_ID_UOM 
                                left join TB_M_SPEC_CHECKLIST_MAPPING SCM on VDH.PK_ID_SPEC_CHECK_ITEM_MAP = SCM.PK_ID 
                                left join TB_M_SPEC_CONDITION SCS on SCM.PK_ID_STANDARD_SPEC = SCS.PK_ID 
                                left join TB_M_SPEC_CONDITION SC on SC.PK_ID = VDH.PK_ID_SELECTED_SPEC_CON 
                                LEFT JOIN TB_M_INSP_CHECKITEM IC ON IC.PK_ID = VDH.PK_ID_CHECKITEM AND DECLARATION_TYPE = 1 
                                LEFT JOIN TB_M_SPEC_CHECKLIST_MASTER SCMM ON SCMM.PK_ID = VDH.PK_ID_CHECKITEM AND DECLARATION_TYPE = 2 
                                LEFT JOIN TB_M_AREA_MAIN AM ON AM.PK_ID = IC.PK_ID_AREA_MAIN 
                                LEFT JOIN TB_M_AREA_MAIN AM1 ON AM1.PK_ID = SCMM.PK_ID_AREA_MAIN 
                                OUTER APPLY(
                                select top 1 PK_ID_VEH_DEFECT,CREATED_BY,CREATED_DATE,PK_ID_LINE,REINSPECTION_DECISION,PK_ID_RESP_SHOP,
                                REPAIRED_BY from #TMP_R_VEH_DEFECT_D where 
                                PK_ID_VEH_DEFECT = VDH.PK_ID order by CREATED_DATE desc)DEFECT_DETAILS 
                                LEFT JOIN TB_M_LINE_MASTER LMD ON LMD.PK_ID = DEFECT_DETAILS.PK_ID_LINE 
                                LEFT JOIN TB_M_DEFECT_RANK_MASTER BDRM on BDRM.PK_ID = CGACM.PK_ID_DEFECT_RANK 
                                LEFT JOIN TB_M_DEFECT_RESP_MASTER BDREM on BDREM.PK_ID = CGACM.PK_ID_DEFECT_RESPONSIBILITY 
                                LEFT JOIN TB_M_DEFECT_RANK_MASTER BDRMFS on BDRMFS.PK_ID = SCMM.PK_ID_DEFECT_RANK 
                                LEFT JOIN TB_M_DEFECT_RESP_MASTER BDREMFS on BDREMFS.PK_ID = SCMM.PK_ID_DEFECT_RESPONSIBILITY 
                                LEFT JOIN TB_M_DEFECT_RESP_MASTER DRM ON DRM.PK_ID = DEFECT_DETAILS.PK_ID_RESP_SHOP 
                                left join TB_M_KATASHIKI_MASTER KM1 ON REPLACE(KM1.KATASHIKI_CD, '-', '') = REPLACE(VEH.MODEL_CD, '-', '')
                                left join TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = VEH.SUFFIX_CD  and SM.PK_ID_KATASHIKI = KM1.PK_ID
                                left join TB_M_BRAND_NAME BM on BM.PK_ID = SM.PK_ID_BRAND_NAME 
                                left join TB_M_LOCATION_TYPE LT on VEH.PK_ID_LOCATION = LT.PK_ID
                                OUTER APPLY(
                                SELECT TOP 1 PK_ID_PROCESS FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE 
                                AND PK_ID_PROCESS = 0 AND SCANNED_DATE > VDH.CREATED_DATE ORDER BY PK_ID ASC
                                )LINE_ENDSCAN_STATUS 
                                OUTER APPLY(
                                select top 1 REINSPECTION_DECISION, PK_ID, CREATED_BY, CREATED_DATE, DEFECT_RESP_SHOP, PK_ID_LINE 
                                from #TMP_R_VEH_DEFECT_D where 
                                PK_ID_VEH_DEFECT = VDH.PK_ID and REINSPECTION_DECISION = 'Repair Offline')DEFECT_DETAILS1 
                                LEFT JOIN TB_M_LINE_MASTER LM_OF ON DEFECT_DETAILS1.PK_ID_LINE = LM_OF.PK_ID 
                                OUTER APPLY(
                                SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND PK_ID_LINE = 13 ORDER BY PK_ID ASC 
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
                                SCANNED_DATE > NEXT_SCAN_AFTER_FINAL.SCANNED_DATE AND PK_ID_LINE <> 10 ORDER BY PK_ID ASC
                                )
                                NEXT_SCAN_AFTER_KAKU 
                                OUTER APPLY(
                                SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND 
                                SCANNED_DATE > FINAL_LINE_SCAN_DTLS.SCANNED_DATE AND PK_ID_LINE <> 13 AND PK_ID_LINE <> 3 ORDER BY PK_ID ASC
                                )
                                NEXT_SCAN_AFTER_FINAL_FOR_DOK 
                                OUTER APPLY(
                                SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND 
                                SCANNED_DATE > FINAL_LINE_SCAN_DTLS_EXP.SCANNED_DATE AND PK_ID_LINE <> 17 AND PK_ID_LINE <> 3 ORDER BY PK_ID ASC)
                                NEXT_SCAN_AFTER_FINAL_FOR_DOK_EXP 
                                OUTER APPLY(
                                SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND 
                                SCANNED_DATE > NEXT_SCAN_AFTER_FINAL.SCANNED_DATE AND PK_ID_LINE <> 10 AND PK_ID_LINE <> 3 ORDER BY PK_ID ASC
                                )
                                NEXT_SCAN_AFTER_KAKU_FOR_DOK 
                                OUTER APPLY(
                                SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND 
                                SCANNED_DATE > NEXT_SCAN_AFTER_FINAL_FOR_DOK_EXP.SCANNED_DATE AND PK_ID_LINE <> 10 AND PK_ID_LINE <> 3 ORDER BY PK_ID ASC)
                                NEXT_SCAN_AFTER_KAKU_FOR_DOK_EXP 
                                OUTER APPLY(
                                SELECT TOP 1 SCANNED_DATE FROM TB_R0_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND PK_ID_LINE = 12 AND SCANNED_DATE 
                                < FINAL_LINE_SCAN_DTLS.SCANNED_DATE
                                )
                                OFFLINE_LINE_SCAN_DTLS */

                                OUTER APPLY(
                                SELECT TOP 1 SCANNED_DATE, PK_ID_LINE
                                FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND PK_ID_LINE = " + _ppoInspectionValue +@" ORDER BY PK_ID ASC
                                )FINAL_LINE_SCAN_DTLS_EXP 
                                OUTER APPLY(
                                SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND 
                                SCANNED_DATE > FINAL_LINE_SCAN_DTLS.SCANNED_DATE AND PK_ID_LINE <> " +_finalInspectionValue +@" ORDER BY PK_ID ASC
                                )
                                NEXT_SCAN_AFTER_FINAL 
                                OUTER APPLY(
                                SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND 
                                SCANNED_DATE > NEXT_SCAN_AFTER_FINAL.SCANNED_DATE AND PK_ID_LINE <> " +_kakuInspectionValue +@" ORDER BY PK_ID ASC
                                )
                                NEXT_SCAN_AFTER_KAKU 
                                OUTER APPLY(
                                SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND 
                                SCANNED_DATE > FINAL_LINE_SCAN_DTLS.SCANNED_DATE AND PK_ID_LINE <> " +_finalInspectionValue +@" AND PK_ID_LINE <> " +_csInspectionValue +@" ORDER BY PK_ID ASC
                                )
                                NEXT_SCAN_AFTER_FINAL_FOR_DOK 
                                OUTER APPLY(
                                SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND 
                                SCANNED_DATE > FINAL_LINE_SCAN_DTLS_EXP.SCANNED_DATE AND PK_ID_LINE <> " +_ppoInspectionValue +@" AND PK_ID_LINE <> " +_csInspectionValue +@" ORDER BY PK_ID ASC)
                                NEXT_SCAN_AFTER_FINAL_FOR_DOK_EXP 
                                OUTER APPLY(
                                SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND 
                                SCANNED_DATE > NEXT_SCAN_AFTER_FINAL.SCANNED_DATE AND PK_ID_LINE <> " +_kakuInspectionValue +@" AND PK_ID_LINE <> " +_csInspectionValue +@" ORDER BY PK_ID ASC
                                )
                                NEXT_SCAN_AFTER_KAKU_FOR_DOK 
                                OUTER APPLY(
                                SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND 
                                SCANNED_DATE > NEXT_SCAN_AFTER_FINAL_FOR_DOK_EXP.SCANNED_DATE AND PK_ID_LINE <> " +_kakuInspectionValue +@" AND PK_ID_LINE <>  " +_csInspectionValue +@" ORDER BY PK_ID ASC)
                                NEXT_SCAN_AFTER_KAKU_FOR_DOK_EXP 
                                OUTER APPLY(
                                SELECT TOP 1 SCANNED_DATE FROM TB_R0_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND PK_ID_LINE =  " +_repairOfflineId +@" AND SCANNED_DATE 
                                < FINAL_LINE_SCAN_DTLS.SCANNED_DATE
                                )
                                OFFLINE_LINE_SCAN_DTLS

                                OUTER APPLY(
                                SELECT TOP 1 LINE_CODE,VEHICLE_ENTRY,PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE 
                                order by SCANNED_DATE desc
                                )
                                VEHICLE_LOCATION 
                                where VDH.PK_ID_VEHICLE IN(SELECT DISTINCT PK_ID_VEHICLE 
                                FROM #TMP_R_VEH_PR_SCAN_HIST WHERE (PK_ID_LINE = LM.PK_ID AND PK_ID_VEHICLE = VEH.PK_ID AND PK_ID_PROCESS = 0) 
                                or(LM.IS_MANDATORY = 0 AND LINE_ENDSCAN_STATUS.PK_ID_PROCESS = 0))";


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
            List<plantStockData> transactionList = new List<plantStockData>();
            if (tmpDefectsForLine.Rows != null && tmpDefectsForLine.Rows.Count > 0)
            {
                foreach (DataRow row in tmpDefectsForLine.Rows)
                {
                    decimal declarationType = (decimal)row["DECLARATION_TYPE"];
                    String defectRegNo = string.Empty;
                    if (!string.IsNullOrEmpty(row["DEFECT_NO"].ToString()))
                    {
                        defectRegNo = row["DEFECT_NO"].ToString().Substring(0, 2);
                    }
                    bool isExpVeh = false;
                    plantStockData tmpkt = new plantStockData();
                    tmpkt.VIN = row["VIN"].ToString();
                    tmpkt.BODY_NO = row["BODY_NO"].ToString();
                    tmpkt.INSPECTED_USER_ID = row["CREATED_BY"].ToString();
                    if (!string.IsNullOrEmpty(row["CREATED_DATE"].ToString()))
                    {
                        tmpkt.INSPECTED_TIME = Convert.ToDateTime(row["CREATED_DATE"]);
                    }

                    tmpkt.INSPECTED_DEPT = row["INSPECTION_DEPT"].ToString();
                    tmpkt.INSPECTED_LINE = row["LINE_NAME"].ToString();
                    tmpkt.INSPECTED_PROCESS = row["PROCESS_NAME"].ToString();
                    tmpkt.DEFECT_REG_NO = row["DEFECT_NO"].ToString();
                    tmpkt.QG_CONVERTED_DEFECT_NO = row["QG_CONVERTED_DEFECT"].ToString();
                    tmpkt.DEFECT_REG_LINE = row["DEFECT_REGISTERED_LINE"].ToString();
                    tmpkt.VEHICLE_ENTRY_COUNT = row["VEHICLE_LOCATION_VEHICLE_ENTRY"].ToString();
                    tmpkt.INSP_CHECK_ITEM = row["INSPECTION_CHECK_ITEM"].ToString();
                    tmpkt.ABNORMAL_CONDITION = row["ABNORMILITY_CONDITION"].ToString();
                    tmpkt.ACTUAL_VALUE = row["ACTUAL_VALUE"].ToString();
                    tmpkt.CURRENT_DEFECT_RANK = row["DEFECT_RANK"].ToString();
                    tmpkt.CURRENT_DEFECT_RESP = row["DEFECT_RESP_SHOP_NAME"].ToString();
                    tmpkt.DEFECT_CATEGORY = row["DEFECT_CATAGORY"].ToString();
                    tmpkt.INSP_DECISSION = row["DEFECT_STATUS_D"].ToString();
                    tmpkt.VEH_SUFFIX = row["MANUAL_CD"].ToString() != "#" && row["MANUAL_CD"] != null ? row["SUFFIX_CD"].ToString() + row["MANUAL_CD"].ToString() : row["SUFFIX_CD"].ToString();
                    tmpkt.VEH_COLOR = row["COLOR_CD"].ToString();
                    tmpkt.QR_CODE_STRING = row["VEHICLE_INFO_CODE"].ToString();
                    tmpkt.DEFECT_STATUS = row["IS_CLOSED"].ToString();
                    if (!string.IsNullOrEmpty(row["VEH_CREATED_DATE"].ToString()))
                    {
                        tmpkt.VEH_N0_DATE = Convert.ToDateTime(row["VEH_CREATED_DATE"]);
                    }
                    tmpkt.UPDATED_DATE = row["UPDATE_DATE"].ToString();
                    tmpkt.IS_REOCCURED = row["IS_REOCCURED"].ToString();
                    tmpkt.VDEM_KAKU_STATUS = row["KAKU_STATUS"].ToString();
                    tmpkt.VEH_UPDATE_ON = row["UPDATE_ON"].ToString();
                    tmpkt.VEH_PK_ID = row["VEH_PK_ID"].ToString();
                    if (declarationType == 1)
                    {
                        tmpkt.STANDARD_CONDITION = row["CHECK_ITEM_STD_CON"].ToString();
                    }
                    if (declarationType == 2)
                    {
                        tmpkt.STANDARD_CONDITION = row["SPEC_ITEM_STD_CON"].ToString();
                    }
                    if (tmpkt.DEFECT_STATUS == "True")
                    {
                        tmpkt.DEFECT_STATUS = "CLOSED";
                    }
                    if (tmpkt.DEFECT_STATUS == "False")
                    {
                        tmpkt.DEFECT_STATUS = "OPEN";
                    }
                    if ((declarationType == 3) || (declarationType == 4))
                    {
                        tmpkt.INSP_CHECK_ITEM = row["DEFECT_DESCRIPTION"].ToString();
                    }
                    if (string.IsNullOrEmpty(tmpkt.INSPECTED_DEPT))
                    {
                        tmpkt.INSPECTED_DEPT = tmp_user_dept[0].USER_DEPARTMENT_NAME;
                    }
                    if ((tmpkt.INSP_DECISSION == "Advance Ok" || string.IsNullOrEmpty(tmpkt.INSP_DECISSION)) &&
                        declarationType != 5 && declarationType != 6)
                    {
                        tmpkt.INSP_DECISSION = "Inspection in Progress";
                    }

                    if ((declarationType == 5 || declarationType == 6) && string.IsNullOrEmpty(tmpkt.INSP_DECISSION))
                    {
                        tmpkt.INSP_DECISSION = "Pending Inspection";
                    }

                    string linecode = row["DEFECT_REGISTERED_LINE"].ToString();
                    TB_M_LINE_MASTER tmp = new TB_M_LINE_MASTER();

                    tmp = tmpLine.SingleOrDefault(s => s.LINE_CODE.ToUpper() == linecode.ToUpper());
                    if (tmp != null)
                    {
                        tmpkt.DEFECT_REG_LINE = tmp.LINE_NAME;
                    }

                    int linecodeForLoc = Convert.ToInt16(row["VEHICLE_LOCATION_PK_ID_LINE"]);
                    TB_M_LINE_MASTER tmp1 = new TB_M_LINE_MASTER();


                    tmp1 = tmpLine.SingleOrDefault(s => s.PK_ID == linecodeForLoc);
                    if (tmp1 != null)
                    {
                        tmpkt.VEHICLE_LOCATION = tmp1.LINE_NAME;
                    }
                    if (!string.IsNullOrEmpty(row["LOCATION_NAME"].ToString()))
                    {
                        tmpkt.VEHICLE_LOCATION = row["LOCATION_NAME"].ToString();
                    }

                    tmpkt.LOC_BAY_NUMBER = row["BAY_NO"].ToString();

                    DateTime today = DateTime.Now;
                    if (tmpkt.VEH_N0_DATE != default(DateTime))
                    {
                        DateTime N0Date = tmpkt.VEH_N0_DATE;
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


                    tmpkt.VEH_BRAND = row["BRAND_NAME"].ToString();

                    string resultDate = row["FINAL_LINE_DATE"].ToString();
                    string nextScanDate = row["NEXT_LINE_DATE"].ToString();
                    string nextScanLine = row["NEXT_LINE_PK_ID_LINE"].ToString();
                    string kakuScanLine = row["KAKU_LINE_PK_ID_LINE"].ToString();
                    string kakuScanDate = row["KAKU_LINE_DATE"].ToString();
                    string nextScanDateForDok = row["NEXT_LINE_DATE_FOR_DOK"].ToString();
                    string nextScanLineForDok = row["NEXT_LINE_PK_ID_LINE_FOR_DOK"].ToString();
                    string kakuScanLineForDok = row["KAKU_LINE_PK_ID_LINE_FOR_DOK"].ToString();
                    string kakuScanDateForDok = row["KAKU_LINE_DATE_FOR_DOK"].ToString();

                    DateTime? offlineScannedDate = null;

                    if (!string.IsNullOrEmpty(resultDate))
                    {

                        if (string.IsNullOrEmpty(nextScanDate))
                        {
                            nextScanDate = DateTime.Now.ToString();
                            nextScanLine = Convert.ToString(_kakuInspectionValue);
                        }

                        if (string.IsNullOrEmpty(kakuScanDate))
                        {
                            kakuScanDate = DateTime.Now.ToString();
                        }

                    }

                    if (!string.IsNullOrEmpty(row["OFF_SCANNED_DATE"].ToString()))
                    {
                        offlineScannedDate = Convert.ToDateTime(row["OFF_SCANNED_DATE"]);
                    }

                    if (tmpkt.DEFECT_STATUS == "CLOSED")
                    {
                        if (tmpkt.UPDATED_DATE != null && tmpkt.UPDATED_DATE != "" && resultDate != null && resultDate != "")
                        {
                            if (Convert.ToDateTime(tmpkt.UPDATED_DATE) < Convert.ToDateTime(resultDate))
                            {
                                tmpkt.INSPECTION_DPV_TYPE = "Online DPV";
                            }
                            else if (Convert.ToDateTime(tmpkt.UPDATED_DATE) < Convert.ToDateTime(nextScanDate))
                            {
                                tmpkt.INSPECTION_DPV_TYPE = "Online DPV";
                            }
                            else if (nextScanLine == Convert.ToString(_kakuInspectionValue) && Convert.ToDateTime(tmpkt.UPDATED_DATE)
                                 < Convert.ToDateTime(kakuScanDate))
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

                    if (tmpkt.INSP_DECISSION == "Not a Defect" || tmpkt.INSP_DECISSION == "RE-INSPECTION COMPLETE" ||
                        declarationType == 5 || declarationType == 6 ||
                       (tmpkt.INSP_DECISSION != "Repair Offline" && tmpkt.IS_REOCCURED == "True"))
                    {
                        tmpkt.INSPECTION_DPV_TYPE = "";
                    }

                    //if (!string.IsNullOrEmpty(resultDate) && Convert.ToDateTime(resultDate) >= Convert.ToDateTime(dateFrom) &&
                    //               Convert.ToDateTime(resultDate) <= Convert.ToDateTime(dateTo))
                    //{
                    //    if (!string.IsNullOrEmpty(nextScanDateForDok))
                    //    {
                    //        if (nextScanLine == "10")
                    //        {
                    //            bool? isKakuDone = false;

                    //            if (string.IsNullOrEmpty(kakuScanDateForDok))
                    //            {
                    //                isKakuDone = tmpkt.VDEM_KAKU_STATUS == "YES" ? true : false;
                    //            }
                    //            else
                    //            {
                    //                if (!string.IsNullOrEmpty(tmpkt.VEH_UPDATE_ON))
                    //                {
                    //                    isKakuDone = Convert.ToDateTime(kakuScanDateForDok) > Convert.ToDateTime(tmpkt.VEH_UPDATE_ON)
                    //                && tmpkt.VDEM_KAKU_STATUS == "YES" ? true : false;
                    //                }
                    //            }

                    //            if (isKakuDone == true)
                    //            {
                    //                tmpkt.PLANT_DOK_STATUS = "DOK";
                    //            }
                    //            else
                    //            {
                    //                tmpkt.PLANT_DOK_STATUS = "Not DOK";
                    //            }
                    //        }
                    //        else
                    //        {
                    //            tmpkt.PLANT_DOK_STATUS = "Not DOK";
                    //        }
                    //    }
                    //    else
                    //    {
                    //        tmpkt.PLANT_DOK_STATUS = "Not DOK";
                    //    }
                    //}
                    tmpkt.PLANT_DOK_STATUS = "Not DOK";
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
                        if (!string.IsNullOrEmpty(resultDate) && Convert.ToDateTime(resultDate) >= Convert.ToDateTime(dateFrom) &&
                                   Convert.ToDateTime(resultDate) <= Convert.ToDateTime(dateTo))
                        {
                            if (!string.IsNullOrEmpty(nextScanDateForDok))
                            {
                                if (nextScanLineForDok == Convert.ToString(_kakuInspectionValue) || nextScanLineForDok == Convert.ToString(_ppoInspectionValue))
                                {
                                    bool? isKakuDone = false;

                                    if (string.IsNullOrEmpty(kakuScanDateForDok))
                                    {
                                        isKakuDone = ExportStatus == true ? true : tmpkt.VDEM_KAKU_STATUS == "YES" ? true : false;
                                    }
                                    else
                                    {
                                        if (ExportUpdate != null)
                                        {
                                            isKakuDone = Convert.ToDateTime(kakuScanDateForDok) > ExportUpdate && ExportStatus == true ? true : false;
                                        }
                                        else if (!string.IsNullOrEmpty(tmpkt.VEH_UPDATE_ON))
                                        {
                                            isKakuDone = Convert.ToDateTime(kakuScanDateForDok) > Convert.ToDateTime(tmpkt.VEH_UPDATE_ON) && tmpkt.VDEM_KAKU_STATUS == "YES" ? true : false;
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

                    isExpVeh = Suffixes.Any(x => x == tmpkt.VEH_SUFFIX);

                    if (defectRegNo == "EX" || defectRegNo == "PP" || isExpVeh == true)
                    {
                        tmpkt.EXPORT_DOK_STATUS =tmpkt.PPO_DOK_STATUS = "Not DOK";
                    }


                    if (resultDateExp != null && resultDateExp >= Convert.ToDateTime(dateFrom) &&
                                                       resultDateExp <= Convert.ToDateTime(dateTo))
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
                                    if (!string.IsNullOrEmpty(tmpkt.VEH_UPDATE_ON))
                                    {
                                        isKakuDone = kakuScanDateForDokExp > Convert.ToDateTime(tmpkt.VEH_UPDATE_ON)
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
                    if (offlineScannedDate != null && (defectRegNo == "EX" || defectRegNo == "PP" || isExpVeh == true))
                    {
                        tmpkt.EXPORT_DOK_STATUS = tmpkt.PPO_DOK_STATUS = "Not DOK";
                    }

                    transactionList.Add(tmpkt);

                    tmpVinPkId += row["VEH_PK_ID"].ToString() + ",";

                }
            }
            log.Info("tmpDefectsForLine fetching and assigining completed " + DateTime.Now);

            //transactionList.RemoveAll(x => x.PK_ID_VEH_DEFECT == "");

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
                                VSH.ACTION_INITIATED,VSH.LINE_CODE,VSH.PK_ID_LINE,VEH.VIN,LM.LINE_NAME,VSH.SCANNED_BY from VW_R_VEH_PR_SCAN_HIST VSH
                                left join VW_R_VEHICLE VEH on VEH.PK_ID = VSH.PK_ID_VEHICLE
                                left join TB_M_LINE_MASTER LM on LM.PK_ID = VSH.PK_ID_LINE
                                where PK_ID_VEHICLE in (" + tmpVinPkId + ") order by SCANNED_DATE";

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
                        tmp.ScannedBy = row["SCANNED_BY"].ToString();

                        tmpScan.Add(tmp);
                    }
                }
                tmpScan = tmpScan.OrderBy(x => x.SCANNED_DATE).ToList();
                List<scanHistory> finalInspectionList = new List<scanHistory>();
                finalInspectionList = tmpScan.Where(x => x.PK_ID_LINE == Convert.ToString(_finalInspectionValue)).ToList();
                offlineInspectionList = tmpScan.Where(x => x.PK_ID_LINE == Convert.ToString(_repairOfflineId)).ToList();

                log.Info("tmpScanList fetching completed " + DateTime.Now);


            }

            //log.Info("Online,offline DPV assigning completed " + DateTime.Now);

            //log.Info("tmpcalender fetching started " + DateTime.Now);

            //DataTable tmpCalender = new DataTable();
            //if (ip.shift != "ALL")
            //{
            //    string SqlQuery1 = @"select CM.PK_ID_SHIFT_TIMING,STM.FROM_TIME,STM.TO_TIME from TB_M_CALENDER_MASTER CM 
            //            left join TB_M_SHIFT_TIMING_MASTER STM on STM.PK_ID = CM.PK_ID_SHIFT_TIMING
            //            where '" + fromDate +
            //            " 00:00:00.000' BETWEEN CM.FROM_DATE AND CM.TO_DATE and '" +
            //            todate +
            //            " 23:59:59.000' BETWEEN CM.FROM_DATE AND CM.TO_DATE and STM.SHIFT_YEAR = " + yearOfFromDate + " AND  CM.PK_ID_SHIFT in (select PK_ID from TB_M_SHIFT_MASTER where SHIFT_NAME = '" + ip.shift + "')";

            //    rc = dbc.ExecuteSql(ref errorMessage, SqlQuery1, ref tmpCalender);
            //    if (rc < 0)
            //    {
            //        log.Error("Error: " + errorMessage);
            //        op.returnMessage = errorMessage;
            //        op.returnValue = rc;
            //        return rc;
            //    }

            //    if (tmpCalender.Rows != null && tmpCalender.Rows.Count == 1)
            //    {
            //        fromTime = tmpCalender.Rows[0]["FROM_TIME"].ToString();
            //        toTime = tmpCalender.Rows[0]["TO_TIME"].ToString();
            //    }
            //    if (tmpCalender.Rows != null && tmpCalender.Rows.Count > 1)
            //    {
            //        int rowCount = tmpCalender.Rows.Count;
            //        fromTime = tmpCalender.Rows[0]["FROM_TIME"].ToString();
            //        toTime = tmpCalender.Rows[rowCount - 1]["TO_TIME"].ToString();

            //    }

            //}

            //log.Info("tmpcalender fetching and assigning completed " + DateTime.Now);

            List<TB_M_LINE_MASTER> tmpMandatoryLine = new List<TB_M_LINE_MASTER>();
            tmpMandatoryLine = tmpLine.ToList();
            List<plantStockData> transactionListOfDefectH = new List<plantStockData>();
            if (!string.IsNullOrEmpty(tmpVinPkId))
            {
                DataTable tmpDefectH = new DataTable();
                string SqlQueryForDefectH = @"select VEH.VIN,VEH.CREATED_DATE,VEH.GALC_RO_DATE,SUBSTRING(VDH.DEFECT_NO,1,2) as DEFECT_REGISTERED_LINE, 
                                            VEHICLE_LOCATION.LINE_CODE as VEHICLE_LOCATION_LINE_CODE, VEHICLE_LOCATION.VEHICLE_ENTRY as VEHICLE_LOCATION_VEHICLE_ENTRY,  
                                            VEHICLE_LOCATION.PK_ID_LINE as VEHICLE_LOCATION_PK_ID_LINE,LT.LOCATION_NAME,VEH.BAY_NO
                                            from VW_R_VEH_DEFECT_H VDH
                                            left join VW_R_VEHICLE VEH on VEH.PK_ID = VDH.PK_ID_VEHICLE
                                            left join TB_M_LOCATION_TYPE LT on VEH.PK_ID_LOCATION = LT.PK_ID
                                            OUTER APPLY(
                                            SELECT TOP 1 LINE_CODE,VEHICLE_ENTRY,PK_ID_LINE FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE
                                            order by SCANNED_DATE desc)VEHICLE_LOCATION 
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
                        plantStockData tmp = new plantStockData();
                        tmp.VIN = row["VIN"].ToString();
                        tmp.VEHICLE_ENTRY_COUNT = row["VEHICLE_LOCATION_VEHICLE_ENTRY"].ToString();
                        if (!string.IsNullOrEmpty(row["CREATED_DATE"].ToString()))
                        {
                            tmp.VEH_N0_DATE = Convert.ToDateTime(row["CREATED_DATE"]);
                        }
                        //tmp.VEH_R0_DATE = row["GALC_RO_DATE"].ToString();

                        string linecode = row["DEFECT_REGISTERED_LINE"].ToString();
                        TB_M_LINE_MASTER tmpLineName = new TB_M_LINE_MASTER();

                        tmpLineName = tmpLine.SingleOrDefault(s => s.LINE_CODE.ToUpper() == linecode.ToUpper());
                        if (tmp != null && tmpLineName != null)
                        {
                            tmp.DEFECT_REG_LINE = tmpLineName.LINE_NAME;
                        }

                        int linecodeForLoc = Convert.ToInt16(row["VEHICLE_LOCATION_PK_ID_LINE"]);
                        TB_M_LINE_MASTER tmpLineName1 = new TB_M_LINE_MASTER();

                        tmpLineName1 = tmpLine.SingleOrDefault(s => s.PK_ID == linecodeForLoc);
                        if (tmp != null && tmpLineName1 != null)
                        {
                            tmp.VEHICLE_LOCATION = tmpLineName1.LINE_NAME;
                        }
                        if (!string.IsNullOrEmpty(row["LOCATION_NAME"].ToString()))
                        {
                            tmp.VEHICLE_LOCATION = row["LOCATION_NAME"].ToString();
                        }
                        tmp.LOC_BAY_NUMBER = row["BAY_NO"].ToString();
                        transactionListOfDefectH.Add(tmp);
                    }
                }

            }


            List<plantStockData> transactionListDistinct1 = new List<plantStockData>();
            //transactionListDistinct1 = transactionList.GroupBy(x => x.VIN).Select(y => y.First()).ToList();

            List<plantStockData> zeroDefectList = new List<plantStockData>();

            for (int i = 0; i < transactionListDistinct1.Count; i++)
            {
                List<scanHistory> scanHistoryForLine = new List<scanHistory>();
                scanHistoryForLine = tmpScan.Where(x => x.VIN == transactionListDistinct1[i].VIN && x.PK_ID_PROCESS == "0").ToList();

                List<plantStockData> transactionListDistinct = new List<plantStockData>();
                transactionListDistinct = transactionListOfDefectH.Where(x => x.VIN == transactionListDistinct1[i].VIN).ToList();

                if (scanHistoryForLine.Count > 0)
                {
                    List<plantStockData> zeroDefectList1 = new List<plantStockData>();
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

                            plantStockData newTransaction = new plantStockData();

                            newTransaction.VIN = transactionListDistinct1[i].VIN;
                            newTransaction.BODY_NO = transactionListDistinct1[i].BODY_NO;
                            newTransaction.VEH_SUFFIX = transactionListDistinct1[i].VEH_SUFFIX;
                            newTransaction.VEH_COLOR = transactionListDistinct1[i].VEH_COLOR;
                            newTransaction.VEH_BRAND = transactionListDistinct1[i].VEH_BRAND;
                            newTransaction.QR_CODE_STRING = transactionListDistinct1[i].QR_CODE_STRING;
                            newTransaction.VEH_N0_DATE = transactionListDistinct1[i].VEH_N0_DATE;
                            newTransaction.VEH_UPDATE_ON = transactionListDistinct1[i].VEH_UPDATE_ON;
                            newTransaction.VDEM_KAKU_STATUS = transactionListDistinct1[i].VDEM_KAKU_STATUS;
                            newTransaction.INSPECTED_USER_ID = scanHistoryForLine[j].ScannedBy;
                            newTransaction.INSPECTED_TIME = scanHistoryForLine[j].SCANNED_DATE;
                            newTransaction.INSPECTED_LINE = scanHistoryForLine[j].LineName;
                            newTransaction.VEHICLE_ENTRY_COUNT = transactionListDistinct1[j].VEHICLE_ENTRY_COUNT;
                            newTransaction.VEHICLE_LOCATION = transactionListDistinct1[j].VEHICLE_LOCATION;
                            newTransaction.INSP_DECISSION = "Zero Defect";
                            newTransaction.INSPECTED_DEPT = tmp_user_dept[0].USER_DEPARTMENT_NAME;
                            newTransaction.PLANT_DOK_STATUS = transactionListDistinct1[j].PLANT_DOK_STATUS;
                            newTransaction.PPO_DOK_STATUS = newTransaction.EXPORT_DOK_STATUS=transactionListDistinct1[j].PPO_DOK_STATUS;

                            zeroDefectList.Add(newTransaction);
                        }

                    }
                }
            }
            transactionList.AddRange(zeroDefectList);
            log.Info("Zero Defect assigninbg completed " + DateTime.Now);

            transactionList = transactionList.OrderBy(x => x.VIN).ToList();

            string SqlQuery2 = string.Empty;
            DataTable tmpDefectsForLine1 = new DataTable();
            SqlQuery2 = @"select* into #TMP_R_VEHICLE from VW_R_VEHICLE where
                        CREATED_DATE is not null and GALC_RO_DATE is null  
                        select * into #TMP_R_VEH_PR_SCAN_HIST FROM VW_R_VEH_PR_SCAN_HIST where PK_ID_VEHICLE in (select distinct PK_ID from #TMP_R_VEHICLE)

                        SELECT distinct VEH.VIN,VEH.BODY_NO,VSH.SCANNED_BY,VSH.SCANNED_DATE,
                        LM.LINE_NAME,PM.PROCESS_NAME,DM.USER_DEPARTMENT_NAME,VEH.SUFFIX_CD,VEH.MANUAL_CD,VEH.CREATED_DATE,VEH.GALC_RO_DATE, 
                        VEH.COLOR_CD,VEH.PAINT,VEH.ADM,VEH.TOE,VEH.S_T,VEH.DRUM,VEH.BRAKE,VEH.VEHICLE_ID,VEH.OPT1, 
                        VEH.OPT2,VEH.UPDATE_ON,VEH.KAKU_STATUS,VSH.PK_ID as SCAN_PKID,VSH.PK_ID_VEHICLE,VSH.PK_ID_PROCESS,VSH.VEHICLE_ENTRY, 
                        VSH.ACTION_INITIATED,VSH.LINE_CODE,VSH.PK_ID_LINE,VEH.VEHICLE_INFO_CODE, 
                        FINAL_LINE_SCAN_DTLS.SCANNED_DATE as FINAL_LINE_DATE,FINAL_LINE_SCAN_DTLS.PK_ID_LINE as FINAL_LINE_PK_ID_LINE, 
                        NEXT_SCAN_AFTER_FINAL.SCANNED_DATE as NEXT_LINE_DATE,NEXT_SCAN_AFTER_FINAL.PK_ID_LINE as NEXT_LINE_PK_ID_LINE, 
                        NEXT_SCAN_AFTER_KAKU.SCANNED_DATE as KAKU_LINE_DATE,NEXT_SCAN_AFTER_KAKU.PK_ID_LINE as KAKU_LINE_PK_ID_LINE, 
                        VEHICLE_LOCATION.LINE_CODE as VEHICLE_LOCATION_LINE_CODE, VEHICLE_LOCATION.VEHICLE_ENTRY as VEHICLE_LOCATION_VEHICLE_ENTRY, 
                        VEHICLE_LOCATION.PK_ID_LINE as VEHICLE_LOCATION_PK_ID_LINE,BM.BRAND_NAME,  
                        FINAL_LINE_SCAN_DTLS_EXP.SCANNED_DATE as FINAL_LINE_DATE_EXP,FINAL_LINE_SCAN_DTLS_EXP.PK_ID_LINE as FINAL_LINE_PK_ID_LINE_EXP,
                        NEXT_SCAN_AFTER_FINAL_EXP.SCANNED_DATE as NEXT_LINE_DATE_EXP,NEXT_SCAN_AFTER_FINAL_EXP.PK_ID_LINE as NEXT_LINE_PK_ID_LINE_EXP,
                        NEXT_SCAN_AFTER_KAKU_EXP.SCANNED_DATE as KAKU_LINE_DATE_EXP,NEXT_SCAN_AFTER_KAKU_EXP.PK_ID_LINE as KAKU_LINE_PK_ID_LINE_EXP,
                        VEH.EXPORT_STATUS,VEH.EXPORT_UPDATE,LT.LOCATION_NAME,VEH.BAY_NO,OFFLINE_LINE_SCAN_DTLS.SCANNED_DATE as OFF_SCANNED_DATE  
                        FROM #TMP_R_VEH_PR_SCAN_HIST VSH 
                        left join #TMP_R_VEHICLE VEH on VSH.PK_ID_VEHICLE = VEH.PK_ID  
                        left join TB_M_LINE_MASTER LM on LM.PK_ID = VSH.PK_ID_LINE 
                        left join TB_M_PROCESS_MASTER PM on PM.PK_ID = VSH.PK_ID_PROCESS 
                        left join TB_M_USER_DEPT_MASTER DM on DM.PK_ID = LM.PK_ID_DEPT 
                        left join TB_M_KATASHIKI_MASTER KM1 ON REPLACE(KM1.KATASHIKI_CD, '-', '') = REPLACE(VEH.MODEL_CD, '-', '')
                        left join TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = VEH.SUFFIX_CD  and SM.PK_ID_KATASHIKI = KM1.PK_ID 
                        left join TB_M_BRAND_NAME BM on BM.PK_ID = SM.PK_ID_BRAND_NAME
                        left join TB_M_LOCATION_TYPE LT on VEH.PK_ID_LOCATION = LT.PK_ID
                        
                        /*OUTER APPLY( 
                        SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VEH.PK_ID AND PK_ID_PROCESS = 0  
                        AND PK_ID_LINE = 13 ORDER BY PK_ID ASC 
                        ) 
                        FINAL_LINE_SCAN_DTLS 
                        OUTER APPLY (
                        SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VEH.PK_ID AND 
                        PK_ID_PROCESS = 0 AND PK_ID_LINE = 17 ORDER BY PK_ID ASC
                        )FINAL_LINE_SCAN_DTLS_EXP
                        OUTER APPLY( 
                        SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VEH.PK_ID AND  
                        SCANNED_DATE > FINAL_LINE_SCAN_DTLS.SCANNED_DATE AND PK_ID_LINE <> 13 AND PK_ID_LINE <> 3 ORDER BY PK_ID ASC 
                        ) 
                        NEXT_SCAN_AFTER_FINAL 
                        OUTER APPLY(
                        SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VEH.PK_ID AND 
                        SCANNED_DATE > FINAL_LINE_SCAN_DTLS_EXP.SCANNED_DATE AND PK_ID_LINE <> 17 AND PK_ID_LINE <> 3 ORDER BY PK_ID ASC)
                        NEXT_SCAN_AFTER_FINAL_EXP
                        OUTER APPLY( 
                        SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VEH.PK_ID AND  
                        SCANNED_DATE > NEXT_SCAN_AFTER_FINAL.SCANNED_DATE AND PK_ID_LINE <> 10 AND PK_ID_LINE <> 3 ORDER BY PK_ID ASC 
                        ) 
                        NEXT_SCAN_AFTER_KAKU 
                        OUTER APPLY(
                        SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VEH.PK_ID AND 
                        SCANNED_DATE > NEXT_SCAN_AFTER_FINAL.SCANNED_DATE AND PK_ID_LINE <> 10 AND PK_ID_LINE <> 3 ORDER BY PK_ID ASC)
                        NEXT_SCAN_AFTER_KAKU_EXP
                        OUTER APPLY(
                        SELECT TOP 1 SCANNED_DATE FROM TB_R0_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VEH.PK_ID AND PK_ID_LINE = 12 AND 
                        SCANNED_DATE < FINAL_LINE_SCAN_DTLS.SCANNED_DATE
                        )
                        OFFLINE_LINE_SCAN_DTLS */
                    
                        OUTER APPLY( 
                        SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VEH.PK_ID AND PK_ID_PROCESS = 0  
                        AND PK_ID_LINE =  " + _finalInspectionValue +@" ORDER BY PK_ID ASC 
                        ) 
                        FINAL_LINE_SCAN_DTLS 
                        OUTER APPLY (
                        SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VEH.PK_ID AND 
                        PK_ID_PROCESS = 0 AND PK_ID_LINE = " +_ppoInspectionValue +@" ORDER BY PK_ID ASC
                        )FINAL_LINE_SCAN_DTLS_EXP
                        OUTER APPLY( 
                        SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VEH.PK_ID AND  
                        SCANNED_DATE > FINAL_LINE_SCAN_DTLS.SCANNED_DATE AND PK_ID_LINE <> " +_finalInspectionValue +@" AND PK_ID_LINE <> " +_csInspectionValue +@" ORDER BY PK_ID ASC 
                        ) 
                        NEXT_SCAN_AFTER_FINAL 
                        OUTER APPLY(
                        SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VEH.PK_ID AND 
                        SCANNED_DATE > FINAL_LINE_SCAN_DTLS_EXP.SCANNED_DATE AND PK_ID_LINE <> " +_ppoInspectionValue +@" AND PK_ID_LINE <>  " +_csInspectionValue +@" ORDER BY PK_ID ASC)
                        NEXT_SCAN_AFTER_FINAL_EXP
                        OUTER APPLY( 
                        SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VEH.PK_ID AND  
                        SCANNED_DATE > NEXT_SCAN_AFTER_FINAL.SCANNED_DATE AND PK_ID_LINE <> " +_kakuInspectionValue +@" AND PK_ID_LINE <>  " +_csInspectionValue +@" ORDER BY PK_ID ASC 
                        ) 
                        NEXT_SCAN_AFTER_KAKU 
                        OUTER APPLY(
                        SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VEH.PK_ID AND 
                        SCANNED_DATE > NEXT_SCAN_AFTER_FINAL.SCANNED_DATE AND PK_ID_LINE <> " +_kakuInspectionValue +@" AND PK_ID_LINE <>  " +_csInspectionValue +@" ORDER BY PK_ID ASC)
                        NEXT_SCAN_AFTER_KAKU_EXP
                        OUTER APPLY(
                        SELECT TOP 1 SCANNED_DATE FROM TB_R0_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VEH.PK_ID AND PK_ID_LINE =  " +_repairOfflineId +@" AND 
                        SCANNED_DATE < FINAL_LINE_SCAN_DTLS.SCANNED_DATE
                        )
                        OFFLINE_LINE_SCAN_DTLS

                        OUTER APPLY( 
                        SELECT TOP 1 LINE_CODE, VEHICLE_ENTRY, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VEH.PK_ID 
                        order by SCANNED_DATE desc)VEHICLE_LOCATION 
                        where VSH.ACTION_INITIATED <> 0 order by VIN 

                        DROP TABLE #TMP_R_VEH_PR_SCAN_HIST 

                        DROP TABLE #TMP_R_VEHICLE";


            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery2, ref tmpDefectsForLine1);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            List<plantStockData> tmpList = new List<plantStockData>();
            if (tmpDefectsForLine1.Rows != null && tmpDefectsForLine1.Rows.Count > 0)
            {
                List<plantStockData> tmpLis1 = new List<plantStockData>();
                foreach (DataRow row in tmpDefectsForLine1.Rows)
                {
                    plantStockData tmpkt = new plantStockData();
                    if (!string.IsNullOrEmpty(row["SCANNED_BY"].ToString()) || !string.IsNullOrEmpty(row["SCANNED_DATE"].ToString()))
                    {
                        bool isExpVeh = false;
                        tmpkt.VIN = row["VIN"].ToString();
                        tmpkt.BODY_NO = row["BODY_NO"].ToString();
                        tmpkt.INSPECTED_USER_ID = row["SCANNED_BY"].ToString();
                        if (!string.IsNullOrEmpty(row["SCANNED_DATE"].ToString()))
                        {
                            tmpkt.INSPECTED_TIME = Convert.ToDateTime(row["SCANNED_DATE"]);
                        }
                        tmpkt.INSPECTED_DEPT = row["USER_DEPARTMENT_NAME"].ToString();
                        tmpkt.INSPECTED_LINE = row["LINE_NAME"].ToString();
                        //tmpkt.INSPECTED_PROCESS = row["PROCESS_NAME"].ToString();
                        tmpkt.INSP_DECISSION = "Zero Defect";
                        tmpkt.VEH_SUFFIX = row["MANUAL_CD"].ToString() != "#" && row["MANUAL_CD"] != null ? row["SUFFIX_CD"].ToString() + row["MANUAL_CD"].ToString() : row["SUFFIX_CD"].ToString(); ;
                        if (!string.IsNullOrEmpty(row["CREATED_DATE"].ToString()))
                        {
                            tmpkt.VEH_N0_DATE = Convert.ToDateTime(row["CREATED_DATE"]);
                        }

                        tmpkt.VEH_COLOR = row["COLOR_CD"].ToString();
                        tmpkt.VEH_UPDATE_ON = row["UPDATE_ON"].ToString();
                        tmpkt.VEH_BRAND = row["BRAND_NAME"].ToString();
                        tmpkt.VDEM_KAKU_STATUS = row["KAKU_STATUS"].ToString();
                        if (tmpkt.VDEM_KAKU_STATUS == "True")
                        {
                            tmpkt.VDEM_KAKU_STATUS = "YES";
                        }
                        if (tmpkt.VDEM_KAKU_STATUS == "False")
                        {
                            tmpkt.VDEM_KAKU_STATUS = "NO";
                        }
                        tmpkt.QR_CODE_STRING = row["VEHICLE_INFO_CODE"].ToString();

                        int linecodeForLoc = Convert.ToInt16(row["VEHICLE_LOCATION_PK_ID_LINE"]);
                        TB_M_LINE_MASTER tmpLineName1 = new TB_M_LINE_MASTER();

                        tmpLineName1 = tmpLine.SingleOrDefault(s => s.PK_ID == linecodeForLoc);
                        if (tmpkt != null && tmpLineName1 != null)
                        {
                            tmpkt.VEHICLE_LOCATION = tmpLineName1.LINE_NAME;
                        }
                        if (!string.IsNullOrEmpty(row["LOCATION_NAME"].ToString()))
                        {
                            tmpkt.VEHICLE_LOCATION = row["LOCATION_NAME"].ToString();
                        }

                        tmpkt.LOC_BAY_NUMBER = row["BAY_NO"].ToString();
                        tmpkt.VEHICLE_ENTRY_COUNT = row["VEHICLE_LOCATION_VEHICLE_ENTRY"].ToString();

                        DateTime today = DateTime.Now;
                        if (tmpkt.VEH_N0_DATE != default(DateTime))
                        {
                            DateTime N0Date = tmpkt.VEH_N0_DATE;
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


                        string resultDate = row["FINAL_LINE_DATE"].ToString();
                        string nextScanDate = row["NEXT_LINE_DATE"].ToString();
                        string nextScanLine = row["NEXT_LINE_PK_ID_LINE"].ToString();
                        string kakuScanLine = row["KAKU_LINE_PK_ID_LINE"].ToString();
                        string kakuScanDate = row["KAKU_LINE_DATE"].ToString();


                        //if (!string.IsNullOrEmpty(resultDate) && Convert.ToDateTime(resultDate) >= Convert.ToDateTime(dateFrom) &&
                        //               Convert.ToDateTime(resultDate) <= Convert.ToDateTime(dateTo))
                        //{
                        //    if (!string.IsNullOrEmpty(nextScanDate))
                        //    {
                        //        if (nextScanLine == "10")
                        //        {
                        //            bool? isKakuDone = false;

                        //            if (string.IsNullOrEmpty(kakuScanDate))
                        //            {
                        //                isKakuDone = tmpkt.VDEM_KAKU_STATUS == "YES" ? true : false;
                        //            }
                        //            else
                        //            {
                        //                if (!string.IsNullOrEmpty(tmpkt.VEH_UPDATE_ON))
                        //                {
                        //                    isKakuDone = Convert.ToDateTime(kakuScanDate) > Convert.ToDateTime(tmpkt.VEH_UPDATE_ON)
                        //                && tmpkt.VDEM_KAKU_STATUS == "YES" ? true : false;
                        //                }
                        //            }

                        //            if (isKakuDone == true)
                        //            {
                        //                tmpkt.PLANT_DOK_STATUS = "DOK";
                        //            }
                        //            else
                        //            {
                        //                tmpkt.PLANT_DOK_STATUS = "Not DOK";
                        //            }
                        //        }
                        //        else
                        //        {
                        //            tmpkt.PLANT_DOK_STATUS = "Not DOK";
                        //        }
                        //    }
                        //    else
                        //    {
                        //        tmpkt.PLANT_DOK_STATUS = "Not DOK";
                        //    }
                        //}

                        DateTime? ExportUpdate = null;
                        DateTime? offlineScannedDate = null;

                        if (!string.IsNullOrEmpty(row["EXPORT_UPDATE"].ToString()))
                        {
                            ExportUpdate = Convert.ToDateTime(row["EXPORT_UPDATE"]);
                        }
                        if (!string.IsNullOrEmpty(row["OFF_SCANNED_DATE"].ToString()))
                        {
                            offlineScannedDate = Convert.ToDateTime(row["OFF_SCANNED_DATE"]);
                        }

                        var ExportStatus = row["EXPORT_STATUS"].ToString() == "False" ? false : true;
                        tmpkt.PLANT_DOK_STATUS = "Not DOK";

                        if (offlineScannedDate != null)
                        {
                            tmpkt.PLANT_DOK_STATUS = "Not DOK";
                        }
                        else
                        {

                            if (!string.IsNullOrEmpty(resultDate) && Convert.ToDateTime(resultDate) >= Convert.ToDateTime(dateFrom) &&
                                       Convert.ToDateTime(resultDate) <= Convert.ToDateTime(dateTo))
                            {
                                if (!string.IsNullOrEmpty(nextScanDate))
                                {
                                    if (nextScanLine == Convert.ToString(_kakuInspectionValue) || nextScanLine == Convert.ToString(_ppoInspectionValue))
                                    {
                                        bool? isKakuDone = false;

                                        if (string.IsNullOrEmpty(kakuScanDate))
                                        {
                                            isKakuDone = ExportStatus == true ? true : tmpkt.VDEM_KAKU_STATUS == "YES" ? true : false;
                                        }
                                        else
                                        {
                                            if (ExportUpdate != null)
                                            {
                                                isKakuDone = Convert.ToDateTime(kakuScanDate) > ExportUpdate && ExportStatus == true ? true : false;
                                            }
                                            else if (!string.IsNullOrEmpty(tmpkt.VEH_UPDATE_ON))
                                            {
                                                isKakuDone = Convert.ToDateTime(kakuScanDate) > Convert.ToDateTime(tmpkt.VEH_UPDATE_ON)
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
                        DateTime? resultDateExp = null;
                        DateTime? nextScanDateExp = null;
                        DateTime? kakuScanDateExp = null;
                        string nextScanLineExp = null;
                        //string kakuScanLineExp = null;

                        if (!string.IsNullOrEmpty(row["FINAL_LINE_DATE_EXP"].ToString()))
                        {
                            resultDateExp = Convert.ToDateTime(row["FINAL_LINE_DATE_EXP"]);
                        }
                        if (!string.IsNullOrEmpty(row["NEXT_LINE_DATE_EXP"].ToString()))
                        {
                            nextScanDateExp = Convert.ToDateTime(row["NEXT_LINE_DATE_EXP"]);
                        }
                        if (!string.IsNullOrEmpty(row["NEXT_LINE_PK_ID_LINE_EXP"].ToString()))
                        {
                            nextScanLineExp = row["NEXT_LINE_PK_ID_LINE_EXP"].ToString();
                        }
                        if (!string.IsNullOrEmpty(row["KAKU_LINE_DATE_EXP"].ToString()))
                        {
                            kakuScanDateExp = Convert.ToDateTime(row["KAKU_LINE_DATE_EXP"]);
                        }

                        isExpVeh = Suffixes.Any(x => x == tmpkt.VEH_SUFFIX);

                        if (isExpVeh == true)
                        {
                            tmpkt.EXPORT_DOK_STATUS = tmpkt.PPO_DOK_STATUS = "Not DOK";
                        }

                        if (resultDateExp != null && resultDateExp >= Convert.ToDateTime(dateFrom) &&
                                       resultDateExp <= Convert.ToDateTime(dateTo))
                        {
                            if (nextScanDateExp != null)
                            {
                                if (nextScanLineExp == Convert.ToString(_kakuInspectionValue))
                                {
                                    bool? isKakuDone = false;

                                    if (kakuScanDateExp == null)
                                    {
                                        isKakuDone = tmpkt.VDEM_KAKU_STATUS == "YES" ? true : false;
                                    }
                                    else
                                    {
                                        if (!string.IsNullOrEmpty(tmpkt.VEH_UPDATE_ON))
                                        {
                                            isKakuDone = kakuScanDateExp > Convert.ToDateTime(tmpkt.VEH_UPDATE_ON)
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
                        if (offlineScannedDate != null && isExpVeh == true)
                        {
                            tmpkt.EXPORT_DOK_STATUS = tmpkt.PPO_DOK_STATUS = "Not DOK";
                        }


                        tmpList.Add(tmpkt);
                    }

                }

                log.Info("tmpDefectsForLine1 fetching and assigning completed " + DateTime.Now);


                log.Info("assigning inspected time started " + DateTime.Now);

                List<plantStockData> tmpVehListForZero = new List<plantStockData>();
                tmpVehListForZero = tmpList.GroupBy(x => x.VIN).Select(x => x.FirstOrDefault()).ToList();
                tmpVehListForZero.RemoveAll(x => transactionList.Any(Y => Y.VIN == x.VIN));
                List<plantStockData> tmpZeroDefectList = new List<plantStockData>();
                for (int i = 0; i < tmpVehListForZero.Count; i++)
                {
                    List<plantStockData> tmps = new List<plantStockData>();
                    List<plantStockData> tmps1 = new List<plantStockData>();

                    tmps = tmpList.Where(x => x.VIN == tmpVehListForZero[i].VIN).ToList();
                    tmps1 = tmps.GroupBy(x => x.INSPECTED_LINE).Select(x => x.FirstOrDefault()).ToList();
                    transactionList.AddRange(tmps1);

                }
                log.Info("assigning inspected time completed " + DateTime.Now);

            }

            List<TB_R_TRIAL_VEH_MASTER> tmptrialVehListMaster = new List<TB_R_TRIAL_VEH_MASTER>();
            whereCondition = " Where PK_ID > 0 ";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmptrialVehListMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            HashSet<string> vinNos = new HashSet<string>(tmptrialVehListMaster.Select(x => x.VIN));

            List<plantStockData> transactionListPlantStock = new List<plantStockData>();
            List<plantStockData> transactionListTrialVeh = new List<plantStockData>();

            //transactionListPlantStock = transactionList.Where(x => tmptrialVehListMaster.All(y => y.VIN != x.VIN)).ToList();
            //transactionListTrialVeh = transactionList.Where(x => tmptrialVehListMaster.All(y => y.VIN == x.VIN)).ToList();

            transactionListPlantStock = transactionList.Where(x => !vinNos.Contains(x.VIN)).ToList();
            transactionListTrialVeh = transactionList.Where(x => vinNos.Contains(x.VIN)).ToList();

            transactionListPlantStock = transactionListPlantStock.OrderByDescending(x => Convert.ToDouble(x.VEH_DELAY_IN_DAYS)).ToList();
            transactionListTrialVeh = transactionListTrialVeh.OrderByDescending(x => Convert.ToDouble(x.VEH_DELAY_IN_DAYS)).ToList();

            for (int i = 0; i < transactionListPlantStock.Count; i++)
            {
                scanHistory offlineTmpTime = new scanHistory();
                if (!string.IsNullOrEmpty(transactionListPlantStock[i].UPDATED_DATE))
                {
                    offlineTmpTime = offlineInspectionList.Where(X => X.PK_ID_VEHICLE == transactionListPlantStock[i].VEH_PK_ID && X.SCANNED_DATE > transactionListPlantStock[i].INSPECTED_TIME &&
                                    X.SCANNED_DATE < Convert.ToDateTime(transactionListPlantStock[i].UPDATED_DATE)).FirstOrDefault();
                }

                if (offlineTmpTime != null || transactionListPlantStock[i].DEFECT_REG_LINE == "Offline Inspection")
                {
                    transactionListPlantStock[i].INSPECTION_DPV_TYPE = "Offline DPV";
                }
                if (transactionListPlantStock[i].INSP_DECISSION == "Not a Defect" || transactionListPlantStock[i].INSP_DECISSION == "RE-INSPECTION COMPLETE" ||
                    transactionListPlantStock[i].INSP_DECISSION == "Zero Defect" ||
                       (transactionListPlantStock[i].INSP_DECISSION != "Repair Offline" && transactionListPlantStock[i].IS_REOCCURED == "True"))
                {
                    transactionListPlantStock[i].INSPECTION_DPV_TYPE = "";
                }
            }

            log.Info("method completed " + DateTime.Now);
            op.transaction = transactionListPlantStock;
            op.transactionTrialVeh = transactionListTrialVeh;
            return rc;
        }

    }
}
