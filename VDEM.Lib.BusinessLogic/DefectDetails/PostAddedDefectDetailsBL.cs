using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.VehicleInspection;
using VDEM.Lib.Database;
using VDEM.Lib.Database.Enumerators;
using VDEM.Lib.Interface.DefectDetails;
using VDEM.Lib.Interface.VehicleInspection;


namespace VDEM.Lib.BusinessLogic.DefectDetails
{
    public class PostAddedDefectDetailsBL : BusinessLogicBC
    {
        public PostAddedDefectDetailsBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
        /// <summary>
        /// Business logic to save defect details
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns></returns>
        
        public int PostAddedDefectDetailsOld(ref PostAddedDefectDetailsIP ip, ref PostAddedDefectDetailsOP op)
        {
            String SqlQueryTemplate = String.Empty;
            String SqlQuery = String.Empty;
            String oTempFilePath = String.Empty;
            List<String> sParamValues = null;
            List<String> QuerLists = new List<String>();
            List<String> TempFilePaths = new List<String>();
            DataTable oDtLineDetails = new DataTable();
            TB_R_VEHICLE tmpVehicleDetails = new TB_R_VEHICLE();
            TB_M_PROCESS_MASTER tmpProcessDetails = new TB_M_PROCESS_MASTER();
            TB_M_SHIFT_MASTER tmpShiftDetails = new TB_M_SHIFT_MASTER();
            TB_M_DEFECT_SEQUENCE tmpDefectSequence = new TB_M_DEFECT_SEQUENCE();
            string defectCode = string.Empty;

            if (!string.IsNullOrEmpty(ip.lineCode) && ip.lineCode.Length > 2)
            {
                SqlQuery = @"SELECT IS_MULTILINE FROM TB_M_LINE_MASTER WHERE LINE_CODE = '{0}'";

                List<string> sParams = new List<string>();
                sParams.Add(ip.lineCode.Substring(0, 2)?.ToUpper());
                SqlQuery = string.Format(SqlQuery, sParams.ToArray());

                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref oDtLineDetails);
                if (oDtLineDetails != null && oDtLineDetails.Rows.Count > 0)
                {
                    bool isMultiLine = false;
                    bool.TryParse(oDtLineDetails.Rows[0]["IS_MULTILINE"].ToString(), out isMultiLine);
                    if (isMultiLine == false)
                    {
                        ip.lineCode = ip.lineCode.Substring(0, 2)?.ToUpper();
                    }
                }
            }

            DataSet oDsDefectNo = new DataSet();

            SqlQueryTemplate = @"
                              DECLARE @NEXT_SEQNO NUMERIC(18,0)
                                DECLARE @DEFECT_NO NVARCHAR(30)
                                DECLARE @CODE NVARCHAR(30)
                                DECLARE @SHIFT NVARCHAR(30)
                                DECLARE @SHOP NVARCHAR(30)
                                DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
                                DECLARE @PK_ID_PROCESS NUMERIC(18,0)
                                DECLARE @AREA_NAME NVARCHAR(50)
                                DECLARE @DEFECT_RANK NVARCHAR(50)
                                DECLARE @SHOP_NAME NVARCHAR(50)
                                DECLARE @CATEGORY_NAME NVARCHAR(50)
                                DECLARE @PK_ID_LINE NUMERIC(18,0)
                                DECLARE @ENTRY_COUNT NUMERIC(18,0)

								DECLARE @USER_ID VARCHAR(50)
								DECLARE @VEHICLE_VIN VARCHAR(50)
								DECLARE @PROCESS_CODE VARCHAR(50)
								DECLARE @SHIFT_ID NUMERIC(18,0)
								DECLARE @DECLARATION_TYPE NUMERIC(18,0)
								DECLARE @DEFECT_SOURCE NUMERIC(18,0)
								DECLARE @SHOP_ID NUMERIC(18,0)
								DECLARE @CATEGORY_ID NUMERIC(18,0)
								DECLARE @AREA_ID NUMERIC(18,0)
								DECLARE @RANK_ID NUMERIC(18,0)
								DECLARE @DEFECT_DESCRIPTION VARCHAR(150)
								DECLARE @IS_CLOSED NUMERIC(18,0)
								DECLARE @DEFECT_IMAGEPATH VARCHAR(150)
								DECLARE @TEMP_FILE_PATH VARCHAR(150)
								DECLARE @LINE_CODE VARCHAR(150)

								SET @USER_ID = '{0}'
								SET @VEHICLE_VIN = '{1}'
								SET @PROCESS_CODE = '{2}'
								SET @SHIFT_ID = {3}
								SET @DECLARATION_TYPE = {4}
								SET @DEFECT_SOURCE = {5}
								SET @SHOP_ID = {6}
								SET @CATEGORY_ID = {7}
								SET @AREA_ID = {8}
								SET @RANK_ID = {9}
								SET @DEFECT_DESCRIPTION = '{10}'
								SET @IS_CLOSED = {11}
								SET @DEFECT_IMAGEPATH = '{12}'
								SET @TEMP_FILE_PATH = '{13}'
								SET @LINE_CODE = '{14}'

                                SELECT @PK_ID_PROCESS = PK_ID,@PK_ID_LINE = PK_ID_LINE FROM TB_M_PROCESS_MASTER WITH (NOLOCK)
								WHERE PROCESS_CODE = @PROCESS_CODE AND IS_ACTIVE = 1

                                SELECT @SHIFT = SHIFT_NAME FROM TB_M_SHIFT_MASTER WITH (NOLOCK) WHERE PK_ID = @SHIFT_ID AND IS_ACTIVE = 1

                                SET @CODE = CONCAT(@LINE_CODE,'-',@SHIFT)
 
                                IF NOT EXISTS(SELECT 1 FROM TB_M_DEFECT_SEQUENCE WITH (NOLOCK) WHERE DEFECT_NO = @CODE)
                                BEGIN
									INSERT INTO TB_M_DEFECT_SEQUENCE(DEFECT_NO,DEFECT_DATE,SEQ_NO) VALUES(@CODE,GETDATE(),0)
								END

	                            IF NOT EXISTS(SELECT 1 FROM TB_M_DEFECT_SEQUENCE WITH (NOLOCK) WHERE DEFECT_NO = @CODE AND CAST(DEFECT_DATE AS DATE) = CAST(GETDATE() AS DATE))
	                            BEGIN
		                                UPDATE TB_M_DEFECT_SEQUENCE SET SEQ_NO = 0,DEFECT_DATE = GETDATE() WHERE DEFECT_NO = @CODE
	                            END

	                            SELECT @NEXT_SEQNO = SEQ_NO + 1 FROM TB_M_DEFECT_SEQUENCE WITH (NOLOCK) WHERE DEFECT_NO = @CODE AND CAST(DEFECT_DATE AS DATE) = CAST(GETDATE() AS DATE)
	                            SELECT @DEFECT_NO = CONCAT(@CODE,'-',FORMAT(DAY(GETDATE()), '00'),FORMAT(MONTH(GETDATE()), '00'),YEAR(GETDATE()),'-',FORMAT(@NEXT_SEQNO, '0000'))

	                            SELECT @PK_ID_VEHICLE = PK_ID FROM TB_R_VEHICLE WITH (NOLOCK) WHERE VIN = @VEHICLE_VIN
	                            SELECT @AREA_NAME = AREA_MAIN_NAME FROM TB_M_AREA_MAIN WITH (NOLOCK) WHERE IS_ACTIVE = 1 AND PK_ID = @AREA_ID
	                            SELECT @DEFECT_RANK = DEFECT_RANK_NAME FROM TB_M_DEFECT_RANK_MASTER WITH (NOLOCK) WHERE IS_ACTIVE = 1 AND PK_ID = @RANK_ID
	                            SELECT @SHOP_NAME = DEFECT_RESP_SHOP_NAME FROM TB_M_DEFECT_RESP_MASTER WITH (NOLOCK) WHERE IS_ACTIVE = 1 AND PK_ID = @SHOP_ID
	                            SELECT @CATEGORY_NAME = DEFECT_CATAGORY_NAME FROM TB_M_DEFECT_CATAGORY_MASTER WITH (NOLOCK) WHERE IS_ACTIVE = 1 AND PK_ID = @CATEGORY_ID
	                            SELECT @ENTRY_COUNT = ENTRY_COUNT FROM TB_R_VEH_ENTRY_COUNT WITH (NOLOCK) WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_LINE = @PK_ID_LINE

