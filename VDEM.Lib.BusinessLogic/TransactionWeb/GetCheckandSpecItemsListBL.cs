using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.TransactionWeb;
using System.Collections.Generic;
using System.Linq;
using VDEM.Lib.Database.Enumerators;
using System.Data;
using System.Collections;
using System;
using System.Threading.Tasks;

namespace VDEM.Lib.BusinessLogic.TransactionWeb
{
    public class GetCheckandSpecItemsListBL : BusinessLogicBC
    {
        public GetCheckandSpecItemsListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch CheckandSpecItem master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing CheckandSpecItem master data</returns>
        public int GetCheckandSpecItemsList(ref GetCheckandSpecItemsListIP ip, ref GetCheckandSpecItemsListOP op)
        {
            string suffixcd = ip.suffixPkId;
            #region Applicable schedule ID
            DataTable scheduleData = new DataTable();
            string sqlquery = @"
                                DECLARE @APPLICABLE_SCHEDULE_ID INT;
                                DECLARE @PK_ID_VEHICLE INT=" + ip.PK_ID_VEHICLE + @"
                                DECLARE @PK_ID_PROCESS INT = " + ip.processPkId + @"
                                DECLARE @IMPLEMENTED_DATETIME DATETIME
                                DECLARE @SCANNED_DATETIME DATETIME =GETDATE()
                                DECLARE @MODELID INT
                                DECLARE @IS_COLOR_REQUIRED bit

                                SELECT @IS_COLOR_REQUIRED=ISNULL(LM.IS_COLOR_REQUIRED,0) FROM TB_M_LINE_MASTER LM
                                JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID_LINE= LM.PK_ID
                                WHERE PM.PK_ID = @PK_ID_PROCESS

                                SELECT TOP 1 @APPLICABLE_SCHEDULE_ID = APPLICABLE_SCHEDULE_ID FROM TB_R_VEH_PR_SCAN_HIST
                                WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS AND ISNULL(@APPLICABLE_SCHEDULE_ID,0) <> 0;
                                
                                IF ISNULL(@APPLICABLE_SCHEDULE_ID,0) <> 0
                                BEGIN
                                    SELECT TOP 1 @IMPLEMENTED_DATETIME = CAST(CAST(SCHEDULE_IMPLIMENT_DATE AS DATETIME) + CAST(ISNULL(SCHEDULE_IMPLIMENT_TIME, '00:00:00') AS DATETIME)AS DATETIME) ,@MODELID=PK_ID_MODEL 
                                    FROM TB_M_SCHEDULE
                                    WHERE PK_ID = @APPLICABLE_SCHEDULE_ID AND PK_ID_PROCESS = @PK_ID_PROCESS AND IS_ACTIVE = 1;

                                    DECLARE @EXPIREDDATETIME DATETIME

									SELECT TOP 1 @EXPIREDDATETIME = CAST(CAST(SCHEDULE_IMPLIMENT_DATE AS DATETIME) + CAST(ISNULL(SCHEDULE_IMPLIMENT_TIME, '00:00:00') AS DATETIME)AS DATETIME)
									FROM TB_M_SCHEDULE WHERE PK_ID > @APPLICABLE_SCHEDULE_ID AND PK_ID_PROCESS = @PK_ID_PROCESS AND PK_ID_MODEL=@MODELID AND IS_ACTIVE = 1 AND SCHEDULE_IMPLIMENT_DATE IS NOT NULL
									ORDER BY PK_ID ASC
                                    IF DATEDIFF(DAY, @EXPIREDDATETIME, @SCANNED_DATETIME) >= 64
                                    BEGIN
                                        SELECT TOP 1 @APPLICABLE_SCHEDULE_ID = PK_ID FROM TB_M_SCHEDULE
                                        WHERE PK_ID_PROCESS = @PK_ID_PROCESS AND IS_ACTIVE = 1 AND CAST(SCHEDULE_IMPLIMENT_DATE AS DATE) <= CAST(@SCANNED_DATETIME AS DATE) AND PK_ID_MODEL=@MODELID
                                        ORDER BY SCHEDULE_IMPLIMENT_DATE DESC, PK_ID DESC;
                                     END
	                                SELECT ISNULL(@APPLICABLE_SCHEDULE_ID,0) AS APPLICABLE_SCHEDULE_ID,@IS_COLOR_REQUIRED as IS_COLOR_REQUIRED;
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

	                                SELECT ISNULL(@APPLICABLE_SCHEDULE_ID,0) as APPLICABLE_SCHEDULE_ID,@IS_COLOR_REQUIRED as IS_COLOR_REQUIRED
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
            bool IS_COLOR_REQUIRED = Convert.ToBoolean(scheduleData.Rows[0]["IS_COLOR_REQUIRED"]);
            #endregion

            if (ip.isFromPending == true)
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
                decimal KatPKID = 0;
                if (tmpkat.Count > 0)
                {
                     KatPKID = tmpkat[0].PK_ID;
                }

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
                whereCondition = IS_COLOR_REQUIRED?"where VEHICLE_COLOR_CODE = '" + ip.colorPkId + "' and PK_ID_SUFFIX = " + tmpSuffix.PK_ID:
                        "where VEHICLE_COLOR_CODE = 'NO COLOR' and PK_ID_SUFFIX = " + tmpSuffix.PK_ID;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpColor);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                ip.suffixPkId = tmpSuffix.PK_ID.ToString();
                ip.colorPkId = tmpColor.PK_ID.ToString();
                ip.manualPkId = tmpManual.PK_ID.ToString();
            }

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

