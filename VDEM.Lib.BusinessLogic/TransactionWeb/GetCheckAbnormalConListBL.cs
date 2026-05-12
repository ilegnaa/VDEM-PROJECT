using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.TransactionWeb;
using System.Collections.Generic;
using System.Linq;
using VDEM.Lib.Database.Enumerators;
using System.Data;
using System.Collections;
using System;

namespace VDEM.Lib.BusinessLogic.TransactionWeb
{
    public class GetCheckAbnormalConListBL : BusinessLogicBC
    {
        public GetCheckAbnormalConListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch CheckAbnormal Condition data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing CheckAbnormal Condition Items data</returns>
        public int GetCheckAbnormalConList(ref GetCheckAbnormalConListIP ip, ref GetCheckAbnormalConListOP op)
        {
            List<VW_R_VEHICLE> vehicleKat = new List<VW_R_VEHICLE>();
            whereCondition = "where PK_ID=" + ip.PK_ID_VEHICLE;
            rc = dbc.Select(ref errorMessage, whereCondition, ref vehicleKat);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            var Kat = vehicleKat[0].MODEL_CD;
            if (Kat.Contains("-"))
            {
                Kat = Kat.Replace("-", "");
            }

            List<TB_M_KATASHIKI_MASTER> tmpkat = new List<TB_M_KATASHIKI_MASTER>();
            whereCondition = "where KATASHIKI_CD='" + Kat + "'";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpkat);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            decimal KatPKID = tmpkat[0].PK_ID;

            TB_M_SUFFIX_MASTER tmpSuffix = new TB_M_SUFFIX_MASTER();
            if (Kat != "")
            {
                whereCondition = " Where VEHICLE_SUFFIX_CODE = '" + ip.suffixPkId + "' AND PK_ID_KATASHIKI = " + KatPKID;
            }
            else
            {
                whereCondition = " Where VEHICLE_SUFFIX_CODE = '" + ip.suffixPkId + "'";
            }
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSuffix);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            //TB_M_SUFFIX_MASTER tmpSuffix = new TB_M_SUFFIX_MASTER();
            //whereCondition = "where VEHICLE_SUFFIX_CODE = '" + ip.suffixPkId + "'";
            //rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSuffix);
            //if (rc < 0)
            //{
            //    log.Error("Error: " + errorMessage);
            //    op.returnMessage = errorMessage;
            //    op.returnValue = rc;
            //    return rc;
            //}