		                        INSERT INTO TB_R_VEH_DEFECT_H(
		                        PK_ID_VEHICLE,PK_ID_PROCESS,DEFECT_NO,DECLARATION_TYPE,DEFECT_SOURCE,PK_ID_AREA,VEHICLE_AREA,DEFECT_PHOTO_PATH,DEFECT_RANK,DEFECT_RESP_SHOP,
		                        DEFECT_CATAGORY,DEFECT_DESCRIPTION,PROCESS_CD,IS_CLOSED,CREATED_BY,CREATED_DATE,VEHICLE_ENTRY,IS_REOCCURED)
		                        VALUES(@PK_ID_VEHICLE,@PK_ID_PROCESS,@DEFECT_NO,@DECLARATION_TYPE,@DEFECT_SOURCE,@AREA_ID,@AREA_NAME,CONCAT(@DEFECT_IMAGEPATH,@DEFECT_NO,'.jpg'),@DEFECT_RANK,@SHOP_NAME,
		                        @CATEGORY_NAME,@DEFECT_DESCRIPTION,@PROCESS_CODE,@IS_CLOSED,@USER_ID,GETDATE(),@ENTRY_COUNT + 1,0)

		                        UPDATE TB_M_DEFECT_SEQUENCE SET SEQ_NO = SEQ_NO + 1 WHERE DEFECT_NO = @CODE AND CAST(DEFECT_DATE AS DATE) = CAST(GETDATE() AS DATE)
		                        SELECT @DEFECT_NO DEFECT_NO,@TEMP_FILE_PATH TEMP_PATH";