            List<TB_M_SPEC_CHECKLIST_MAPPING> tmpSpecItemMap = new List<TB_M_SPEC_CHECKLIST_MAPPING>();
            whereCondition = "where PK_ID_PROCESS = " + ip.processPkId +
                             " and PK_ID_SUFFIX = " + ip.suffixPkId +
                             " and PK_ID_COLOR = " + ip.colorPkId +
                             " and PK_ID_MANUAL = " + ip.manualPkId +
                             " and START_SCHEDULE_PK_ID <=" + scheduleId +
                             " and (END_SCHEDULE_PK_ID is null or END_SCHEDULE_PK_ID>" + scheduleId + ") ";//+ 
                             //" and IS_ACTIVE = 1";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecItemMap);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpSpecItemMap.Count > 0)
            {
                List<TB_M_SPEC_CHECKLIST_MASTER> tmpSpecItem = new List<TB_M_SPEC_CHECKLIST_MASTER>();
                string specValues = string.Join(",", tmpSpecItemMap.Select(b => b.PK_ID_SPEC_CHECK_ITEM).ToArray());
                whereCondition = "where PK_ID in ( " + specValues + " )";

                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecItem);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                List<TB_M_SPEC_CHECKLIST_MAPPING> tempResult = tmpSpecItemMap.OrderBy(x => x.SPEC_CHECK_ITEM_SEQUENCE).ToList();