            TB_M_MANUAL_SFX_MAP tmpManual = new TB_M_MANUAL_SFX_MAP();
            whereCondition = " Where VEHICLE_MANUAL_CODE = '" + ip.manualPkId + "' and PK_ID_SUFFIX = " + tmpSuffix.PK_ID;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpManual);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            TB_M_MODEL_COLOR tmpColor = new TB_M_MODEL_COLOR();
            whereCondition = "where VEHICLE_COLOR_CODE = '" + ip.colorPkId + "' and PK_ID_SUFFIX = " + tmpSuffix.PK_ID;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpColor);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            #region Applicable schedule ID
            DataTable scheduleData = new DataTable();
            string sqlquery = @"
                                DECLARE @APPLICABLE_SCHEDULE_ID INT;
                                DECLARE @PK_ID_VEHICLE INT=" + ip.PK_ID_VEHICLE + @"
                                DECLARE @PK_ID_PROCESS INT = " + ip.processPkId + @"
                                DECLARE @IMPLEMENTED_DATETIME DATETIME
                                DECLARE @SCANNED_DATETIME DATETIME =GETDATE()
                                DECLARE @MODELID INT

                                SELECT TOP 1 @APPLICABLE_SCHEDULE_ID = APPLICABLE_SCHEDULE_ID FROM TB_R_VEH_PR_SCAN_HIST
                                WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS AND ISNULL(@APPLICABLE_SCHEDULE_ID,0) <> 0;

                                IF ISNULL(@APPLICABLE_SCHEDULE_ID,0) <> 0 
                                BEGIN
                                    SELECT TOP 1 @IMPLEMENTED_DATETIME = CAST(CAST(SCHEDULE_IMPLIMENT_DATE AS DATETIME) + CAST(ISNULL(SCHEDULE_IMPLIMENT_TIME, '00:00:00') AS DATETIME)AS DATETIME),
                                    @MODELID=PK_ID_MODEL FROM TB_M_SCHEDULE  WITH (NOLOCK)
                                    WHERE PK_ID = @APPLICABLE_SCHEDULE_ID AND PK_ID_PROCESS = @PK_ID_PROCESS AND IS_ACTIVE = 1 ;
                                    DECLARE @EXPIREDDATETIME DATETIME

									SELECT TOP 1 @EXPIREDDATETIME = CAST(CAST(SCHEDULE_IMPLIMENT_DATE AS DATETIME) + CAST(ISNULL(SCHEDULE_IMPLIMENT_TIME, '00:00:00') AS DATETIME)AS DATETIME)
									FROM TB_M_SCHEDULE WHERE PK_ID > @APPLICABLE_SCHEDULE_ID AND PK_ID_PROCESS = @PK_ID_PROCESS AND PK_ID_MODEL=@MODELID AND IS_ACTIVE = 1 AND SCHEDULE_IMPLIMENT_DATE IS NOT NULL
									ORDER BY PK_ID ASC
                                    IF DATEDIFF(DAY, @EXPIREDDATETIME, @SCANNED_DATETIME) >= 64
                                    BEGIN
                                        SELECT TOP 1 @APPLICABLE_SCHEDULE_ID = PK_ID FROM TB_M_SCHEDULE
                                        WHERE PK_ID_PROCESS = @PK_ID_PROCESS AND IS_ACTIVE = 1 AND PK_ID_MODEL=@MODELID AND CAST(SCHEDULE_IMPLIMENT_DATE AS DATE) <= CAST(@SCANNED_DATETIME AS DATE)
                                        ORDER BY SCHEDULE_IMPLIMENT_DATE DESC, PK_ID DESC;
                                     END
	                                SELECT ISNULL(@APPLICABLE_SCHEDULE_ID,0) AS APPLICABLE_SCHEDULE_ID;
                                END
                                ELSE
                                BEGIN
	                                SELECT TOP 1 @MODELID = CASE WHEN ISNULL(V.MODEL_CD, '') <> '' THEN 
                                                    (SELECT TOP 1 PK_ID_MODEL FROM TB_M_KATASHIKI_MASTER WHERE KATASHIKI_CD = REPLACE(V.MODEL_CD, '-', ''))
                                                ELSE 
                                                    (SELECT TOP 1 PK_ID_MODEL FROM TB_M_SUFFIX_MASTER WHERE VEHICLE_SUFFIX_CODE = V.SUFFIX_CD)
                                            END
                                    FROM TB_R_VEHICLE V
                                    WHERE PK_ID = @PK_ID_VEHICLE
  
	                                SELECT TOP 1 @APPLICABLE_SCHEDULE_ID = PK_ID FROM TB_M_SCHEDULE
                                    WHERE IS_ACTIVE = 1 AND PK_ID_PROCESS=@PK_ID_PROCESS AND PK_ID_MODEL=@MODELID
                                        AND (
                                            (SCHEDULE_IMPLIMENT_TIME IS NOT NULL AND @SCANNED_DATETIME >= CAST(SCHEDULE_IMPLIMENT_DATE AS DATETIME) + CAST(SCHEDULE_IMPLIMENT_TIME AS DATETIME))
                                            OR
                                            (SCHEDULE_IMPLIMENT_TIME IS NULL AND @PK_ID_VEHICLE>= ISNULL(PK_ID_VEHICLE, PK_ID_SUBASSY))
                                        )
                                    ORDER BY SCHEDULE_IMPLIMENT_DATE DESC, PK_ID DESC;

	                                SELECT ISNULL(@APPLICABLE_SCHEDULE_ID,0) as APPLICABLE_SCHEDULE_ID
                                END
                               ";
            rc = dbc.ExecuteSql(ref errorMessage, sqlquery, ref scheduleData);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            int scheduleId = Convert.ToInt32(scheduleData.Rows[0]["APPLICABLE_SCHEDULE_ID"]);
            #endregion

            TB_M_SCHEDULE tmpSchedule = new TB_M_SCHEDULE();
            whereCondition = "where PK_ID = " + scheduleId;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSchedule);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.applicableSchedule = tmpSchedule;

            List<TB_M_CHECK_ITEM_SFX_PR_MAP> tmpCheckItemMap = new List<TB_M_CHECK_ITEM_SFX_PR_MAP>();
            whereCondition = "where PK_ID_PROCESS = " + ip.processPkId +
                             " and PK_ID_SUFFIX = " + tmpSuffix.PK_ID +
                             " and PK_ID_COLOR = " + tmpColor.PK_ID +
                             " and PK_ID_MANUAL = " + tmpManual.PK_ID +
                             " and PK_ID_AREA = " + ip.areaPkId +
                             " and START_SCHEDULE_PK_ID <=" + scheduleId +
                             " and (END_SCHEDULE_PK_ID is null or END_SCHEDULE_PK_ID>" + scheduleId + ") ";//+
                             //" and IS_ACTIVE = 1";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCheckItemMap);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpCheckItemMap.Count > 0)
            {
                List<TB_M_INSP_CHECKITEM> tmpCheckItem = new List<TB_M_INSP_CHECKITEM>();
                string inspValues = string.Join(",", tmpCheckItemMap.Select(b => b.PK_ID_INSP_CHECK_ITEM).ToArray());
                whereCondition = "where PK_ID in ( " + inspValues + " )";
                
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCheckItem);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                List<TB_M_CHKITEM_GR_ABNORML_CON_MAP> tmpAbnoraml = new List<TB_M_CHKITEM_GR_ABNORML_CON_MAP>();
                whereCondition = "where PK_ID_INSP_CHEKITEM in ( " + inspValues + " ) and IS_ACTIVE = 1";
                
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpAbnoraml);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                List<TB_M_ABNORMAL_CONDITION> tmpCondition = new List<TB_M_ABNORMAL_CONDITION>();
                string conValues = string.Join(",", tmpAbnoraml.Select(b => b.PK_ID_ABNORMAL_CONDITION).ToArray());
                whereCondition = "where PK_ID in ( " + conValues + " )";
                
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCondition);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                foreach (TB_M_CHKITEM_GR_ABNORML_CON_MAP item in tmpAbnoraml)
                {
                    CheckItemsConditions checkCon = new CheckItemsConditions();
                    checkCon.AbnormalpkId = item.PK_ID;
                    checkCon.isStandardQty = item.IS_QUANTIFY_STANDARD;
                    checkCon.checkItempkId = item.PK_ID_INSP_CHEKITEM;
                    checkCon.minvalue = item.MIN_TOLERANCE_VALUE;
                    checkCon.maxvalue = item.MAX_TOLERANCE_VALUE;
                    checkCon.displayOrder = item.DISPLAY_SEQUENCE;
                    checkCon.condPkId = tmpCondition.Single(x => x.PK_ID == item.PK_ID_ABNORMAL_CONDITION).PK_ID;
                    checkCon.condName = tmpCondition.Single(x => x.PK_ID == item.PK_ID_ABNORMAL_CONDITION).ABNORMAL_CONDITION_NAME;
                    op.checkConMaster.Add(checkCon);
                }


                List<TB_M_CHECK_ITEM_SFX_PR_MAP> tempResult = tmpCheckItemMap.OrderBy(x => x.INSP_CHECK_ITEM_SEQUENCE).ToList();

                foreach (TB_M_CHECK_ITEM_SFX_PR_MAP item in tempResult)
                {
                    CheckItems checkitem = new CheckItems();
                    checkitem.pkId = item.PK_ID_INSP_CHECK_ITEM;
                    checkitem.areaPkId = item.PK_ID_AREA;
                    checkitem.checkItemName = tmpCheckItem.Single(x => x.PK_ID == item.PK_ID_INSP_CHECK_ITEM).VEHICLE_INSPECTION_CHECK_ITEM;
                    checkitem.checkPriority = tmpCheckItem.Single(x => x.PK_ID == item.PK_ID_INSP_CHECK_ITEM).PK_ID_DEFECT_PRIORITY;
                    op.checkItems.Add(checkitem);
                }     
            }
            List<TB_M_SUB_ASSEMBLY_PART_MASTER> tmpsubassypart = new List<TB_M_SUB_ASSEMBLY_PART_MASTER>();
            whereCondition = "WHERE IS_ACTIVE=1 AND PK_ID_PROCESS_MASTER=" + ip.processPkId + " ORDER BY MARRIAGE_DISPLAY_ORDER ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpsubassypart);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if (tmpsubassypart.Count > 0)
            {
                List<TB_R_VEH_PR_SCAN_HIST> tmpScan = new List<TB_R_VEH_PR_SCAN_HIST>();
                whereCondition = "Where PK_ID_VEHICLE=" + ip.PK_ID_VEHICLE + " AND PK_ID_PROCESS=" + ip.processPkId;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpScan);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                if (tmpScan.Count > 0)
                {
                    decimal ACTION = tmpScan.OrderByDescending(x => x.SCANNED_DATE).FirstOrDefault()?.ACTION_INITIATED ?? 0;
                    if (ACTION == 1)
                    {
                        List<TB_R_VEH_DEFECT_H> tmpdefect = new List<TB_R_VEH_DEFECT_H>();
                        whereCondition = "Where DECLARATION_TYPE in (9,11) AND PK_ID_VEHICLE=" + ip.PK_ID_VEHICLE + " AND PK_ID_PROCESS=" + ip.processPkId;
                        if (rc < 0)
                        {
                            log.Error("Error: " + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                        List<decimal> marriageOpenDefects = tmpdefect.Where(x => x.IS_CLOSED == false).Select(x => x.PK_ID_SUB_ASSY_PART).Distinct().ToList();
                        tmpsubassypart = tmpsubassypart.Where(x => marriageOpenDefects.Contains(x.PK_ID)).ToList();
                    }
                }
                foreach (var item in tmpsubassypart)
                {
                    string filePath = item.PHOTO_PATH;
                    if (System.IO.File.Exists(filePath))
                    {
                        byte[] fileBytes = System.IO.File.ReadAllBytes(filePath);
                        item.PHOTO_PATH = Convert.ToBase64String(fileBytes);
                    }
                }
                op.SubAssyPartDetails = tmpsubassypart;
            }


            return rc;
        }
    }
}