            log.Info("Start : PostAddedDefectDetails defect iteration UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);
            foreach (DefectInfo oDefectsDetails in ip.defects)
            {
                oTempFilePath = String.Empty;
                SqlQuery = String.Empty;
                sParamValues = new List<String>();
                if (oDefectsDetails.defectImageInByte != null)
                {
                    //guid is generated to avoid duplication of file name
                    Guid guid = Guid.NewGuid();
                    oTempFilePath =  ip.defectImagePath + "TempDefect\\" + DateTime.Now.ToString("yyyyMMddHHss") + "_" + guid.ToString("N").Substring(0, 10) + ".jpg";
                    System.IO.File.WriteAllBytes(oTempFilePath, oDefectsDetails.defectImageInByte);
                }

                sParamValues.Add(ip.userId);
                sParamValues.Add(ip.vehicleVIN);
                sParamValues.Add(ip.processCode);
                sParamValues.Add(ip.shiftId.ToString());
                sParamValues.Add(oDefectsDetails.declarationType.ToString());
                sParamValues.Add(ip.defectSource.ToString());
                sParamValues.Add(oDefectsDetails.shopId.ToString());
                sParamValues.Add(oDefectsDetails.categoryId.ToString());
                sParamValues.Add(oDefectsDetails.areaId.ToString());
                sParamValues.Add(oDefectsDetails.rankId.ToString());
                sParamValues.Add(oDefectsDetails.defectDescription);
                sParamValues.Add(oDefectsDetails.isClosed.ToString());
                sParamValues.Add(ip.defectImagePath);
                sParamValues.Add(oTempFilePath);
                sParamValues.Add(ip.lineCode);
                SqlQuery = string.Format(SqlQueryTemplate, sParamValues.ToArray());
                TempFilePaths.Add(oTempFilePath);

                log.Info("Query:" + SqlQuery);
                QuerLists.Add(SqlQuery);
            }

            //On caling PostInspectionDefectsDetails() action_initiated column is updated to 1 against the scanHistoryId provided with input details

            string ScanHistoryUpdtQuer = "UPDATE TB_R_VEH_PR_SCAN_HIST SET ACTION_INITIATED = 2 WHERE PK_ID = " + ip.scanHistoryId;
            QuerLists.Add(ScanHistoryUpdtQuer);

            log.Info("Start : PostAddedDefectDetails Execute query UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);

            //returns with generated defectno and temporary filepath to be replaced with defectno
            //Executes in transaction
            rc = dbc.ExecuteSql(ref errorMessage, QuerLists, ref oDsDefectNo);

            log.Info("Defects count: " + QuerLists.Count);
            log.Info("End : PostAddedDefectDetails Execute query UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);

            //after successful execution file is moved from temporary location to actual location with exact defectNo
            if (rc >= 0)
            {
                if (oDsDefectNo != null && oDsDefectNo.Tables != null)
                {
                    for (int itr = 0; itr < oDsDefectNo.Tables.Count - 1; itr++)
                    {
                        if (oDsDefectNo.Tables[itr].Rows != null && oDsDefectNo.Tables[0].Rows.Count > 0)
                        {
                            string defectNo = oDsDefectNo.Tables[itr].Rows[0]["DEFECT_NO"].ToString();
                            oTempFilePath = oDsDefectNo.Tables[itr].Rows[0]["TEMP_PATH"].ToString();
                            if (!string.IsNullOrEmpty(oTempFilePath))
                            {
                                System.IO.FileInfo defectFile = new System.IO.FileInfo(oTempFilePath);
                                // Check if file is there  
                                if (defectFile.Exists)
                                {
                                    System.IO.FileInfo ActualFile = new System.IO.FileInfo(ip.defectImagePath + defectNo + ".jpg");
                                    if (ActualFile.Exists)
                                    {
                                        ActualFile.Delete();
                                    }
                                    string OrgFilepath = ip.defectImagePath + defectNo + ".jpg";
                                    defectFile.MoveTo(OrgFilepath);
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                foreach (String oSql in TempFilePaths)
                {
                    //delete the files from the temporary location if any error occurs in execution
                    System.IO.FileInfo defectFile = new System.IO.FileInfo(oSql);
                    // Check if file is there  
                    if (defectFile.Exists)
                    {
                        File.Delete(oSql);
                    }
                }
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            return rc;

        }

        public int PostAddedDefectDetails(ref PostAddedDefectDetailsIP ip, ref PostAddedDefectDetailsOP op)
        {
            String SqlInsertQueryTemplate = String.Empty;
            String SqlQueryMasterDataTemplate = String.Empty;
            String SqlQuery = String.Empty;
            String oTempFilePath = String.Empty;
            List<String> sParamValues = null;
            List<decimal> declarationPkIds = new List<decimal>();
            List<String> QuerLists = new List<String>();
            List<String> TempFilePaths = new List<String>();
            DataTable oDtLineDetails = new DataTable();
            DataTable oDtMasterDetails = new DataTable();
            TB_R_VEHICLE tmpVehicleDetails = new TB_R_VEHICLE();
            TB_R_SUBASSEMBLY tmpSubAssembly = new TB_R_SUBASSEMBLY();
            TB_R0_SUBASSEMBLY tmpR0SubAssy = new TB_R0_SUBASSEMBLY();
            TB_M_PROCESS_MASTER tmpProcessDetails = new TB_M_PROCESS_MASTER();
            TB_M_SHIFT_MASTER tmpShiftDetails = new TB_M_SHIFT_MASTER();
            TB_R_VEH_ENTRY_COUNT tmpEntryCount = new TB_R_VEH_ENTRY_COUNT();
            TB_M_AREA_MASTER tB_M_AREA_MAIN = new TB_M_AREA_MASTER();
            string defectCode = string.Empty;
            List<int> insertedPkIds = new List<int>();
            int pk_id = 0;
            int PK_ID_VEH_DEFECT = 0;
            if (!string.IsNullOrEmpty(ip.userId))
            {
                DataTable oDtShiftDetails = new DataTable();
                SqlQuery = @"DECLARE @PK_ID_SHIFT_TIMING INT
                            SELECT @PK_ID_SHIFT_TIMING = PK_ID FROM TB_M_SHIFT_TIMING_MASTER WITH (NOLOCK)  WHERE Convert(Time, GetDate()) >= FROM_TIME AND 
                            Convert(Time, GetDate()) <= TO_TIME AND SHIFT_YEAR = YEAR(GETDATE())

                            SELECT UM.USER_ID,SHIFT_DETAILS.PK_ID PK_ID_SHIFT,SHIFT_DETAILS.SHIFT_NAME FROM TB_M_USER_MASTER UM WITH (NOLOCK) 
                            JOIN TB_M_SHIFT_MASTER SM WITH (NOLOCK)  ON UM.PK_ID_SHIFT = SM.PK_ID
                            JOIN TB_M_PLANT_MASTER PM WITH (NOLOCK)  ON UM.PK_ID_PLANT = PM.PK_ID
                            OUTER APPLY
                            (
	                            SELECT SM.PK_ID,SM.SHIFT_NAME FROM TB_M_CALENDER_MASTER CM WITH (NOLOCK) 
	                            JOIN TB_M_SHIFT_MASTER SM WITH (NOLOCK)  ON SM.PK_ID = CM.PK_ID_SHIFT
	                            WHERE CM.PK_ID_PLANT = UM.PK_ID_PLANT AND GETDATE() >= FROM_DATE AND GETDATE() <= TO_DATE AND PK_ID_SHIFT_TIMING = @PK_ID_SHIFT_TIMING
                            ) SHIFT_DETAILS
                            WHERE UM.USER_ID = '{0}'";

                List<string> sParams = new List<string>();
                sParams.Add(ip.userId.ToString());
                SqlQuery = string.Format(SqlQuery, sParams.ToArray());

                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref oDtShiftDetails);
                if (oDtShiftDetails != null && oDtShiftDetails.Rows.Count > 0)
                {
                    int shiftId = 0;
                    int.TryParse(oDtShiftDetails.Rows[0]["PK_ID_SHIFT"].ToString(), out shiftId);
                    ip.shiftId = shiftId;
                }
            }

            if (!string.IsNullOrEmpty(ip.lineCode) && ip.lineCode.Length > 2)
            {
                SqlQuery = @"SELECT IS_MULTILINE FROM TB_M_LINE_MASTER WITH (NOLOCK)  WHERE LINE_CODE = '{0}'";

                List<string> sParams = new List<string>();
                sParams.Add(ip.lineCode.Substring(0, 2));
                SqlQuery = string.Format(SqlQuery, sParams.ToArray());

                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref oDtLineDetails);
                if (oDtLineDetails != null && oDtLineDetails.Rows.Count > 0)
                {
                    bool isMultiLine = false;
                    bool.TryParse(oDtLineDetails.Rows[0]["IS_MULTILINE"].ToString(), out isMultiLine);
                    if (isMultiLine == true)
                    {
                        ip.lineCode = ip.lineCode.Substring(0, 2)?.ToUpper();
                    }
                }
            }

            #region DataConstruction


            if (ip.isSubAssy)
            {
               
                whereCondition = " where SUB_ASSEMBLY_PART_NUMBER = '" + ip.sub_Assy_Part_No + "'";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSubAssembly);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                if (tmpSubAssembly == null || tmpSubAssembly.PK_ID == 0)
                {
                    
                    whereCondition = " where SUB_ASSEMBLY_PART_NUMBER = '" + ip.sub_Assy_Part_No + "'";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpR0SubAssy);
                    if (rc < 0)
                    {
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    VW_R_VEHICLE tmpveh = new VW_R_VEHICLE();
                    whereCondition = tmpSubAssembly.PK_ID_VEHICLE!=0?"Where PK_ID=" + tmpSubAssembly.PK_ID_VEHICLE: "Where PK_ID=" + tmpR0SubAssy.PK_ID_VEHICLE;
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpveh);
                    if (rc<0)
                    {
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    if (tmpveh.KAKU_STATUS == true)
                    {
                        if (ip.is_Inline_Repair)
                        {
                            op.returnMessage = "Vehicle KAKU completed. No Repair possible.";
                        }
                        else
                        {
                            op.returnMessage = "Vehicle KAKU completed. No Inspection possible.";
                        }
                        op.returnValue = -2;
                        return rc;
                    }
                    else
                    {
                        tmpVehicleDetails.PK_ID = tmpveh.PK_ID;
                        tmpVehicleDetails.IS_VEHICLE_IN_QI = tmpveh.IS_VEHICLE_IN_QI;
                    }
                    if (tmpR0SubAssy != null && tmpR0SubAssy.PK_ID > 0)
                    {
                        if (ip.is_Inline_Repair)
                        {
                            op.returnMessage = "Vehicle KAKU completed. No Repair possible.";
                        }
                        else
                        {
                            op.returnMessage = "Vehicle KAKU completed. No Inspection possible.";
                        }
                        op.returnValue = -2;
                        return rc;
                    }
                }
            }
            else
            {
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
            }
           

            //List<TB_M_LINE_MASTER> tmpLinediv = new List<TB_M_LINE_MASTER>();
            //whereCondition = "WHERE PK_ID=" + ip.defects[0].lineId;
            //rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLinediv);
            //if (rc < 0)
            //{
            //    log.Error("Error: " + errorMessage);
            //    op.returnMessage = errorMessage;
            //    op.returnValue = rc;
            //    return rc;
            //}

            int divid = ip.DivisionId;

            //rc = dbc.Select(ref errorMessage, whereCondition, ref tmpProcessDetails);

            whereCondition = " where PROCESS_CODE = '" + ip.processCode + "' AND IS_ACTIVE = 1 AND PK_ID_DIVISION="+divid;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpProcessDetails);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if (tmpProcessDetails == null || tmpProcessDetails.PK_ID == 0)
            {
                op.returnMessage = "Invalid process code";
                op.returnValue = -1;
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

            if (ip.isSubAssy)
            {
                whereCondition = "  WHERE PK_ID_SUBASSEMBLY = " + tmpSubAssembly.PK_ID + " AND PK_ID_LINE = " + tmpProcessDetails.PK_ID_LINE;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpEntryCount);
            }
            else
            {
                whereCondition = "  WHERE PK_ID_VEHICLE = " + tmpVehicleDetails.PK_ID + " AND PK_ID_LINE = " + tmpProcessDetails.PK_ID_LINE;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpEntryCount);
            }
           
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if (tmpEntryCount == null || tmpEntryCount.PK_ID == 0)
            {
                tmpEntryCount = new TB_R_VEH_ENTRY_COUNT();
                tmpEntryCount.PK_ID_LINE = tmpProcessDetails.PK_ID_LINE; ;
                if (ip.isSubAssy)
                {
                    tmpEntryCount.PK_ID_SUBASSEMBLY = tmpSubAssembly.PK_ID;
                }
                else
                {
                    tmpEntryCount.PK_ID_VEHICLE = tmpVehicleDetails.PK_ID;

                }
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

            defectCode = ip.lineCode +ip.DefectshopCode + "-" + tmpShiftDetails.SHIFT_NAME;
            //SqlInsertQueryTemplate = @"DECLARE @CODE VARCHAR(20)
            //                            SET @CODE = '{0}'
            //                            IF NOT EXISTS(SELECT 1 FROM TB_M_DEFECT_SEQUENCE WITH (NOLOCK) WHERE DEFECT_NO = @CODE)
            //                            BEGIN
		          //                              INSERT INTO TB_M_DEFECT_SEQUENCE(DEFECT_NO,DEFECT_DATE,SEQ_NO) VALUES(@CODE,GETDATE(),0)
            //                            END
            //                            IF NOT EXISTS(SELECT 1 FROM TB_M_DEFECT_SEQUENCE WITH (NOLOCK) WHERE DEFECT_NO = @CODE AND CAST(DEFECT_DATE AS DATE) = CAST(GETDATE() AS DATE))
            //                            BEGIN
            //                                    UPDATE TB_M_DEFECT_SEQUENCE SET SEQ_NO = 0,DEFECT_DATE = GETDATE() WHERE DEFECT_NO = @CODE
            //                            END";

            //sParamValues = new List<String>();
            //sParamValues.Add(defectCode);
            //SqlQuery = string.Format(SqlInsertQueryTemplate, sParamValues.ToArray());
            //rc = dbc.ExecuteSql(ref errorMessage, SqlQuery);

            #endregion

            DataSet oDsDefectNo = new DataSet();

            SqlQueryMasterDataTemplate = @"DECLARE @SHOP_NAME NVARCHAR(100)
									DECLARE @AREA_NAME NVARCHAR(100)
									DECLARE @DEFECT_RANK NVARCHAR(100)
                                    DECLARE @CATEGORY_NAME NVARCHAR(50)
                                    DECLARE @SHOP_ID NUMERIC(18,0)
                                    DECLARE @CATEGORY_ID NUMERIC(18,0)
                                    DECLARE @AREA_ID NUMERIC(18,0)
									DECLARE @PK_ID_PROCESS NUMERIC(18,0)
                                    DECLARE @RANK_ID NUMERIC(18,0)
									DECLARE @PK_ID_DEFECT_RANK NUMERIC(18,0)
									DECLARE @PK_ID_DEFECT_RESP_SHOP NUMERIC(18,0)
									DECLARE @PK_ID_DEFECT_CATAGORY NUMERIC(18,0)
									DECLARE @USER_DEPT VARCHAR(100)

                                    SET @AREA_ID = {0}
                                    SET @RANK_ID = {1}
                                    SET @SHOP_ID = {2}
                                    SET @CATEGORY_ID = {3}
									SET @PK_ID_PROCESS = {4}

									SELECT @USER_DEPT = UDM.USER_DEPARTMENT_NAME FROM TB_M_PROCESS_MASTER PM 
									JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
									JOIN TB_M_USER_DEPT_MASTER UDM ON UDM.PK_ID = LM.PK_ID_DEPT WHERE PM.PK_ID = @PK_ID_PROCESS

                                    SELECT @AREA_NAME = AREA_MAIN_NAME FROM TB_M_AREA_MAIN WITH (NOLOCK) WHERE IS_ACTIVE = 1 AND PK_ID = @AREA_ID
                                    SELECT @DEFECT_RANK = DEFECT_RANK_NAME,@PK_ID_DEFECT_RANK = PK_ID FROM TB_M_DEFECT_RANK_MASTER WITH (NOLOCK) WHERE IS_ACTIVE = 1 AND PK_ID = @RANK_ID
                                    SELECT @SHOP_NAME = DEFECT_RESP_SHOP_NAME,@PK_ID_DEFECT_RESP_SHOP = PK_ID FROM TB_M_DEFECT_RESP_MASTER WITH (NOLOCK) WHERE IS_ACTIVE = 1 AND PK_ID = @SHOP_ID
                                    SELECT @CATEGORY_NAME = DEFECT_CATAGORY_NAME,@PK_ID_DEFECT_CATAGORY = PK_ID FROM TB_M_DEFECT_CATAGORY_MASTER WITH (NOLOCK) WHERE IS_ACTIVE = 1 AND PK_ID = @CATEGORY_ID

                                    SELECT @PK_ID_DEFECT_RANK PK_ID_DEFECT_RANK,@PK_ID_DEFECT_RESP_SHOP PK_ID_DEFECT_RESP_SHOP,@PK_ID_DEFECT_CATAGORY PK_ID_DEFECT_CATAGORY,ISNULL(@AREA_NAME,'') AREA_NAME,ISNULL(@DEFECT_RANK,'') DEFECT_RANK,
									ISNULL(@SHOP_NAME,'') SHOP_NAME,ISNULL(@CATEGORY_NAME,'') CATEGORY_NAME,ISNULL(@USER_DEPT,'') USER_DEPT";

            SqlInsertQueryTemplate = @"DECLARE @NEXT_SEQNO NUMERIC(18,0)
                            DECLARE @DEFECT_NO NVARCHAR(30)
                            DECLARE @CODE NVARCHAR(30)
                            DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
                            DECLARE @PK_ID_PROCESS NUMERIC(18,0)
                            DECLARE @AREA_NAME NVARCHAR(50)
                            DECLARE @DEFECT_RANK NVARCHAR(50)
                            DECLARE @SHOP_NAME NVARCHAR(50)
                            DECLARE @CATEGORY_NAME NVARCHAR(50)
                            DECLARE @ENTRY_COUNT NUMERIC(18,0)
                            DECLARE @USER_ID VARCHAR(50)
                            DECLARE @PROCESS_CODE VARCHAR(50)
                            DECLARE @DECLARATION_TYPE NUMERIC(18,0)
                            DECLARE @DEFECT_SOURCE NUMERIC(18,0)
                            DECLARE @DEFECT_DESCRIPTION VARCHAR(150)
                            DECLARE @IS_CLOSED NUMERIC(18,0)
                            DECLARE @DEFECT_IMAGEPATH VARCHAR(150)
                            DECLARE @TEMP_FILE_PATH VARCHAR(150)
                            DECLARE @LINE_CODE VARCHAR(150)
                            DECLARE @USER_DEPT VARCHAR(150)
                            DECLARE @AREA_ID NUMERIC(18,0)
                            DECLARE @SL_NO NUMERIC(18,0)
                            DECLARE @PK_ID_DEFECT_RANK NUMERIC(18,0)
                            DECLARE @PK_ID_DEFECT_RESP_SHOP NUMERIC(18,0)
                            DECLARE @PK_ID_DEFECT_CATAGORY NUMERIC(18,0)
                            DECLARE @PK_ID_DEFECT_RESP_LINE NUMERIC(18,0)
                            DECLARE @PK_ID_DEFECT_RESP_PROCESS NUMERIC(18,0)
                            DECLARE @PK_ID_DIVISION NUMERIC(18,0)
                            DECLARE @PK_ID_SUBASSEMBLY NUMERIC(18,0)
                            DECLARE @IS_INLINE_DEFECT NUMERIC(18,0)

                            SET @PK_ID_VEHICLE = {0}
                            SET @PK_ID_PROCESS = {1}
                            SET @PROCESS_CODE = '{2}'
                            SET @USER_ID = '{3}'
                            SET @DEFECT_SOURCE = {4}
                            SET @IS_CLOSED = {5}
                            SET @AREA_NAME = '{6}'
                            SET @DEFECT_RANK = '{7}'
                            SET @SHOP_NAME = '{8}'
                            SET @CATEGORY_NAME = '{9}'
                            SET @ENTRY_COUNT = {10}
                            SET @DECLARATION_TYPE = {11}
                            SET @DEFECT_DESCRIPTION = '{12}'
                            SET @DEFECT_IMAGEPATH = '{13}'
                            SET @TEMP_FILE_PATH = '{14}'
                            SET @LINE_CODE = '{15}'
                            SET @AREA_ID = {16}
                            set @CODE = '{17}'
                            SET @PK_ID_DEFECT_RANK = {18}
                            SET @PK_ID_DEFECT_RESP_SHOP = {19}
                            SET @PK_ID_DEFECT_CATAGORY = {20}
                            SET @USER_DEPT = '{21}'
                            SET @PK_ID_DEFECT_RESP_LINE = {22}
                            SET @PK_ID_DEFECT_RESP_PROCESS = {23}
                            SET @PK_ID_DIVISION = {24}
                            SET @PK_ID_SUBASSEMBLY = {25}
                            SET @IS_INLINE_DEFECT ={26}

                            SELECT @DEFECT_NO = CONCAT(@CODE,'-',FORMAT(DAY(GETDATE()), '00'),FORMAT(MONTH(GETDATE()), '00'),YEAR(GETDATE()))
                            If @DEFECT_SOURCE = 2
                            Begin
                                SET @DEFECT_IMAGEPATH = ''
                            End
                            Else
                            Begin
                                SET @DEFECT_IMAGEPATH = CONCAT(@DEFECT_IMAGEPATH,@DEFECT_NO,'.jpg')
                            End

                            INSERT INTO TB_R_VEH_DEFECT_H(
                                PK_ID_VEHICLE,PK_ID_PROCESS,DEFECT_NO,DECLARATION_TYPE,DEFECT_SOURCE,PK_ID_AREA,VEHICLE_AREA,DEFECT_PHOTO_PATH,DEFECT_RANK,DEFECT_RESP_SHOP,
                                DEFECT_CATAGORY,DEFECT_DESCRIPTION,PROCESS_CD,IS_CLOSED,CREATED_BY,CREATED_DATE,VEHICLE_ENTRY,IS_REOCCURED,SL_NO,PK_ID_DEFECT_RANK,PK_ID_DEFECT_RESP_SHOP,PK_ID_DEFECT_CATAGORY,TEMP_DEFECT_NO,INSPECTION_DEPT,PK_ID_DEFECT_RESP_LINE,PK_ID_DEFECT_RESP_PROCESS,PK_ID_DIVISION,PK_ID_SUBASSEMBLY,IS_INLINE_DEFECT)
                            VALUES(
                                @PK_ID_VEHICLE,@PK_ID_PROCESS,@DEFECT_NO,@DECLARATION_TYPE,@DEFECT_SOURCE,@AREA_ID,@AREA_NAME,@DEFECT_IMAGEPATH,@DEFECT_RANK,@SHOP_NAME,
                                @CATEGORY_NAME,@DEFECT_DESCRIPTION,@PROCESS_CODE,@IS_CLOSED,@USER_ID,GETDATE(),@ENTRY_COUNT,0,@SL_NO,@PK_ID_DEFECT_RANK,@PK_ID_DEFECT_RESP_SHOP,@PK_ID_DEFECT_CATAGORY,@DEFECT_NO,@USER_DEPT,@PK_ID_DEFECT_RESP_LINE,@PK_ID_DEFECT_RESP_PROCESS,@PK_ID_DIVISION,@PK_ID_SUBASSEMBLY,@IS_INLINE_DEFECT)

                            SELECT SCOPE_IDENTITY() AS PK_ID_DEFECT,@TEMP_FILE_PATH TEMP_PATH";

            // Helper method to safely escape single quotes
            string EscapeQuotes(string value) => string.IsNullOrEmpty(value) ? "" : value.Replace("'", "''");

            log.Info("Start : PostAddedDefectDetails defect iteration UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);

            foreach (DefectInfo oDefectsDetails in ip.defects)
            {
                oTempFilePath = String.Empty;
                SqlQuery = String.Empty;
                sParamValues = new List<String>();
                oDtMasterDetails = new DataTable();

                // Save defect image if present
                if (oDefectsDetails.defectImageInByte != null)
                {
                    Guid guid = Guid.NewGuid();
                    oTempFilePath = ip.defectImagePath + "TempDefect\\" + DateTime.Now.ToString("yyyyMMddHHss") + "_" + guid.ToString("N").Substring(0, 10) + ".jpg";
                    System.IO.File.WriteAllBytes(oTempFilePath, oDefectsDetails.defectImageInByte);
                }

                // Fetch master data
                sParamValues.Add(oDefectsDetails.areaId.ToString());
                sParamValues.Add(oDefectsDetails.rankId.ToString());
                sParamValues.Add(oDefectsDetails.shopId.ToString());
                sParamValues.Add(oDefectsDetails.categoryId.ToString());
                sParamValues.Add(tmpProcessDetails.PK_ID.ToString());
                SqlQuery = string.Format(SqlQueryMasterDataTemplate, sParamValues.ToArray());
                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref oDtMasterDetails);

                // Default values if no master data returned
                int rankId = 0, shopId = 0, categoryId = 0;
                string areaName = "", defectRank = "", shopName = "", categoryName = "", userDept = "";

                if (oDtMasterDetails.Rows.Count > 0)
                {
                    var row = oDtMasterDetails.Rows[0];
                    int.TryParse(row["PK_ID_DEFECT_RANK"].ToString(), out rankId);
                    int.TryParse(row["PK_ID_DEFECT_RESP_SHOP"].ToString(), out shopId);
                    int.TryParse(row["PK_ID_DEFECT_CATAGORY"].ToString(), out categoryId);

                    areaName = EscapeQuotes(row["AREA_NAME"].ToString());
                    defectRank = EscapeQuotes(row["DEFECT_RANK"].ToString());
                    shopName = EscapeQuotes(row["SHOP_NAME"].ToString());
                    categoryName = EscapeQuotes(row["CATEGORY_NAME"].ToString());
                    userDept = EscapeQuotes(row["USER_DEPT"].ToString());
                }

                sParamValues = new List<string>();

                if (ip.isSubAssy)
                { sParamValues.Add(tmpSubAssembly.PK_ID_VEHICLE == 0 ? "NULL" : tmpSubAssembly.PK_ID_VEHICLE.ToString()); }
                else { sParamValues.Add(tmpVehicleDetails.PK_ID.ToString()); }
                sParamValues.Add(tmpProcessDetails.PK_ID.ToString());
                sParamValues.Add(EscapeQuotes(tmpProcessDetails.PROCESS_CODE));
                sParamValues.Add(EscapeQuotes(ip.userId));
                sParamValues.Add(ip.defectSource.ToString());
                sParamValues.Add(oDefectsDetails.isClosed.ToString());
                sParamValues.Add(areaName);
                sParamValues.Add(defectRank);
                sParamValues.Add(shopName);
                sParamValues.Add(categoryName);
                sParamValues.Add(tmpEntryCount.ENTRY_COUNT.ToString());
                sParamValues.Add(EscapeQuotes(oDefectsDetails.declarationType.ToString()));
                sParamValues.Add(EscapeQuotes(oDefectsDetails.defectDescription));
                sParamValues.Add(EscapeQuotes(ip.defectImagePath));
                sParamValues.Add(EscapeQuotes(oTempFilePath));
                sParamValues.Add(EscapeQuotes(ip.lineCode));
                sParamValues.Add(oDefectsDetails.areaId.ToString());
                sParamValues.Add(EscapeQuotes(defectCode));
                sParamValues.Add(rankId.ToString());
                sParamValues.Add(shopId.ToString());
                sParamValues.Add(categoryId.ToString());
                sParamValues.Add(userDept);
                sParamValues.Add(oDefectsDetails.lineId.ToString());
                sParamValues.Add(oDefectsDetails.processId.ToString());
                sParamValues.Add(divid.ToString());
                sParamValues.Add(tmpSubAssembly.PK_ID.ToString());
                sParamValues.Add(ip.IsInlinerepair ? "1" : "0");

                SqlQuery = string.Format(SqlInsertQueryTemplate, sParamValues.ToArray());
                TempFilePaths.Add(oTempFilePath);

                log.Info("Query:" + SqlQuery);
                QuerLists.Add(SqlQuery);
            }

            //On caling PostAddedDefectsDetails() action_initiated column is updated to 2 against the scanHistoryId provided with input details

            log.Info("Start : PostAddedDefectDetails Execute query UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);

            //returns with generated defectno and temporary filepath to be replaced with defectno
            //Executes in transaction
            rc = dbc.ExecuteSql(ref errorMessage, QuerLists, ref oDsDefectNo);
            #region Process Defect Status Update

            if (oDsDefectNo != null && oDsDefectNo.Tables.Count > 0 && oDsDefectNo.Tables[0].Rows.Count > 0)
            {
                declarationPkIds = new List<decimal>();

                foreach (DataRow row in oDsDefectNo.Tables[0].Rows)
                {
                    long defectId = Convert.ToInt64(row["PK_ID_DEFECT"]);
                    declarationPkIds.Add(defectId);

                    string errorMessage = string.Empty;

                    DataTable dtDefectH = new DataTable();
                    string defectHQuery = $@"
            SELECT PK_ID_DIVISION, PK_ID_DEFECT_RESP_SHOP, PK_ID_DEFECT_RANK
            FROM TB_R_VEH_DEFECT_H WITH(NOLOCK) 
            WHERE PK_ID = {defectId}";

                    int result = dbc.ExecuteSql(ref errorMessage, defectHQuery, ref dtDefectH);
                    if (result >= 0 && dtDefectH.Rows.Count > 0)
                    {
                        int defectDivId = Convert.ToInt32(dtDefectH.Rows[0]["PK_ID_DIVISION"]);

                        if ((decimal)defectDivId != ip.QIdivisionId)
                        {
                            DataTable dtProcess = new DataTable();
                            string processQuery = $@"
                    SELECT PK_ID_LINE 
                    FROM TB_M_PROCESS_MASTER WITH(NOLOCK) 
                    WHERE PROCESS_CODE = '{ip.processCode}'";

                            result = dbc.ExecuteSql(ref errorMessage, processQuery, ref dtProcess);
                            if (result >= 0 && dtProcess.Rows.Count > 0)
                            {
                                int lineId = Convert.ToInt32(dtProcess.Rows[0]["PK_ID_LINE"]);

                                DataTable dtLineInfo = new DataTable();
                                string lineInfoQuery = $@"
                        SELECT IS_DEFECT_STATUS_CHANGED, CHANGE_DEFECT_STATUS_TO 
                        FROM TB_M_LINE_MASTER WITH(NOLOCK) 
                        WHERE PK_ID = {lineId}";

                                result = dbc.ExecuteSql(ref errorMessage, lineInfoQuery, ref dtLineInfo);
                                if (result >= 0 && dtLineInfo.Rows.Count > 0)
                                {
                                    bool isChanged = Convert.ToBoolean(dtLineInfo.Rows[0]["IS_DEFECT_STATUS_CHANGED"]);
                                    string repairDecision = dtLineInfo.Rows[0]["CHANGE_DEFECT_STATUS_TO"]?.ToString();

                                    if (isChanged)
                                    {
                                        // Get values for insertion
                                        string respShop = dtDefectH.Rows[0]["PK_ID_DEFECT_RESP_SHOP"] != DBNull.Value
                                            ? dtDefectH.Rows[0]["PK_ID_DEFECT_RESP_SHOP"].ToString()
                                            : "NULL";

                                        string defectRank = dtDefectH.Rows[0]["PK_ID_DEFECT_RANK"] != DBNull.Value
                                            ? dtDefectH.Rows[0]["PK_ID_DEFECT_RANK"].ToString()
                                            : "NULL";

                                        string insertSql = $@"
                                INSERT INTO TB_R_VEH_DEFECT_D 
                                (PK_ID_VEH_DEFECT, PK_ID_LINE, REINSPECTION_DECISION, CREATED_BY, CREATED_DATE,
                                 PK_ID_RESP_SHOP, PK_ID_RANK,UPDATE_BY,UPDATE_DATE)
                                VALUES ({defectId}, {lineId}, '{repairDecision}', '{ip.userId}', GETDATE(),
                                        {respShop}, {defectRank},'{ip.userId}', GETDATE())";

                                        result = dbc.ExecuteSql(ref errorMessage, insertSql);
                                        if (result < 0)
                                        {
                                            op.returnMessage = errorMessage;
                                            op.returnValue = result;
                                            return result;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            #endregion

            if (ip.IsInlinerepair && ip.defectSource == (int)Enumerators.VehicleInspection.DefectSource.WebDeclared)
            {
                int.TryParse(oDsDefectNo.Tables[0].Rows[0]["PK_ID_DEFECT"].ToString(),out  PK_ID_VEH_DEFECT);
            }
            log.Info("Defects count: " + QuerLists.Count);
            log.Info("End : PostAddedDefectDetails Execute query UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);

            //after successful execution file is moved from temporary location to actual location with exact defectNo
            if (rc >= 0)
            {
                if (oDsDefectNo != null && oDsDefectNo.Tables != null)
                {
                    for (int itr = 0; itr < oDsDefectNo.Tables.Count; itr++)
                    {
                        if (oDsDefectNo.Tables[itr].Rows != null && oDsDefectNo.Tables[0].Rows.Count > 0)
                        {
                            pk_id = 0;
                            int.TryParse(oDsDefectNo.Tables[itr].Rows[0]["PK_ID_DEFECT"].ToString(), out pk_id);
                            insertedPkIds.Add(pk_id);
                            try
                            {
                                FirebaseNotificationService firebaseNotificationService = new FirebaseNotificationService();
                                string SqlFirebaseQuery = string.Empty;
                                SqlFirebaseQuery = @"DECLARE @PK_ID_VEH_DEFECT_H NUMERIC(18,0)
                                                        SET @PK_ID_VEH_DEFECT_H = {0};

                                                         SELECT DISTINCT D.PK_ID, D.DEFECT_DESCRIPTION, FT.DEVICE_ID, FT.DEVICE_TOKEN, 
                                                               CASE 
                                                                   
                                                                   WHEN D.DECLARATION_TYPE = 3 OR D.DECLARATION_TYPE = 4 THEN 
                                                                       CASE 
                                                                           WHEN D.PK_ID_DEFECT_RESP_PROCESS IS NOT NULL AND D.PK_ID_DEFECT_RESP_PROCESS != 0 THEN 'From PK_ID_DEFECT_RESP_PROCESS'
                                                                           WHEN D.PK_ID_DEFECT_RESP_LINE IS NOT NULL AND (D.PK_ID_DEFECT_RESP_PROCESS IS NULL OR D.PK_ID_DEFECT_RESP_PROCESS = 0) THEN 'From PK_ID_DEFECT_RESP_LINE'
                                                                           ELSE 'From PK_ID_DEFECT_RESP_SHOP'
                                                                       END
                                                                   ELSE 'Fallback' 
                                                               END AS Source
                                                        FROM TB_R_VEH_DEFECT_H D  WITH (NOLOCK)
                                                     
                                                        LEFT JOIN TB_M_PROCESS_GROUP_MAP PG  WITH (NOLOCK)
                                                               ON (D.PK_ID_PROCESS = PG.PK_ID_PROCESS ) 
                                                        LEFT JOIN TB_M_FIREBASE_TOKEN FT  WITH (NOLOCK)
                                                               ON (PG.PK_ID_GROUP = FT.PK_ID_GROUP)
                                                            
                                                              OR (D.DECLARATION_TYPE IN (3, 4) AND D.PK_ID_DEFECT_RESP_PROCESS = FT.PK_ID_PROCESS)
                                                              OR (D.DECLARATION_TYPE IN (3, 4) AND D.PK_ID_DEFECT_RESP_LINE = FT.PK_ID_LINE AND (D.PK_ID_DEFECT_RESP_PROCESS IS NULL OR D.PK_ID_DEFECT_RESP_PROCESS = 0))
                                                              OR (D.DECLARATION_TYPE IN (3, 4) AND D.PK_ID_DEFECT_RESP_PROCESS IS NULL AND D.PK_ID_DEFECT_RESP_LINE IS NULL AND D.PK_ID_DEFECT_RESP_SHOP = FT.PK_ID_USER_SHOP)
                                                              OR (D.PK_ID_DEFECT_RESP_SHOP = FT.PK_ID_USER_SHOP  
                                                                  )
                                                        WHERE D.PK_ID = @PK_ID_VEH_DEFECT_H AND FT.IS_ACTIVE = 1
                                                          AND (D.PK_ID_DEFECT_RESP_SHOP IS NOT NULL)";
                                sParamValues = new List<String>();
                                DataTable dataTable = new DataTable();
                                List<string> deviceTokens = new List<string>();
                                sParamValues.Add(pk_id.ToString());
                                SqlQuery = string.Format(SqlFirebaseQuery, sParamValues.ToArray());
                                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref dataTable);
                                if (rc > 0)
                                {

                                    if (dataTable != null && dataTable.Rows != null && dataTable.Rows.Count > 0)
                                    {
                                        foreach (DataRow dataRow in dataTable.Rows)
                                        {
                                            string deviceToken = dataRow["DEVICE_TOKEN"].ToString();
                                            if (!string.IsNullOrEmpty(deviceToken))
                                            {
                                                deviceTokens.Add(deviceToken);
                                            }
                                        }
                                    }
                                    if (deviceTokens.Count > 0)
                                    {
                                        
                                        ip.deviceToken = deviceTokens;

                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                log.Error(ex.ToString());
                            }

                            string defectNo = pk_id.ToString();
                            oTempFilePath = oDsDefectNo.Tables[itr].Rows[0]["TEMP_PATH"].ToString();
                            if (!string.IsNullOrEmpty(oTempFilePath))
                            {
                                System.IO.FileInfo defectFile = new System.IO.FileInfo(oTempFilePath);
                                // Check if file is there  
                                if (defectFile.Exists)
                                {
                                    System.IO.FileInfo ActualFile = new System.IO.FileInfo( ip.defectImagePath + defectNo + ".jpg");
                                    if (!ActualFile.Exists)
                                    {
                                        //ActualFile.Delete();
                                        string OrgFilepath =  ip.defectImagePath + defectNo + ".jpg";
                                        defectFile.MoveTo(OrgFilepath);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                foreach (String oSql in TempFilePaths)
                {
                    //delete the files from the temporary location if any error occurs in execution
                    System.IO.FileInfo defectFile = new System.IO.FileInfo(oSql);
                    // Check if file is there  
                    if (defectFile.Exists)
                    {
                        File.Delete(oSql);
                    }
                }
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if (ip.defectSource == (int)Enumerators.VehicleInspection.DefectSource.WebDeclared)
            {
                string scanHistoryEntry = @"DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
                                            DECLARE @PK_ID_PROCESS NUMERIC(18,0)
                                            DECLARE @ENTRY_COUNT NUMERIC(18,0)
                                            DECLARE @LINE_CODE VARCHAR(50)
                                            DECLARE @PK_ID_LINE NUMERIC(18,0)
                                            DECLARE @USER_ID VARCHAR(50)
                                            DECLARE @PK_ID_DIVISION NUMERIC(18,0)
                                            DECLARE @PK_ID_SUBASSEMBLY NUMERIC(18,0)
                                            DECLARE @SCAN_TYPE VARCHAR(50)

                                            SET @PK_ID_VEHICLE = {0}
                                            SET @PK_ID_PROCESS = {1}
                                            SET @USER_ID = '{2}'
                                            SET @ENTRY_COUNT = {3}
                                            SET @LINE_CODE = '{4}'
                                            SET @PK_ID_LINE = {5}
                                            SET @PK_ID_DIVISION = {6}
                                            SET @PK_ID_SUBASSEMBLY = {7}
                                            SET @SCAN_TYPE = '{8}'
 
                                            INSERT INTO TB_R_VEH_PR_SCAN_HIST(PK_ID_VEHICLE,PK_ID_PROCESS,SCANNED_DATE,SCANNED_BY,VEHICLE_ENTRY,LINE_CODE,PK_ID_LINE,ACTION_INITIATED,PK_ID_DIVISION,PK_ID_SUBASSEMBLY,SCAN_TYPE)
                                            VALUES(@PK_ID_VEHICLE,@PK_ID_PROCESS,GETDATE(),@USER_ID,@ENTRY_COUNT + 1,@LINE_CODE,@PK_ID_LINE,1,@PK_ID_DIVISION, @PK_ID_SUBASSEMBLY,@SCAN_TYPE)";

                List<string> sParam = new List<string>();
                if (ip.isSubAssy)
                {
                    // Set parameter value directly as NULL if PK_ID_VEHICLE is 0
                    sParam.Add(tmpSubAssembly.PK_ID_VEHICLE == 0 ? "NULL" : tmpSubAssembly.PK_ID_VEHICLE.ToString());
                }
                else
                {
                    sParam.Add(tmpVehicleDetails.PK_ID.ToString());
                }
                sParam.Add(tmpProcessDetails.PK_ID.ToString());
                sParam.Add(ip.userId);
                sParam.Add(tmpEntryCount.ENTRY_COUNT.ToString());
                sParam.Add(ip.lineCode);
                sParam.Add(tmpProcessDetails.PK_ID_LINE.ToString());
                sParam.Add(divid.ToString());
                sParam.Add(tmpSubAssembly.PK_ID.ToString());
                sParam.Add("WEB");
                scanHistoryEntry = string.Format(scanHistoryEntry, sParam.ToArray());

                rc = dbc.ExecuteSql(ref errorMessage, scanHistoryEntry);
                if (rc < 0)
                {
                    op.returnValue = rc;
                    op.returnMessage = errorMessage;
                    return rc;
                }
            }

            string ScanHistoryUpdtQuer = "UPDATE TB_R_VEH_PR_SCAN_HIST SET ACTION_INITIATED = 2 WHERE PK_ID = " + ip.scanHistoryId;

            rc = dbc.ExecuteSql(ref errorMessage, ScanHistoryUpdtQuer);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnValue = rc;
                op.returnMessage = errorMessage;
                return rc;
            }

            if (insertedPkIds.Count > 0)
            {
                string InsertedIds = string.Join(",", insertedPkIds);
                if (ip.defectSource == 1 || (ip.IsInlinerepair && ip.defectSource == (int)Enumerators.VehicleInspection.DefectSource.WebDeclared && ip.defects[0].defectImageInByte!=null))
                {
                    string filePathQuery = "UPDATE TB_R_VEH_DEFECT_H SET DEFECT_PHOTO_PATH = CONCAT('" + ip.defectImagePath + "',PK_ID,'.jpg') where DECLARATION_TYPE in (3,4) AND PK_ID IN(" + InsertedIds + ")";

                    rc = dbc.ExecuteSql(ref errorMessage, filePathQuery);
                    if (rc < 0)
                    {
                        log.Error("Error: Photo path updation" + errorMessage);
                        op.returnValue = rc;
                        op.returnMessage = errorMessage;
                        return rc;
                    }
                }

                string DefectNoUpdationQuery = @"WITH CTE AS(
                                        SELECT PK_ID,TEMP_DEFECT_NO,ROW_NUMBER() OVER(PARTITION BY TEMP_DEFECT_NO ORDER BY CREATED_DATE) SLNO FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) WHERE TEMP_DEFECT_NO IS NOT NULL
                                        )

                                        UPDATE VDH SET DEFECT_NO = CONCAT(CTE.TEMP_DEFECT_NO,'-',FORMAT(CTE.SLNO, '0000')) FROM CTE
                                        JOIN TB_R_VEH_DEFECT_H VDH ON VDH.PK_ID = CTE.PK_ID WHERE VDH.PK_ID IN({0})";

                sParamValues = new List<string>();
                sParamValues.Add(InsertedIds);
                DefectNoUpdationQuery = string.Format(DefectNoUpdationQuery, sParamValues.ToArray());

                rc = dbc.ExecuteSql(ref errorMessage, DefectNoUpdationQuery);
                if (rc < 0)
                {
                    log.Error("Error: Defect No updation " + errorMessage);
                    op.returnValue = rc;
                    op.returnMessage = errorMessage;
                    return rc;
                }

                string SlNoUpdationQuery = @"
                                            WITH CTE AS (
                                                SELECT 
                                                    PK_ID_VEHICLE, 
                                                    PK_ID, 
                                                    PK_ID_SUBASSEMBLY,
                                                    ROW_NUMBER() OVER(
                                                        PARTITION BY 
                                                            CASE 
                                                                WHEN PK_ID_VEHICLE IS NOT NULL THEN PK_ID_VEHICLE
                                                                ELSE PK_ID_SUBASSEMBLY
                                                            END 
                                                        ORDER BY CREATED_DATE
                                                    ) AS SLNO 
                                                FROM 
                                                    TB_R_VEH_DEFECT_H WITH (NOLOCK) 
                                                WHERE 
                                                    (PK_ID_VEHICLE = {0} OR PK_ID_SUBASSEMBLY = {0}) 
                                                    AND PK_ID_DIVISION = {2} 
                                                    AND DEFECT_NO IS NOT NULL
                                            )
                                            UPDATE VDH 
                                            SET SL_NO = CTE.SLNO 
                                            FROM CTE
                                            JOIN TB_R_VEH_DEFECT_H VDH ON VDH.PK_ID = CTE.PK_ID 
                                            WHERE 
                                                VDH.PK_ID IN({1}) 
                                                AND VDH.DEFECT_NO IS NOT NULL 
                                                AND ((VDH.PK_ID_VEHICLE = CTE.PK_ID_VEHICLE AND CTE.PK_ID_VEHICLE IS NOT NULL) 
                                                     OR (VDH.PK_ID_SUBASSEMBLY = CTE.PK_ID_SUBASSEMBLY AND CTE.PK_ID_VEHICLE IS NULL));

                                            ";


                sParamValues = new List<string>();
                if (ip.isSubAssy)
                {
                    // Check if PK_ID_VEHICLE is present (non-zero); use PK_ID_VEHICLE if available, else use PK_ID_SUBASSEMBLY
                    sParamValues.Add(tmpSubAssembly.PK_ID_VEHICLE != 0 ? tmpSubAssembly.PK_ID_VEHICLE.ToString() : tmpSubAssembly.PK_ID.ToString());
                }

                else
                {
                    sParamValues.Add(tmpVehicleDetails.PK_ID.ToString());
                }
                sParamValues.Add(InsertedIds);
                sParamValues.Add(ip.DivisionId.ToString());
                sParamValues.Add(tmpSubAssembly.PK_ID.ToString());
                
                    SlNoUpdationQuery = string.Format(SlNoUpdationQuery, sParamValues.ToArray());

                    rc = dbc.ExecuteSql(ref errorMessage, SlNoUpdationQuery);
                    if (rc < 0)
                    {
                        log.Error("Error: SlNo Updation " + errorMessage);
                        op.returnValue = rc;
                        op.returnMessage = errorMessage;
                        return rc;
                    }
                }
            if (declarationPkIds != null && declarationPkIds.Count > 0 && ip.DivisionId != ip.QIdivisionId && tmpVehicleDetails.IS_VEHICLE_IN_QI)
            {
                DataTable dtProcess = new DataTable();
                int latestProcessId = 0;

                string processQuery = $@"
                                        SELECT PK_ID_PROCESS 
                                        FROM TB_R_VEH_PR_SCAN_HIST WITH(NOLOCK)
                                        WHERE PK_ID_VEHICLE = {tmpVehicleDetails.PK_ID}
                                          AND PK_ID_DIVISION = {ip.QIdivisionId}
                                          AND ACTION_INITIATED IN (0, 1) AND PK_ID_PROCESS<>0
                                        ORDER BY PK_ID DESC";

                int result = dbc.ExecuteSql(ref errorMessage, processQuery, ref dtProcess);

                if (result >= 0 && dtProcess.Rows.Count > 0)
                {
                    latestProcessId = Convert.ToInt32(dtProcess.Rows[0]["PK_ID_PROCESS"]);
                }
                whereCondition = " where PK_ID = " + latestProcessId;
                TB_M_PROCESS_MASTER tbmProcessDt = new TB_M_PROCESS_MASTER();
                rc = dbc.Select(ref errorMessage, whereCondition, ref tbmProcessDt);
                decimal latestLineId = tbmProcessDt.PK_ID_LINE;

                whereCondition = " where PK_ID = " + latestLineId;
                TB_M_LINE_MASTER tbmLineDt = new TB_M_LINE_MASTER();
                rc = dbc.Select(ref errorMessage, whereCondition, ref tbmLineDt);

                whereCondition = " where PK_ID = " + ip.QIdivisionId;
                TB_M_DIVISION_MASTER tbmDivisionDt = new TB_M_DIVISION_MASTER();
                rc = dbc.Select(ref errorMessage, whereCondition, ref tbmDivisionDt);
                decimal refrespshopid = Convert.ToDecimal(tbmDivisionDt.PK_ID_DEFECT_RESP_SHOP);

                whereCondition = " where PK_ID = " + refrespshopid;
                TB_M_DEFECT_RESP_MASTER tbmRespShopDt = new TB_M_DEFECT_RESP_MASTER();
                rc = dbc.Select(ref errorMessage, whereCondition, ref tbmRespShopDt);

                PostInspectionDefectsDetailsIP ipd = new PostInspectionDefectsDetailsIP();
                ipd.defects = new List<Interface.DefectDetails.DefectInfo>();
                List<TB_R_VEH_DEFECT_H> tmpDefectH = new List<TB_R_VEH_DEFECT_H>();
                string DefectId = string.Join(",", declarationPkIds);
                whereCondition = "WHERE IS_CLOSED = 0 AND DECLARATION_TYPE IN (1,2,3,4,9) AND PK_ID IN (" + DefectId + ")";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectH);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                foreach (var item in tmpDefectH)
                {
                    DefectInfo defectInfo = new DefectInfo();
                    defectInfo.categoryId = Convert.ToInt32(item.PK_ID_DEFECT_CATAGORY);
                    defectInfo.shopId = Convert.ToInt32(item.PK_ID_DEFECT_RESP_SHOP);
                    defectInfo.rankId = Convert.ToInt32(item.PK_ID_DEFECT_RANK);
                    defectInfo.declarationType = 4;
                    defectInfo.areaId = Convert.ToInt32(item.PK_ID_AREA);
                    defectInfo.processId = Convert.ToInt32(item.PK_ID_DEFECT_RESP_PROCESS); ;
                    defectInfo.lineId = Convert.ToInt32(item.PK_ID_DEFECT_RESP_LINE);
                    defectInfo.prevDefectId = item.PK_ID;
                    defectInfo.PK_ID_SUB_ASSY_PART = Convert.ToDecimal(item.PK_ID_SUB_ASSY_PART);

                    if (item.DECLARATION_TYPE == 1 || item.DECLARATION_TYPE == 2)
                    {
                        defectInfo.defectDescription = item.INSPECTION_CHECK_ITEM + " - " + item.ABNORMILITY_CONDITION;

                        if (item.DECLARATION_TYPE == 1)
                        {
                            whereCondition = "WHERE PK_ID = " + item.PK_ID_AREA;
                            rc = dbc.Select(ref errorMessage, whereCondition, ref tB_M_AREA_MAIN);
                            if (rc < 0)
                            {
                                op.returnMessage = errorMessage;
                                op.returnValue = rc;
                                return rc;
                            }
                            if (tB_M_AREA_MAIN != null && tB_M_AREA_MAIN.PK_ID > 0)
                            {
                                defectInfo.areaId = Convert.ToInt32(tB_M_AREA_MAIN.PK_ID_AREA_MAIN);
                            }
                        }
                    }
                    else
                    {
                        defectInfo.defectDescription = Convert.ToString(item.DEFECT_DESCRIPTION);
                    }

                    defectInfo.prevDefectFilePath = Convert.ToString(item.DEFECT_PHOTO_PATH);
                    ipd.defects.Add(defectInfo);
                }
                if (ipd.defects != null && ipd.defects.Count > 0)
                {
                    ipd.vehicleVIN = tmpVehicleDetails.VIN;
                    ipd.shiftId = ip.shiftId;
                    ipd.processCode = tbmProcessDt.PROCESS_CODE;
                    ipd.lineCode = tbmLineDt.LINE_CODE;
                    ipd.userId = ip.userId;
                    ipd.defectSource = (int)Enumerators.VehicleInspection.DefectSource.Mobile;
                    ipd.DivisionId = (int)ip.QIdivisionId;
                    ipd.DefectshopCode = tbmRespShopDt.DEFECT_RESP_SHOP_CD;
                    ipd.IsDeclaredDefectsFromShop = true;
                    ipd.QIdivisionId = (int)ip.QIdivisionId;

                    PostInspectionDefectsDetailsOP opd = new PostInspectionDefectsDetailsOP();
                    PostInspectionDefectsDetailsBL bl1 = new PostInspectionDefectsDetailsBL(ref dbc);

                    rc = bl1.PostInspectionDefectsDetails(ref ipd, ref opd);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                }
            }

            //if (ip.IsInlinerepair && ip.defectSource == (int)Enumerators.VehicleInspection.DefectSource.WebDeclared)
            //{
            //    DataTable tmpdefectstatus = new DataTable();

            //    string query = @"
            //        select ISNULL(LM.CHANGE_DEFECT_STATUS_TO,'') AS DEFECT_STATUS_CHANGE_TO,LM.PK_ID from TB_M_LINE_MASTER LM
            //        JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID_LINE= LM.PK_ID
            //        JOIN TB_R_VEH_DEFECT_H VDH ON VDH.PK_ID_PROCESS = PM.PK_ID
            //        WHERE VDH.PK_ID="+PK_ID_VEH_DEFECT+@"
            //        ";
            //    rc = dbc.SelectQuery(ref errorMessage, query, ref tmpdefectstatus);
            //    string changerepairstatus= tmpdefectstatus.Rows[0]["DEFECT_STATUS_CHANGE_TO"].ToString();
            //    string lineId = tmpdefectstatus.Rows[0]["PK_ID"].ToString();
            //    if (changerepairstatus != "")
            //    {
            //        string insertquery=  @"INSERT INTO TB_R_VEH_DEFECT_D(
            //                        PK_ID_VEH_DEFECT,PK_ID_RESP_SHOP,PK_ID_RANK,PK_ID_LINE,REINSPECTION_DECISION,INLINE_REPAIR_DECISION,CREATED_BY,UPDATE_BY,CREATED_DATE,UPDATE_DATE)
            //                        values({0},{1},{2},{3},'{4}','{5}','VDEM','VDEM',GETDATE(),GETDATE())";

            //        List<string> tmpQueryList = new List<string>();
            //        foreach (var item in ip.defects)
            //        {
            //            List<string> tmpParams = new List<string>();
            //            tmpParams.Add(PK_ID_VEH_DEFECT.ToString());
            //            tmpParams.Add(item.shopId.ToString());
            //            tmpParams.Add(item.rankId.ToString());
            //            tmpParams.Add(lineId);
            //            tmpParams.Add(changerepairstatus);
            //            tmpParams.Add(changerepairstatus);
            //            string Sql = string.Format(insertquery, tmpParams.ToArray());
            //            tmpQueryList.Add(Sql);
            //        }
            //        rc = dbc.ExecuteSql(ref errorMessage, tmpQueryList);
            //        if (rc < 0)
            //        {
            //            log.Error("Error: " + errorMessage);
            //            op.returnMessage = errorMessage;
            //            op.returnValue = rc;
            //            return rc;
            //        }
            //    }
            //}
            return rc;

        }
    }
}