                foreach (TB_M_SPEC_CHECKLIST_MAPPING item in tempResult)
                {
                    SpecItems specitem = new SpecItems();
                    specitem.pkId = item.PK_ID_SPEC_CHECK_ITEM;
                    specitem.specItemMappkId = item.PK_ID;
                    specitem.specConStdId = item.PK_ID_STANDARD_SPEC;
                    var spec = tmpSpecItem.Single(x => x.PK_ID == item.PK_ID_SPEC_CHECK_ITEM);
                    specitem.specItemName = spec.SPEC_CHECK_ITEM_NAME;
                    specitem.isGalc = spec.GALC_FLAG;
                    specitem.galcCondition = spec.GALC_STD_FIELD;
                    specitem.isGalcMultiple = spec.GALC_IS_MULTIPLE;
                    specitem.isPartScan = spec.PART_SCAN_FLAG;
                    op.specItems.Add(specitem);
                }
                var resultIds = string.Join(",", op.specItems.Where(item => item.isPartScan).Select(item => item.pkId).ToArray());
                List<TB_M_SPEC_CONDITION> tmpSpecCondition = new List<TB_M_SPEC_CONDITION>();
                whereCondition = " Where PK_ID_SPEC_CHECKITEM in ( " + specValues + " )";

                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecCondition);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                op.specConMaster = tmpSpecCondition;

                foreach (TB_M_SPEC_CONDITION item in op.specConMaster)
                {
                    if (!string.IsNullOrWhiteSpace(item.PHOTO_PATH))
                    {
                        System.IO.FileInfo syncFile = new System.IO.FileInfo(item.PHOTO_PATH);

                        if (syncFile.Exists)
                        {
                            byte[] filebyteArr = System.IO.File.ReadAllBytes(item.PHOTO_PATH);
                            item.PHOTO_PATH = Convert.ToBase64String(filebyteArr);
                        }
                    }
                }

                List<TB_M_SPECITEM_FAMILY> tmpSpecFamily = new List<TB_M_SPECITEM_FAMILY>();
                whereCondition = " Where SUFFIX_NAME = '" + ip.sfxManCode + "' and IS_ACTIVE = 1";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecFamily);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                op.specFamilyMaster = tmpSpecFamily;
            }

            List<TB_M_CHECK_ITEM_SFX_PR_MAP> tmpCheckItemMap = new List<TB_M_CHECK_ITEM_SFX_PR_MAP>();
            whereCondition = " where PK_ID_PROCESS = " + ip.processPkId +
                             " and PK_ID_SUFFIX = " + ip.suffixPkId +
                             " and PK_ID_COLOR = " + ip.colorPkId +
                             " and PK_ID_MANUAL = " + ip.manualPkId +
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
                    checkCon.newAreaId = tmpCheckItem.Single(x => x.PK_ID == item.PK_ID_INSP_CHEKITEM).PK_ID_VEHICLE_AREA;
                    op.checkConMaster.Add(checkCon);
                }

                List<TB_M_AREA_MASTER> tmparea = new List<TB_M_AREA_MASTER>();
                string area = string.Join(",", tmpCheckItemMap.Select(b => b.PK_ID_AREA).ToArray().Distinct());
                whereCondition = "where PK_ID in ( " + area + " )";

                rc = dbc.Select(ref errorMessage, whereCondition, ref tmparea);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                List<TB_M_CHECK_ITEM_SFX_PR_MAP> tempResult = tmpCheckItemMap.OrderBy(x => x.INSP_CHECK_ITEM_SEQUENCE).ToList();

                foreach (TB_M_CHECK_ITEM_SFX_PR_MAP item in tempResult)
                {
                    CheckItems checkitem = new CheckItems();
                    checkitem.pkId = item.PK_ID_INSP_CHECK_ITEM;
                    checkitem.areaPkId = item.PK_ID_AREA;
                    checkitem.checkItemName = tmpCheckItem.Single(x => x.PK_ID == item.PK_ID_INSP_CHECK_ITEM).VEHICLE_INSPECTION_CHECK_ITEM;
                    checkitem.checksequence = item.INSP_CHECK_ITEM_SEQUENCE;
                    checkitem.checkPriority = tmpCheckItem.Single(x => x.PK_ID == item.PK_ID_INSP_CHECK_ITEM).PK_ID_DEFECT_PRIORITY;
                    op.checkItems.Add(checkitem);
                }

                var result = tmpCheckItemMap.OrderBy(x => x.AREA_SEQUENCE).ToList().Select(p => p.PK_ID_AREA).Distinct().ToList();

                foreach (decimal item in result)
                {
                    Area areaitem = new Area();
                    areaitem.pkId = item;
                    areaitem.areaName = tmparea.Single(x => x.PK_ID == item).AREA_NAME;
                    areaitem.PHOTO_PATH = tmparea.Single(x => x.PK_ID == item).PHOTO_PATH;
                    op.areaMaster.Add(areaitem);
                }

                foreach (Area item in op.areaMaster)
                {
                    System.IO.FileInfo syncFile = new System.IO.FileInfo(item.PHOTO_PATH);

                    if (syncFile.Exists)
                    {
                        byte[] filebyteArr = System.IO.File.ReadAllBytes(item.PHOTO_PATH);
                        item.PHOTO_PATH = Convert.ToBase64String(filebyteArr);
                    }
                }
            }

            DataTable subassyData = new DataTable();
            string query = @"
                        DECLARE @PK_ID_MODEL INT
                        DECLARE @PK_ID_KATASHIKI INT
                        DECLARE @KATSHIKI_CD VARCHAR(50) = '" + ip.katashikiCd + @"'
                        DECLARE @PK_ID_SUFFIX INT
                        
                        IF @KATSHIKI_CD<>'' AND EXISTS (
                            SELECT 1 FROM TB_M_KATASHIKI_MASTER 
                            WHERE KATASHIKI_CD = REPLACE(@KATSHIKI_CD, '-', ''))
                        BEGIN
                            SELECT @PK_ID_MODEL=PK_ID_MODEL,@PK_ID_KATASHIKI=PK_ID from TB_M_KATASHIKI_MASTER where KATASHIKI_CD = REPLACE(@KATSHIKI_CD,'-','') 
                            SELECT @PK_ID_SUFFIX = PK_ID FROM TB_M_SUFFIX_MASTER Where VEHICLE_SUFFIX_CODE = '" + suffixcd + @"' and PK_ID_MODEL  = @PK_ID_MODEL AND PK_ID_KATASHIKI=@PK_ID_KATASHIKI
                        END
                        ELSE
                        BEGIN
                            SELECT @PK_ID_SUFFIX =PK_ID FROM TB_M_SUFFIX_MASTER WHERE VEHICLE_SUFFIX_CODE = '" + suffixcd + @"'
                        END
                        SELECT DISTINCT PK_ID_SUB_ASSEMBLY from TB_M_SUB_ASSEMBLY_SFX_MAP 
                        Where PK_ID_SUB_ASSEMBLY in (SELECT PK_ID FROM TB_M_SUB_ASSEMBLY_PART_MASTER where IS_ACTIVE=1 AND PK_ID_PROCESS_MASTER =" + ip.processPkId + @"
                        ) and PK_ID_SUFFIX = @PK_ID_SUFFIX";
            rc = dbc.ExecuteSql(ref errorMessage, query, ref subassyData);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnValue = rc;
                op.returnMessage = errorMessage;
                return rc;
            }
            string PK_ID_SUB_ASSY = string.Join(",", subassyData.AsEnumerable().Select(row => row.Field<decimal>("PK_ID_SUB_ASSEMBLY")));

            List<TB_M_SUB_ASSEMBLY_PART_MASTER> tmpsubassypart = new List<TB_M_SUB_ASSEMBLY_PART_MASTER>();
            whereCondition = PK_ID_SUB_ASSY!=""?"WHERE IS_ACTIVE=1 AND PK_ID_PROCESS_MASTER=" + ip.processPkId+" AND PK_ID in ("+ PK_ID_SUB_ASSY +") ORDER BY MARRIAGE_DISPLAY_ORDER ASC":
                "WHERE IS_ACTIVE=1 AND PK_ID_PROCESS_MASTER=" + ip.processPkId + " ORDER BY MARRIAGE_DISPLAY_ORDER ASC";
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
                if(tmpScan.Count > 0)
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
