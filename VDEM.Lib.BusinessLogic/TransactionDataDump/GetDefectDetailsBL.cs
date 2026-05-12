using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.TransactionDataDump;
using System.Data;
using System.Collections.Generic;
using VDEM.Lib.Interface.DefectDetails;
using System.IO;
using System;

namespace VDEM.Lib.BusinessLogic.TransactionDataDump
{
    public class GetDefectDetailsBL : BusinessLogicBC
    {
        public GetDefectDetailsBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific zone.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing zone data</returns>
        public int GetDefectDetails(ref GetDefectDetailsIP ip, ref GetDefectDetailsOP op)
        {

            DataTable tmpDefectHistory = new DataTable();
            string SqlQueryForShiftTiming = @"select DISTINCT VDH.VEHICLE_ENTRY,VDH.DEFECT_NO,VDH.INSPECTION_CHECK_ITEM,VDH.ABNORMILITY_CONDITION,
                                            CASE DECLARATION_TYPE WHEN 1 THEN AM.AREA_MAIN_NAME WHEN 2 THEN AM1.AREA_MAIN_NAME 
                                            WHEN 3 THEN VDH.VEHICLE_AREA WHEN 4 THEN VDH.VEHICLE_AREA WHEN 7 THEN VDH.VEHICLE_AREA END AS AREA_MAIN,
                                            CONCAT(CHECK_CON.MIN_TOLERANCE_VALUE,'-',CHECK_CON.MAX_TOLERANCE_VALUE,' ',UOM.UOM_NAME) as CHECK_ITEM_STD_CON,
                                            SCS.SPEC_CONDITION AS SPEC_ITEM_STD_CON,VDH.DEFECT_RANK,VDH.DEFECT_RESP_SHOP,VDH.DECLARATION_TYPE,VDH.DEFECT_CATAGORY,
                                            DPM.DEFECT_PRIORITY_NAME,VDH.CREATED_BY,VDH.CREATED_DATE, VDH.INSPECTION_DEPT,LM.LINE_NAME,
                                            PM.PROCESS_NAME,DEFECT_DETAILS1.REINSPECTION_DECISION as OFF_DESCISSION,DEFECT_DETAILS.REPAIRED_BY,
                                            DEFECT_DETAILS.CREATED_BY as DEFECT_D_CREATED_BY,DEFECT_DETAILS.CREATED_DATE as DEFECT_D_CREATED_DATE,
                                            LM1.LINE_NAME as DEFECT_D_LINE,DEFECT_DETAILS.REINSPECTION_COUNT as DEFECT_D_REINSPECTION_COUNT,
                                            DEFECT_DETAILS.REINSPECTION_DECISION as DEFECT_STATUS_D,VDH.IS_CLOSED,DEFECT_DETAILS.REMARKS as Remarks,VEH.VIN,
                                            VDH.ACTUAL_VALUE,VDH.DEFECT_PHOTO_PATH,VEH.CREATED_DATE as VEH_N0_DATE, VEH.GALC_RO_DATE as VEH_R0_DATE,VDH.PK_ID,
                                            VEH.KAKU_STATUS,VEH.BODY_NO,VEH.SUFFIX_CD,VEH.MANUAL_CD,VEH.COLOR_CD,VDH.DEFECT_DESCRIPTION,
                                            DRM.DEFECT_RANK_NAME,DRSM.DEFECT_RESP_SHOP_NAME,DEFCT_D_ACTUAL_VALUE.ACTUAL_VALUE as DEFCT_D_ACTUAL_VALUE,VWH.DEFECT_NO as CON_DEFECT_NO,
                                            DEFCT_D_REMARKS.REMARKS as DEFCT_D_REMARKS,
                                            CASE WHEN VDH.PK_ID_SUBASSEMBLY IS NOT NULL THEN 1 ELSE 0 END AS IsSubAssy,ISNULL(SubAssyDetail.SUB_ASSEMBLY_PART_NUMBER,'') AS SUB_ASSEMBLY_PART_NUMBER,
                                            RQ.STANDARD_CONDITION
                                            from VW_R_VEH_DEFECT_H VDH
                                            left join VW_R_VEHICLE VEH on VEH.PK_ID = VDH.PK_ID_VEHICLE
                                            left join TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = VEH.SUFFIX_CD
                                            left join TB_M_KATASHIKI_MASTER KM on KM.PK_ID = SM.PK_ID_KATASHIKI
                                            left join TB_M_BRAND_NAME BM on BM.PK_ID = SM.PK_ID_BRAND_NAME
                                            left join TB_M_PROCESS_MASTER PM on PM.PK_ID = VDH.PK_ID_PROCESS
                                            left join TB_M_DEFECT_PRIORITY_MASTER DPM on DPM.PK_ID = VDH.PK_ID_DEFECT_PROIRITY
                                            LEFT JOIN TB_M_INSP_CHECKITEM IC ON IC.PK_ID = VDH.PK_ID_CHECKITEM AND DECLARATION_TYPE = 1
                                            LEFT JOIN TB_M_SPEC_CHECKLIST_MASTER SCMM ON SCMM.PK_ID = VDH.PK_ID_CHECKITEM AND DECLARATION_TYPE = 2
                                            LEFT JOIN TB_M_AREA_MAIN AM ON AM.PK_ID = IC.PK_ID_AREA_MAIN
                                            LEFT JOIN TB_M_AREA_MAIN AM1 ON AM1.PK_ID = SCMM.PK_ID_AREA_MAIN
                                            left join TB_M_SPEC_CHECKLIST_MAPPING SCM on VDH.PK_ID_SPEC_CHECK_ITEM_MAP = SCM.PK_ID
                                            left join TB_M_SPEC_CONDITION SCS on SCM.PK_ID_STANDARD_SPEC = SCS.PK_ID
                                            left join TB_M_CHKITEM_GR_ABNORML_CON_MAP CGACM ON CGACM.PK_ID = VDH.PK_ID_CHEKITEM_GR_ABR_CON
                                            LEFT JOIN TB_M_REASON_QHOLD RQ ON VDH.PK_ID_QHOLD_NO = RQ.PK_ID
                                            OUTER APPLY( 
                                            SELECT CONCAT(SUFFIX_CD,'-',ISNULL(COLOR_CD,''),'-',SUB_ASSEMBLY_PART_NUMBER) SUB_ASSEMBLY_PART_NUMBER FROM VW_R_SUBASSEMBLY WHERE PK_ID = VDH.PK_ID_SUBASSEMBLY                                         
                                            ) SubAssyDetail
                                            OUTER APPLY(
                                            SELECT DEFECT_NO FROM VW_R_VEH_DEFECT_H where PK_ID = VDH.PK_ID_DEFECT_REF AND VDH.PK_ID_DEFECT_REF is not null and VDH.PK_ID_DEFECT_REF<>0) VWH
                                            OUTER APPLY(
                                            select * from TB_M_CHKITEM_GR_ABNORML_CON_MAP where 
                                            PK_ID = VDH.PK_ID_CHEKITEM_GR_ABR_CON and IS_QUANTIFY_STANDARD = 1)CHECK_CON
                                            left join TB_M_UOM_MASTER UOM on UOM.PK_ID = CGACM.PK_ID_UOM
                                            OUTER APPLY(
                                            select top 1 PK_ID_VEH_DEFECT,CREATED_BY,CREATED_DATE,PK_ID_LINE,REINSPECTION_DECISION,PK_ID_RESP_SHOP,
                                            REPAIRED_BY,REINSPECTION_COUNT,REMARKS,PK_ID_RANK from VW_R_VEH_DEFECT_D where 
                                            PK_ID_VEH_DEFECT = VDH.PK_ID order by PK_ID desc)DEFECT_DETAILS
                                            OUTER APPLY(
                                            select top 1 ACTUAL_VALUE from VW_R_VEH_DEFECT_D where 
                                            PK_ID_VEH_DEFECT = VDH.PK_ID and ACTUAL_VALUE is not null order by PK_ID desc)DEFCT_D_ACTUAL_VALUE
                                            OUTER APPLY(
                                            select top 1 REMARKS from VW_R_VEH_DEFECT_D where 
                                            PK_ID_VEH_DEFECT = VDH.PK_ID and ACTUAL_VALUE is not null order by PK_ID desc)DEFCT_D_REMARKS
                                            left join TB_M_DEFECT_RANK_MASTER DRM on DRM.PK_ID = DEFECT_DETAILS.PK_ID_RANK
                                            left join TB_M_DEFECT_RESP_MASTER DRSM on DRSM.PK_ID = DEFECT_DETAILS.PK_ID_RESP_SHOP
                                            left join TB_M_LINE_MASTER LM on LM.PK_ID = PM.PK_ID_LINE
                                            OUTER APPLY(
                                            select top 1 REINSPECTION_DECISION, PK_ID, CREATED_BY, CREATED_DATE, PK_ID_RESP_SHOP, PK_ID_LINE
                                            from VW_R_VEH_DEFECT_D where
                                            PK_ID_VEH_DEFECT = VDH.PK_ID and REINSPECTION_DECISION = 'Need Repair')DEFECT_DETAILS1
                                            left join TB_M_LINE_MASTER LM1 on LM1.PK_ID = DEFECT_DETAILS1.PK_ID_LINE
                                            where VDH.DEFECT_NO = '" + ip.defectNo + "'";


            rc = dbc.ExecuteSql(ref errorMessage, SqlQueryForShiftTiming, ref tmpDefectHistory);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<defectHistoryData> defectHistoryDataList = new List<defectHistoryData>();
            if (tmpDefectHistory.Rows != null && tmpDefectHistory.Rows.Count > 0)
            {
                foreach (DataRow row in tmpDefectHistory.Rows)
                {
                    defectHistoryData tmp = new defectHistoryData();

                    tmp.VEHICLE_ENTRY_COUNT = row["VEHICLE_ENTRY"].ToString();
                    tmp.DEFECT_REG_NO = row["DEFECT_NO"].ToString();
                    tmp.INSP_CHECK_ITEM = row["INSPECTION_CHECK_ITEM"].ToString();
                    decimal declarationType = (decimal)row["DECLARATION_TYPE"];
                    if ((declarationType == 3) || (declarationType == 4))
                    {
                        tmp.INSP_CHECK_ITEM = row["DEFECT_DESCRIPTION"].ToString();
                    }
                    tmp.ABNORMAL_CONDITION = row["ABNORMILITY_CONDITION"].ToString();
                    tmp.VEHICLE_AREA = row["AREA_MAIN"].ToString();
                    if (declarationType == 1)
                    {
                        tmp.STANDARD_CONDITION = row["CHECK_ITEM_STD_CON"].ToString();
                        tmp.DEFECT_REGISTRATION_TYPE = "Area Inspection";
                    }
                    if (declarationType == 2)
                    {
                        tmp.STANDARD_CONDITION = row["SPEC_ITEM_STD_CON"].ToString();
                        tmp.DEFECT_REGISTRATION_TYPE = "Spec Inspection";
                    }
                    if (declarationType == 3)
                    {
                        tmp.DEFECT_REGISTRATION_TYPE = "Added Defect";
                    }
                    if (declarationType == 4)
                    {
                        tmp.DEFECT_REGISTRATION_TYPE = "Declared Defect";
                    }
                    if (declarationType == 5)
                    {
                        tmp.DEFECT_REGISTRATION_TYPE = "Pending Area Inspection";
                    }
                    if (declarationType == 6)
                    {
                        tmp.DEFECT_REGISTRATION_TYPE = "Pending Spec Inspection";
                    }
                    if (declarationType == 7)
                    {
                        tmp.DEFECT_REGISTRATION_TYPE = "Qhold_Declaration";
                        tmp.STANDARD_CONDITION = row["STANDARD_CONDITION"].ToString();
                        tmp.INSP_CHECK_ITEM = row["DEFECT_DESCRIPTION"].ToString();
                    }
                    tmp.CURRENT_DEFECT_RANK_STATUS = row["DEFECT_RANK_NAME"].ToString();
                    tmp.DEFECT_RANK_STATUS = row["DEFECT_RANK"].ToString();
                    tmp.CURRENT_DEFECT_RESP_STATUS = row["DEFECT_RESP_SHOP_NAME"].ToString();
                    tmp.DEFECT_RESP_STATUS = row["DEFECT_RESP_SHOP"].ToString();
                    tmp.DEFECT_CATEGORY = row["DEFECT_CATAGORY"].ToString();
                    tmp.DEFECT_PRIORITY = row["DEFECT_PRIORITY_NAME"].ToString();
                    tmp.INSPECTED_USER_ID = row["CREATED_BY"].ToString();
                    if(!string.IsNullOrEmpty(row["CREATED_DATE"].ToString()))
                    {
                        tmp.INSPECTED_TIME = Convert.ToDateTime(row["CREATED_DATE"]);
                    }
                    
                    tmp.INSPECTED_DEPT = row["INSPECTION_DEPT"].ToString();
                    tmp.INSPECTED_LINE = row["LINE_NAME"].ToString();
                    tmp.INSPECTED_PROCESS = row["PROCESS_NAME"].ToString();
                    tmp.STANDARD_RE_INSPECTION = row["OFF_DESCISSION"].ToString();
                    tmp.REPAIRED_BY_STATUS = row["REPAIRED_BY"].ToString();
                    tmp.RE_INSPECTION_TM_NO = row["DEFECT_D_CREATED_BY"].ToString();
                    if(!string.IsNullOrEmpty(row["DEFECT_D_CREATED_DATE"].ToString()))
                    {
                        tmp.RE_INSPECTION_TIME = Convert.ToDateTime(row["DEFECT_D_CREATED_DATE"]);
                    }
                    tmp.RE_INSPECTION_LINE = row["DEFECT_D_LINE"].ToString();
                    tmp.RE_INSPECTION_COUNT = row["DEFECT_D_REINSPECTION_COUNT"].ToString();
                    tmp.INSP_DECISSION = row["DEFECT_STATUS_D"].ToString();
                    tmp.DEFECT_STATUS = row["IS_CLOSED"].ToString();
                    if (tmp.DEFECT_STATUS == "True")
                    {
                        tmp.DEFECT_STATUS = "Closed";
                    }
                    if (tmp.DEFECT_STATUS == "False")
                    {
                        tmp.DEFECT_STATUS = "";
                    }
                    if( !string.IsNullOrEmpty(row["DEFCT_D_REMARKS"].ToString()))
                    {
                        tmp.REMARKS = row["DEFCT_D_REMARKS"].ToString();
                    }
                    else
                    {
                        tmp.REMARKS = row["Remarks"].ToString();
                    }
                    tmp.VIN = row["VIN"].ToString();
                     if( !string.IsNullOrEmpty(row["DEFCT_D_ACTUAL_VALUE"].ToString()))
                    {
                        tmp.ACTUAL_VALUE = row["DEFCT_D_ACTUAL_VALUE"].ToString();
                    }
                     else
                    {
                        tmp.ACTUAL_VALUE = row["ACTUAL_VALUE"].ToString();
                    }
                    tmp.DEFECT_PHOTO_PATH = row["DEFECT_PHOTO_PATH"].ToString();
                    if(!string.IsNullOrEmpty(row["VEH_N0_DATE"].ToString()))
                    {
                        tmp.VEH_N0_DATE = Convert.ToDateTime(row["VEH_N0_DATE"]);
                    }
                    if(!string.IsNullOrEmpty(row["VEH_R0_DATE"].ToString()))
                    {
                        tmp.VEH_R0_DATE = Convert.ToDateTime(row["VEH_R0_DATE"]);
                    }
                    
                    tmp.VDH_PK_ID = row["PK_ID"].ToString();
                    tmp.KAKU_STATUS = row["KAKU_STATUS"].ToString();
                    if (tmp.KAKU_STATUS == "True" && tmp.VEH_R0_DATE != default(DateTime))
                    {
                        //tmp.TIME_TAKEN = (Convert.ToDateTime(tmp.VEH_R0_DATE) - Convert.ToDateTime(tmp.VEH_N0_DATE)).TotalDays.ToString();

                        DateTime N0Date = tmp.VEH_N0_DATE;
                        DateTime R0Date = tmp.VEH_R0_DATE;
                        double ts = (R0Date - N0Date).TotalHours;
                        string roundedValue = Math.Round((ts / 24), 2).ToString();
                        string[] num = roundedValue.Split(".");
                        double decimalNo = Convert.ToDouble(num[num.Length - 1]);
                        if (decimalNo <= 50)
                        {
                            tmp.TIME_TAKEN = num[0];
                        }
                        else
                        {
                            tmp.TIME_TAKEN = num[0] + ".5";

                        }
                    }
                    tmp.BODY_NO = row["BODY_NO"].ToString();
                    tmp.SUFFIX_CODE = row["MANUAL_CD"].ToString() != "#" ? row["SUFFIX_CD"].ToString() + row["MANUAL_CD"].ToString() : row["SUFFIX_CD"].ToString();
                    tmp.COLOR_CODE = row["COLOR_CD"].ToString();
                    tmp.CON_DEFECT_NO = row["CON_DEFECT_NO"].ToString();
                    tmp.IsSubAssy = row["IsSubAssy"].ToString()=="1"?true:false;
                    tmp.SUB_ASSEMBLY_PART_NUMBER = row["SUB_ASSEMBLY_PART_NUMBER"].ToString();
                    string ImageCheck = tmp.DEFECT_PHOTO_PATH;
                    if (!string.IsNullOrEmpty(tmp.DEFECT_PHOTO_PATH))
                    {
                        tmp.IS_IMAGE_PRESENT = File.Exists(ImageCheck).ToString();
                        if(tmp.IS_IMAGE_PRESENT == "True")
                        {
                            op.isImagePresent = false;
                        }
                        if (tmp.IS_IMAGE_PRESENT == "False")
                        {
                            op.isImagePresent = true;
                        }
                    }
                    else
                    {
                        tmp.IS_IMAGE_PRESENT = "False";
                        op.isImagePresent = true;
                    }
                    defectHistoryDataList.Add(tmp);

                }

            }

            DataTable tmpDefectHistoryList = new DataTable();
            //string SqlQueryForDefectHistoryList = @"select VDH.REINSPECTION_DECISION,VDH.CREATED_BY,VDH.CREATED_DATE,VDH.REPAIRED_BY,VDH.ACTUAL_VALUE,
            //                                        VDH.REINSPECTION_COUNT,VDH.REMARKS,DRM.DEFECT_RESP_SHOP_NAME,LM.LINE_NAME from VW_R_VEH_DEFECT_D VDH
            //                                        left join TB_M_DEFECT_RESP_MASTER DRM on DRM.PK_ID = VDH.PK_ID_RESP_SHOP
            //                                        left join TB_M_LINE_MASTER LM on LM.PK_ID = VDH.PK_ID_LINE
            //                                        where VDH.PK_ID_VEH_DEFECT =
            //                                        (select PK_ID,PK_ID_DEFECT_REF from VW_R_VEH_DEFECT_H where DEFECT_NO = '" + ip.defectNo + "')";
            string SqlQueryForDefectHistoryList = @" 
                                                    WITH Table1 AS (
                                                        SELECT PK_ID, PK_ID_DEFECT_REF, PK_ID_DIVISION FROM VW_R_VEH_DEFECT_H
                                                        WHERE  DEFECT_NO = '" + ip.defectNo + @"'
                                                    ),
                                                    Defectdetails AS (
                                                        SELECT PK_ID AS VEH_DEFECT_ID, PK_ID_DIVISION FROM VW_R_VEH_DEFECT_H
                                                        WHERE PK_ID = (SELECT PK_ID_DEFECT_REF FROM Table1)
	                                                    UNION
	                                                    SELECT PK_ID AS VEH_DEFECT_ID, PK_ID_DIVISION FROM Table1   
                                                    )
                                                    select VDH.REINSPECTION_DECISION,VDH.CREATED_BY,VDH.CREATED_DATE,VDH.REPAIRED_BY,VDH.ACTUAL_VALUE,
                                                    VDH.REINSPECTION_COUNT,VDH.REMARKS,DRM.DEFECT_RESP_SHOP_NAME,LM.LINE_NAME,DM.DIVISION_NAME from VW_R_VEH_DEFECT_D VDH
                                                    left join TB_M_DEFECT_RESP_MASTER DRM ON DRM.PK_ID = VDH.PK_ID_RESP_SHOP
                                                    left join TB_M_LINE_MASTER LM ON LM.PK_ID = VDH.PK_ID_LINE
                                                    inner join Defectdetails DD ON DD.VEH_DEFECT_ID = VDH.PK_ID_VEH_DEFECT
                                                    left join TB_M_DIVISION_MASTER DM ON DM.PK_ID = DD.PK_ID_DIVISION
                                                    ORDER BY 
                                                        CASE 
                                                            WHEN VDH.PK_ID_VEH_DEFECT = (SELECT PK_ID_DEFECT_REF FROM Table1) THEN 0
                                                            ELSE 1
                                                        END";

            rc = dbc.ExecuteSql(ref errorMessage, SqlQueryForDefectHistoryList, ref tmpDefectHistoryList);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<defectHistoryDataList> defectHistoryDataDetails = new List<defectHistoryDataList>();
            if (tmpDefectHistoryList.Rows != null && tmpDefectHistoryList.Rows.Count > 0)
            {
                foreach (DataRow row in tmpDefectHistoryList.Rows)
                {
                    defectHistoryDataList tmp = new defectHistoryDataList();
                    tmp.REINSP_DECISION = row["REINSPECTION_DECISION"].ToString();
                    tmp.TM_NO = row["CREATED_BY"].ToString();
                    tmp.TIME = row["CREATED_DATE"].ToString();
                    tmp.DEFECT_RESP = row["DEFECT_RESP_SHOP_NAME"].ToString();
                    tmp.REINSPECTION_LINE = row["LINE_NAME"].ToString();
                    tmp.REPAIR_BY = row["REPAIRED_BY"].ToString();
                    tmp.ACTUAL_VALUE = row["ACTUAL_VALUE"].ToString();
                    tmp.REINSP_COUNT = row["REINSPECTION_COUNT"].ToString();
                    tmp.REMARKS = row["REMARKS"].ToString();
                    tmp.DIVISION_NAME = row["DIVISION_NAME"].ToString();
                    defectHistoryDataDetails.Add(tmp);
                }
            }



            op.defectHistoryData = defectHistoryDataList;
            op.defectHistoryDetail = defectHistoryDataDetails;
            return rc;
        }
    }
}
