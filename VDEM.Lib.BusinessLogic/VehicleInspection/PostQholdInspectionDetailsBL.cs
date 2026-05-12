using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.VehicleInspection;
using VDEM.Lib.Database.Enumerators;
using VDEM.Lib.Interface.QHold;

namespace VDEM.Lib.BusinessLogic.VehicleInspection
{
    
    public class PostQholdInspectionDetailsBL : BusinessLogicBC
    {
        public PostQholdInspectionDetailsBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
        /// <summary>
        /// Business logic Save Qhold Inspection Details
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns></returns>
        public int PostQholdInspectionDetails(ref PostQholdInspectionDetailsIP ip, ref PostQholdInspectionDetailsOP op)
        {
            String SqlInsertQueryTemplate = String.Empty;
            String SqlQueryMasterDataTemplate = String.Empty;
            String SqlQueryFamilyDataTemplate = String.Empty;
            String SqlQueryFamilyInsertTemplate = String.Empty;
            String SqlQuery = String.Empty;
            String oTempFilePath = String.Empty;
            List<String> sParamValues = null;
            List<String> QuerLists = new List<String>();
            List<String> TempFilePaths = new List<String>();
            DataSet oDsResults = new DataSet();
            DataTable oDtLineDetails = new DataTable();
            DataTable oDtMasterDetails = new DataTable();
            TB_R_VEHICLE tmpVehicleDetails = new TB_R_VEHICLE();
            DataTable tmpLineDetails = new DataTable();
            TB_M_PROCESS_MASTER tmpProcessDetails = new TB_M_PROCESS_MASTER();
            DataTable tmpProcessDetails1 = new DataTable();
            TB_M_SHIFT_MASTER tmpShiftDetails = new TB_M_SHIFT_MASTER();
            TB_R_VEH_ENTRY_COUNT tmpEntryCount = new TB_R_VEH_ENTRY_COUNT();
            List<TB_R_VEH_DEFECT_H> tmpVehilceDefect = new List<TB_R_VEH_DEFECT_H>();
            List<TB_R_FAMILY_VEH_DEFECT_H> tmpFamVehilceDefect = new List<TB_R_FAMILY_VEH_DEFECT_H>();
            DataTable tmpFamVehilceDefectDt = new DataTable();
            string defectCode = string.Empty;
            List<int> insertedPkIds = new List<int>();
            List<int> PendingAreas = new List<int>();
            List<int> PendingSpecs = new List<int>();
            int pk_id = 0;
            string StandardSpecQR = string.Empty;
            List<SpecificationDetails> Familydefects = new List<SpecificationDetails>();
            List<SpecificationDetails> tmpFamilyDefects = new List<SpecificationDetails>();
            List<TB_R_FAMILY_VEH_DEFECT_H> specFamilyDefects = new List<TB_R_FAMILY_VEH_DEFECT_H>();
            String FamilyInsertQuery = String.Empty;
            #region DataConstruction

            whereCondition = " where KAKU_STATUS = 0 AND VIN = '" + ip.vehicleVIN + "'";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicleDetails);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if (tmpVehicleDetails == null || tmpVehicleDetails.PK_ID == 0)
            {
                op.returnMessage = "Vehicle KAKU completed. No entry possible.";
                op.returnValue = -1;
                return rc;
            }


            whereCondition = $@";
            WITH LatestLine AS (
                SELECT TOP(1) PK_ID_LINE
                FROM TB_R_VEH_PR_SCAN_HIST
                WHERE PK_ID_VEHICLE = {tmpVehicleDetails.PK_ID}
                ORDER BY SCANNED_DATE DESC
            )
            SELECT LM.*
            FROM LatestLine LL
            JOIN TB_M_LINE_MASTER LM ON LL.PK_ID_LINE = LM.PK_ID
           ;";

            rc = dbc.ExecuteSql(ref errorMessage, whereCondition, ref tmpLineDetails);

            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }


            if (!string.IsNullOrEmpty(ip.processCode))
            {
                whereCondition = " where PROCESS_CODE = '" + ip.processCode + "' AND IS_ACTIVE = 1";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpProcessDetails);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
            }
            //if (tmpProcessDetails == null || tmpProcessDetails.PK_ID == 0)
            //{
            //    op.returnMessage = "Invalid process code";
            //    op.returnValue = -1;
            //    return rc;
            //}
            if (tmpProcessDetails.PK_ID == 0 && ip.qHoldInspectionDetails.Count == 0)
            {
                op.returnMessage = "Invalid process code";
                op.returnValue = -1;
                return rc;
            }

            whereCondition = $@";
            WITH LatestLine AS (
                SELECT TOP(1) PK_ID_LINE
                FROM TB_R_VEH_PR_SCAN_HIST
                WHERE PK_ID_VEHICLE = {tmpVehicleDetails.PK_ID}
                ORDER BY SCANNED_DATE DESC
            ),
            LatestProcess AS (
                SELECT TOP(1)  PM.*
                FROM TB_M_PROCESS_MASTER PM
                WHERE PK_ID_LINE = (SELECT PK_ID_LINE FROM LatestLine)
                ORDER BY PK_ID DESC  
            )
            SELECT LP.*
            FROM LatestLine LL
            JOIN TB_M_LINE_MASTER LM ON LL.PK_ID_LINE = LM.PK_ID
            JOIN LatestProcess LP ON LM.PK_ID = LP.PK_ID_LINE;";
            rc = dbc.ExecuteSql(ref errorMessage, whereCondition, ref tmpProcessDetails1);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }


            whereCondition = "  WHERE PK_ID = " + ip.shiftId;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpShiftDetails);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            whereCondition = "  WHERE PK_ID_VEHICLE = " + tmpVehicleDetails.PK_ID + " AND PK_ID_LINE = " + tmpProcessDetails.PK_ID_LINE;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpEntryCount);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if (tmpEntryCount == null || tmpEntryCount.PK_ID == 0)
            {
                tmpEntryCount = new TB_R_VEH_ENTRY_COUNT();
                tmpEntryCount.PK_ID_LINE = tmpProcessDetails.PK_ID_LINE;
                tmpEntryCount.PK_ID_VEHICLE = tmpVehicleDetails.PK_ID;
                tmpEntryCount.ENTRY_COUNT = 0;

                rc = dbc.Save(ref errorMessage, ref tmpEntryCount);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
            }
            if (ip.defectSource == (int)Enumerators.VehicleInspection.DefectSource.Mobile)
            {
                tmpEntryCount.ENTRY_COUNT = tmpEntryCount.ENTRY_COUNT + 1;
            }
            if (tmpEntryCount.ENTRY_COUNT == 0)
            {
                tmpEntryCount.ENTRY_COUNT = 1;
            }

            defectCode = ip.lineCode?.ToUpper() + "-" + tmpShiftDetails.SHIFT_NAME;

            #endregion
            #region Qhold Inspection
            if (ip.qHoldInspectionDetails != null && ip.qHoldInspectionDetails.Count > 0)
            {
                sParamValues = new List<String>();
                SqlQueryMasterDataTemplate = @"
                                           DECLARE @AREA_NAME NVARCHAR(50)
										    DECLARE @SHIFT_NAME NVARCHAR(100)
											DECLARE @AREA_ID NUMERIC(18,0)
											DECLARE @ABNORMAL_CONDITION_NAME NVARCHAR(100)
                                            DECLARE @QHOLD_NO NVARCHAR(100)
                                            DECLARE @DEFECT_DESCRIPTION NVARCHAR(100)
                                            DECLARE @INSPECTION_DEPT NVARCHAR(100)
                                            DECLARE @PHOTO_PATH NVARCHAR(100)
                                            DECLARE @PRIORITY NVARCHAR(100)
                                            DECLARE @CATEGORY NVARCHAR(100)
											DECLARE @SHOP NVARCHAR(100)
											DECLARE @RANK NVARCHAR(100)
											DECLARE @ZONE NVARCHAR(100)
											DECLARE @PK_ID_DEFECT_RANK NUMERIC(18,0)
											DECLARE @PK_ID_DEFECT_PROIRITY NUMERIC(18,0)
											DECLARE @PK_ID_DEFECT_RESP_SHOP NUMERIC(18,0)
											DECLARE @PK_ID_DEFECT_CATAGORY NUMERIC(18,0)
											DECLARE @PK_ID_INSPECTION_DEPT NUMERIC(18,0)
											DECLARE @PK_ID_VEHICLE_ZONE NUMERIC(18,0)
											DECLARE @PK_ID_QHOLD_NO NUMERIC(18,0)

                                            SET @AREA_ID = {0}
                                            SET @PK_ID_QHOLD_NO = {1}
                                           
	                                       SELECT @AREA_NAME = AREA_NAME FROM TB_M_AREA_MASTER WITH (NOLOCK) WHERE PK_ID = @AREA_ID
                                            BEGIN
                                                    SELECT 
                                                        @ABNORMAL_CONDITION_NAME = QC.ABNORMILITY_CONDITION,
                                                        @QHOLD_NO = QC.QHOLD_NO,
                                                        @DEFECT_DESCRIPTION = QC.DEFECT_DESCRIPTION,
                                                        @PHOTO_PATH = QC.DEFECT_IMAGE,
                                                        @SHOP = QC.DEFECT_RESP_SHOP,
														@SHIFT_NAME = QC.SHIFT_NAME,
                                                        @RANK = DRAM.DEFECT_RANK_NAME,
                                                        @PRIORITY = DPM.DEFECT_PRIORITY_NAME,
                                                        @CATEGORY = DCM.DEFECT_CATAGORY_NAME,
                                                        @ZONE = ZM.ZONE_NAME,
                                                        @PK_ID_DEFECT_RANK = TRY_CAST(DRAM.PK_ID AS INT),
                                                        @PK_ID_DEFECT_PROIRITY = TRY_CAST(DPM.PK_ID AS INT),
                                                        @PK_ID_DEFECT_RESP_SHOP = TRY_CAST(DRM.PK_ID AS INT),
                                                        @PK_ID_QHOLD_NO = TRY_CAST(QC.PK_ID AS INT),
                                                        @PK_ID_DEFECT_CATAGORY = TRY_CAST(DCM.PK_ID AS INT),
                                                        @PK_ID_VEHICLE_ZONE = TRY_CAST(ZM.PK_ID AS INT)
                                                    FROM TB_M_REASON_QHOLD QC
                                                     LEFT JOIN TB_M_DEFECT_RESP_MASTER DRM WITH (NOLOCK) ON (QC.DEFECT_RESP_SHOP) = DRM.DEFECT_RESP_SHOP_NAME
                                                    LEFT JOIN TB_M_DEFECT_RANK_MASTER DRAM WITH (NOLOCK) ON TRY_CAST(QC.DEFECT_RANK AS INT) = DRAM.PK_ID
                                                    LEFT JOIN TB_M_DEFECT_PRIORITY_MASTER DPM WITH (NOLOCK) ON TRY_CAST(QC.DEFECT_PROIRITY AS INT) = DPM.PK_ID
                                                    LEFT JOIN TB_M_DEFECT_CATAGORY_MASTER DCM WITH (NOLOCK) ON TRY_CAST(QC.DEFECT_CATAGORY AS INT) = DCM.PK_ID
                                                    LEFT JOIN TB_M_ZONE_MASTER ZM WITH (NOLOCK) ON TRY_CAST(QC.VEHICLE_ZONE AS INT) = ZM.PK_ID
                                                    WHERE TRY_CAST(QC.PK_ID AS INT) = @PK_ID_QHOLD_NO
                                                END



											SELECT ISNULL(@AREA_NAME,'') AREA_NAME,ISNULL(@SHIFT_NAME,'') SHIFT_NAME,ISNULL(@ABNORMAL_CONDITION_NAME,'') ABNORMAL_CONDITION_NAME,ISNULL(@QHOLD_NO,'') QHOLD_NO,ISNULL(@DEFECT_DESCRIPTION,'') DEFECT_DESCRIPTION,ISNULL(@PHOTO_PATH,'') PHOTO_PATH,
											ISNULL(@INSPECTION_DEPT,'') INSPECTION_DEPT,ISNULL(@SHOP,'') SHOP,ISNULL(@RANK,'') RANK,ISNULL(@PRIORITY,'') PRIORITY,ISNULL(@CATEGORY,'') CATEGORY,ISNULL(@ZONE,'') ZONE,
											@PK_ID_DEFECT_RANK PK_ID_DEFECT_RANK,@PK_ID_DEFECT_PROIRITY PK_ID_DEFECT_PROIRITY,@PK_ID_DEFECT_RESP_SHOP PK_ID_DEFECT_RESP_SHOP,@PK_ID_DEFECT_CATAGORY PK_ID_DEFECT_CATAGORY,
											@PK_ID_INSPECTION_DEPT PK_ID_INSPECTION_DEPT,@PK_ID_VEHICLE_ZONE PK_ID_VEHICLE_ZONE,@PK_ID_QHOLD_NO PK_ID_QHOLD_NO";

                SqlInsertQueryTemplate = @"
                                            DECLARE @NEXT_SEQNO NUMERIC(18,0)
                                            DECLARE @DEFECT_NO NVARCHAR(30)
                                            DECLARE @CODE NVARCHAR(30)
											DECLARE @AREA_ID NUMERIC(18,0)
											DECLARE @DECLARATION_TYPE NUMERIC(18,0)
											DECLARE @DEFECT_SOURCE NUMERIC(18,0)
											DECLARE @IS_CLOSED NUMERIC(18,0)
											DECLARE @ACTUAL_VALUE VARCHAR(100)
											DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
                                            DECLARE @PK_ID_PROCESS NUMERIC(18,0)
											DECLARE @SHOP NVARCHAR(100)
											DECLARE @RANK NVARCHAR(100)
											DECLARE @ZONE NVARCHAR(100)
											DECLARE @ABNORMAL_CONDITION_NAME NVARCHAR(100)
                                            DECLARE @QHOLD_NO NVARCHAR(100)
                                            DECLARE @DEFECT_DESCRIPTION NVARCHAR(100)
                                            DECLARE @INSPECTION_DEPT NVARCHAR(100)
                                            DECLARE @PHOTO_PATH NVARCHAR(100)
                                            DECLARE @PRIORITY NVARCHAR(100)
                                            DECLARE @CATEGORY NVARCHAR(100)
                                            DECLARE @ENTRY_COUNT NUMERIC(18,0)
                                            DECLARE @AREA_NAME NVARCHAR(50)
                                            DECLARE @USER_ID VARCHAR(50)
                                            DECLARE @PROCESS_CODE VARCHAR(50)
                                            DECLARE @SL_NO NUMERIC(18,0)
                                            DECLARE @PK_ID_DEFECT_RANK NUMERIC(18,0)
                                            DECLARE @PK_ID_DEFECT_PROIRITY NUMERIC(18,0)
                                            DECLARE @PK_ID_DEFECT_RESP_SHOP NUMERIC(18,0)
                                            DECLARE @PK_ID_DEFECT_CATAGORY NUMERIC(18,0)
                                            DECLARE @PK_ID_INSPECTION_DEPT NUMERIC(18,0)
                                            DECLARE @PK_ID_VEHICLE_ZONE NUMERIC(18,0)
                                            DECLARE @PK_ID_QHOLD_NO NUMERIC(18,0)
                                            DECLARE @IS_PHOTOGRID BIT
                                            DECLARE @TEMP_FILE_PATH VARCHAR(150)

                                            SET @CODE = '{0}'
											SET @AREA_ID = {1}
											SET @DECLARATION_TYPE = {2}
											SET @DEFECT_SOURCE = {3}
											SET @IS_CLOSED = {4}
											SET @ACTUAL_VALUE = '{5}'
											SET @PK_ID_VEHICLE = {6}
                                            SET @PK_ID_PROCESS = {7}
											SET @SHOP = '{8}'
											SET @RANK = '{9}'
											SET @ZONE = '{10}'
											SET @ABNORMAL_CONDITION_NAME = '{11}'
                                            SET @QHOLD_NO = '{12}'
                                            SET @DEFECT_DESCRIPTION = '{30}'
                                            SET @INSPECTION_DEPT = '{13}'
                                            SET @PHOTO_PATH = '{14}'
                                            SET @PRIORITY = '{15}'
                                            SET @CATEGORY = '{16}'
                                            SET @ENTRY_COUNT = {17}
                                            SET @AREA_NAME = '{18}'
                                            SET @USER_ID = '{19}'
                                            SET @PROCESS_CODE = '{20}'
                                            SET @PK_ID_DEFECT_RANK = {21}
                                            SET @PK_ID_DEFECT_PROIRITY = {22}
                                            SET @PK_ID_DEFECT_RESP_SHOP = {23}
                                            SET @PK_ID_DEFECT_CATAGORY = {24}
                                            SET @PK_ID_INSPECTION_DEPT = {25}
                                            SET @PK_ID_VEHICLE_ZONE = {26}
                                            SET @PK_ID_QHOLD_NO = {27}
                                            SET @IS_PHOTOGRID = {28}
                                            SET @TEMP_FILE_PATH = '{29}'
                                            
                                            SELECT @DEFECT_NO = CONCAT(@CODE,'-',FORMAT(DAY(GETDATE()), '00'),FORMAT(MONTH(GETDATE()), '00'),YEAR(GETDATE()))
	                                            
                                            
                                            IF @IS_PHOTOGRID = 1
                                            BEGIN
                                            SET @PHOTO_PATH = CONCAT(@PHOTO_PATH,@DEFECT_NO,'.jpg')
                                            END
                                            INSERT INTO TB_R_VEH_DEFECT_H(
                                            PK_ID_VEHICLE,PK_ID_PROCESS,DEFECT_NO,DECLARATION_TYPE,DEFECT_SOURCE,DEFECT_PROIRITY,DEFECT_CATAGORY,PK_ID_AREA,VEHICLE_AREA,QHOLD_NO,DEFECT_DESCRIPTION,
                                            ABNORMILITY_CONDITION,DEFECT_PHOTO_PATH,DEFECT_RANK,DEFECT_RESP_SHOP,ACTUAL_VALUE,INSPECTION_DEPT,PROCESS_CD,IS_CLOSED,CREATED_BY,CREATED_DATE,VEHICLE_ENTRY,IS_REOCCURED,VEHICLE_ZONE,SL_NO,
                                            PK_ID_DEFECT_RANK,PK_ID_DEFECT_PROIRITY,PK_ID_DEFECT_RESP_SHOP,PK_ID_DEFECT_CATAGORY,PK_ID_INSPECTION_DEPT,PK_ID_VEHICLE_ZONE,PK_ID_QHOLD_NO,TEMP_DEFECT_NO
                                            )
                                            VALUES(@PK_ID_VEHICLE,@PK_ID_PROCESS,@DEFECT_NO,@DECLARATION_TYPE,@DEFECT_SOURCE,@PRIORITY,@CATEGORY,@AREA_ID,@AREA_NAME,
                                            @QHOLD_NO,@DEFECT_DESCRIPTION,@ABNORMAL_CONDITION_NAME,@PHOTO_PATH,@RANK,@SHOP,@ACTUAL_VALUE,@INSPECTION_DEPT,@PROCESS_CODE,@IS_CLOSED,@USER_ID,GETDATE(),@ENTRY_COUNT,0,@ZONE,@SL_NO,
                                            @PK_ID_DEFECT_RANK,@PK_ID_DEFECT_PROIRITY,@PK_ID_DEFECT_RESP_SHOP,@PK_ID_DEFECT_CATAGORY,@PK_ID_INSPECTION_DEPT,@PK_ID_VEHICLE_ZONE,@PK_ID_QHOLD_NO,@DEFECT_NO)
		                                    
                                            SELECT @@IDENTITY PK_ID_DEFECT,@TEMP_FILE_PATH TEMP_PATH,@DECLARATION_TYPE DECLARATION_TYPE";

                //var tepval1 = ip.qHoldInspectionDetails.Where(x => x.isPhotoGrid == true).ToList();
                //var tepval2 = ip.qHoldInspectionDetails.Where(x => x.isPhotoGrid == false).ToList();

                //ip.qHoldInspectionDetails.Clear();
                //if (tepval1.Count() != 0)
                //{
                //    ip.qHoldInspectionDetails.AddRange(tepval1);
                //}
                //if (tepval2.Count() != 0)
                //{
                //    ip.qHoldInspectionDetails.AddRange(tepval2);
                //}

                foreach (QholdDetails oqHold in ip.qHoldInspectionDetails)
                {
                    bool duplicated = true;

                    //if (oqHold.qHoldId == 0)
                    //{
                    //    var defects = tmpVehilceDefect.Where(x => x.PK_ID_QHOLD_NO == 0 && x.PK_ID_AREA == oqHold.areaId && x.DECLARATION_TYPE == 7);

                    //    if (defects == null || defects.Count() == 0)
                    //    {
                    //        duplicated = false;
                    //    }
                    //}
                    //else
                    //{
                    //    if (oqHold.isPhotoGrid == false)
                    //    {
                    //        var defects = tmpVehilceDefect.Where(x => x.PK_ID_QHOLD_NO == oqHold.qHoldId && x.DECLARATION_TYPE == 7);

                    //        if (defects == null || defects.Count() == 0)
                    //        {
                    //            duplicated = false;
                    //        }
                    //    }
                    //    else
                    //    {
                    //        duplicated = false;
                    //    }
                    //}
                    if (duplicated == true)
                    {
                        sParamValues = new List<String>();
                        oDtMasterDetails = new DataTable();

                        if (oqHold.defectImageInByte != null)
                        {
                            Guid guid = Guid.NewGuid();
                            oTempFilePath = ip.defectImagePath + "TempDefect\\" + DateTime.Now.ToString("yyyyMMddHHss") + "_" + guid.ToString("N").Substring(0, 10) + ".jpg";
                            System.IO.File.WriteAllBytes(oTempFilePath, oqHold.defectImageInByte);
                        }

                        sParamValues.Add(oqHold.areaId.ToString());
                        sParamValues.Add(oqHold.qHoldId.ToString());
                        SqlQuery = string.Format(SqlQueryMasterDataTemplate, sParamValues.ToArray());
                        rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref oDtMasterDetails);

                        sParamValues = new List<String>();
                        SqlQuery = String.Empty;

                        int rankId = 0;
                        int priorityId = 0;
                        int shopId = 0;
                        int categoryId = 0;
                        int deptId = 0;
                        int zoneId = 0;

                        int qHoldId = 0;
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_RANK"].ToString(), out rankId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_PROIRITY"].ToString(), out priorityId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_RESP_SHOP"].ToString(), out shopId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_CATAGORY"].ToString(), out categoryId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_INSPECTION_DEPT"].ToString(), out deptId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_VEHICLE_ZONE"].ToString(), out zoneId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_QHOLD_NO"].ToString(), out qHoldId);

                        sParamValues.Add(
                            (tmpLineDetails.Rows[0]["LINE_CODE"]?.ToString().ToUpper() ?? string.Empty) + "-" +
                            (oDtMasterDetails.Rows[0]["SHIFT_NAME"]?.ToString().Replace("'", "''") ?? string.Empty)
                        );

                        sParamValues.Add(oqHold.areaId.ToString());
                        sParamValues.Add(oqHold.declarationType.ToString()); ;
                        sParamValues.Add(ip.defectSource.ToString());
                        sParamValues.Add(oqHold.isClosed.ToString());
                        sParamValues.Add(oqHold.actualValue == null ? string.Empty : oqHold.actualValue.Replace("'", "''"));
                        sParamValues.Add(tmpVehicleDetails.PK_ID.ToString());
                        sParamValues.Add(tmpProcessDetails1.Rows[0]["PK_ID"].ToString());
                        sParamValues.Add(oDtMasterDetails.Rows[0]["SHOP"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["RANK"].ToString().Replace("'", "''"));
                        sParamValues.Add(oqHold.isPhotoGrid ? oqHold.zoneName : oDtMasterDetails.Rows[0]["ZONE"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["ABNORMAL_CONDITION_NAME"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["QHOLD_NO"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["INSPECTION_DEPT"].ToString().Replace("'", "''"));
                        sParamValues.Add(oqHold.isPhotoGrid ? ip.defectImagePath : oDtMasterDetails.Rows[0]["PHOTO_PATH"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["PRIORITY"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["CATEGORY"].ToString().Replace("'", "''"));
                        sParamValues.Add(tmpEntryCount.ENTRY_COUNT.ToString());
                        sParamValues.Add(oDtMasterDetails.Rows[0]["AREA_NAME"].ToString().Replace("'", "''"));
                        sParamValues.Add(ip.userId);
                        sParamValues.Add(tmpProcessDetails1.Rows[0]["PROCESS_CODE"].ToString().Replace("'", "''"));
                        sParamValues.Add(rankId.ToString());
                        sParamValues.Add(priorityId.ToString());
                        sParamValues.Add(shopId.ToString());
                        sParamValues.Add(categoryId.ToString());
                        sParamValues.Add(deptId.ToString());
                        sParamValues.Add(oqHold.isPhotoGrid ? oqHold.zonePkid.ToString() : zoneId.ToString());
                        sParamValues.Add(qHoldId.ToString());
                        sParamValues.Add(oqHold.isPhotoGrid == true ? "1" : "0");
                        sParamValues.Add(oTempFilePath);
                        sParamValues.Add(oDtMasterDetails.Rows[0]["DEFECT_DESCRIPTION"].ToString().Replace("'", "''"));
                        SqlQuery = string.Format(SqlInsertQueryTemplate, sParamValues.ToArray());
                        TempFilePaths.Add(oTempFilePath);

                        QuerLists.Add(SqlQuery);
                        //log.Info("Area defect Query: " + SqlQuery);
                    }
                }
            }
            #endregion

            if (QuerLists.Count > 0)
            {
                rc = dbc.ExecuteSql(ref errorMessage, QuerLists, ref oDsResults);
            }
            if (rc < 0)
            {
                log.Error("Error - Executing: " + errorMessage);
                op.returnValue = rc;
                op.returnMessage = errorMessage;
                return rc;
            }
            string ScanHistoryUpdtQuer = "UPDATE TB_R_VEH_PR_SCAN_HIST SET ACTION_INITIATED = 1 WHERE PK_ID = " + ip.scanHistoryId;

            rc = dbc.ExecuteSql(ref errorMessage, ScanHistoryUpdtQuer);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnValue = rc;
                op.returnMessage = errorMessage;
                return rc;
            }

            if (ip.defectSource == (int)Enumerators.VehicleInspection.DefectSource.WebDeclared && String.IsNullOrEmpty(ip.Inspection_Decision))
            {
                string scanHistoryEntry = @"DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
                                            DECLARE @PK_ID_PROCESS NUMERIC(18,0)
                                            DECLARE @ENTRY_COUNT NUMERIC(18,0)
                                            DECLARE @LINE_CODE VARCHAR(50)
                                            DECLARE @PK_ID_LINE NUMERIC(18,0)
                                            DECLARE @USER_ID VARCHAR(50)

                                            SET @PK_ID_VEHICLE = {0}
                                            SET @PK_ID_PROCESS = {1}
                                            SET @USER_ID = '{2}'
                                            SET @ENTRY_COUNT = {3}
                                            SET @LINE_CODE = '{4}'
                                            SET @PK_ID_LINE = {5}
 
                                            INSERT INTO TB_R_VEH_PR_SCAN_HIST(PK_ID_VEHICLE,PK_ID_PROCESS,SCANNED_DATE,SCANNED_BY,VEHICLE_ENTRY,LINE_CODE,PK_ID_LINE,ACTION_INITIATED)
                                            VALUES(@PK_ID_VEHICLE,@PK_ID_PROCESS,GETDATE(),@USER_ID,@ENTRY_COUNT + 1,@LINE_CODE,@PK_ID_LINE,1)";

                List<string> sParam = new List<string>();
                sParam.Add(tmpVehicleDetails.PK_ID.ToString());
                sParam.Add(tmpProcessDetails.PK_ID.ToString());
                sParam.Add(ip.userId);
                sParam.Add(tmpEntryCount.ENTRY_COUNT.ToString());
                sParam.Add(ip.lineCode);
                sParam.Add(tmpProcessDetails.PK_ID_LINE.ToString());
                scanHistoryEntry = string.Format(scanHistoryEntry, sParam.ToArray());

                rc = dbc.ExecuteSql(ref errorMessage, scanHistoryEntry);
                if (rc < 0)
                {
                    op.returnValue = rc;
                    op.returnMessage = errorMessage;
                    return rc;
                }
            }

            //if (insertedPkIds.Count > 0)
            //{
            //    string InsertedIds = string.Join(",", insertedPkIds);
            //    string abnorIds = string.Join(",", photoGridIds);

            //    string filePathQuery = "UPDATE TB_R_VEH_DEFECT_H SET DEFECT_PHOTO_PATH = CONCAT('" + ip.defectImagePath + "',PK_ID,'.jpg') where DECLARATION_TYPE in (3,4) AND PK_ID IN(" + InsertedIds + ")";

            //    rc = dbc.ExecuteSql(ref errorMessage, filePathQuery);
            //    if (rc < 0)
            //    {
            //        log.Error("Error: Photo path updation" + errorMessage);
            //        op.returnValue = rc;
            //        op.returnMessage = errorMessage;
            //        return rc;
            //    }

            //    if (photoGridIds.Count > 0)
            //    {
            //        string wherCon = "UPDATE TB_R_VEH_DEFECT_H SET DEFECT_PHOTO_PATH = CONCAT('" + ip.defectImagePath + "',PK_ID,'.jpg') where DECLARATION_TYPE in (1) AND PK_ID IN(" + abnorIds + ")";
            //        rc = dbc.ExecuteSql(ref errorMessage, wherCon);
            //        if (rc < 0)
            //        {
            //            log.Error("Error: Photo path updation" + errorMessage);
            //            op.returnValue = rc;
            //            op.returnMessage = errorMessage;
            //            return rc;
            //        }
            //    }

            //    string DefectNoUpdationQuery = @"WITH CTE AS(
            //                                SELECT PK_ID,TEMP_DEFECT_NO,ROW_NUMBER() OVER(PARTITION BY TEMP_DEFECT_NO ORDER BY CREATED_DATE) SLNO FROM VW_R_VEH_DEFECT_H WITH (NOLOCK) WHERE TEMP_DEFECT_NO IS NOT NULL
            //                                )

            //                                UPDATE VDH SET DEFECT_NO = CONCAT(CTE.TEMP_DEFECT_NO,'-',FORMAT(CTE.SLNO, '0000')) FROM CTE
            //                                JOIN TB_R_VEH_DEFECT_H VDH ON VDH.PK_ID = CTE.PK_ID WHERE VDH.PK_ID IN({0})";

            //    sParamValues = new List<string>();
            //    sParamValues.Add(InsertedIds);
            //    DefectNoUpdationQuery = string.Format(DefectNoUpdationQuery, sParamValues.ToArray());

            //    rc = dbc.ExecuteSql(ref errorMessage, DefectNoUpdationQuery);
            //    if (rc < 0)
            //    {
            //        log.Error("Error: Defect No updation " + errorMessage);
            //        op.returnValue = rc;
            //        op.returnMessage = errorMessage;
            //        return rc;
            //    }

            //    string SlNoUpdationQuery = @"WITH CTE AS(
            //                                SELECT PK_ID_VEHICLE,PK_ID,ROW_NUMBER() OVER(PARTITION BY PK_ID_VEHICLE ORDER BY CREATED_DATE) SLNO FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) WHERE PK_ID_VEHICLE = {0} AND DEFECT_NO IS NOT NULL
            //                                )
            //                                UPDATE VDH SET SL_NO = CTE.SLNO FROM CTE
            //                                JOIN TB_R_VEH_DEFECT_H VDH ON VDH.PK_ID = CTE.PK_ID WHERE VDH.PK_ID IN({1}) AND VDH.DEFECT_NO IS NOT NULL";

            //    sParamValues = new List<string>();
            //    sParamValues.Add(tmpVehicleDetails.PK_ID.ToString());
            //    sParamValues.Add(InsertedIds);
            //    SlNoUpdationQuery = string.Format(SlNoUpdationQuery, sParamValues.ToArray());

            //    rc = dbc.ExecuteSql(ref errorMessage, SlNoUpdationQuery);
            //    if (rc < 0)
            //    {
            //        log.Error("Error: SlNo Updation " + errorMessage);
            //        op.returnValue = rc;
            //        op.returnMessage = errorMessage;
            //        return rc;
            //    }
            //}

            return rc;
        }
    }
}
