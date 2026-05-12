using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.VehicleTransaction;
using VDEM.Lib.Database;
using VDEM.Lib.Database.Enumerators;
using VDEM.Lib.Interface.DefectDetails;
using VDEM.Lib.Interface.VehicleInspection;
using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;
using VDEM.Lib.Interface.VehicleTransaction;
using VDEM.Lib.BusinessLogic.Report;
using System.Configuration;
using System.Security.Cryptography;
using SQLitePCL;

namespace VDEM.Lib.BusinessLogic.VehicleInspection
{
    [DataContract]
    public class PostInspectionDefectsDetailsBL : BusinessLogicBC
    {
        public PostInspectionDefectsDetailsBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic Save Area Inspection Details
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns></returns>
        public int PostInspectionDefectsDetailsOld(ref PostInspectionDefectsDetailsIP ip, ref PostInspectionDefectsDetailsOP op)
        {
            String SqlQueryTemplate = String.Empty;
            String SqlQuery = String.Empty;
            String oTempFilePath = String.Empty;
            List<String> sParamValues = null;
            List<String> QuerLists = new List<String>();
            List<String> TempFilePaths = new List<String>();
            DataSet oDsResults = new DataSet();
            DataTable oDtLineDetails = new DataTable();

            if (!string.IsNullOrEmpty(ip.lineCode) && ip.lineCode.Length > 2)
            {
                SqlQuery = @"SELECT IS_MULTILINE FROM TB_M_LINE_MASTER WHERE LINE_CODE = '{0}'";

                List<string> sParams = new List<string>();
                sParams.Add(ip.lineCode.Substring(0, 2));
                SqlQuery = string.Format(SqlQuery, sParams.ToArray());

                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref oDtLineDetails);
                if (oDtLineDetails != null && oDtLineDetails.Rows.Count > 0)
                {
                    bool isMultiLine = false;
                    bool.TryParse(oDtLineDetails.Rows[0]["IS_MULTILINE"].ToString(), out isMultiLine);
                    if(isMultiLine == false)
                    {
                        ip.lineCode = ip.lineCode.Substring(0, 2);
                    }
                }
            }

            #region Defects
            if (ip.defects != null && ip.defects.Count > 0)
            {
                sParamValues = new List<String>();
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

                foreach (DefectInfo oDefectsDetails in ip.defects)
                {
                    oTempFilePath = String.Empty;
                    SqlQuery = String.Empty;
                    sParamValues = new List<String>();
                    if (oDefectsDetails.defectImageInByte != null)
                    {
                        //guid is generated to avoid duplication of file name
                        Guid guid = Guid.NewGuid();
                        oTempFilePath = ip.defectImagePath + "TempDefect\\" + DateTime.Now.ToString("yyyyMMddHHss") + "_" + guid.ToString("N").Substring(0, 10) + ".jpg";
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

                    QuerLists.Add(SqlQuery);
                    log.Info("Defect/Declaration Query: " + SqlQuery);

                }
            }
            #endregion

            #region Area Inspection
            if (ip.areaInspectionDetails != null && ip.areaInspectionDetails.Count > 0)
            {
                sParamValues = new List<String>();
                SqlQueryTemplate = @"
                                        DECLARE @NEXT_SEQNO NUMERIC(18,0)
                                            DECLARE @DEFECT_NO NVARCHAR(30)
                                            DECLARE @CODE NVARCHAR(30)
                                            DECLARE @SHIFT NVARCHAR(30)
                                            DECLARE @AREA_NAME NVARCHAR(50)
                                            DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
                                            DECLARE @PK_ID_PROCESS NUMERIC(18,0)
                                            DECLARE @ABNORMAL_CONDITION_NAME NVARCHAR(100)
                                            DECLARE @INSPECTION_CHECK_ITEM NVARCHAR(100)
                                            DECLARE @INSPECTION_DEPT NVARCHAR(100)
                                            DECLARE @PHOTO_PATH NVARCHAR(200)
                                            DECLARE @PRIORITY NVARCHAR(100)
                                            DECLARE @CATEGORY NVARCHAR(100)
                                            DECLARE @PK_ID_LINE NUMERIC(18,0)
                                            DECLARE @ENTRY_COUNT NUMERIC(18,0)
                                            DECLARE @PK_ID_CHEKITEM_GR_ABR_CON NUMERIC(18,0)
											DECLARE @CONDITION NVARCHAR(100)
											DECLARE @SHOP NVARCHAR(100)
											DECLARE @RANK NVARCHAR(100)
											DECLARE @ZONE NVARCHAR(100)

											DECLARE @USER_ID VARCHAR(50)
											DECLARE @PROCESS_CODE VARCHAR(50)
											DECLARE @VEHICLE_VIN VARCHAR(50)
											DECLARE @CHK_ITEM_ABN_CON_ID NUMERIC(18,0)
											DECLARE @AREA_ID NUMERIC(18,0)
											DECLARE @DECLARATION_TYPE NUMERIC(18,0)
											DECLARE @DEFECT_SOURCE NUMERIC(18,0)
											DECLARE @IS_CLOSED NUMERIC(18,0)
											DECLARE @ACTUAL_VALUE VARCHAR(100)
											DECLARE @SHIFT_ID NUMERIC(18,0)
											DECLARE @LINE_CODE VARCHAR(50)

											SET @USER_ID = '{0}'
											SET @PROCESS_CODE = '{1}'
											SET @VEHICLE_VIN = '{2}'
											SET @CHK_ITEM_ABN_CON_ID = {3}
											SET @AREA_ID = {4}
											SET @DECLARATION_TYPE = {5}
											SET @DEFECT_SOURCE = {6}
											SET @IS_CLOSED = {7}
											SET @ACTUAL_VALUE = '{8}'
											SET @SHIFT_ID = {9}
											SET @LINE_CODE = '{10}'
                                           
											SELECT @PK_ID_PROCESS = PK_ID,@PK_ID_LINE = PK_ID_LINE FROM TB_M_PROCESS_MASTER WITH (NOLOCK)
											WHERE PROCESS_CODE = @PROCESS_CODE AND IS_ACTIVE = 1

                                            SELECT @SHIFT = SHIFT_NAME FROM TB_M_SHIFT_MASTER WITH (NOLOCK) WHERE PK_ID = @SHIFT_ID AND IS_ACTIVE = 1
	                                        SELECT @PK_ID_VEHICLE = PK_ID FROM TB_R_VEHICLE WITH (NOLOCK) WHERE VIN = @VEHICLE_VIN
	                                        SELECT @AREA_NAME = AREA_NAME FROM TB_M_AREA_MASTER WITH (NOLOCK) WHERE IS_ACTIVE = 1 AND PK_ID = @AREA_ID
	                                        SELECT @ENTRY_COUNT = ENTRY_COUNT FROM TB_R_VEH_ENTRY_COUNT WITH (NOLOCK) WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_LINE = @PK_ID_LINE
											IF @DEFECT_SOURCE = 1
											BEGIN
												SET @ENTRY_COUNT = @ENTRY_COUNT + 1
											END

                                            IF @CHK_ITEM_ABN_CON_ID = 0
                                            BEGIN
                                                SET @PK_ID_CHEKITEM_GR_ABR_CON = NULL
												SELECT @CONDITION = 1 FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS AND 
												PK_ID_CHEKITEM_GR_ABR_CON IS NULL AND PK_ID_AREA = @AREA_ID AND DECLARATION_TYPE = @DECLARATION_TYPE AND IS_CLOSED = 0 AND VEHICLE_ENTRY = @ENTRY_COUNT
                                            END
                                            ELSE
                                            BEGIN
                                                SELECT @ABNORMAL_CONDITION_NAME = AC.ABNORMAL_CONDITION_NAME,@INSPECTION_CHECK_ITEM = IC.VEHICLE_INSPECTION_CHECK_ITEM,
                                                @PHOTO_PATH = IC.PHOTO_PATH,@INSPECTION_DEPT = UDM.USER_DEPARTMENT_NAME,@SHOP = DRM.DEFECT_RESP_SHOP_NAME,@RANK = DRAM.DEFECT_RANK_NAME,
                                                @PRIORITY = DPM.DEFECT_PRIORITY_NAME,@CATEGORY = DCM.DEFECT_CATAGORY_NAME,@ZONE = ZM.ZONE_NAME
                                                FROM TB_M_CHKITEM_GR_ABNORML_CON_MAP CGACM
                                                LEFT JOIN TB_M_ABNORMAL_CONDITION AC WITH (NOLOCK) ON CGACM.PK_ID_ABNORMAL_CONDITION = AC.PK_ID
                                                LEFT JOIN TB_M_INSP_CHECKITEM IC WITH (NOLOCK) ON CGACM.PK_ID_INSP_CHEKITEM = IC.PK_ID
                                                LEFT JOIN TB_M_USER_DEPT_MASTER UDM WITH (NOLOCK) ON IC.PK_ID_DEPARTMENT = UDM.PK_ID
                                                LEFT JOIN TB_M_DEFECT_RESP_MASTER DRM WITH (NOLOCK) ON CGACM.PK_ID_DEFECT_RESPONSIBILITY = DRM.PK_ID
												LEFT JOIN TB_M_DEFECT_RANK_MASTER DRAM WITH (NOLOCK) ON CGACM.PK_ID_DEFECT_RANK = DRAM.PK_ID
                                                LEFT JOIN TB_M_DEFECT_PRIORITY_MASTER DPM WITH (NOLOCK) ON IC.PK_ID_DEFECT_PRIORITY = DPM.PK_ID
                                                LEFT JOIN TB_M_DEFECT_CATAGORY_MASTER DCM WITH (NOLOCK) ON CGACM.PK_ID_DEFECT_CATEGORY = DCM.PK_ID
												LEFT JOIN TB_M_ZONE_MASTER ZM WITH (NOLOCK) ON ZM.PK_ID = IC.PK_ID_VEHICLE_ZONE
                                                WHERE CGACM.IS_ACTIVE = 1 AND CGACM.PK_ID = @CHK_ITEM_ABN_CON_ID
                            
                                                SET @PK_ID_CHEKITEM_GR_ABR_CON = @CHK_ITEM_ABN_CON_ID
												SELECT @CONDITION = 1 FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS AND 
												PK_ID_CHEKITEM_GR_ABR_CON = @PK_ID_CHEKITEM_GR_ABR_CON AND DECLARATION_TYPE = @DECLARATION_TYPE AND IS_CLOSED = 0 AND VEHICLE_ENTRY = @ENTRY_COUNT
                                            END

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
	                                            
	                                        IF ISNULL(@CONDITION,2) = 2
	                                        BEGIN
                                                IF @CHK_ITEM_ABN_CON_ID = 0
                                                BEGIN
                                                    IF EXISTS(SELECT 1 FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS AND 
		                                            PK_ID_CHEKITEM_GR_ABR_CON IS NULL AND PK_ID_AREA = @AREA_ID AND DECLARATION_TYPE = @DECLARATION_TYPE AND IS_REOCCURED = 0)
                                                    BEGIN
                                                        UPDATE TB_R_VEH_DEFECT_H SET IS_REOCCURED = 1,IS_CLOSED = 1 WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS AND 
		                                                PK_ID_CHEKITEM_GR_ABR_CON IS NULL AND PK_ID_AREA = @AREA_ID AND DECLARATION_TYPE = @DECLARATION_TYPE AND IS_REOCCURED = 0
                                                    END
                                                END
                                                ELSE
                                                BEGIN
                                                    IF EXISTS(SELECT 1 FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS AND 
		                                            PK_ID_CHEKITEM_GR_ABR_CON = @CHK_ITEM_ABN_CON_ID AND DECLARATION_TYPE = @DECLARATION_TYPE AND IS_REOCCURED = 0)
                                                    BEGIN
                                                        UPDATE TB_R_VEH_DEFECT_H SET IS_REOCCURED = 1,IS_CLOSED = 1 WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS AND 
		                                                PK_ID_CHEKITEM_GR_ABR_CON = @CHK_ITEM_ABN_CON_ID AND DECLARATION_TYPE = @DECLARATION_TYPE AND IS_REOCCURED = 0
                                                    END
                                                END

		                                        INSERT INTO TB_R_VEH_DEFECT_H(
		                                        PK_ID_CHEKITEM_GR_ABR_CON,PK_ID_VEHICLE,PK_ID_PROCESS,DEFECT_NO,DECLARATION_TYPE,DEFECT_SOURCE,DEFECT_PROIRITY,DEFECT_CATAGORY,PK_ID_AREA,VEHICLE_AREA,INSPECTION_CHECK_ITEM,
		                                        ABNORMILITY_CONDITION,DEFECT_PHOTO_PATH,DEFECT_RANK,DEFECT_RESP_SHOP,ACTUAL_VALUE,INSPECTION_DEPT,PROCESS_CD,IS_CLOSED,CREATED_BY,CREATED_DATE,VEHICLE_ENTRY,IS_REOCCURED,VEHICLE_ZONE
		                                        )
		                                        VALUES(@PK_ID_CHEKITEM_GR_ABR_CON,@PK_ID_VEHICLE,@PK_ID_PROCESS,@DEFECT_NO,@DECLARATION_TYPE,@DEFECT_SOURCE,@PRIORITY,@CATEGORY,@AREA_ID,@AREA_NAME,
												@INSPECTION_CHECK_ITEM,@ABNORMAL_CONDITION_NAME,@PHOTO_PATH,@RANK,@SHOP,@ACTUAL_VALUE,@INSPECTION_DEPT,@PROCESS_CODE,@IS_CLOSED,@USER_ID,GETDATE(),@ENTRY_COUNT,0,@ZONE)
		                                           
		                                        UPDATE TB_M_DEFECT_SEQUENCE SET SEQ_NO = SEQ_NO + 1 WHERE DEFECT_NO = @CODE AND CAST(DEFECT_DATE AS DATE) = CAST(GETDATE() AS DATE)

	                                        END";

                foreach (CheckItemDetails ocheckItem in ip.areaInspectionDetails)
                {
                    sParamValues = new List<string>();
                    sParamValues.Add(ip.userId);
                    sParamValues.Add(ip.processCode);
                    sParamValues.Add(ip.vehicleVIN);
                    sParamValues.Add(ocheckItem.chkItemAbnConId.ToString());
                    sParamValues.Add(ocheckItem.areaId.ToString());
                    sParamValues.Add(ocheckItem.declarationType.ToString());
                    sParamValues.Add(ip.defectSource.ToString());
                    sParamValues.Add(ocheckItem.isClosed.ToString());
                    sParamValues.Add(ocheckItem.actualValue);
                    sParamValues.Add(ip.shiftId.ToString());
                    sParamValues.Add(ip.lineCode);
                    SqlQuery = string.Format(SqlQueryTemplate, sParamValues.ToArray());

                    QuerLists.Add(SqlQuery);
                    log.Info("Area defect Query: " + SqlQuery);
                }
            }
            #endregion

            #region Spec inspection
            if (ip.specInspectionDetails != null && ip.specInspectionDetails.Count > 0)
            {
                sParamValues = new List<String>();
                SqlQueryTemplate = @"
                                        DECLARE @NEXT_SEQNO INT
                                            DECLARE @DEFECT_NO NVARCHAR(30)
                                            DECLARE @CODE NVARCHAR(30)
                                            DECLARE @SHIFT NVARCHAR(30)
                                            DECLARE @PK_ID_VEHICLE INT
                                            DECLARE @PK_ID_PROCESS INT
                                            DECLARE @ABNORMAL_CONDITION_NAME NVARCHAR(100)
                                            DECLARE @INSPECTION_CHECK_ITEM NVARCHAR(100)
                                            DECLARE @INSPECTION_DEPT NVARCHAR(100)
                                            DECLARE @PHOTO_PATH NVARCHAR(200)
                                            DECLARE @PK_ID_LINE NUMERIC(18,0)
                                            DECLARE @ENTRY_COUNT NUMERIC(18,0)
											DECLARE @SHOP NVARCHAR(50)
											DECLARE @RANK NVARCHAR(50)
											DECLARE @ZONE NVARCHAR(50)
                                            DECLARE @CATEGORY NVARCHAR(100)
                                            DECLARE @PRIORITY NVARCHAR(100)

											DECLARE @USER_ID VARCHAR(50)
											DECLARE @PROCESS_CODE VARCHAR(50)
											DECLARE @VEHICLE_VIN VARCHAR(50)
											DECLARE @SPEC_CHECK_ITEM_MAP_ID NUMERIC(18,0)
											DECLARE @SELECTED_SPEC_CONDITION_ID NUMERIC(18,0)
											DECLARE @DECLARATION_TYPE NUMERIC(18,0)
											DECLARE @DEFECT_SOURCE NUMERIC(18,0)
											DECLARE @IS_CLOSED NUMERIC(18,0)
											DECLARE @SHIFT_ID NUMERIC(18,0)
											DECLARE @LINE_CODE VARCHAR(50)
                                            DECLARE @GALC_DEFECTDESC VARCHAR(50)

											SET @USER_ID = '{0}'
											SET @PROCESS_CODE = '{1}'
											SET @VEHICLE_VIN = '{2}'
											SET @SPEC_CHECK_ITEM_MAP_ID = {3}
											SET @SELECTED_SPEC_CONDITION_ID = {4}
											SET @DECLARATION_TYPE = {5}
											SET @DEFECT_SOURCE = {6}
											SET @IS_CLOSED = {7}
											SET @SHIFT_ID = {8}
											SET @LINE_CODE = '{9}'
                                            SET @GALC_DEFECTDESC = '{10}'

                                            SELECT @ABNORMAL_CONDITION_NAME = SPEC_CONDITION,@PHOTO_PATH = PHOTO_PATH,@CATEGORY = DCM.DEFECT_CATAGORY_NAME FROM TB_M_SPEC_CONDITION SC WITH (NOLOCK)
                                            LEFT JOIN TB_M_DEFECT_CATAGORY_MASTER DCM WITH (NOLOCK) ON DCM.PK_ID = SC.PK_ID_DEFECT_CATEGORY
                                            WHERE SC.IS_ACTIVE = 1 AND SC.PK_ID = @SELECTED_SPEC_CONDITION_ID

                                            SELECT @INSPECTION_CHECK_ITEM = SCMTR.SPEC_CHECK_ITEM_NAME,@INSPECTION_DEPT = UDM.USER_DEPARTMENT_NAME,
											@SHOP = DRM.DEFECT_RESP_SHOP_NAME,@RANK = DRAM.DEFECT_RANK_NAME,@ZONE = ZM.ZONE_NAME,@PRIORITY = DPM.DEFECT_PRIORITY_NAME
                                            FROM TB_M_SPEC_CHECKLIST_MAPPING SCM
                                            LEFT JOIN TB_M_SPEC_CHECKLIST_MASTER SCMTR WITH (NOLOCK) ON SCM.PK_ID_SPEC_CHECK_ITEM = SCMTR.PK_ID 
                                            LEFT JOIN TB_M_USER_DEPT_MASTER UDM WITH (NOLOCK) ON SCMTR.PK_ID_DEPARTMENT = UDM.PK_ID 
											LEFT JOIN TB_M_DEFECT_RESP_MASTER DRM WITH (NOLOCK) ON SCMTR.PK_ID_DEFECT_RESPONSIBILITY = DRM.PK_ID
											LEFT JOIN TB_M_DEFECT_RANK_MASTER DRAM WITH (NOLOCK) ON SCMTR.PK_ID_DEFECT_RANK = DRAM.PK_ID
                                            LEFT JOIN TB_M_DEFECT_PRIORITY_MASTER DPM WITH (NOLOCK) ON SCMTR.PK_ID_DEFECT_PRIORITY = DPM.PK_ID
											LEFT JOIN TB_M_ZONE_MASTER ZM WITH (NOLOCK) ON ZM.PK_ID = SCMTR.PK_ID_VEHICLE_ZONE
                                            WHERE SCM.IS_ACTIVE = 1 AND SCM.PK_ID = @SPEC_CHECK_ITEM_MAP_ID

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

	                                        SELECT @PK_ID_PROCESS = PK_ID FROM TB_M_PROCESS_MASTER WITH (NOLOCK) WHERE IS_ACTIVE = 1 AND PROCESS_CODE = @PROCESS_CODE
	                                        SELECT @PK_ID_VEHICLE = PK_ID FROM TB_R_VEHICLE WITH (NOLOCK) WHERE VIN = @VEHICLE_VIN
	                                        SELECT @ENTRY_COUNT = ENTRY_COUNT FROM TB_R_VEH_ENTRY_COUNT WITH (NOLOCK) WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_LINE = @PK_ID_LINE
											IF @DEFECT_SOURCE = 1
											BEGIN
												SET @ENTRY_COUNT = @ENTRY_COUNT + 1
											END

	                                        IF NOT EXISTS(SELECT 1 FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS AND 
                                                PK_ID_SPEC_CHECK_ITEM_MAP = @SPEC_CHECK_ITEM_MAP_ID AND DECLARATION_TYPE = @DECLARATION_TYPE AND IS_CLOSED = 0 AND VEHICLE_ENTRY = @ENTRY_COUNT)
	                                        BEGIN
                                                IF EXISTS(SELECT 1 FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS AND 
		                                        PK_ID_SPEC_CHECK_ITEM_MAP = @SPEC_CHECK_ITEM_MAP_ID AND DECLARATION_TYPE = @DECLARATION_TYPE AND IS_REOCCURED = 0)
                                                BEGIN
                                                    UPDATE TB_R_VEH_DEFECT_H SET IS_REOCCURED = 1,IS_CLOSED = 1 WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS AND 
		                                            PK_ID_SPEC_CHECK_ITEM_MAP = @SPEC_CHECK_ITEM_MAP_ID AND DECLARATION_TYPE = @DECLARATION_TYPE AND IS_REOCCURED = 0
                                                END

		                                        INSERT INTO TB_R_VEH_DEFECT_H(
												PK_ID_SPEC_CHECK_ITEM_MAP,PK_ID_SELECTED_SPEC_CON,PK_ID_VEHICLE,PK_ID_PROCESS,DEFECT_NO,DECLARATION_TYPE,DEFECT_SOURCE,DEFECT_PROIRITY,DEFECT_CATAGORY,
		                                        INSPECTION_CHECK_ITEM,ABNORMILITY_CONDITION,DEFECT_PHOTO_PATH,DEFECT_RANK,DEFECT_RESP_SHOP,INSPECTION_DEPT,PROCESS_CD,IS_CLOSED,CREATED_BY,CREATED_DATE,VEHICLE_ENTRY,IS_REOCCURED,VEHICLE_ZONE,DEFECT_DESCRIPTION
												)
		                                        values(@SPEC_CHECK_ITEM_MAP_ID,@SELECTED_SPEC_CONDITION_ID,@PK_ID_VEHICLE,@PK_ID_PROCESS,@DEFECT_NO,@DECLARATION_TYPE,@DEFECT_SOURCE,@PRIORITY,@CATEGORY,@INSPECTION_CHECK_ITEM,
												@ABNORMAL_CONDITION_NAME,@PHOTO_PATH,@RANK,@SHOP,@INSPECTION_DEPT,@PROCESS_CODE,@IS_CLOSED,@USER_ID,GETDATE(),@ENTRY_COUNT,0,@ZONE,@GALC_DEFECTDESC)
		                                           
		                                        UPDATE TB_M_DEFECT_SEQUENCE SET SEQ_NO = SEQ_NO + 1 WHERE DEFECT_NO = @CODE AND CAST(DEFECT_DATE AS DATE) = CAST(GETDATE() AS DATE)
	                                        END";


                foreach (SpecificationDetails oSpecDetails in ip.specInspectionDetails)
                {
                    sParamValues = new List<String>();
                    sParamValues.Add(ip.userId);
                    sParamValues.Add(ip.processCode);
                    sParamValues.Add(ip.vehicleVIN);
                    sParamValues.Add(oSpecDetails.specCheckItemMapId.ToString());
                    sParamValues.Add(oSpecDetails.selectedSpecConditionId.ToString());
                    sParamValues.Add(oSpecDetails.declarationType.ToString());
                    sParamValues.Add(ip.defectSource.ToString());
                    sParamValues.Add(oSpecDetails.isClosed.ToString());
                    sParamValues.Add(ip.shiftId.ToString());
                    sParamValues.Add(ip.lineCode);
                    sParamValues.Add(oSpecDetails.GALCDefectDescription);
                    SqlQuery = string.Format(SqlQueryTemplate, sParamValues.ToArray());

                    QuerLists.Add(SqlQuery);
                    log.Info("Spec defect Query: " + SqlQuery);
                }
            }
            #endregion

            #region Pending Areas
            if (ip.pendingAreaInspectionDetails != null && ip.pendingAreaInspectionDetails.Count > 0)
            {
                sParamValues = new List<String>();
                SqlQueryTemplate = @"
                                         DECLARE @AREA_NAME NVARCHAR(50)
                                        DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
                                        DECLARE @PK_ID_PROCESS NUMERIC(18,0)
                                        DECLARE @PK_ID_LINE NUMERIC(18,0)
                                        DECLARE @ENTRY_COUNT NUMERIC(18,0)

										DECLARE @USER_ID VARCHAR(50)
										DECLARE @PROCESS_CODE VARCHAR(50)
										DECLARE @VEHICLE_VIN VARCHAR(50)
										DECLARE @AREA_ID NUMERIC(18,0)
										DECLARE @DEFECT_DESCRIPTION VARCHAR(150)
                                        DECLARE @SHOP_NAME NVARCHAR(100)
										DECLARE @DECLARATION_TYPE NUMERIC(18,0)
										DECLARE @IS_CLOSED NUMERIC(18,0)
										DECLARE @DEFECT_SOURCE NUMERIC(18,0)
										DECLARE @PK_ID_REASON NUMERIC(18,0)

										SET @USER_ID = '{0}'
										SET @PROCESS_CODE = '{1}'
										SET @VEHICLE_VIN = '{2}'
										SET @AREA_ID = {3}
										SET @PK_ID_REASON = {4}
										SET @DECLARATION_TYPE = {5}
										SET @IS_CLOSED = {6}
										SET @DEFECT_SOURCE = {7}

										IF @AREA_ID = 0
										BEGIN
											SET @AREA_ID = NULL
										END

                                        SELECT @PK_ID_PROCESS = PK_ID,@PK_ID_LINE = PK_ID_LINE FROM TB_M_PROCESS_MASTER WITH (NOLOCK) WHERE IS_ACTIVE = 1 AND PROCESS_CODE = @PROCESS_CODE
                                        SELECT @PK_ID_VEHICLE = PK_ID FROM TB_R_VEHICLE WITH (NOLOCK) WHERE VIN = @VEHICLE_VIN
                                        SELECT @AREA_NAME = AREA_NAME FROM TB_M_AREA_MASTER WITH (NOLOCK) WHERE IS_ACTIVE = 1 AND PK_ID = @AREA_ID
										SELECT @DEFECT_DESCRIPTION = RM.REASON,@SHOP_NAME = DRM.DEFECT_RESP_SHOP_NAME FROM TB_M_REASON_MASTER RM WITH (NOLOCK)
                                            LEFT JOIN TB_M_DEFECT_RESP_MASTER DRM WITH (NOLOCK) ON DRM.PK_ID = RM.PK_ID_DEFECT_RESPONSIBILITY
                                            WHERE RM.IS_ACTIVE = 1 AND RM.PK_ID = @PK_ID_REASON
                                        SELECT @ENTRY_COUNT = ENTRY_COUNT FROM TB_R_VEH_ENTRY_COUNT WITH (NOLOCK) WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_LINE = @PK_ID_LINE

                                        IF @DEFECT_SOURCE = 1
										BEGIN
											SET @ENTRY_COUNT = @ENTRY_COUNT + 1
										END

                                        IF NOT EXISTS(SELECT 1 FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS AND ISNULL(PK_ID_AREA,0) = ISNULL(@AREA_ID,0) AND 
                                            DECLARATION_TYPE = @DECLARATION_TYPE AND IS_CLOSED = 0 AND VEHICLE_ENTRY = @ENTRY_COUNT)
                                        BEGIN
                                            IF EXISTS(SELECT 1 FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS AND 
	                                        PK_ID_AREA = @AREA_ID AND DECLARATION_TYPE = @DECLARATION_TYPE AND IS_REOCCURED = 0)
                                            BEGIN
                                                UPDATE TB_R_VEH_DEFECT_H SET IS_REOCCURED = 1,IS_CLOSED = 1 WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS AND 
	                                            PK_ID_AREA = @AREA_ID AND DECLARATION_TYPE = @DECLARATION_TYPE AND IS_REOCCURED = 0
                                            END

	                                        INSERT INTO TB_R_VEH_DEFECT_H(PK_ID_VEHICLE,PK_ID_PROCESS,DECLARATION_TYPE,DEFECT_SOURCE,PK_ID_AREA,VEHICLE_AREA,DEFECT_DESCRIPTION,PROCESS_CD,DEFECT_RESP_SHOP,
	                                        IS_CLOSED,CREATED_BY,CREATED_DATE,VEHICLE_ENTRY,IS_REOCCURED,PK_ID_REASON
	                                        )
	                                        VALUES(@PK_ID_VEHICLE,@PK_ID_PROCESS,@DECLARATION_TYPE,@DEFECT_SOURCE,@AREA_ID,@AREA_NAME,@DEFECT_DESCRIPTION,@PROCESS_CODE,@SHOP_NAME,@IS_CLOSED,@USER_ID,GETDATE(),@ENTRY_COUNT,0,@PK_ID_REASON)
	                                        
                                        END";

                foreach (PendingAreaInspectionDetails oAreaDetails in ip.pendingAreaInspectionDetails)
                {
                    sParamValues = new List<String>();
                    sParamValues.Add(ip.userId);
                    sParamValues.Add(ip.processCode);
                    sParamValues.Add(ip.vehicleVIN);
                    sParamValues.Add(oAreaDetails.areaId.ToString());
                    sParamValues.Add(oAreaDetails.reasonId.ToString());
                    sParamValues.Add(oAreaDetails.declarationType.ToString());
                    sParamValues.Add(oAreaDetails.isClosed.ToString());
                    sParamValues.Add(ip.defectSource.ToString());
                    SqlQuery = string.Format(SqlQueryTemplate, sParamValues.ToArray());

                    QuerLists.Add(SqlQuery);
                    log.Info("Pending Area defect Query: " + SqlQuery);
                }
            }
            #endregion

            #region Pending Specs
            if (ip.pendingSpecInspectionDetails != null && ip.pendingSpecInspectionDetails.Count > 0)
            {
                sParamValues = new List<String>();
                SqlQueryTemplate = @"
                                         DECLARE @AREA_NAME NVARCHAR(50)
                                        DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
                                        DECLARE @PK_ID_PROCESS NUMERIC(18,0)
                                        DECLARE @INSPECTION_CHECK_ITEM NVARCHAR(100)
                                        DECLARE @INSPECTION_DEPT NVARCHAR(100)
                                        DECLARE @PK_ID_LINE NUMERIC(18,0)
                                        DECLARE @ENTRY_COUNT NUMERIC(18,0)
										DECLARE @SHOP NVARCHAR(100)
										DECLARE @RANK NVARCHAR(100)
										DECLARE @ZONE NVARCHAR(100)
										DECLARE @PRIORITY NVARCHAR(100)
                                        DECLARE @PK_ID_REASON NUMERIC(18,0)

										DECLARE @USER_ID VARCHAR(50)
										DECLARE @PROCESS_CODE VARCHAR(50)
										DECLARE @VEHICLE_VIN VARCHAR(50)
										DECLARE @SPEC_ID NUMERIC(18,0)
										DECLARE @DEFECT_DESCRIPTION VARCHAR(150)
										DECLARE @DECLARATION_TYPE NUMERIC(18,0)
										DECLARE @IS_CLOSED NUMERIC(18,0)
										DECLARE @DEFECT_SOURCE NUMERIC(18,0)

										SET @USER_ID = '{0}'
										SET @PROCESS_CODE = '{1}'
										SET @VEHICLE_VIN = '{2}'
										SET @SPEC_ID = {3}
										SET @DEFECT_DESCRIPTION = '{4}'
										SET @DECLARATION_TYPE = {5}
										SET @IS_CLOSED = {6}
										SET @DEFECT_SOURCE = {7}

                                        SELECT @PK_ID_REASON = RM.PK_ID FROM TB_M_REASON_MASTER RM
                                        WHERE RM.IS_ACTIVE = 1 AND RM.REASON = 'INSPECTION MISS'

                                        SELECT @INSPECTION_CHECK_ITEM = SCMTR.SPEC_CHECK_ITEM_NAME,@INSPECTION_DEPT = UDM.USER_DEPARTMENT_NAME, 
										@SHOP = DRM.DEFECT_RESP_SHOP_NAME,@RANK = DRAM.DEFECT_RANK_NAME,@ZONE = ZM.ZONE_NAME,@PRIORITY = DPM.DEFECT_PRIORITY_NAME
										FROM TB_M_SPEC_CHECKLIST_MAPPING SCM WITH (NOLOCK)
                                        JOIN TB_M_SPEC_CHECKLIST_MASTER SCMTR WITH (NOLOCK) ON SCM.PK_ID_SPEC_CHECK_ITEM = SCMTR.PK_ID 
										LEFT JOIN TB_M_DEFECT_RESP_MASTER DRM WITH (NOLOCK) ON SCMTR.PK_ID_DEFECT_RESPONSIBILITY = DRM.PK_ID
										LEFT JOIN TB_M_DEFECT_RANK_MASTER DRAM WITH (NOLOCK) ON SCMTR.PK_ID_DEFECT_RANK = DRAM.PK_ID
										LEFT JOIN TB_M_DEFECT_PRIORITY_MASTER DPM WITH (NOLOCK) ON SCMTR.PK_ID_DEFECT_PRIORITY = DPM.PK_ID
										LEFT JOIN TB_M_ZONE_MASTER ZM WITH (NOLOCK) ON ZM.PK_ID = SCMTR.PK_ID_VEHICLE_ZONE
                                        LEFT JOIN TB_M_USER_DEPT_MASTER UDM WITH (NOLOCK) ON SCMTR.PK_ID_DEPARTMENT = UDM.PK_ID WHERE SCM.IS_ACTIVE = 1 AND SCM.PK_ID = @SPEC_ID

                                        SELECT @PK_ID_PROCESS = PK_ID,@PK_ID_LINE = PK_ID_LINE FROM TB_M_PROCESS_MASTER WITH (NOLOCK) WHERE IS_ACTIVE = 1 AND PROCESS_CODE = @PROCESS_CODE
                                        SELECT @PK_ID_VEHICLE = PK_ID FROM TB_R_VEHICLE WITH (NOLOCK) WHERE VIN = @VEHICLE_VIN
                                        SELECT @ENTRY_COUNT = ENTRY_COUNT FROM TB_R_VEH_ENTRY_COUNT WITH (NOLOCK) WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_LINE = @PK_ID_LINE

										IF @DEFECT_SOURCE = 1
										BEGIN
											SET @ENTRY_COUNT = @ENTRY_COUNT + 1
										END

                                        IF NOT EXISTS(SELECT 1 FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS AND 
                                            PK_ID_SPEC_CHECK_ITEM_MAP = @SPEC_ID AND DECLARATION_TYPE = @DECLARATION_TYPE AND IS_CLOSED = 0 AND VEHICLE_ENTRY = @ENTRY_COUNT)
                                        BEGIN
                                            IF EXISTS(SELECT 1 FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS AND 
	                                        PK_ID_SPEC_CHECK_ITEM_MAP = @SPEC_ID  AND DECLARATION_TYPE = @DECLARATION_TYPE AND IS_REOCCURED = 0)
                                            BEGIN
                                            UPDATE TB_R_VEH_DEFECT_H SET IS_REOCCURED = 1,IS_CLOSED = 1 WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS AND 
	                                                                                    PK_ID_SPEC_CHECK_ITEM_MAP = @SPEC_ID  AND DECLARATION_TYPE = @DECLARATION_TYPE AND IS_REOCCURED = 0
                                            END

	                                        INSERT INTO TB_R_VEH_DEFECT_H(PK_ID_SPEC_CHECK_ITEM_MAP,PK_ID_VEHICLE,PK_ID_PROCESS,DECLARATION_TYPE,DEFECT_SOURCE,DEFECT_PROIRITY,
	                                        INSPECTION_CHECK_ITEM,INSPECTION_DEPT,DEFECT_DESCRIPTION,PROCESS_CD,IS_CLOSED,DEFECT_RANK,DEFECT_RESP_SHOP,VEHICLE_ZONE,PK_ID_REASON,
	                                        CREATED_BY,CREATED_DATE,VEHICLE_ENTRY,IS_REOCCURED)
	                                        values(@SPEC_ID,@PK_ID_VEHICLE,@PK_ID_PROCESS,@DECLARATION_TYPE,@DEFECT_SOURCE,@PRIORITY,@INSPECTION_CHECK_ITEM,@INSPECTION_DEPT,
											@DEFECT_DESCRIPTION,@PROCESS_CODE,@IS_CLOSED,@RANK,@SHOP,@ZONE,@PK_ID_REASON,@USER_ID,GETDATE(),@ENTRY_COUNT,0)
	                                        
                                        END";

                foreach (PendingSpecInspectionDetails oSpecDetails in ip.pendingSpecInspectionDetails)
                {
                    sParamValues = new List<String>();
                    sParamValues.Add(ip.userId);
                    sParamValues.Add(ip.processCode);
                    sParamValues.Add(ip.vehicleVIN);
                    sParamValues.Add(oSpecDetails.specId.ToString());
                    sParamValues.Add(oSpecDetails.defectDescription);
                    sParamValues.Add(oSpecDetails.declarationType.ToString());
                    sParamValues.Add(oSpecDetails.isClosed.ToString());
                    sParamValues.Add(ip.defectSource.ToString());
                    SqlQuery = string.Format(SqlQueryTemplate, sParamValues.ToArray());

                    QuerLists.Add(SqlQuery);
                    log.Info("Pending Spec defect Query: " + SqlQuery);
                }
            }
            #endregion

            //On caling PostInspectionDefectsDetails() action_initiated column is updated to 1 against the scanHistoryId provided with input details.

            string ScanHistoryUpdtQuer = "UPDATE TB_R_VEH_PR_SCAN_HIST SET ACTION_INITIATED = 1 WHERE PK_ID = " + ip.scanHistoryId;
            QuerLists.Add(ScanHistoryUpdtQuer);

            log.Info("Start PostInspectionDefectsDetails() Execute Insert queries UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);
            log.Info("Inspection Defects Count: " + (QuerLists.Count - 1));

            rc = dbc.ExecuteSql(ref errorMessage, QuerLists, ref oDsResults);

            log.Info("End PostInspectionDefectsDetails() Execute Insert queries UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);
            if (rc >= 0)
            {
                if (oDsResults != null && oDsResults.Tables != null)
                {
                    for (int itr = 0; itr < ip.defects.Count; itr++)
                    {
                        if (oDsResults.Tables[itr].Rows != null && oDsResults.Tables[0].Rows.Count > 0)
                        {
                            string defectNo = oDsResults.Tables[itr].Rows[0]["DEFECT_NO"].ToString();
                            oTempFilePath = oDsResults.Tables[itr].Rows[0]["TEMP_PATH"].ToString();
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
            else
            {
                foreach (String oSql in TempFilePaths)
                {
                    File.Delete(oSql);
                }
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            return rc;
        }

        public int PostInspectionDefectsDetails(ref PostInspectionDefectsDetailsIP ip, ref PostInspectionDefectsDetailsOP op)
        {
            String SqlInsertQueryTemplate = String.Empty;
            String SqlQueryMasterDataTemplate = String.Empty;
            String SqlQueryFamilyDataTemplate = String.Empty;
            String SqlQueryFamilyInsertTemplate = String.Empty;
            String SqlQueryCriteriaDataTemplate = String.Empty;
            String SqlQuerySkipDataTemplate =String.Empty;
            String SqlQuery = String.Empty;
            String SqlQueryForCriteria = String.Empty;
            String oTempFilePath = String.Empty;
            List<String> sParamValues = null;
            List<String> sCriteriaParamValues = null;
            List<String> sSkipParamValues = null;
            List<String> QuerLists = new List<String>();
            List<String> CriteriaQuerLists = new List<String>();
            List<String> SkipQuerLists = new List<String>();
            List<String> TempFilePaths = new List<String>();
            DataSet oDsResults = new DataSet();
            DataSet oDsDataResults = new DataSet();
            DataTable tmpisTable = new DataTable();
            DataTable oDtLineDetails = new DataTable();
            DataTable oDtMasterDetails = new DataTable();
            DataTable oDtSkipDetails = new DataTable();
            TB_R_VEHICLE tmpVehicleDetails = new TB_R_VEHICLE();
            TB_R_SUBASSEMBLY tmpSubAssembly = new TB_R_SUBASSEMBLY();
            TB_R0_SUBASSEMBLY tmpR0SubAssy = new TB_R0_SUBASSEMBLY();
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
            List<decimal> declarationPkIds = new List<decimal>();
            List<int> PendingAreas = new List<int>();
            List<int> PendingSpecs = new List<int>();
            int pk_id = 0;
            string StandardSpecQR = string.Empty;
            List<SpecificationDetails> Familydefects = new List<SpecificationDetails>();
            List<SpecificationDetails> tmpFamilyDefects = new List<SpecificationDetails>();
            List<TB_R_FAMILY_VEH_DEFECT_H> specFamilyDefects = new List<TB_R_FAMILY_VEH_DEFECT_H>();
            String FamilyInsertQuery = String.Empty;
            String InsertSqlQuery = String.Empty;
            List<String> InsertQuerLists = new List<String>();
            List<TB_R_VEH_DEFECT_H> tmpSubAssyDefect = new List<TB_R_VEH_DEFECT_H>();
            List<int> PendingMarriageId = new List<int>();
            PostVehicleApplicableIdDetailsOP rca = new PostVehicleApplicableIdDetailsOP();
            TB_R_SUBASSEMBLY tbrSubAssyDtls = new TB_R_SUBASSEMBLY();
            TB_M_PROCESS_MASTER tbmProcessDtls = new TB_M_PROCESS_MASTER();
            TB_R_VEHICLE tbrVehDtls = new TB_R_VEHICLE();
            TB_M_AREA_MASTER tB_M_AREA_MAIN = new TB_M_AREA_MASTER();
            TB_M_LINE_MASTER tmpLineMasterForMandatory = new TB_M_LINE_MASTER();
            string multiLineCode = string.Empty;

            log.Info("PostInspectionDefectsDetails() : Input :  " + Serialize(ip));

            if (!string.IsNullOrEmpty(ip.userId))
            {
                DataTable oDtShiftDetails = new DataTable();
                SqlQuery = @"DECLARE @PK_ID_SHIFT_TIMING INT
                            SELECT @PK_ID_SHIFT_TIMING = PK_ID FROM TB_M_SHIFT_TIMING_MASTER WITH (NOLOCK) WHERE Convert(Time, GetDate()) >= FROM_TIME AND 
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
                    multiLineCode = ip.lineCode;
                    bool.TryParse(oDtLineDetails.Rows[0]["IS_MULTILINE"].ToString(), out isMultiLine);
                    if (isMultiLine == true)
                    {
                        ip.lineCode = ip.lineCode.Substring(0, 2);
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
                    whereCondition = tmpSubAssembly.PK_ID_VEHICLE != 0 ? "Where PK_ID=" + tmpSubAssembly.PK_ID_VEHICLE : "Where PK_ID=" + tmpR0SubAssy.PK_ID_VEHICLE;
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpveh);
                    if (rc < 0)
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

            if(ip.qHoldInspectionDetails != null && ip.qHoldInspectionDetails.Count > 0)
            {
                whereCondition = $@";
            WITH LatestLine AS (
                SELECT TOP(1) PK_ID_LINE
                FROM TB_R_VEH_PR_SCAN_HIST
                WHERE PK_ID_VEHICLE = {tmpVehicleDetails.PK_ID} and PK_ID_DIVISION=2
                ORDER BY SCANNED_DATE DESC
            )
            SELECT LM.*,DM.PK_ID AS PK_ID_INSPECTION_DEPT, DM.USER_DEPARTMENT_NAME AS INSPECTION_DEPT
            FROM LatestLine LL
            JOIN TB_M_LINE_MASTER LM ON LL.PK_ID_LINE = LM.PK_ID
            JOIN TB_M_USER_DEPT_MASTER DM ON LM.PK_ID_DEPT = DM.PK_ID
           ;";

                rc = dbc.ExecuteSql(ref errorMessage, whereCondition, ref tmpLineDetails);

                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }


                if (tmpLineDetails.Rows.Count == 0)
                {
                    errorMessage = "No data found for the provided vehicle details.";
                    op.returnMessage = errorMessage;
                    op.returnValue = -1;
                    return -1;
                }
                decimal QRlineID = ip.QrLineCode;
                int kakulineID = ip.KakuInspection;
                if (QRlineID == kakulineID)
                {
                    whereCondition = $@"select TOP 1 PM.*,LM.LINE_CODE  from TB_M_PROCESS_MASTER PM
                        LEFT JOIN TB_M_LINE_MASTER LM ON PM.PK_ID_LINE = LM.PK_ID
                        where PM.PK_ID_LINE = 12 and PM.IS_ACTIVE = 1 order by PK_ID";
                }
                else
                {
                                    whereCondition = $@";
                            WITH LatestLine AS (
                                SELECT TOP(1) PK_ID_PROCESS,PK_ID_LINE 
                                FROM TB_R_VEH_PR_SCAN_HIST
                                WHERE PK_ID_VEHICLE = {tmpVehicleDetails.PK_ID} and PK_ID_DIVISION = 2 and PK_ID_PROCESS > 0 and ACTION_INITIATED = 1 and PK_ID_LINE = " + QRlineID + @"
                                ORDER BY SCANNED_DATE DESC
                            ),
                            LatestProcess AS (
                                SELECT TOP(1)  PM.*
                                FROM TB_M_PROCESS_MASTER PM
                                WHERE PK_ID = (SELECT PK_ID_PROCESS FROM LatestLine)
                            )
                            SELECT LP.*,LM.LINE_CODE,LM.IS_MANDATORY
                            FROM LatestLine LL
                            JOIN TB_M_LINE_MASTER LM ON LL.PK_ID_LINE = LM.PK_ID
                            JOIN LatestProcess LP ON LM.PK_ID = LP.PK_ID_LINE;";
                }
            rc = dbc.ExecuteSql(ref errorMessage, whereCondition, ref tmpProcessDetails1);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }


            
            whereCondition = "  WHERE PK_ID = " + QRlineID;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLineMasterForMandatory);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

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
           
            if ((tmpProcessDetails == null || tmpProcessDetails.PK_ID == 0) && ip.qHoldInspectionDetails.Count == 0)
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
                tmpEntryCount.PK_ID_LINE = tmpProcessDetails.PK_ID_LINE;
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

            int divid = ip.DivisionId;
            decimal QIdivid = ip.QHolddivisionId;

            defectCode = ip.lineCode?.ToUpper() +ip.DefectshopCode + "-" + tmpShiftDetails.SHIFT_NAME;
            #endregion

            #region Defects
            if (ip.defects != null && ip.defects.Count > 0 && !ip.is_Inspection_Not_Managed)
            {
                sParamValues = new List<String>();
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

									SELECT @USER_DEPT = UDM.USER_DEPARTMENT_NAME FROM TB_M_PROCESS_MASTER PM   WITH (NOLOCK)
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
                                        DECLARE @PK_ID_DIVISION NUMERIC(18,0)
                                        DECLARE @PK_ID_DEFECT_RESP_LINE NUMERIC(18,0)
                                        DECLARE @PK_ID_DEFECT_RESP_PROCESS NUMERIC(18,0)
                                        DECLARE @PK_ID_DEFECT_REF NUMERIC(18,0)
                                        DECLARE @DEFECT_PHOTOPATH VARCHAR(300)
                                        DECLARE @PK_ID_SUBASSEMBLY NUMERIC(18,0)
                                        DECLARE @PK_ID_SUB_ASSY_PART NUMERIC(18,0)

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
                                        SET @PK_ID_DIVISION = {22}
                                        SET @PK_ID_DEFECT_RESP_LINE = {23}
                                        SET @PK_ID_DEFECT_RESP_PROCESS = {24}
                                        SET @PK_ID_DEFECT_REF = {25}
                                        SET @PK_ID_SUBASSEMBLY = {26}
                                        SET @PK_ID_SUB_ASSY_PART = {27}

                                        SELECT @DEFECT_NO = CONCAT(@CODE,'-',FORMAT(DAY(GETDATE()), '00'),FORMAT(MONTH(GETDATE()), '00'),YEAR(GETDATE()))
                                        IF @PK_ID_DEFECT_REF IS NULL OR @PK_ID_DEFECT_REF = 0
                                        BEGIN
                                           SELECT @DEFECT_PHOTOPATH = CONCAT(@DEFECT_IMAGEPATH,@DEFECT_NO,'.jpg')
                                        END
                                        ELSE
                                        BEGIN
                                           SELECT @DEFECT_PHOTOPATH = @DEFECT_IMAGEPATH
                                        END
                                        

                                        INSERT INTO TB_R_VEH_DEFECT_H(
                                        PK_ID_VEHICLE,PK_ID_PROCESS,DEFECT_NO,DECLARATION_TYPE,DEFECT_SOURCE,PK_ID_AREA,VEHICLE_AREA,DEFECT_PHOTO_PATH,DEFECT_RANK,DEFECT_RESP_SHOP,
                                        DEFECT_CATAGORY,DEFECT_DESCRIPTION,PROCESS_CD,IS_CLOSED,CREATED_BY,CREATED_DATE,VEHICLE_ENTRY,IS_REOCCURED,SL_NO,PK_ID_DEFECT_RANK,PK_ID_DEFECT_RESP_SHOP,PK_ID_DEFECT_CATAGORY,TEMP_DEFECT_NO,INSPECTION_DEPT,PK_ID_DIVISION, PK_ID_DEFECT_RESP_LINE, PK_ID_DEFECT_RESP_PROCESS, PK_ID_DEFECT_REF, PK_ID_SUBASSEMBLY, PK_ID_SUB_ASSY_PART)
                                        VALUES(@PK_ID_VEHICLE,@PK_ID_PROCESS,@DEFECT_NO,@DECLARATION_TYPE,@DEFECT_SOURCE,@AREA_ID,@AREA_NAME,@DEFECT_PHOTOPATH,@DEFECT_RANK,@SHOP_NAME,
                                        @CATEGORY_NAME,@DEFECT_DESCRIPTION,@PROCESS_CODE,@IS_CLOSED,@USER_ID,GETDATE(),@ENTRY_COUNT,0,@SL_NO,@PK_ID_DEFECT_RANK,@PK_ID_DEFECT_RESP_SHOP,@PK_ID_DEFECT_CATAGORY,@DEFECT_NO,@USER_DEPT,@PK_ID_DIVISION,@PK_ID_DEFECT_RESP_LINE, @PK_ID_DEFECT_RESP_PROCESS, @PK_ID_DEFECT_REF, @PK_ID_SUBASSEMBLY, @PK_ID_SUB_ASSY_PART)

                                        SELECT @@IDENTITY PK_ID_DEFECT,@TEMP_FILE_PATH TEMP_PATH,@DECLARATION_TYPE DECLARATION_TYPE";

                foreach (DefectInfo oDefectsDetails in ip.defects)
                {
                    oTempFilePath = String.Empty;
                    SqlQuery = String.Empty;
                    sParamValues = new List<String>();
                    oDtMasterDetails = new DataTable();
                    if (oDefectsDetails.defectImageInByte != null)
                    {
                        //guid is generated to avoid duplication of file name
                        Guid guid = Guid.NewGuid();
                        oTempFilePath = ip.defectImagePath + "TempDefect\\" + DateTime.Now.ToString("yyyyMMddHHss") + "_" + guid.ToString("N").Substring(0, 10) + ".jpg";
                        System.IO.File.WriteAllBytes(oTempFilePath, oDefectsDetails.defectImageInByte);
                    }
                    else if (!string.IsNullOrWhiteSpace(oDefectsDetails.prevDefectFilePath))
                    {
                        ip.defectImagePath = oDefectsDetails.prevDefectFilePath;
                    }

                    sParamValues.Add(oDefectsDetails.areaId.ToString());
                    sParamValues.Add(oDefectsDetails.rankId.ToString());
                    sParamValues.Add(oDefectsDetails.shopId.ToString());
                    sParamValues.Add(oDefectsDetails.categoryId.ToString());
                    sParamValues.Add(tmpProcessDetails.PK_ID.ToString());
                    SqlQuery = string.Format(SqlQueryMasterDataTemplate, sParamValues.ToArray());
                    rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref oDtMasterDetails);

                    sParamValues = new List<string>();
                    SqlQuery = string.Empty;

                    int rankId = 0;
                    int shopId = 0;
                    int categoryId = 0;
                    int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_RANK"].ToString(), out rankId);
                    int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_RESP_SHOP"].ToString(), out shopId);
                    int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_CATAGORY"].ToString(), out categoryId);

                    if (ip.isSubAssy)
                    {
                        // Set parameter value directly as NULL if PK_ID_VEHICLE is 0
                        sParamValues.Add(tmpSubAssembly.PK_ID_VEHICLE == 0 ? "NULL" : tmpSubAssembly.PK_ID_VEHICLE.ToString());
                    }
                    else
                    {
                        sParamValues.Add(tmpVehicleDetails.PK_ID.ToString());
                    }
                    sParamValues.Add(tmpProcessDetails.PK_ID.ToString());
                    sParamValues.Add(tmpProcessDetails.PROCESS_CODE);
                    sParamValues.Add(ip.userId);
                    sParamValues.Add(ip.defectSource.ToString());
                    sParamValues.Add(oDefectsDetails.isClosed.ToString());
                    sParamValues.Add(oDtMasterDetails.Rows[0]["AREA_NAME"].ToString().Replace("'", "''"));
                    sParamValues.Add(oDtMasterDetails.Rows[0]["DEFECT_RANK"].ToString().Replace("'", "''"));
                    sParamValues.Add(oDtMasterDetails.Rows[0]["SHOP_NAME"].ToString().Replace("'", "''"));
                    sParamValues.Add(oDtMasterDetails.Rows[0]["CATEGORY_NAME"].ToString().Replace("'", "''"));
                    sParamValues.Add(tmpEntryCount.ENTRY_COUNT.ToString());
                    sParamValues.Add(oDefectsDetails.declarationType.ToString());
                    sParamValues.Add(oDefectsDetails.defectDescription?.Replace("'", "''"));
                    sParamValues.Add(ip.defectImagePath);
                    sParamValues.Add(oTempFilePath);
                    sParamValues.Add(ip.lineCode);
                    sParamValues.Add(oDefectsDetails.areaId.ToString());
                    sParamValues.Add(defectCode);
                    sParamValues.Add(rankId.ToString());
                    sParamValues.Add(shopId.ToString());
                    sParamValues.Add(categoryId.ToString());
                    sParamValues.Add(oDtMasterDetails.Rows[0]["USER_DEPT"].ToString().Replace("'", "''"));
                    sParamValues.Add(divid.ToString());
                    sParamValues.Add(oDefectsDetails.lineId.ToString());
                    sParamValues.Add(oDefectsDetails.processId.ToString());
                    sParamValues.Add(oDefectsDetails.prevDefectId.ToString());
                    sParamValues.Add(tmpSubAssembly.PK_ID.ToString());
                    sParamValues.Add(oDefectsDetails.PK_ID_SUB_ASSY_PART > 0 ? "NULL" : oDefectsDetails.PK_ID_SUB_ASSY_PART.ToString());
                    SqlQuery = string.Format(SqlInsertQueryTemplate, sParamValues.ToArray());
                    TempFilePaths.Add(oTempFilePath);

                    QuerLists.Add(SqlQuery);
                    //log.Info("Defect/Declaration Query: " + SqlQuery);

                }
            }
            #endregion

            tmpVehilceDefect = new List<TB_R_VEH_DEFECT_H>();
            if (ip.isSubAssy)
            {
                whereCondition = "  WHERE PK_ID_SUBASSEMBLY = " + tmpSubAssembly.PK_ID + " AND DECLARATION_TYPE NOT IN(3,4) AND PK_ID_PROCESS = " + tmpProcessDetails.PK_ID + " AND IS_CLOSED = 0 AND VEHICLE_ENTRY = " + tmpEntryCount.ENTRY_COUNT;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehilceDefect);
            }
            else
            {
                whereCondition = " WHERE PK_ID_VEHICLE = " + tmpVehicleDetails.PK_ID + " AND DECLARATION_TYPE NOT IN(3,4) AND PK_ID_PROCESS = " + tmpProcessDetails.PK_ID + " AND IS_CLOSED = 0 AND VEHICLE_ENTRY = " + tmpEntryCount.ENTRY_COUNT;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehilceDefect);
            }
            
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;      
            }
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
                                            DECLARE @PHOTO_PATH NVARCHAR(200)
                                            DECLARE @PRIORITY NVARCHAR(100)
                                            DECLARE @VEHICLE_AREA NVARCHAR(100)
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
                                            DECLARE @DEFECTRESPSHOPCD NVARCHAR(100)
                                            DECLARE @LINECODE NVARCHAR(100)
                                            DECLARE @MAXSERIALNO INT
                                            DECLARE @VEHMAXSERIALNO INT
											DECLARE @VEHPKID INT

                                            SET @AREA_ID = {0}
                                            SET @PK_ID_QHOLD_NO = {1}
                                            SET @LINECODE = {2}
                                            SET @VEHPKID = {3}

	                                       SELECT @AREA_NAME = AREA_NAME FROM TB_M_AREA_MASTER WITH (NOLOCK) WHERE PK_ID = @AREA_ID
                                            BEGIN
                                                    SELECT 
                                                        @ABNORMAL_CONDITION_NAME = AB.ABNORMAL_CONDITION_NAME,
                                                        @QHOLD_NO = QC.QHOLD_NO,
                                                        @DEFECT_DESCRIPTION = QC.DEFECT_DESCRIPTION,
                                                        @PHOTO_PATH = QC.DEFECT_IMAGE,
                                                        @SHOP = QC.DEFECT_RESP_SHOP,
														@SHIFT_NAME = QC.SHIFT_NAME,
                                                        @RANK = DRAM.DEFECT_RANK_NAME,
                                                        @PRIORITY = DPM.DEFECT_PRIORITY_NAME,
                                                        @VEHICLE_AREA = AM.AREA_MAIN_NAME,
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
                                                    LEFT JOIN TB_M_AREA_MAIN AM WITH (NOLOCK) ON TRY_CAST(QC.VEHICLE_AREA AS INT) = AM.PK_ID
                                                    LEFT JOIN TB_M_ABNORMAL_CONDITION AB WITH (NOLOCK) ON TRY_CAST(QC.ABNORMILITY_CONDITION AS INT) = AB.PK_ID
                                                    LEFT JOIN TB_M_DEFECT_PRIORITY_MASTER DPM WITH (NOLOCK) ON TRY_CAST(QC.DEFECT_PROIRITY AS INT) = DPM.PK_ID
                                                    LEFT JOIN TB_M_DEFECT_CATAGORY_MASTER DCM WITH (NOLOCK) ON TRY_CAST(QC.DEFECT_CATAGORY AS INT) = DCM.PK_ID
                                                    LEFT JOIN TB_M_ZONE_MASTER ZM WITH (NOLOCK) ON TRY_CAST(QC.VEHICLE_ZONE AS INT) = ZM.PK_ID
                                                    WHERE TRY_CAST(QC.PK_ID AS INT) = @PK_ID_QHOLD_NO

                                                    SELECT @DEFECTRESPSHOPCD = DRM.DEFECT_RESP_SHOP_CD
                                                    FROM TB_M_DEFECT_RESP_MASTER DRM WITH (NOLOCK)
                                                    JOIN TB_M_DIVISION_MASTER DM WITH (NOLOCK) ON DRM.PK_ID = DM.PK_ID_DEFECT_RESP_SHOP
                                                    JOIN TB_M_LINE_MASTER LM WITH (NOLOCK) ON DM.PK_ID = LM.PK_ID_DIVISION
                                                    WHERE LM.LINE_CODE = @LINECODE 


                                                    SELECT @MAXSERIALNO = MAX(CAST(RIGHT(DEFECT_NO, 4) AS INT)) FROM VW_R_VEH_DEFECT_H WHERE DEFECT_NO LIKE CONCAT(@LINECODE, '%-', @SHIFT_NAME, '-', FORMAT(GETDATE(), 'ddMMyyyy'), '-%');
                                    
                                                    select @VEHMAXSERIALNO =  MAX(SL_NO) from TB_R_VEH_DEFECT_H where PK_ID_VEHICLE = @VEHPKID 
                                                END



											SELECT ISNULL(@AREA_NAME,'') AREA_NAME,ISNULL(@SHIFT_NAME,'') SHIFT_NAME,ISNULL(@ABNORMAL_CONDITION_NAME,'') ABNORMAL_CONDITION_NAME,ISNULL(@QHOLD_NO,'') QHOLD_NO,ISNULL(@DEFECT_DESCRIPTION,'') DEFECT_DESCRIPTION,ISNULL(@PHOTO_PATH,'') PHOTO_PATH,
											ISNULL(@INSPECTION_DEPT,'') INSPECTION_DEPT,ISNULL(@SHOP,'') SHOP,ISNULL(@RANK,'') RANK,ISNULL(@PRIORITY,'') PRIORITY,ISNULL(@VEHICLE_AREA,'') VEHICLE_AREA,ISNULL(@CATEGORY,'') CATEGORY,ISNULL(@ZONE,'') ZONE,
											@PK_ID_DEFECT_RANK PK_ID_DEFECT_RANK,@PK_ID_DEFECT_PROIRITY PK_ID_DEFECT_PROIRITY,@PK_ID_DEFECT_RESP_SHOP PK_ID_DEFECT_RESP_SHOP,@PK_ID_DEFECT_CATAGORY PK_ID_DEFECT_CATAGORY,
											@PK_ID_INSPECTION_DEPT PK_ID_INSPECTION_DEPT,@PK_ID_VEHICLE_ZONE PK_ID_VEHICLE_ZONE,@PK_ID_QHOLD_NO PK_ID_QHOLD_NO,@DEFECTRESPSHOPCD as DEFECTRESPSHOPCD,@MAXSERIALNO AS MAXSERIALNO,@VEHMAXSERIALNO as VEHMAXSERIALNO";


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
                                        DECLARE @PHOTO_PATH NVARCHAR(200)
                                        DECLARE @PRIORITY NVARCHAR(100)
                                        DECLARE @VEHICLE_AREA NVARCHAR(100)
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
                                        DECLARE @PK_ID_DIVISION NUMERIC(18,0)
                                        DECLARE @BASE_DEFECT_NO NVARCHAR(50)
			                            						DECLARE @MAX_SERIAL NUMERIC(4,0)
                                                                DECLARE @LineCode NVARCHAR(10)
                                                                DECLARE @DefectRespShopCd NVARCHAR(10)
                                                                DECLARE @ShiftFromCode NVARCHAR(10)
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
                                        SET @VEHICLE_AREA = '{31}'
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
                                        SET @PK_ID_DIVISION= {32}
                                        SET @DEFECT_NO= {33}
                                        SET @SL_NO = {34}
                                        SET @LineCode = LEFT(@CODE, CHARINDEX('-', @CODE) - 1)
                                        SET @ShiftFromCode = SUBSTRING(@CODE, CHARINDEX('-', @CODE) + 1, LEN(@CODE))

                                        SELECT @DefectRespShopCd = DRM.DEFECT_RESP_SHOP_CD
                                        FROM TB_M_DEFECT_RESP_MASTER DRM WITH (NOLOCK)
                                        JOIN TB_M_DIVISION_MASTER DM WITH (NOLOCK) ON DRM.PK_ID = DM.PK_ID_DEFECT_RESP_SHOP
                                        JOIN TB_M_LINE_MASTER LM WITH (NOLOCK) ON DM.PK_ID = LM.PK_ID_DIVISION
                                        WHERE LM.LINE_CODE = @LineCode

                                        SET @CODE = @LineCode + @DefectRespShopCd + '-' + @ShiftFromCode

                                        --SET @BASE_DEFECT_NO = CONCAT(@CODE,'-',FORMAT(GETDATE(), 'ddMMyyyy'))
                                        --SELECT @MAX_SERIAL = MAX(CAST(RIGHT(DEFECT_NO, 4) AS INT)) FROM VW_R_VEH_DEFECT_H WHERE DEFECT_NO LIKE CONCAT(@CODE, '-', FORMAT(GETDATE(), 'ddMMyyyy'), '-%')
			                            --						IF @MAX_SERIAL IS NULL
			                            --						BEGIN
                                        --SET @MAX_SERIAL = 1
                                        --END
			                            --						ELSE
			                            --						BEGIN
                                        --SET @MAX_SERIAL = @MAX_SERIAL + 1
                                        --END
                                        --SET @DEFECT_NO = CONCAT(@BASE_DEFECT_NO, '-', FORMAT(@MAX_SERIAL, '0000'))
                                        
                                        IF @IS_PHOTOGRID = 1
                                        BEGIN
                                        SET @PHOTO_PATH = CONCAT(@PHOTO_PATH,@DEFECT_NO,'.jpg')
                                        END
                                        INSERT INTO TB_R_VEH_DEFECT_H(
                                        PK_ID_VEHICLE,PK_ID_PROCESS,DEFECT_NO,DECLARATION_TYPE,DEFECT_SOURCE,DEFECT_PROIRITY,VEHICLE_AREA,DEFECT_CATAGORY,PK_ID_AREA,QHOLD_NO,DEFECT_DESCRIPTION,
                                        ABNORMILITY_CONDITION,DEFECT_PHOTO_PATH,DEFECT_RANK,DEFECT_RESP_SHOP,ACTUAL_VALUE,INSPECTION_DEPT,PROCESS_CD,IS_CLOSED,CREATED_BY,CREATED_DATE,VEHICLE_ENTRY,IS_REOCCURED,VEHICLE_ZONE,SL_NO,
                                        PK_ID_DEFECT_RANK,PK_ID_DEFECT_PROIRITY,PK_ID_DEFECT_RESP_SHOP,PK_ID_DEFECT_CATAGORY,PK_ID_INSPECTION_DEPT,PK_ID_VEHICLE_ZONE,PK_ID_QHOLD_NO,TEMP_DEFECT_NO,PK_ID_DIVISION
                                        )
                                        VALUES(@PK_ID_VEHICLE,@PK_ID_PROCESS,@DEFECT_NO,@DECLARATION_TYPE,@DEFECT_SOURCE,@PRIORITY,@VEHICLE_AREA,@CATEGORY,@AREA_ID,
                                        @QHOLD_NO,@DEFECT_DESCRIPTION,@ABNORMAL_CONDITION_NAME,@PHOTO_PATH,@RANK,@SHOP,@ACTUAL_VALUE,@INSPECTION_DEPT,@PROCESS_CODE,@IS_CLOSED,@USER_ID,GETDATE(),@ENTRY_COUNT,0,@ZONE,@SL_NO,
                                        @PK_ID_DEFECT_RANK,@PK_ID_DEFECT_PROIRITY,@PK_ID_DEFECT_RESP_SHOP,@PK_ID_DEFECT_CATAGORY,@PK_ID_INSPECTION_DEPT,@PK_ID_VEHICLE_ZONE,@PK_ID_QHOLD_NO,@DEFECT_NO,@PK_ID_DIVISION)
                                        SELECT @@IDENTITY PK_ID_DEFECT,@TEMP_FILE_PATH TEMP_PATH,@DECLARATION_TYPE DECLARATION_TYPE";

                

                var tepval1 = ip.qHoldInspectionDetails.Where(x => x.isPhotoGrid == true).ToList();
                var tepval2 = ip.qHoldInspectionDetails.Where(x => x.isPhotoGrid == false).ToList();

                ip.qHoldInspectionDetails.Clear();
                if (tepval1.Count() != 0)
                {
                    ip.qHoldInspectionDetails.AddRange(tepval1);
                }
                if (tepval2.Count() != 0)
                {
                    ip.qHoldInspectionDetails.AddRange(tepval2);
                }
                int serialNO = 0;
                int vehSerialNO = 0;
                int iteration = 1;
                foreach (QholdDetails oqHold in ip.qHoldInspectionDetails)
                {
                    bool duplicated = true;

                   
                    if (tmpProcessDetails1.Rows.Count > 0)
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
                        sParamValues.Add("'"+tmpProcessDetails1.Rows[0]["LINE_CODE"]?.ToString().ToUpper()+"'");
                        sParamValues.Add(tmpVehicleDetails.PK_ID.ToString());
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
                        string shopCD = string.Empty;
                       
                        int qHoldId = 0;
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_RANK"].ToString(), out rankId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_PROIRITY"].ToString(), out priorityId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_RESP_SHOP"].ToString(), out shopId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_CATAGORY"].ToString(), out categoryId);
                        int.TryParse(tmpLineDetails.Rows[0]["PK_ID_INSPECTION_DEPT"].ToString(), out deptId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_VEHICLE_ZONE"].ToString(), out zoneId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_QHOLD_NO"].ToString(), out qHoldId);
                        if(iteration == 1)
                        {
                            int.TryParse(oDtMasterDetails.Rows[0]["MAXSERIALNO"].ToString(), out serialNO);
                            int.TryParse(oDtMasterDetails.Rows[0]["VEHMAXSERIALNO"].ToString(), out vehSerialNO);
                        }
                        shopCD = oDtMasterDetails.Rows[0]["DEFECTRESPSHOPCD"].ToString();


                        sParamValues.Add(
                            (tmpProcessDetails1.Rows[0]["LINE_CODE"]?.ToString().ToUpper() ?? string.Empty) + "-" +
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
                        sParamValues.Add(tmpLineDetails.Rows[0]["INSPECTION_DEPT"].ToString().Replace("'", "''"));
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
                        sParamValues.Add(oDtMasterDetails.Rows[0]["VEHICLE_AREA"].ToString().Replace("'", "''"));
                        //sParamValues.Add(QIdivid.ToString());
                        sParamValues.Add(tmpProcessDetails1.Rows[0]["PK_ID_DIVISION"].ToString());
                        //sParamValues.Add(tmpProcessDetails1.Rows[0]["PK_ID_DIVISION"].ToString());

                        string defectNo = tmpProcessDetails1.Rows[0]["LINE_CODE"]?.ToString().ToUpper() + shopCD + "-" + oDtMasterDetails.Rows[0]["SHIFT_NAME"]?.ToString().Replace("'", "''") + "-" + DateTime.Now.ToString("ddMMyyyy") + "-" + (serialNO + 1).ToString("0000");
                        sParamValues.Add("'"+defectNo+"'");
                        sParamValues.Add((vehSerialNO+1).ToString());
                        SqlQuery = string.Format(SqlInsertQueryTemplate, sParamValues.ToArray());
                        
                        TempFilePaths.Add(oTempFilePath);

                        string isLineMandatory = tmpProcessDetails1.Rows[0]["IS_MANDATORY"]?.ToString();

                        string updateQHoldVinStatus = @"update TB_M_QHOLDLOG_VIN set QHOLD_APPLY_STATUS = 'Applied' , QHOLD_APPLY_DATETIME = GETDATE() where VIN = '" + ip.vehicleVIN + "'";
                        if (tmpLineMasterForMandatory.IS_MANDATORY == true)
                        {
                            QuerLists.Add(SqlQuery);
                            QuerLists.Add(updateQHoldVinStatus);
                        }
                        serialNO++;
                        vehSerialNO++;
                        iteration++;
                    }
                }
            }
            #endregion
            #region Area Inspection
            if (ip.areaInspectionDetails != null && ip.areaInspectionDetails.Count > 0 && !ip.is_Inspection_Not_Managed)
            {
                sParamValues = new List<String>();
                SqlQueryMasterDataTemplate = @"
                                            DECLARE @AREA_NAME NVARCHAR(50)
											DECLARE @AREA_ID NUMERIC(18,0)
											DECLARE @CHK_ITEM_ABN_CON_ID NUMERIC(18,0)
											DECLARE @ABNORMAL_CONDITION_NAME NVARCHAR(100)
                                            DECLARE @INSPECTION_CHECK_ITEM NVARCHAR(100)
                                            DECLARE @INSPECTION_DEPT NVARCHAR(100)
                                            DECLARE @PHOTO_PATH NVARCHAR(200)
                                            DECLARE @PRIORITY NVARCHAR(100)
                                            DECLARE @CATEGORY NVARCHAR(100)
											DECLARE @SHOP NVARCHAR(100)
											DECLARE @RANK NVARCHAR(100)
											DECLARE @ZONE NVARCHAR(100)
											DECLARE @PK_ID_CHEKITEM_GR_ABR_CON NUMERIC(18,0)
											DECLARE @PK_ID_DEFECT_RANK NUMERIC(18,0)
											DECLARE @PK_ID_DEFECT_PROIRITY NUMERIC(18,0)
											DECLARE @PK_ID_DEFECT_RESP_SHOP NUMERIC(18,0)
											DECLARE @PK_ID_DEFECT_CATAGORY NUMERIC(18,0)
											DECLARE @PK_ID_INSPECTION_DEPT NUMERIC(18,0)
											DECLARE @PK_ID_VEHICLE_ZONE NUMERIC(18,0)
											DECLARE @PK_ID_CONDITION NUMERIC(18,0)
											DECLARE @PK_ID_CHECKITEM NUMERIC(18,0)

											SET @CHK_ITEM_ABN_CON_ID = {0}
                                            SET @AREA_ID = {1}
                                           
	                                        SELECT @AREA_NAME = AREA_NAME FROM TB_M_AREA_MASTER WITH (NOLOCK) WHERE PK_ID = @AREA_ID

                                            IF @CHK_ITEM_ABN_CON_ID <> 0
                                            BEGIN
                                                SELECT @ABNORMAL_CONDITION_NAME = AC.ABNORMAL_CONDITION_NAME,@INSPECTION_CHECK_ITEM = IC.VEHICLE_INSPECTION_CHECK_ITEM,
                                                @PHOTO_PATH = IC.PHOTO_PATH,@INSPECTION_DEPT = UDM.USER_DEPARTMENT_NAME,@SHOP = DRM.DEFECT_RESP_SHOP_NAME,@RANK = DRAM.DEFECT_RANK_NAME,
                                                @PRIORITY = DPM.DEFECT_PRIORITY_NAME,@CATEGORY = DCM.DEFECT_CATAGORY_NAME,@ZONE = ZM.ZONE_NAME,
												@PK_ID_DEFECT_RANK = DRAM.PK_ID,@PK_ID_DEFECT_PROIRITY = DPM.PK_ID,@PK_ID_DEFECT_RESP_SHOP = DRM.PK_ID,@PK_ID_CHECKITEM = IC.PK_ID,
												@PK_ID_DEFECT_CATAGORY = DCM.PK_ID,@PK_ID_INSPECTION_DEPT = UDM.PK_ID,@PK_ID_VEHICLE_ZONE = ZM.PK_ID,@PK_ID_CONDITION = AC.PK_ID
                                                FROM TB_M_CHKITEM_GR_ABNORML_CON_MAP CGACM
                                                LEFT JOIN TB_M_ABNORMAL_CONDITION AC WITH (NOLOCK) ON CGACM.PK_ID_ABNORMAL_CONDITION = AC.PK_ID
                                                LEFT JOIN TB_M_INSP_CHECKITEM IC WITH (NOLOCK) ON CGACM.PK_ID_INSP_CHEKITEM = IC.PK_ID
                                                LEFT JOIN TB_M_USER_DEPT_MASTER UDM WITH (NOLOCK) ON IC.PK_ID_DEPARTMENT = UDM.PK_ID
                                                LEFT JOIN TB_M_DEFECT_RESP_MASTER DRM WITH (NOLOCK) ON CGACM.PK_ID_DEFECT_RESPONSIBILITY = DRM.PK_ID
												LEFT JOIN TB_M_DEFECT_RANK_MASTER DRAM WITH (NOLOCK) ON CGACM.PK_ID_DEFECT_RANK = DRAM.PK_ID
                                                LEFT JOIN TB_M_DEFECT_PRIORITY_MASTER DPM WITH (NOLOCK) ON IC.PK_ID_DEFECT_PRIORITY = DPM.PK_ID
                                                LEFT JOIN TB_M_DEFECT_CATAGORY_MASTER DCM WITH (NOLOCK) ON CGACM.PK_ID_DEFECT_CATEGORY = DCM.PK_ID
												LEFT JOIN TB_M_ZONE_MASTER ZM WITH (NOLOCK) ON ZM.PK_ID = IC.PK_ID_VEHICLE_ZONE
                                                WHERE CGACM.PK_ID = @CHK_ITEM_ABN_CON_ID
                                            END

											SELECT ISNULL(@AREA_NAME,'') AREA_NAME,ISNULL(@ABNORMAL_CONDITION_NAME,'') ABNORMAL_CONDITION_NAME,ISNULL(@INSPECTION_CHECK_ITEM,'') INSPECTION_CHECK_ITEM,ISNULL(@PHOTO_PATH,'') PHOTO_PATH,
											ISNULL(@INSPECTION_DEPT,'') INSPECTION_DEPT,ISNULL(@SHOP,'') SHOP,ISNULL(@RANK,'') RANK,ISNULL(@PRIORITY,'') PRIORITY,ISNULL(@CATEGORY,'') CATEGORY,ISNULL(@ZONE,'') ZONE,
											@PK_ID_DEFECT_RANK PK_ID_DEFECT_RANK,@PK_ID_DEFECT_PROIRITY PK_ID_DEFECT_PROIRITY,@PK_ID_DEFECT_RESP_SHOP PK_ID_DEFECT_RESP_SHOP,@PK_ID_DEFECT_CATAGORY PK_ID_DEFECT_CATAGORY,
											@PK_ID_INSPECTION_DEPT PK_ID_INSPECTION_DEPT,@PK_ID_VEHICLE_ZONE PK_ID_VEHICLE_ZONE,@PK_ID_CONDITION PK_ID_CONDITION,@PK_ID_CHECKITEM PK_ID_CHECKITEM";

                SqlInsertQueryTemplate = @"DECLARE @NEXT_SEQNO               NUMERIC(18,0)
                                            DECLARE @DEFECT_NO                NVARCHAR(30)
                                            DECLARE @CODE                     NVARCHAR(30)
                                            DECLARE @CHK_ITEM_ABN_CON_ID      NUMERIC(18,0)
                                            DECLARE @AREA_ID                  NUMERIC(18,0)
                                            DECLARE @DECLARATION_TYPE         NUMERIC(18,0)
                                            DECLARE @DEFECT_SOURCE            NUMERIC(18,0)
                                            DECLARE @IS_CLOSED                NUMERIC(18,0)
                                            DECLARE @ACTUAL_VALUE             VARCHAR(100)
                                            DECLARE @PK_ID_VEHICLE            NUMERIC(18,0)
                                            DECLARE @PK_ID_PROCESS            NUMERIC(18,0)
                                            DECLARE @SHOP                     NVARCHAR(100)
                                            DECLARE @RANK                     NVARCHAR(100)
                                            DECLARE @ZONE                     NVARCHAR(100)
                                            DECLARE @ABNORMAL_CONDITION_NAME  NVARCHAR(100)
                                            DECLARE @INSPECTION_CHECK_ITEM    NVARCHAR(100)
                                            DECLARE @INSPECTION_DEPT          NVARCHAR(100)
                                            DECLARE @PHOTO_PATH               NVARCHAR(200)
                                            DECLARE @PRIORITY                 NVARCHAR(100)
                                            DECLARE @CATEGORY                 NVARCHAR(100)
                                            DECLARE @ENTRY_COUNT              NUMERIC(18,0)
                                            DECLARE @PK_ID_CHEKITEM_GR_ABR_CON NUMERIC(18,0)
                                            DECLARE @AREA_NAME                NVARCHAR(50)
                                            DECLARE @USER_ID                  VARCHAR(50)
                                            DECLARE @PROCESS_CODE             VARCHAR(50)
                                            DECLARE @SL_NO                    NUMERIC(18,0)
                                            DECLARE @PK_ID_DEFECT_RANK        NUMERIC(18,0)
                                            DECLARE @PK_ID_DEFECT_PROIRITY    NUMERIC(18,0)
                                            DECLARE @PK_ID_DEFECT_RESP_SHOP   NUMERIC(18,0)
                                            DECLARE @PK_ID_DEFECT_CATAGORY    NUMERIC(18,0)
                                            DECLARE @PK_ID_INSPECTION_DEPT    NUMERIC(18,0)
                                            DECLARE @PK_ID_VEHICLE_ZONE       NUMERIC(18,0)
                                            DECLARE @PK_ID_CONDITION          NUMERIC(18,0)
                                            DECLARE @PK_ID_CHECKITEM          NUMERIC(18,0)
                                            DECLARE @IS_PHOTOGRID             BIT
                                            DECLARE @TEMP_FILE_PATH           VARCHAR(150)
                                            DECLARE @PK_ID_DIVISION           NUMERIC(18,0)
                                            DECLARE @PK_ID_SUBASSEMBLY        NUMERIC(18,0)
                                            DECLARE @ISSUBASSY                BIT

                                            SET @CODE                     = '{0}'
                                            SET @CHK_ITEM_ABN_CON_ID      = {1}
                                            SET @AREA_ID                  = {2}
                                            SET @DECLARATION_TYPE         = {3}
                                            SET @DEFECT_SOURCE            = {4}
                                            SET @IS_CLOSED                = {5}
                                            SET @ACTUAL_VALUE             = '{6}'
                                            SET @PK_ID_VEHICLE            = {7}
                                            SET @PK_ID_PROCESS            = {8}
                                            SET @SHOP                     = '{9}'
                                            SET @RANK                     = '{10}'
                                            SET @ZONE                     = '{11}'
                                            SET @ABNORMAL_CONDITION_NAME  = '{12}'
                                            SET @INSPECTION_CHECK_ITEM    = '{13}'
                                            SET @INSPECTION_DEPT          = '{14}'
                                            SET @PHOTO_PATH               = '{15}'
                                            SET @PRIORITY                 = '{16}'
                                            SET @CATEGORY                 = '{17}'
                                            SET @ENTRY_COUNT              = {18}
                                            SET @PK_ID_CHEKITEM_GR_ABR_CON = {19}
                                            SET @AREA_NAME                = '{20}'
                                            SET @USER_ID                  = '{21}'
                                            SET @PROCESS_CODE             = '{22}'
                                            SET @PK_ID_DEFECT_RANK        = {23}
                                            SET @PK_ID_DEFECT_PROIRITY    = {24}
                                            SET @PK_ID_DEFECT_RESP_SHOP   = {25}
                                            SET @PK_ID_DEFECT_CATAGORY    = {26}
                                            SET @PK_ID_INSPECTION_DEPT    = {27}
                                            SET @PK_ID_VEHICLE_ZONE       = {28}
                                            SET @PK_ID_CONDITION          = {29}
                                            SET @PK_ID_CHECKITEM          = {30}
                                            SET @IS_PHOTOGRID             = {31}
                                            SET @TEMP_FILE_PATH           = '{32}'
                                            SET @PK_ID_DIVISION           = {33}
                                            SET @PK_ID_SUBASSEMBLY        = {34}
                                            SET @ISSUBASSY                = {35}

                                            SELECT @DEFECT_NO = CONCAT(
                                                @CODE, '-', 
                                                FORMAT(DAY(GETDATE()), '00'), 
                                                FORMAT(MONTH(GETDATE()), '00'), 
                                                YEAR(GETDATE())
                                            )

                                            IF @CHK_ITEM_ABN_CON_ID = 0
                                            BEGIN
                                                IF @ISSUBASSY = 1
                                                BEGIN
                                                    IF EXISTS(
                                                        SELECT 1
                                                        FROM TB_R_VEH_DEFECT_H WITH (NOLOCK)
                                                        WHERE PK_ID_PROCESS = @PK_ID_PROCESS
                                                          AND PK_ID_CHEKITEM_GR_ABR_CON IS NULL
                                                          AND PK_ID_AREA = @AREA_ID
                                                          AND DECLARATION_TYPE = @DECLARATION_TYPE
                                                          AND IS_REOCCURED = 0
                                                          AND PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY
                                                          AND (@PK_ID_VEHICLE IS NULL OR PK_ID_VEHICLE = @PK_ID_VEHICLE)
                                                    )
                                                    BEGIN
                                                        UPDATE TB_R_VEH_DEFECT_H
                                                        SET IS_REOCCURED = 1,
                                                            IS_CLOSED   = 1
                                                        WHERE PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY
                                                          AND (@PK_ID_VEHICLE IS NULL OR PK_ID_VEHICLE = @PK_ID_VEHICLE)
                                                          AND PK_ID_PROCESS = @PK_ID_PROCESS
                                                          AND ISNULL(PK_ID_CHEKITEM_GR_ABR_CON, 0) = 0
                                                          AND PK_ID_AREA = @AREA_ID
                                                          AND DECLARATION_TYPE = @DECLARATION_TYPE
                                                          AND IS_REOCCURED = 0
                                                    END
                                                END
                                                ELSE
                                                BEGIN
                                                    IF EXISTS(
                                                        SELECT 1
                                                        FROM TB_R_VEH_DEFECT_H WITH (NOLOCK)
                                                        WHERE PK_ID_PROCESS = @PK_ID_PROCESS
                                                          AND PK_ID_CHEKITEM_GR_ABR_CON IS NULL
                                                          AND PK_ID_AREA = @AREA_ID
                                                          AND DECLARATION_TYPE = @DECLARATION_TYPE
                                                          AND IS_REOCCURED = 0
                                                          AND PK_ID_VEHICLE = @PK_ID_VEHICLE
                                                    )
                                                    BEGIN
                                                        UPDATE TB_R_VEH_DEFECT_H
                                                        SET IS_REOCCURED = 1,
                                                            IS_CLOSED   = 1
                                                        WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE
                                                          AND PK_ID_PROCESS = @PK_ID_PROCESS
                                                          AND ISNULL(PK_ID_CHEKITEM_GR_ABR_CON, 0) = 0
                                                          AND PK_ID_AREA = @AREA_ID
                                                          AND DECLARATION_TYPE = @DECLARATION_TYPE
                                                          AND IS_REOCCURED = 0
                                                    END
                                                END
                                            END
                                            ELSE IF @IS_PHOTOGRID = 0
                                            BEGIN
                                                IF @ISSUBASSY = 1
                                                BEGIN
                                                    IF EXISTS(
                                                        SELECT 1
                                                        FROM TB_R_VEH_DEFECT_H WITH (NOLOCK)
                                                        WHERE PK_ID_PROCESS = @PK_ID_PROCESS
                                                          AND PK_ID_CHEKITEM_GR_ABR_CON IS NULL
                                                          AND PK_ID_AREA = @AREA_ID
                                                          AND DECLARATION_TYPE = @DECLARATION_TYPE
                                                          AND IS_REOCCURED = 0
                                                          AND PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY
                                                          AND (@PK_ID_VEHICLE IS NULL OR PK_ID_VEHICLE = @PK_ID_VEHICLE)
                                                    )
                                                    BEGIN
                                                        UPDATE TB_R_VEH_DEFECT_H
                                                        SET IS_REOCCURED = 1,
                                                            IS_CLOSED   = 1
                                                        WHERE PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY
                                                          AND (@PK_ID_VEHICLE IS NULL OR PK_ID_VEHICLE = @PK_ID_VEHICLE)
                                                          AND PK_ID_PROCESS = @PK_ID_PROCESS
                                                          AND PK_ID_CHEKITEM_GR_ABR_CON = @CHK_ITEM_ABN_CON_ID
                                                          AND DECLARATION_TYPE = @DECLARATION_TYPE
                                                          AND IS_REOCCURED = 0
                                                    END
                                                END
                                                ELSE
                                                BEGIN
                                                    IF EXISTS(
                                                        SELECT 1
                                                        FROM TB_R_VEH_DEFECT_H WITH (NOLOCK)
                                                        WHERE PK_ID_PROCESS = @PK_ID_PROCESS
                                                          AND PK_ID_CHEKITEM_GR_ABR_CON IS NULL
                                                          AND PK_ID_AREA = @AREA_ID
                                                          AND DECLARATION_TYPE = @DECLARATION_TYPE
                                                          AND IS_REOCCURED = 0
                                                          AND PK_ID_VEHICLE = @PK_ID_VEHICLE
                                                    )
                                                    BEGIN
                                                        UPDATE TB_R_VEH_DEFECT_H
                                                        SET IS_REOCCURED = 1,
                                                            IS_CLOSED   = 1
                                                        WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE
                                                          AND PK_ID_PROCESS = @PK_ID_PROCESS
                                                          AND PK_ID_CHEKITEM_GR_ABR_CON = @CHK_ITEM_ABN_CON_ID
                                                          AND DECLARATION_TYPE = @DECLARATION_TYPE
                                                          AND IS_REOCCURED = 0
                                                    END
                                                END
                                            END

                                            IF @PK_ID_CHEKITEM_GR_ABR_CON = 0
                                            BEGIN
                                                SET @PK_ID_CHEKITEM_GR_ABR_CON = NULL
                                            END

                                            IF @IS_PHOTOGRID = 1
                                            BEGIN
                                                SET @PHOTO_PATH = CONCAT(@PHOTO_PATH, @DEFECT_NO, '.jpg')
                                            END

                                            INSERT INTO TB_R_VEH_DEFECT_H (
                                                PK_ID_CHEKITEM_GR_ABR_CON, PK_ID_VEHICLE, PK_ID_PROCESS, DEFECT_NO, DECLARATION_TYPE, DEFECT_SOURCE,
                                                DEFECT_PROIRITY, DEFECT_CATAGORY, PK_ID_AREA, VEHICLE_AREA, INSPECTION_CHECK_ITEM, ABNORMILITY_CONDITION,
                                                DEFECT_PHOTO_PATH, DEFECT_RANK, DEFECT_RESP_SHOP, ACTUAL_VALUE, INSPECTION_DEPT, PROCESS_CD, IS_CLOSED,
                                                CREATED_BY, CREATED_DATE, VEHICLE_ENTRY, IS_REOCCURED, VEHICLE_ZONE, SL_NO, PK_ID_DEFECT_RANK,
                                                PK_ID_DEFECT_PROIRITY, PK_ID_DEFECT_RESP_SHOP, PK_ID_DEFECT_CATAGORY, PK_ID_INSPECTION_DEPT,
                                                PK_ID_VEHICLE_ZONE, PK_ID_CONDITION, PK_ID_CHECKITEM, TEMP_DEFECT_NO, PK_ID_DIVISION, PK_ID_SUBASSEMBLY
                                            )
                                            VALUES (
                                                @PK_ID_CHEKITEM_GR_ABR_CON, @PK_ID_VEHICLE, @PK_ID_PROCESS, @DEFECT_NO, @DECLARATION_TYPE, @DEFECT_SOURCE,
                                                @PRIORITY, @CATEGORY, @AREA_ID, @AREA_NAME, @INSPECTION_CHECK_ITEM, @ABNORMAL_CONDITION_NAME,
                                                @PHOTO_PATH, @RANK, @SHOP, @ACTUAL_VALUE, @INSPECTION_DEPT, @PROCESS_CODE, @IS_CLOSED,
                                                @USER_ID, GETDATE(), @ENTRY_COUNT, 0, @ZONE, @SL_NO, @PK_ID_DEFECT_RANK,
                                                @PK_ID_DEFECT_PROIRITY, @PK_ID_DEFECT_RESP_SHOP, @PK_ID_DEFECT_CATAGORY, @PK_ID_INSPECTION_DEPT,
                                                @PK_ID_VEHICLE_ZONE, @PK_ID_CONDITION, @PK_ID_CHECKITEM, @DEFECT_NO, @PK_ID_DIVISION, @PK_ID_SUBASSEMBLY
                                            )

                                            SELECT @@IDENTITY      AS PK_ID_DEFECT,
                                                   @TEMP_FILE_PATH AS TEMP_PATH,
                                                   @DECLARATION_TYPE AS DECLARATION_TYPE

                                            UPDATE TB_R_CRITICAL_CHECKITEMS
                                            SET IS_PENDING_DECLARED = 0
                                            WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE
                                              AND PK_ID_PROCESS = @PK_ID_PROCESS
                                              AND PK_ID_CHECKITEM = @PK_ID_CHECKITEM
                                            ";


                var tepval1 = ip.areaInspectionDetails.Where(x => x.isPhotoGrid == true).ToList();
                var tepval2 = ip.areaInspectionDetails.Where(x => x.isPhotoGrid == false).ToList();

                ip.areaInspectionDetails.Clear();
                if (tepval1.Count() != 0)
                {
                    ip.areaInspectionDetails.AddRange(tepval1);
                }
                if (tepval2.Count() != 0)
                {
                    ip.areaInspectionDetails.AddRange(tepval2);
                }

                foreach (CheckItemDetails ocheckItem in ip.areaInspectionDetails)
                {
                    bool duplicated = true;
                    if (ocheckItem.chkItemAbnConId == 0)
                    {
                        var defects = tmpVehilceDefect.Where(x => x.PK_ID_CHEKITEM_GR_ABR_CON == 0 && x.PK_ID_AREA == ocheckItem.areaId && x.DECLARATION_TYPE == 1);

                        if (defects == null || defects.Count() == 0)
                        {
                            duplicated = false;
                        }
                    }
                    else
                    {
                        if (ocheckItem.isPhotoGrid == false)
                        {
                            var defects = tmpVehilceDefect.Where(x => x.PK_ID_CHEKITEM_GR_ABR_CON == ocheckItem.chkItemAbnConId && x.DECLARATION_TYPE == 1);

                            if (defects == null || defects.Count() == 0)
                            {
                                duplicated = false;
                            }
                        }
                        else
                        {
                            duplicated = false;
                        }
                    }

                    if (duplicated == false)
                    {
                        sParamValues = new List<String>();
                        oDtMasterDetails = new DataTable();

                        if (ocheckItem.defectImageInByte != null)
                        {
                            Guid guid = Guid.NewGuid();
                            oTempFilePath = ip.defectImagePath + "TempDefect\\" + DateTime.Now.ToString("yyyyMMddHHss") + "_" + guid.ToString("N").Substring(0, 10) + ".jpg";
                            System.IO.File.WriteAllBytes(oTempFilePath, ocheckItem.defectImageInByte);
                        }

                        sParamValues.Add(ocheckItem.chkItemAbnConId.ToString());
                        sParamValues.Add(ocheckItem.areaId.ToString());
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
                        int conditionId = 0;
                        int checkItemId = 0;
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_RANK"].ToString(), out rankId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_PROIRITY"].ToString(), out priorityId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_RESP_SHOP"].ToString(), out shopId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_CATAGORY"].ToString(), out categoryId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_INSPECTION_DEPT"].ToString(), out deptId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_VEHICLE_ZONE"].ToString(), out zoneId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_CONDITION"].ToString(), out conditionId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_CHECKITEM"].ToString(), out checkItemId);

                        sParamValues.Add(defectCode);
                        sParamValues.Add(ocheckItem.chkItemAbnConId.ToString());
                        sParamValues.Add(ocheckItem.areaId.ToString());
                        sParamValues.Add(ocheckItem.declarationType.ToString()); ;
                        sParamValues.Add(ip.defectSource.ToString());
                        sParamValues.Add(ocheckItem.isClosed.ToString());
                        sParamValues.Add(ocheckItem.actualValue == null ? string.Empty : ocheckItem.actualValue.Replace("'", "''"));
                        if (ip.isSubAssy)
                        {
                            // Set parameter value directly as NULL if PK_ID_VEHICLE is 0
                            sParamValues.Add(tmpSubAssembly.PK_ID_VEHICLE == 0 ? "NULL" : tmpSubAssembly.PK_ID_VEHICLE.ToString());
                        }
                        else
                        {
                            sParamValues.Add(tmpVehicleDetails.PK_ID.ToString());
                        }
                        sParamValues.Add(tmpProcessDetails.PK_ID.ToString());
                        sParamValues.Add(oDtMasterDetails.Rows[0]["SHOP"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["RANK"].ToString().Replace("'", "''"));
                        sParamValues.Add(ocheckItem.isPhotoGrid ? ocheckItem.zoneName : oDtMasterDetails.Rows[0]["ZONE"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["ABNORMAL_CONDITION_NAME"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["INSPECTION_CHECK_ITEM"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["INSPECTION_DEPT"].ToString().Replace("'", "''"));
                        sParamValues.Add(ocheckItem.isPhotoGrid ? ip.defectImagePath : oDtMasterDetails.Rows[0]["PHOTO_PATH"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["PRIORITY"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["CATEGORY"].ToString().Replace("'", "''"));
                        sParamValues.Add(tmpEntryCount.ENTRY_COUNT.ToString());
                        sParamValues.Add(ocheckItem.chkItemAbnConId.ToString());
                        sParamValues.Add(oDtMasterDetails.Rows[0]["AREA_NAME"].ToString().Replace("'", "''"));
                        sParamValues.Add(ip.userId);
                        sParamValues.Add(tmpProcessDetails.PROCESS_CODE);
                        sParamValues.Add(rankId.ToString());
                        sParamValues.Add(priorityId.ToString());
                        sParamValues.Add(shopId.ToString());
                        sParamValues.Add(categoryId.ToString());
                        sParamValues.Add(deptId.ToString());
                        sParamValues.Add(ocheckItem.isPhotoGrid ? ocheckItem.zonePkid.ToString() : zoneId.ToString());
                        sParamValues.Add(conditionId.ToString());
                        sParamValues.Add(checkItemId.ToString());
                        sParamValues.Add(ocheckItem.isPhotoGrid == true ? "1" : "0");
                        sParamValues.Add(oTempFilePath);
                        sParamValues.Add(divid.ToString());
                        sParamValues.Add(tmpSubAssembly.PK_ID.ToString());
                        sParamValues.Add(ip.isSubAssy ? "1" : "0");
                        SqlQuery = string.Format(SqlInsertQueryTemplate, sParamValues.ToArray());
                        
                        TempFilePaths.Add(oTempFilePath);

                        QuerLists.Add(SqlQuery);
                        
                    }
                }
            }
            #endregion
            // Changes related to Group Validation 
            #region Spec_Family inspection
            if (ip.specFamilyInspectionDetails != null && ip.specFamilyInspectionDetails.Count > 0 &&   !ip.is_Inspection_Not_Managed)
            {
                if (ip.specFamilyInspectionDetails != null && ip.specFamilyInspectionDetails.Count() > 1 && ip.specFamilyInspectionDetails.Select(x => x.FamilyName).Distinct().Count() == 1)
                {
                    ip.specFamilyInspectionDetails = ip.specFamilyInspectionDetails.OrderByDescending(item => item.Is_Base_Value).ToList();
                }

                sParamValues = new List<String>();
                #region Query  Formation
                FamilyInsertQuery = @"DECLARE @PK_ID NUMERIC(18,0)
                                    DECLARE @PK_ID_SPEC_CHECK_ITEM_MAP NUMERIC(18,0)
                                    DECLARE @PK_ID_SELECTED_SPEC_CON NUMERIC(18,0)
                                    DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
                                    DECLARE @PK_ID_PROCESS NUMERIC(18,0)
                                    DECLARE @DEFECT_NO VARCHAR(30)
                                    DECLARE @DECLARATION_TYPE NUMERIC(2,0)
                                    DECLARE @DEFECT_SOURCE NUMERIC(1,0)
                                    DECLARE @VEHICLE_AREA VARCHAR(50)
                                    DECLARE @INSPECTION_CHECK_ITEM VARCHAR(100)
                                    DECLARE @ABNORMALITY_CONDITION VARCHAR(MAX)
                                    DECLARE @DEFECT_DESCRIPTION VARCHAR(400)
                                    DECLARE @IS_CLOSED BIT
                                    DECLARE @CREATED_BY VARCHAR(20)
                                    DECLARE @CREATED_DATE DateTime
                                    DECLARE @UPDATE_BY VARCHAR(20)
                                    DECLARE @UPDATE_DATE DateTime
                                    DECLARE @PK_ID_CHECKITEM NUMERIC(18,0)
                                    DECLARE @PK_ID_CONDITION NUMERIC(18,0)
                                    DECLARE @FAMILY_NAME VARCHAR(100)
                                    DECLARE @IS_BASE_VALUE BIT
                                    DECLARE @USER_ID VARCHAR(50)
                                    DECLARE @CODE NVARCHAR(30)
                                    DECLARE @ENTRY_COUNT NUMERIC(18,0)
                                    DECLARE @PROCESS_CD varchar(50)
                                    DECLARE @STD_BASE_VALUE varchar(100)
                                    DECLARE @DEFECT_STATUS varchar(20)
                                    DECLARE @PK_ID_SUBASSEMBLY NUMERIC(18,0)
                                    DECLARE @ISSUBASSY BIT

                                    SET @PK_ID_SPEC_CHECK_ITEM_MAP = {0}
                                    SET @PK_ID_SELECTED_SPEC_CON = {1}
                                    SET @PK_ID_VEHICLE  = {2}
                                    SET @PK_ID_PROCESS = '{3}'
                                    SET @DEFECT_SOURCE = {5}
                                    SET @VEHICLE_AREA = '{6}'
                                    SET @INSPECTION_CHECK_ITEM = '{7}'
                                    SET @ABNORMALITY_CONDITION = '{8}'
                                    SET @DEFECT_DESCRIPTION = '{9}'
                                    SET @IS_CLOSED = {10}
                                    SET @PK_ID_CHECKITEM = {11}
                                    SET @PK_ID_CONDITION = {12}
                                    SET @FAMILY_NAME = '{13}'
                                    SET @IS_BASE_VALUE = '{14}'
                                    SET @USER_ID = '{15}'
                                    SET @DECLARATION_TYPE = {16}
                                    SET @CODE = '{4}'
                                    SET @ENTRY_COUNT = {17}
                                    SET @PROCESS_CD = '{18}'
                                    SET @STD_BASE_VALUE = '{19}'
                                    SET @DEFECT_STATUS = '{20}'
                                    SET @PK_ID_SUBASSEMBLY = {21}
                                    SET @ISSUBASSY = {22}

                                    -- Generate DEFECT_NO
                                    SELECT @DEFECT_NO = CONCAT(@CODE,'-',FORMAT(DAY(GETDATE()), '00'),FORMAT(MONTH(GETDATE()), '00'),YEAR(GETDATE()))

                                    -- Separate logic by ISSUBASSY
                                    IF @ISSUBASSY = 0
                                    BEGIN
                                        IF EXISTS (SELECT 1 
                                                   FROM TB_R_FAMILY_VEH_DEFECT_H 
                                                   WHERE FAMILY_NAME = @FAMILY_NAME 
                                                     AND PK_ID_CHECKITEM = @PK_ID_CHECKITEM 
                                                     AND PK_ID_VEHICLE = @PK_ID_VEHICLE)
                                        BEGIN
                                            UPDATE TB_R_FAMILY_VEH_DEFECT_H
                                            SET
                                                PK_ID_SPEC_CHECK_ITEM_MAP = @PK_ID_SPEC_CHECK_ITEM_MAP,
                                                PK_ID_SELECTED_SPEC_CON = @PK_ID_SELECTED_SPEC_CON,
                                                PK_ID_PROCESS = @PK_ID_PROCESS,
                                                DEFECT_NO = @DEFECT_NO,
                                                DECLARATION_TYPE = @DECLARATION_TYPE,
                                                DEFECT_SOURCE = @DEFECT_SOURCE,
                                                VEHICLE_AREA = @VEHICLE_AREA,
                                                INSPECTION_CHECK_ITEM = @INSPECTION_CHECK_ITEM,
                                                ABNORMALITY_CONDITION = @ABNORMALITY_CONDITION,
                                                DEFECT_DESCRIPTION = @DEFECT_DESCRIPTION,
                                                IS_CLOSED = @IS_CLOSED,
                                                PK_ID_CONDITION = @PK_ID_CONDITION,
                                                UPDATE_BY = @USER_ID,
                                                UPDATE_DATE = GETDATE(),
                                                VEHICLE_ENTRY = @ENTRY_COUNT,
                                                IS_BASE_VALUE = @IS_BASE_VALUE,
                                                STD_BASE_VALUE = @STD_BASE_VALUE,
                                                DEFECT_STATUS = @DEFECT_STATUS
                                            WHERE FAMILY_NAME = @FAMILY_NAME  
                                              AND PK_ID_CHECKITEM = @PK_ID_CHECKITEM 
                                              AND PK_ID_VEHICLE = @PK_ID_VEHICLE;
                                        END
                                        ELSE
                                        BEGIN
                                            INSERT INTO TB_R_FAMILY_VEH_DEFECT_H (
                                                PK_ID_SPEC_CHECK_ITEM_MAP,
                                                PK_ID_SELECTED_SPEC_CON,
                                                PK_ID_VEHICLE,
                                                PK_ID_PROCESS,
                                                DEFECT_NO,
                                                DECLARATION_TYPE,
                                                DEFECT_SOURCE,
                                                VEHICLE_AREA,
                                                INSPECTION_CHECK_ITEM,
                                                ABNORMALITY_CONDITION,
                                                DEFECT_DESCRIPTION,
                                                IS_CLOSED,
                                                CREATED_BY,
                                                CREATED_DATE,
                                                PK_ID_CHECKITEM,
                                                PK_ID_CONDITION,
                                                VEHICLE_ENTRY,
                                                FAMILY_NAME,
                                                IS_BASE_VALUE,
                                                PROCESS_CD,
                                                STD_BASE_VALUE,
                                                DEFECT_STATUS,
                                                PK_ID_SUBASSEMBLY
                                            )
                                            VALUES (
                                                @PK_ID_SPEC_CHECK_ITEM_MAP,
                                                @PK_ID_SELECTED_SPEC_CON,
                                                @PK_ID_VEHICLE,
                                                @PK_ID_PROCESS,
                                                @DEFECT_NO,
                                                @DECLARATION_TYPE,
                                                @DEFECT_SOURCE,
                                                @VEHICLE_AREA,
                                                @INSPECTION_CHECK_ITEM,
                                                @ABNORMALITY_CONDITION,
                                                @DEFECT_DESCRIPTION,
                                                @IS_CLOSED,
                                                @USER_ID,
                                                GETDATE(),
                                                @PK_ID_CHECKITEM,
                                                @PK_ID_CONDITION,
                                                @ENTRY_COUNT,
                                                @FAMILY_NAME,
                                                @IS_BASE_VALUE,
                                                @PROCESS_CD,
                                                @STD_BASE_VALUE,
                                                @DEFECT_STATUS,
                                                @PK_ID_SUBASSEMBLY
                                            );
                                        END
                                    END
                                    ELSE  -- @ISSUBASSY = 1
                                    BEGIN
                                        IF EXISTS (SELECT 1 
                                                   FROM TB_R_FAMILY_VEH_DEFECT_H 
                                                   WHERE FAMILY_NAME = @FAMILY_NAME 
                                                     AND PK_ID_CHECKITEM = @PK_ID_CHECKITEM 
                                                     AND PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY)
                                        BEGIN
                                            UPDATE TB_R_FAMILY_VEH_DEFECT_H
                                            SET
                                                PK_ID_SPEC_CHECK_ITEM_MAP = @PK_ID_SPEC_CHECK_ITEM_MAP,
                                                PK_ID_SELECTED_SPEC_CON = @PK_ID_SELECTED_SPEC_CON,
                                                PK_ID_PROCESS = @PK_ID_PROCESS,
                                                DEFECT_NO = @DEFECT_NO,
                                                DECLARATION_TYPE = @DECLARATION_TYPE,
                                                DEFECT_SOURCE = @DEFECT_SOURCE,
                                                VEHICLE_AREA = @VEHICLE_AREA,
                                                INSPECTION_CHECK_ITEM = @INSPECTION_CHECK_ITEM,
                                                ABNORMALITY_CONDITION = @ABNORMALITY_CONDITION,
                                                DEFECT_DESCRIPTION = @DEFECT_DESCRIPTION,
                                                IS_CLOSED = @IS_CLOSED,
                                                PK_ID_CONDITION = @PK_ID_CONDITION,
                                                UPDATE_BY = @USER_ID,
                                                UPDATE_DATE = GETDATE(),
                                                VEHICLE_ENTRY = @ENTRY_COUNT,
                                                IS_BASE_VALUE = @IS_BASE_VALUE,
                                                STD_BASE_VALUE = @STD_BASE_VALUE,
                                                DEFECT_STATUS = @DEFECT_STATUS
                                            WHERE FAMILY_NAME = @FAMILY_NAME  
                                              AND PK_ID_CHECKITEM = @PK_ID_CHECKITEM 
                                              AND PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY;
                                        END
                                        ELSE
                                        BEGIN
                                            INSERT INTO TB_R_FAMILY_VEH_DEFECT_H (
                                                PK_ID_SPEC_CHECK_ITEM_MAP,
                                                PK_ID_SELECTED_SPEC_CON,
                                                PK_ID_VEHICLE,
                                                PK_ID_PROCESS,
                                                DEFECT_NO,
                                                DECLARATION_TYPE,
                                                DEFECT_SOURCE,
                                                VEHICLE_AREA,
                                                INSPECTION_CHECK_ITEM,
                                                ABNORMALITY_CONDITION,
                                                DEFECT_DESCRIPTION,
                                                IS_CLOSED,
                                                CREATED_BY,
                                                CREATED_DATE,
                                                PK_ID_CHECKITEM,
                                                PK_ID_CONDITION,
                                                VEHICLE_ENTRY,
                                                FAMILY_NAME,
                                                IS_BASE_VALUE,
                                                PROCESS_CD,
                                                STD_BASE_VALUE,
                                                DEFECT_STATUS,
                                                PK_ID_SUBASSEMBLY
                                            )
                                            VALUES (
                                                @PK_ID_SPEC_CHECK_ITEM_MAP,
                                                @PK_ID_SELECTED_SPEC_CON,
                                                @PK_ID_VEHICLE,
                                                @PK_ID_PROCESS,
                                                @DEFECT_NO,
                                                @DECLARATION_TYPE,
                                                @DEFECT_SOURCE,
                                                @VEHICLE_AREA,
                                                @INSPECTION_CHECK_ITEM,
                                                @ABNORMALITY_CONDITION,
                                                @DEFECT_DESCRIPTION,
                                                @IS_CLOSED,
                                                @USER_ID,
                                                GETDATE(),
                                                @PK_ID_CHECKITEM,
                                                @PK_ID_CONDITION,
                                                @ENTRY_COUNT,
                                                @FAMILY_NAME,
                                                @IS_BASE_VALUE,
                                                @PROCESS_CD,
                                                @STD_BASE_VALUE,
                                                @DEFECT_STATUS,
                                                @PK_ID_SUBASSEMBLY
                                            );
                                        END
                                    END
                                    ";
                SqlQueryFamilyDataTemplate = @"
                                            DECLARE @ABNORMAL_CONDITION_NAME NVARCHAR(100)
                                            DECLARE @INSPECTION_CHECK_ITEM NVARCHAR(100)
											DECLARE @PK_ID_CONDITION NUMERIC(18,0)
                                            DECLARE @AREA_MAIN NVARCHAR(100)
											DECLARE @PK_ID_CHECKITEM NUMERIC(18,0)
											DECLARE @SPEC_CHECK_ITEM_MAP_ID NUMERIC(18,0)
											DECLARE @SELECTED_SPEC_CONDITION_ID NUMERIC(18,0)

											SET @SPEC_CHECK_ITEM_MAP_ID = {0}
											SET @SELECTED_SPEC_CONDITION_ID = {1}

                                            SELECT @ABNORMAL_CONDITION_NAME = SPEC_CONDITION,
											@PK_ID_CONDITION = SC.PK_ID FROM TB_M_SPEC_CONDITION SC WITH (NOLOCK)
                                            LEFT JOIN TB_M_DEFECT_CATAGORY_MASTER DCM WITH (NOLOCK) ON DCM.PK_ID = SC.PK_ID_DEFECT_CATEGORY
                                            WHERE SC.PK_ID = @SELECTED_SPEC_CONDITION_ID

                                            SELECT @INSPECTION_CHECK_ITEM = SCMTR.SPEC_CHECK_ITEM_NAME,
											@PK_ID_CHECKITEM = SCMTR.PK_ID,@AREA_MAIN = AM.AREA_MAIN_NAME
                                            FROM TB_M_SPEC_CHECKLIST_MAPPING SCM
                                            LEFT JOIN TB_M_SPEC_CHECKLIST_MASTER SCMTR WITH (NOLOCK) ON SCM.PK_ID_SPEC_CHECK_ITEM = SCMTR.PK_ID 
                                            LEFT JOIN TB_M_USER_DEPT_MASTER UDM WITH (NOLOCK) ON SCMTR.PK_ID_DEPARTMENT = UDM.PK_ID 
											LEFT JOIN TB_M_DEFECT_RESP_MASTER DRM WITH (NOLOCK) ON SCMTR.PK_ID_DEFECT_RESPONSIBILITY = DRM.PK_ID
											LEFT JOIN TB_M_DEFECT_RANK_MASTER DRAM WITH (NOLOCK) ON SCMTR.PK_ID_DEFECT_RANK = DRAM.PK_ID
                                            LEFT JOIN TB_M_DEFECT_PRIORITY_MASTER DPM WITH (NOLOCK) ON SCMTR.PK_ID_DEFECT_PRIORITY = DPM.PK_ID
											LEFT JOIN TB_M_ZONE_MASTER ZM WITH (NOLOCK) ON ZM.PK_ID = SCMTR.PK_ID_VEHICLE_ZONE
											LEFT JOIN TB_M_AREA_MAIN AM WITH (NOLOCK)  ON AM.PK_ID = SCMTR.PK_ID_AREA_MAIN
                                            WHERE SCM.PK_ID = @SPEC_CHECK_ITEM_MAP_ID

											SELECT ISNULL(@ABNORMAL_CONDITION_NAME,'') ABNORMAL_CONDITION_NAME,ISNULL(@INSPECTION_CHECK_ITEM,'') INSPECTION_CHECK_ITEM,ISNULL(@AREA_MAIN,'') AREA_MAIN,
											@PK_ID_CONDITION PK_ID_CONDITION,@PK_ID_CHECKITEM PK_ID_CHECKITEM";
                #endregion


                foreach (SpecificationDetails oSpecDetails in ip.specFamilyInspectionDetails)
                {
                    //Retrieve the records from TB_R_FAMILY_VEH_DEFECT_H against PK_ID_VEHICLE and Family Name for base value comparison

                    tmpFamVehilceDefect = new List<TB_R_FAMILY_VEH_DEFECT_H>();
                    if (ip.isSubAssy)
                    {
                        whereCondition = "  WHERE PK_ID_SUBASSEMBLY = " + tmpSubAssembly.PK_ID + " AND FAMILY_NAME = '" + oSpecDetails.FamilyName + "'";
                        rc = dbc.Select(ref errorMessage, whereCondition, ref tmpFamVehilceDefect);
                    }
                    else
                    {
                        whereCondition = "where PK_ID_VEHICLE = " + tmpVehicleDetails.PK_ID + " AND FAMILY_NAME = '" + oSpecDetails.FamilyName + "'";
                        rc = dbc.Select(ref errorMessage, whereCondition, ref tmpFamVehilceDefect);
                    }
                       
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    #region GetStandardQRCode
                    if (oSpecDetails.Is_Base_Value)
                    {
                        StandardSpecQR = oSpecDetails.STD_BASE_VALUE;
                    }
                    else if (tmpFamVehilceDefect.Count > 0 && tmpFamVehilceDefect.Where(x => x.IS_BASE_VALUE == true).Count() > 0)
                    {
                        StandardSpecQR = tmpFamVehilceDefect.Where(x => x.IS_BASE_VALUE == true).FirstOrDefault().STD_BASE_VALUE;
                    }

                    #endregion

                    string Defect_Status = string.Empty;
                    #region BaseValue
                    if (oSpecDetails.Is_Base_Value)
                    {
                        Defect_Status = !string.IsNullOrWhiteSpace(StandardSpecQR) ? "OK" : "NG";
                        tmpFamilyDefects.Add(oSpecDetails);
                        List<TB_R_FAMILY_VEH_DEFECT_H> NonBaseValueList = new List<TB_R_FAMILY_VEH_DEFECT_H>();
                        NonBaseValueList = tmpFamVehilceDefect.Where(x => x.IS_BASE_VALUE == false).ToList();
                        if (ip.specFamilyInspectionDetails != null && ip.specFamilyInspectionDetails.Count() > 1 && ip.specFamilyInspectionDetails.Select(x => x.FamilyName).Distinct().Count() == 1)
                        {
                            var famlist = ip.specFamilyInspectionDetails;
                            if(tmpFamVehilceDefect != null && tmpFamVehilceDefect.Count() > 0)
                            {
                                tmpFamVehilceDefect = tmpFamVehilceDefect.Where(item2 =>
                !famlist.Any(item1 => item1.specCheckItemMapId == item2.PK_ID_SPEC_CHECK_ITEM_MAP && !item1.Is_Base_Value)).ToList();

                            }
                            

                        }
                        foreach (var item in tmpFamVehilceDefect)
                        {
                            List<TB_R_VEH_DEFECT_H> tmpDefectH = new List<TB_R_VEH_DEFECT_H>();
                            if(ip.isSubAssy)
                            {
                                whereCondition = "WHERE PK_ID_SPEC_CHECK_ITEM_MAP = " + item.PK_ID_SPEC_CHECK_ITEM_MAP + "and PK_ID_SUBASSEMBLY = " + tmpSubAssembly.PK_ID + "and PK_ID_Process = " + item.PK_ID_PROCESS + "  and (DECLARATION_TYPE = 2 or DECLARATION_TYPE = 6) AND IS_CLOSED = 0";
                                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectH);
                            }
                            else
                            {
                                whereCondition = "WHERE PK_ID_SPEC_CHECK_ITEM_MAP = " + item.PK_ID_SPEC_CHECK_ITEM_MAP + "and PK_ID_VEHICLE = " + tmpVehicleDetails.PK_ID + "and PK_ID_Process = " + item.PK_ID_PROCESS + "  and (DECLARATION_TYPE = 2 or DECLARATION_TYPE = 6) AND IS_CLOSED = 0";
                                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectH);
                            }
                           
                            if (rc < 0)
                            {
                                log.Error("Error: " + errorMessage);
                                op.returnMessage = errorMessage;
                                op.returnValue = rc;
                                return rc;
                            }
                            bool result = false;
                            bool IsPendingNotExists = false;
                            #region Base Value NG or not yet scanned
                            if (string.IsNullOrEmpty(StandardSpecQR) || string.IsNullOrWhiteSpace(StandardSpecQR))
                            {

                                IsPendingNotExists = tmpDefectH != null && tmpDefectH.Count() > 0 && tmpDefectH[0].DECLARATION_TYPE == 2 && !string.IsNullOrWhiteSpace(item.STD_BASE_VALUE);
                                if (NonBaseValueList != null && NonBaseValueList.Count() > 0 && tmpDefectH != null && item.IS_BASE_VALUE == false && (tmpDefectH.Count() == 0 || (IsPendingNotExists)))
                                {

                                    ip.pendingSpecInspectionDetails.Add(new PendingSpecInspectionDetails
                                    {
                                        declarationType = 6,
                                        specId = Convert.ToInt32(item.PK_ID_SPEC_CHECK_ITEM_MAP),
                                        defectDescription = item.DEFECT_DESCRIPTION,
                                        isClosed = 0,
                                        PROCESS_ID = Convert.ToInt32(item.PK_ID_PROCESS),
                                        PROCESS_CODE = Convert.ToString(item.PROCESS_CD),
                                        DEFECT_NO = Convert.ToString(item.DEFECT_NO)



                                    });

                                }

                            }
                            #endregion

                            #region Base Value scanned and OK condition
                            else
                            {

                                if (NonBaseValueList != null && NonBaseValueList.Count() > 0 && item.IS_BASE_VALUE == false)
                                {
                                    if (!string.IsNullOrWhiteSpace(item.STD_BASE_VALUE) && item.STD_BASE_VALUE != StandardSpecQR)
                                    {
                                        if (ip.defectSource == 1)
                                        {
                                            item.DEFECT_DESCRIPTION = item.DEFECT_DESCRIPTION + ",Group Validation Mismatch with Base Value:" + StandardSpecQR; ;
                                        }
                                        else
                                        {
                                            string[] galcdesc = item.DEFECT_DESCRIPTION.Split(':');
                                            item.DEFECT_DESCRIPTION = item.DEFECT_DESCRIPTION.Contains(':') ? galcdesc[1] : item.DEFECT_DESCRIPTION + ",Group Validation Mismatch with Base Value:" + StandardSpecQR;

                                        }
                                        ip.specInspectionDetails.Add(new SpecificationDetails
                                        {

                                            specCheckItemMapId = Convert.ToInt32(item.PK_ID_SPEC_CHECK_ITEM_MAP),
                                            selectedSpecConditionId = Convert.ToInt32(item.PK_ID_SELECTED_SPEC_CON),
                                            GALCDefectDescription = item.DEFECT_DESCRIPTION,
                                            declarationType = 2,
                                            isClosed = Convert.ToInt32(item.IS_CLOSED),
                                            PROCESS_ID = Convert.ToInt32(item.PK_ID_PROCESS),
                                            PROCESS_CODE = Convert.ToString(item.PROCESS_CD),
                                            DEFECT_NO = Convert.ToString(item.DEFECT_NO)

                                    });


                                    }

                                }


                                result = (!string.IsNullOrWhiteSpace(item.STD_BASE_VALUE)) || (item.IS_BASE_VALUE ?? false);




                            }
                            if (result || IsPendingNotExists)
                            {
                                if (tmpDefectH != null && tmpDefectH.Count() > 0)
                                {
                                    tmpDefectH[0].IS_CLOSED = true;
                                    tmpDefectH[0].UPDATE_DATE = DateTime.Now;
                                    tmpDefectH[0].UPDATE_BY = ip.userId;
                                    rc = dbc.Save(ref errorMessage, ref tmpDefectH);
                                    if (rc < 0)
                                    {
                                        log.Error("Error: " + errorMessage);
                                        op.returnMessage = errorMessage;
                                        op.returnValue = rc;
                                        return rc;
                                    }
                                    List<TB_R_VEH_DEFECT_D> tmpDefect = new List<TB_R_VEH_DEFECT_D>();
                                    TB_R_VEH_DEFECT_D vehDefect = new TB_R_VEH_DEFECT_D();
                                    vehDefect.PK_ID_RESP_SHOP = tmpDefectH[0].PK_ID_DEFECT_RESP_SHOP == 0 ? null : tmpDefectH[0].PK_ID_DEFECT_RESP_SHOP;
                                    vehDefect.PK_ID_RANK = tmpDefectH[0].PK_ID_DEFECT_RANK == 0 ? null : tmpDefectH[0].PK_ID_DEFECT_RANK;
                                    vehDefect.CREATED_DATE = DateTime.Now;
                                    vehDefect.UPDATE_DATE = DateTime.Now;
                                    vehDefect.PK_ID_VEH_DEFECT = tmpDefectH[0].PK_ID;
                                    vehDefect.PK_ID_LINE = tmpProcessDetails.PK_ID_LINE;
                                    vehDefect.REINSPECTION_DECISION = tmpDefectH[0].DECLARATION_TYPE == 2 ? (!string.IsNullOrWhiteSpace(ip.Inspection_Decision) ? ip.Inspection_Decision: "Confirmed Ok")  : "RE-INSPECTION COMPLETE";
                                    vehDefect.CREATED_BY = ip.userId;
                                    vehDefect.UPDATE_BY = ip.userId;


                                    tmpDefect.Add(vehDefect);

                                    rc = dbc.Save(ref errorMessage, ref tmpDefect);
                                    if (rc < 0)
                                    {
                                        log.Error("Error: " + errorMessage);
                                        op.returnMessage = errorMessage;
                                        op.returnValue = rc;
                                        return rc;
                                    }

                                }

                            }

                            #endregion


                        }




                    }
                    #endregion
                    #region Non-BaseValue
                    else
                    {

                        tmpFamilyDefects.Add(oSpecDetails);
                        if (!string.IsNullOrWhiteSpace(oSpecDetails.STD_BASE_VALUE))
                        {
                            #region Base Value not yet scanned or NG Condition
                            if ((string.IsNullOrEmpty(StandardSpecQR) || string.IsNullOrWhiteSpace(StandardSpecQR)))
                            {

                                ip.pendingSpecInspectionDetails.Add(new PendingSpecInspectionDetails
                                {
                                    declarationType = 6,
                                    specId = oSpecDetails.specCheckItemMapId,
                                    defectDescription = oSpecDetails.GALCDefectDescription,
                                    isClosed = 0,
                                    PROCESS_ID = Convert.ToInt32(tmpProcessDetails.PK_ID),
                                    PROCESS_CODE = Convert.ToString(tmpProcessDetails.PROCESS_CODE),



                                });
                            }
                            #endregion
                            #region Non Base not matches with Base Value
                            else
                            {
                                if (oSpecDetails.STD_BASE_VALUE != StandardSpecQR)
                                {
                                    oSpecDetails.declarationType = 2;
                                    if (ip.defectSource == 1)
                                    {
                                        oSpecDetails.GALCDefectDescription = oSpecDetails.GALCDefectDescription + ",Group Validation Mismatch with Base Value:" + StandardSpecQR;

                                    }
                                    else
                                    {
                                        string[] galcdesc = oSpecDetails.GALCDefectDescription.Split(':');
                                        oSpecDetails.GALCDefectDescription = oSpecDetails.GALCDefectDescription.Contains(':')?galcdesc[1]: oSpecDetails.GALCDefectDescription + ",Group Validation Mismatch with Base Value:" + StandardSpecQR;

                                    }
                                   
                                    ip.specInspectionDetails.Add(oSpecDetails);
                                }

                            }
                            #endregion


                        }
                        List<TB_R_VEH_DEFECT_H> tmpDefectH = new List<TB_R_VEH_DEFECT_H>();
                        if (ip.isSubAssy)
                        {
                            whereCondition = "WHERE PK_ID_SPEC_CHECK_ITEM_MAP = " + oSpecDetails.specCheckItemMapId + "and PK_ID_SUBASSEMBLY = " + tmpSubAssembly.PK_ID + "and PK_ID_Process = " + tmpProcessDetails.PK_ID + "  and (DECLARATION_TYPE = 2 or DECLARATION_TYPE = 6) AND IS_CLOSED = 0";
                            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectH);
                        }
                        else
                        {
                            whereCondition = "WHERE PK_ID_SPEC_CHECK_ITEM_MAP = " + oSpecDetails.specCheckItemMapId + "and PK_ID_VEHICLE = " + tmpVehicleDetails.PK_ID + "and PK_ID_Process = " + tmpProcessDetails.PK_ID + "  and (DECLARATION_TYPE = 2 or DECLARATION_TYPE = 6) AND IS_CLOSED = 0";
                            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectH);
                        }
                       
                        if (rc < 0)
                        {
                            log.Error("Error: " + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                        if (tmpDefectH != null && tmpDefectH.Count() > 0)
                        {
                            tmpDefectH[0].IS_CLOSED = true;
                            tmpDefectH[0].UPDATE_DATE = DateTime.Now;
                            tmpDefectH[0].UPDATE_BY = ip.userId;
                            rc = dbc.Save(ref errorMessage, ref tmpDefectH);
                            if (rc < 0)
                            {
                                log.Error("Error: " + errorMessage);
                                op.returnMessage = errorMessage;
                                op.returnValue = rc;
                                return rc;
                            }
                            foreach (var defect in tmpVehilceDefect)
                            {
                                if (defect.PK_ID_SPEC_CHECK_ITEM_MAP == tmpDefectH[0].PK_ID_SPEC_CHECK_ITEM_MAP)
                                {
                                    defect.IS_CLOSED = true;
                                }


                            }
                            List<TB_R_VEH_DEFECT_D> tmpDefect = new List<TB_R_VEH_DEFECT_D>();
                            TB_R_VEH_DEFECT_D vehDefect = new TB_R_VEH_DEFECT_D();
                            vehDefect.PK_ID_RESP_SHOP = tmpDefectH[0].PK_ID_DEFECT_RESP_SHOP == 0 ? null : tmpDefectH[0].PK_ID_DEFECT_RESP_SHOP;
                            vehDefect.PK_ID_RANK = tmpDefectH[0].PK_ID_DEFECT_RANK == 0 ? null : tmpDefectH[0].PK_ID_DEFECT_RANK;
                            vehDefect.CREATED_DATE = DateTime.Now;
                            vehDefect.UPDATE_DATE = DateTime.Now;
                            vehDefect.PK_ID_VEH_DEFECT = tmpDefectH[0].PK_ID;
                            vehDefect.PK_ID_LINE = tmpProcessDetails.PK_ID_LINE;
                            vehDefect.REINSPECTION_DECISION = tmpDefectH[0].DECLARATION_TYPE == 2 ? (!string.IsNullOrWhiteSpace(ip.Inspection_Decision) ? ip.Inspection_Decision : "Confirmed Ok") : "RE-INSPECTION COMPLETE";
                            vehDefect.CREATED_BY = ip.userId;
                            vehDefect.UPDATE_BY = ip.userId;


                            tmpDefect.Add(vehDefect);

                            rc = dbc.Save(ref errorMessage, ref tmpDefect);
                            if (rc < 0)
                            {
                                log.Error("Error: " + errorMessage);
                                op.returnMessage = errorMessage;
                                op.returnValue = rc;
                                return rc;
                            }

                        }
                    }


                    #endregion


                    #region TB_R_FAMILY_VEH_DEFECT_H

                    if (tmpFamilyDefects != null && tmpFamilyDefects.Count() > 0)
                    {
                        List<string> famQueryList = new List<string>();
                        foreach (var item in tmpFamilyDefects)
                        {
                            if (item != null)
                            {
                                sParamValues = new List<String>();
                                oDtMasterDetails = new DataTable();

                                sParamValues.Add(oSpecDetails.specCheckItemMapId.ToString());
                                sParamValues.Add(oSpecDetails.selectedSpecConditionId.ToString());
                                SqlQuery = string.Format(SqlQueryFamilyDataTemplate, sParamValues.ToArray());
                                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref oDtMasterDetails);
                                if (rc < 0)
                                {
                                    op.returnMessage = errorMessage;
                                    op.returnValue = rc;
                                    return rc;
                                }

                                sParamValues = new List<string>();
                                SqlQuery = string.Empty;

                                int conditionId = 0;
                                int checkItemId = 0;
                                int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_CONDITION"].ToString(), out conditionId);
                                int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_CHECKITEM"].ToString(), out checkItemId);
                                int declarationType = 10;

                                sParamValues = new List<string>();
                                sParamValues.Add(item.specCheckItemMapId.ToString());
                                sParamValues.Add(item.selectedSpecConditionId.ToString());
                                if (ip.isSubAssy)
                                {
                                    // Set parameter value directly as NULL if PK_ID_VEHICLE is 0
                                    sParamValues.Add(tmpSubAssembly.PK_ID_VEHICLE == 0 ? "NULL" : tmpSubAssembly.PK_ID_VEHICLE.ToString());
                                }
                                else
                                {
                                    sParamValues.Add(tmpVehicleDetails.PK_ID.ToString());
                                }
                                sParamValues.Add(tmpProcessDetails.PK_ID.ToString());
                                sParamValues.Add(defectCode);
                                sParamValues.Add(ip.defectSource.ToString());
                                sParamValues.Add(oDtMasterDetails.Rows[0]["AREA_MAIN"].ToString().Replace("'", "''"));
                                sParamValues.Add(oDtMasterDetails.Rows[0]["INSPECTION_CHECK_ITEM"].ToString().Replace("'", "''"));
                                sParamValues.Add(oDtMasterDetails.Rows[0]["ABNORMAL_CONDITION_NAME"].ToString().Replace("'", "''"));
                                sParamValues.Add(item.GALCDefectDescription);
                                sParamValues.Add(item.isClosed.ToString());
                                sParamValues.Add(checkItemId.ToString());
                                sParamValues.Add(conditionId.ToString());
                                sParamValues.Add(item.FamilyName.ToString());
                                sParamValues.Add(item.Is_Base_Value.ToString());
                                sParamValues.Add(ip.userId.ToString());
                                sParamValues.Add(declarationType.ToString());
                                sParamValues.Add(tmpEntryCount.ENTRY_COUNT.ToString());
                                sParamValues.Add(tmpProcessDetails.PROCESS_CODE.ToString());
                                sParamValues.Add(Convert.ToString(item.STD_BASE_VALUE.ToString()));
                                sParamValues.Add(Convert.ToString(Defect_Status.ToString()));
                                sParamValues.Add(tmpSubAssembly.PK_ID.ToString());
                               sParamValues.Add(ip.isSubAssy ? "1" : "0");
                                SqlQuery = string.Format(FamilyInsertQuery, sParamValues.ToArray());

                                famQueryList.Add(SqlQuery);



                            }
                        }
                        if (famQueryList.Count > 0)
                        {
                            DataSet dataTable = new DataSet();
                            rc = dbc.ExecuteSql(ref errorMessage, famQueryList, ref dataTable);

                        }
                        if (rc < 0)
                        {
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }


                    }
                    #endregion

                }
            }
            #endregion

            #region Spec inspection
            if (ip.specInspectionDetails != null && ip.specInspectionDetails.Count > 0 && !ip.is_Inspection_Not_Managed)
            {
                sParamValues = new List<String>();
                SqlQueryMasterDataTemplate = @"
                                            DECLARE @ABNORMAL_CONDITION_NAME NVARCHAR(100)
                                            DECLARE @INSPECTION_CHECK_ITEM NVARCHAR(100)
                                            DECLARE @INSPECTION_DEPT NVARCHAR(100)
                                            DECLARE @PHOTO_PATH NVARCHAR(200)
											DECLARE @SHOP NVARCHAR(100)
											DECLARE @RANK NVARCHAR(100)
											DECLARE @ZONE NVARCHAR(100)
                                            DECLARE @CATEGORY NVARCHAR(100)
                                            DECLARE @PRIORITY NVARCHAR(100)
											DECLARE @AREA_MAIN NVARCHAR(100)
											DECLARE @PK_ID_DEFECT_RANK NUMERIC(18,0)
											DECLARE @PK_ID_DEFECT_PROIRITY NUMERIC(18,0)
											DECLARE @PK_ID_DEFECT_RESP_SHOP NUMERIC(18,0)
											DECLARE @PK_ID_DEFECT_CATAGORY NUMERIC(18,0)
											DECLARE @PK_ID_INSPECTION_DEPT NUMERIC(18,0)
											DECLARE @PK_ID_VEHICLE_ZONE NUMERIC(18,0)
											DECLARE @PK_ID_CONDITION NUMERIC(18,0)
											DECLARE @PK_ID_CHECKITEM NUMERIC(18,0)
                                            DECLARE @PK_ID_AREA NUMERIC(18,0)

											DECLARE @SPEC_CHECK_ITEM_MAP_ID NUMERIC(18,0)
											DECLARE @SELECTED_SPEC_CONDITION_ID NUMERIC(18,0)

											SET @SPEC_CHECK_ITEM_MAP_ID = {0}
											SET @SELECTED_SPEC_CONDITION_ID = {1}

                                            SELECT @ABNORMAL_CONDITION_NAME = SPEC_CONDITION,@PHOTO_PATH = PHOTO_PATH,@CATEGORY = DCM.DEFECT_CATAGORY_NAME,
											@PK_ID_CONDITION = SC.PK_ID,@PK_ID_DEFECT_CATAGORY = DCM.PK_ID FROM TB_M_SPEC_CONDITION SC WITH (NOLOCK)
                                            LEFT JOIN TB_M_DEFECT_CATAGORY_MASTER DCM WITH (NOLOCK) ON DCM.PK_ID = SC.PK_ID_DEFECT_CATEGORY
                                            WHERE SC.PK_ID = @SELECTED_SPEC_CONDITION_ID

                                            SELECT @INSPECTION_CHECK_ITEM = SCMTR.SPEC_CHECK_ITEM_NAME,@INSPECTION_DEPT = UDM.USER_DEPARTMENT_NAME,
											@SHOP = DRM.DEFECT_RESP_SHOP_NAME,@RANK = DRAM.DEFECT_RANK_NAME,@ZONE = ZM.ZONE_NAME,@PRIORITY = DPM.DEFECT_PRIORITY_NAME,
											@PK_ID_CHECKITEM = SCMTR.PK_ID,@PK_ID_INSPECTION_DEPT = UDM.PK_ID,@PK_ID_DEFECT_RESP_SHOP = DRM.PK_ID,@PK_ID_DEFECT_RANK = DRAM.PK_ID,
											@PK_ID_VEHICLE_ZONE = ZM.PK_ID,@PK_ID_DEFECT_PROIRITY = DPM.PK_ID,@AREA_MAIN = AM.AREA_MAIN_NAME, @PK_ID_AREA = AM.PK_ID
                                            FROM TB_M_SPEC_CHECKLIST_MAPPING SCM
                                            LEFT JOIN TB_M_SPEC_CHECKLIST_MASTER SCMTR WITH (NOLOCK) ON SCM.PK_ID_SPEC_CHECK_ITEM = SCMTR.PK_ID 
                                            LEFT JOIN TB_M_USER_DEPT_MASTER UDM WITH (NOLOCK) ON SCMTR.PK_ID_DEPARTMENT = UDM.PK_ID 
											LEFT JOIN TB_M_DEFECT_RESP_MASTER DRM WITH (NOLOCK) ON SCMTR.PK_ID_DEFECT_RESPONSIBILITY = DRM.PK_ID
											LEFT JOIN TB_M_DEFECT_RANK_MASTER DRAM WITH (NOLOCK) ON SCMTR.PK_ID_DEFECT_RANK = DRAM.PK_ID
                                            LEFT JOIN TB_M_DEFECT_PRIORITY_MASTER DPM WITH (NOLOCK) ON SCMTR.PK_ID_DEFECT_PRIORITY = DPM.PK_ID
											LEFT JOIN TB_M_ZONE_MASTER ZM WITH (NOLOCK) ON ZM.PK_ID = SCMTR.PK_ID_VEHICLE_ZONE
											LEFT JOIN TB_M_AREA_MAIN AM ON AM.PK_ID = SCMTR.PK_ID_AREA_MAIN
                                            WHERE SCM.PK_ID = @SPEC_CHECK_ITEM_MAP_ID

											SELECT ISNULL(@ABNORMAL_CONDITION_NAME,'') ABNORMAL_CONDITION_NAME,ISNULL(@PHOTO_PATH,'') PHOTO_PATH,ISNULL(@CATEGORY,'') CATEGORY,ISNULL(@INSPECTION_CHECK_ITEM,'') INSPECTION_CHECK_ITEM,
											ISNULL(@INSPECTION_DEPT,'') INSPECTION_DEPT,ISNULL(@SHOP,'') SHOP,ISNULL(@RANK,'') RANK,ISNULL(@ZONE,'') ZONE,ISNULL(@PRIORITY,'') PRIORITY,ISNULL(@AREA_MAIN,'') AREA_MAIN,
											@PK_ID_DEFECT_RANK PK_ID_DEFECT_RANK,@PK_ID_DEFECT_PROIRITY PK_ID_DEFECT_PROIRITY,@PK_ID_DEFECT_RESP_SHOP PK_ID_DEFECT_RESP_SHOP,@PK_ID_DEFECT_CATAGORY PK_ID_DEFECT_CATAGORY,
											@PK_ID_INSPECTION_DEPT PK_ID_INSPECTION_DEPT,@PK_ID_VEHICLE_ZONE PK_ID_VEHICLE_ZONE,@PK_ID_CONDITION PK_ID_CONDITION,@PK_ID_CHECKITEM PK_ID_CHECKITEM, @PK_ID_AREA PK_ID_AREA";

                SqlInsertQueryTemplate = @"DECLARE @NEXT_SEQNO INT
                                            DECLARE @DEFECT_NO NVARCHAR(30)
                                            DECLARE @CODE NVARCHAR(30)
                                            DECLARE @PK_ID_VEHICLE INT
                                            DECLARE @PK_ID_PROCESS INT
                                            DECLARE @USER_ID VARCHAR(50)
                                            DECLARE @PROCESS_CODE VARCHAR(50)
                                            DECLARE @DECLARATION_TYPE NUMERIC(18,0)
                                            DECLARE @DEFECT_SOURCE NUMERIC(18,0)
                                            DECLARE @IS_CLOSED NUMERIC(18,0)
                                            DECLARE @SPEC_CHECK_ITEM_MAP_ID NUMERIC(18,0)
                                            DECLARE @SELECTED_SPEC_CONDITION_ID NUMERIC(18,0)
                                            DECLARE @ENTRY_COUNT NUMERIC(18,0)
                                            DECLARE @ABNORMAL_CONDITION_NAME NVARCHAR(100)
                                            DECLARE @INSPECTION_CHECK_ITEM NVARCHAR(100)
                                            DECLARE @INSPECTION_DEPT NVARCHAR(100)
                                            DECLARE @PHOTO_PATH NVARCHAR(200)
                                            DECLARE @SHOP NVARCHAR(100)
                                            DECLARE @RANK NVARCHAR(100)
                                            DECLARE @ZONE NVARCHAR(100)
                                            DECLARE @CATEGORY NVARCHAR(100)
                                            DECLARE @PRIORITY NVARCHAR(100)
                                            DECLARE @AREA_MAIN NVARCHAR(100)
                                            DECLARE @GALC_DEFECTDESC VARCHAR(400)
                                            DECLARE @SL_NO NUMERIC(18,0)
                                            DECLARE @PK_ID_DEFECT_RANK NUMERIC(18,0)
                                            DECLARE @PK_ID_DEFECT_PROIRITY NUMERIC(18,0)
                                            DECLARE @PK_ID_DEFECT_RESP_SHOP NUMERIC(18,0)
                                            DECLARE @PK_ID_DEFECT_CATAGORY NUMERIC(18,0)
                                            DECLARE @PK_ID_INSPECTION_DEPT NUMERIC(18,0)
                                            DECLARE @PK_ID_VEHICLE_ZONE NUMERIC(18,0)
                                            DECLARE @PK_ID_CONDITION NUMERIC(18,0)
                                            DECLARE @PK_ID_CHECKITEM NUMERIC(18,0)
                                            DECLARE @PK_ID_DIVISION NUMERIC(18,0)
                                            DECLARE @PK_ID_SUBASSEMBLY NUMERIC(18,0)
                                            DECLARE @ISSUBASSY BIT
                                            DECLARE @PK_ID_AREA NUMERIC(18,0)

                                            SET @CODE = '{0}'
                                            SET @PK_ID_VEHICLE = {1}
                                            SET @PK_ID_PROCESS = {2}
                                            SET @PROCESS_CODE = '{3}'
                                            SET @USER_ID = '{4}'
                                            SET @DECLARATION_TYPE = {5}
                                            SET @DEFECT_SOURCE = {6}
                                            SET @IS_CLOSED = {7}
                                            SET @SPEC_CHECK_ITEM_MAP_ID = {8}
                                            SET @SELECTED_SPEC_CONDITION_ID = {9}
                                            SET @ENTRY_COUNT = {10}
                                            SET @ABNORMAL_CONDITION_NAME = '{11}'
                                            SET @INSPECTION_CHECK_ITEM = '{12}'
                                            SET @INSPECTION_DEPT = '{13}'
                                            SET @PHOTO_PATH = '{14}'
                                            SET @SHOP = '{15}'
                                            SET @RANK = '{16}'
                                            SET @ZONE = '{17}'
                                            SET @CATEGORY = '{18}'
                                            SET @PRIORITY = '{19}'
                                            SET @GALC_DEFECTDESC = '{20}'
                                            SET @PK_ID_DEFECT_RANK = {21}
                                            SET @PK_ID_DEFECT_PROIRITY = {22}
                                            SET @PK_ID_DEFECT_RESP_SHOP = {23}
                                            SET @PK_ID_DEFECT_CATAGORY = {24}
                                            SET @PK_ID_INSPECTION_DEPT = {25}
                                            SET @PK_ID_VEHICLE_ZONE = {26}
                                            SET @PK_ID_CONDITION = {27}
                                            SET @PK_ID_CHECKITEM = {28}
                                            SET @AREA_MAIN = '{29}'
                                            SET @PK_ID_DIVISION = {30}
                                            SET @PK_ID_SUBASSEMBLY = {31}
                                            SET @ISSUBASSY = {32}
                                            SET @PK_ID_AREA = {33}

                                            SELECT @DEFECT_NO = CONCAT(@CODE,'-',FORMAT(DAY(GETDATE()), '00'),FORMAT(MONTH(GETDATE()), '00'),YEAR(GETDATE()))

                                            -- Handle existing defect update
                                            IF @ISSUBASSY = 1
                                            BEGIN
                                                IF EXISTS (
                                                    SELECT 1
                                                    FROM TB_R_VEH_DEFECT_H WITH (NOLOCK)
                                                    WHERE PK_ID_PROCESS = @PK_ID_PROCESS
                                                      AND PK_ID_SPEC_CHECK_ITEM_MAP = @SPEC_CHECK_ITEM_MAP_ID
                                                      AND DECLARATION_TYPE = @DECLARATION_TYPE
                                                      AND IS_REOCCURED = 0
                                                      AND PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY
                                                      AND (@PK_ID_VEHICLE IS NULL OR PK_ID_VEHICLE = @PK_ID_VEHICLE)
                                                )
                                                BEGIN
                                                    UPDATE TB_R_VEH_DEFECT_H
                                                    SET IS_REOCCURED = 1, IS_CLOSED = 1
                                                    WHERE PK_ID_PROCESS = @PK_ID_PROCESS
                                                      AND PK_ID_SPEC_CHECK_ITEM_MAP = @SPEC_CHECK_ITEM_MAP_ID
                                                      AND DECLARATION_TYPE = @DECLARATION_TYPE
                                                      AND IS_REOCCURED = 0
                                                      AND PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY
                                                      AND (@PK_ID_VEHICLE IS NULL OR PK_ID_VEHICLE = @PK_ID_VEHICLE);
                                                END
                                            END
                                            ELSE
                                            BEGIN
                                                IF EXISTS (
                                                    SELECT 1
                                                    FROM TB_R_VEH_DEFECT_H WITH (NOLOCK)
                                                    WHERE PK_ID_PROCESS = @PK_ID_PROCESS
                                                      AND PK_ID_SPEC_CHECK_ITEM_MAP = @SPEC_CHECK_ITEM_MAP_ID
                                                      AND DECLARATION_TYPE = @DECLARATION_TYPE
                                                      AND IS_REOCCURED = 0
                                                      AND PK_ID_VEHICLE = @PK_ID_VEHICLE
                                                )
                                                BEGIN
                                                    UPDATE TB_R_VEH_DEFECT_H
                                                    SET IS_REOCCURED = 1, IS_CLOSED = 1
                                                    WHERE PK_ID_PROCESS = @PK_ID_PROCESS
                                                      AND PK_ID_SPEC_CHECK_ITEM_MAP = @SPEC_CHECK_ITEM_MAP_ID
                                                      AND DECLARATION_TYPE = @DECLARATION_TYPE
                                                      AND IS_REOCCURED = 0
                                                      AND PK_ID_VEHICLE = @PK_ID_VEHICLE;
                                                END
                                            END

                                            -- Single INSERT always
                                            INSERT INTO TB_R_VEH_DEFECT_H (
                                                PK_ID_SPEC_CHECK_ITEM_MAP,PK_ID_SELECTED_SPEC_CON,PK_ID_VEHICLE,PK_ID_PROCESS,DEFECT_NO,
                                                DECLARATION_TYPE,DEFECT_SOURCE,DEFECT_PROIRITY,DEFECT_CATAGORY,INSPECTION_CHECK_ITEM,
                                                ABNORMILITY_CONDITION,DEFECT_PHOTO_PATH,DEFECT_RANK,DEFECT_RESP_SHOP,INSPECTION_DEPT,
                                                PROCESS_CD,IS_CLOSED,CREATED_BY,CREATED_DATE,VEHICLE_ENTRY,IS_REOCCURED,
                                                VEHICLE_ZONE,DEFECT_DESCRIPTION,SL_NO,PK_ID_DEFECT_RANK,PK_ID_DEFECT_PROIRITY,
                                                PK_ID_DEFECT_RESP_SHOP,PK_ID_DEFECT_CATAGORY,PK_ID_INSPECTION_DEPT,PK_ID_VEHICLE_ZONE,
                                                PK_ID_CONDITION,PK_ID_CHECKITEM,TEMP_DEFECT_NO,VEHICLE_AREA,PK_ID_DIVISION,
                                                PK_ID_SUBASSEMBLY,PK_ID_AREA
                                            )
                                            VALUES (
                                                @SPEC_CHECK_ITEM_MAP_ID,@SELECTED_SPEC_CONDITION_ID,@PK_ID_VEHICLE,@PK_ID_PROCESS,@DEFECT_NO,
                                                @DECLARATION_TYPE,@DEFECT_SOURCE,@PRIORITY,@CATEGORY,@INSPECTION_CHECK_ITEM,
                                                @ABNORMAL_CONDITION_NAME,@PHOTO_PATH,@RANK,@SHOP,@INSPECTION_DEPT,
                                                @PROCESS_CODE,@IS_CLOSED,@USER_ID,GETDATE(),@ENTRY_COUNT,0,
                                                @ZONE,@GALC_DEFECTDESC,@SL_NO,@PK_ID_DEFECT_RANK,@PK_ID_DEFECT_PROIRITY,
                                                @PK_ID_DEFECT_RESP_SHOP,@PK_ID_DEFECT_CATAGORY,@PK_ID_INSPECTION_DEPT,@PK_ID_VEHICLE_ZONE,
                                                @PK_ID_CONDITION,@PK_ID_CHECKITEM,@DEFECT_NO,@AREA_MAIN,@PK_ID_DIVISION,
                                                @PK_ID_SUBASSEMBLY,@PK_ID_AREA
                                            );

                                            SELECT @@IDENTITY PK_ID_DEFECT,@DECLARATION_TYPE DECLARATION_TYPE;
	                                            ";

               
                foreach (SpecificationDetails oSpecDetails in ip.specInspectionDetails)
                {
                    var defects = tmpVehilceDefect.Where(x => x.PK_ID_SPEC_CHECK_ITEM_MAP == oSpecDetails.specCheckItemMapId && x.DECLARATION_TYPE == 2 && x.IS_CLOSED == false);

                    if (defects == null || defects.Count() == 0)
                    {
                        sParamValues = new List<String>();
                        oDtMasterDetails = new DataTable();

                        sParamValues.Add(oSpecDetails.specCheckItemMapId.ToString());
                        sParamValues.Add(oSpecDetails.selectedSpecConditionId.ToString());
                        SqlQuery = string.Format(SqlQueryMasterDataTemplate, sParamValues.ToArray());
                        rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref oDtMasterDetails);

                        sParamValues = new List<string>();
                        SqlQuery = string.Empty;

                        int rankId = 0;
                        int priorityId = 0;
                        int shopId = 0;
                        int categoryId = 0;
                        int deptId = 0;
                        int zoneId = 0;
                        int conditionId = 0;
                        int checkItemId = 0;
                        int areaId = 0;
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_RANK"].ToString(), out rankId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_PROIRITY"].ToString(), out priorityId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_RESP_SHOP"].ToString(), out shopId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_CATAGORY"].ToString(), out categoryId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_INSPECTION_DEPT"].ToString(), out deptId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_VEHICLE_ZONE"].ToString(), out zoneId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_CONDITION"].ToString(), out conditionId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_CHECKITEM"].ToString(), out checkItemId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_AREA"].ToString(), out areaId);
                        string Process_Code = string.Empty;
                        int Process_ID = 0;
                        Process_Code = !string.IsNullOrWhiteSpace(oSpecDetails.PROCESS_CODE) ? oSpecDetails.PROCESS_CODE : tmpProcessDetails.PROCESS_CODE;
                        Process_ID = oSpecDetails.PROCESS_ID != 0 ? oSpecDetails.PROCESS_ID : Convert.ToInt32(tmpProcessDetails.PK_ID);

                        sParamValues.Add(defectCode);
                        if (ip.isSubAssy)
                        {
                           
                            sParamValues.Add(tmpSubAssembly.PK_ID_VEHICLE == 0 ? "NULL" : tmpSubAssembly.PK_ID_VEHICLE.ToString());
                        }
                        else
                        {
                            sParamValues.Add(tmpVehicleDetails.PK_ID.ToString());
                        }

                        sParamValues.Add(Process_ID.ToString());
                        sParamValues.Add(Process_Code);
                        sParamValues.Add(ip.userId);
                        sParamValues.Add(oSpecDetails.declarationType.ToString());
                        sParamValues.Add(ip.defectSource.ToString());
                        sParamValues.Add(oSpecDetails.isClosed.ToString());
                        sParamValues.Add(oSpecDetails.specCheckItemMapId.ToString());
                        sParamValues.Add(oSpecDetails.selectedSpecConditionId.ToString());
                        sParamValues.Add(tmpEntryCount.ENTRY_COUNT.ToString());
                        sParamValues.Add(oDtMasterDetails.Rows[0]["ABNORMAL_CONDITION_NAME"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["INSPECTION_CHECK_ITEM"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["INSPECTION_DEPT"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["PHOTO_PATH"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["SHOP"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["RANK"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["ZONE"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["CATEGORY"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["PRIORITY"].ToString().Replace("'", "''"));
                        sParamValues.Add(oSpecDetails.GALCDefectDescription);
                        sParamValues.Add(rankId.ToString());
                        sParamValues.Add(priorityId.ToString());
                        sParamValues.Add(shopId.ToString());
                        sParamValues.Add(categoryId.ToString());
                        sParamValues.Add(deptId.ToString());
                        sParamValues.Add(zoneId.ToString());
                        sParamValues.Add(conditionId.ToString());
                        sParamValues.Add(checkItemId.ToString());
                        sParamValues.Add(oDtMasterDetails.Rows[0]["AREA_MAIN"].ToString().Replace("'", "''"));
                        sParamValues.Add(divid.ToString());
                        sParamValues.Add(tmpSubAssembly.PK_ID.ToString());
                        sParamValues.Add(ip.isSubAssy ? "1" : "0");
                        sParamValues.Add(areaId.ToString());
                        SqlQuery = string.Format(SqlInsertQueryTemplate, sParamValues.ToArray());
                        


                        QuerLists.Add(SqlQuery);
                       
                    }
                }
            }
            #endregion

            #region SubAssyMarriageDefects
            if (ip.subAssyMarriageDefects != null && ip.subAssyMarriageDefects.Count > 0)
            {

                foreach (var item in ip.subAssyMarriageDefects)
                {
                    if (!string.IsNullOrWhiteSpace(item.SUB_ASSY_PART_NUM))
                    {
                        DataTable dtProcess = new DataTable();
                        tmpSubAssembly = new TB_R_SUBASSEMBLY();
                        whereCondition = "  WHERE SUB_ASSEMBLY_PART_NUMBER = '" + item.SUB_ASSY_PART_NUM + "' ";
                        rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSubAssembly);
                        if (tmpSubAssembly == null || string.IsNullOrWhiteSpace(tmpSubAssembly.SUB_ASSEMBLY_PART_NUMBER))
                        {
                            log.Error("Error: " + "Sub Assy Part Not exists");
                            op.returnValue = -2;
                            op.returnMessage = "Sub Assy Part Not exists";
                            return rc;
                        }
                        TB_M_SUB_ASSEMBLY_PART_MASTER tB_M_SUB_ASSEMBLY_PART_MASTER = new TB_M_SUB_ASSEMBLY_PART_MASTER();
                        whereCondition = "  WHERE PK_ID = " + item.subAssyPartID;
                        rc = dbc.Select(ref errorMessage, whereCondition, ref tB_M_SUB_ASSEMBLY_PART_MASTER);
                        if (tB_M_SUB_ASSEMBLY_PART_MASTER == null || tB_M_SUB_ASSEMBLY_PART_MASTER.PK_ID == 0)
                        {
                            log.Error("Error: " + "Sub Assy Part ID Not exists");
                            op.returnValue = -2;
                            op.returnMessage = "Sub Assy Part ID Not exists";
                            return rc;
                        }
                        else
                        {
                            item.PK_ID_LINE = tB_M_SUB_ASSEMBLY_PART_MASTER.PK_ID_LINE;
                        }
                        if (Convert.ToString(tmpSubAssembly.PK_ID_VEHICLE) == null || tmpSubAssembly.PK_ID_VEHICLE == 0)
                        {
                            SqlQueryMasterDataTemplate = @"DECLARE @PK_ID_SUBASSEMBLY NUMERIC(18,0); 
                                                           DECLARE @PK_ID_LINE NUMERIC(18,0);

                                                            DECLARE @MissingProcesses TABLE (
                                                                PK_ID_PROCESS NUMERIC(18,0),
                                                                PK_ID_SUBASSEMBLY NUMERIC(18,0),
                                                                PROCESS_CODE VARCHAR(40) ,
	                                                            PK_ID_DIVISION NUMERIC(18,0)
                                                            );
                                                            SET @PK_ID_SUBASSEMBLY = {0}
											                SET @PK_ID_LINE = {1} 
                                                           
                                                            INSERT INTO @MissingProcesses
                                                            SELECT mp.PK_ID AS PK_ID_PROCESS, @PK_ID_SUBASSEMBLY, mp.PROCESS_CODE, mp.PK_ID_DIVISION
                                                            FROM TB_M_PROCESS_MASTER mp
                                                            INNER JOIN TB_M_LINE_MASTER lm ON mp.PK_ID_LINE = lm.PK_ID
                                                            WHERE lm.IS_SUBLINE = 1   
                                                            AND mp.IS_MANDATORY = 1
                                                            AND mp.IS_ACTIVE = 1
                                                            AND mp.PK_ID_LINE = @PK_ID_LINE
                                                            AND mp.PROCESS_CATEGORY = 'Inspection Process'
                                                            AND NOT EXISTS (
                                                                SELECT 1 FROM TB_R_VEH_PR_SCAN_HIST sp WITH (NOLOCK)
                                                                WHERE sp.PK_ID_PROCESS = mp.PK_ID 
                                                                AND sp.PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY
                                                                AND sp.ACTION_INITIATED = 1
                                                                AND lm.PK_ID = @PK_ID_LINE
                                                            );

                                                            SELECT PK_ID_PROCESS, PROCESS_CODE, PK_ID_DIVISION FROM @MissingProcesses;
                                                            ";

                            ;
                            sParamValues = new List<string>();

                            sParamValues.Add(tmpSubAssembly.PK_ID.ToString());
                            sParamValues.Add(item.PK_ID_LINE.ToString());
                            SqlQuery = string.Format(SqlQueryMasterDataTemplate, sParamValues.ToArray());
                            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref dtProcess);

                            if (rc < 0)
                            {
                                log.Error("Error: " + errorMessage);
                                op.returnValue = rc;
                                op.returnMessage = errorMessage;
                                return rc;
                            }
                            else if (rc > 0)
                            {
                                if (dtProcess != null && dtProcess.Rows.Count > 0)
                                {

                                    SqlInsertQueryTemplate = @"
                                      
                                        DECLARE @PK_ID_PROCESS NUMERIC(18,0)
                                        DECLARE @DECLARATION_TYPE NUMERIC(18,0)
                                        DECLARE @IS_CLOSED NUMERIC(18,0)
                                        DECLARE @DEFECT_SOURCE NUMERIC(18,0)
										DECLARE @USER_DEPT VARCHAR(100)
                                        DECLARE @USER_ID VARCHAR(50)
                                        DECLARE @PROCESS_CODE VARCHAR(50)
                                        DECLARE @ENTRY_COUNT NUMERIC(18,0)
										DECLARE @SL_NO NUMERIC(18,0)
                                        DECLARE @PK_ID_DIVISION NUMERIC(18,0)
                                        DECLARE @PK_ID_SUB_ASSY_PART NUMERIC(18,0)
                                        DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
                                        DECLARE @PK_ID_SUBASSEMBLY NUMERIC(18,0)

                                        SET @PK_ID_PROCESS = {0}
                                        SET @DECLARATION_TYPE = {1}
                                        SET @IS_CLOSED = {2}
                                        SET @DEFECT_SOURCE = {3}
                                        SET @USER_ID = '{4}'
                                        SET @PROCESS_CODE = '{5}'
                                        SET @ENTRY_COUNT = {6}
                                        SET @PK_ID_DIVISION = {7}
                                        SET @PK_ID_SUB_ASSY_PART = {8}
                                        SET @PK_ID_VEHICLE = {9}
                                        SET @PK_ID_SUBASSEMBLY = {10}
                                       

										SELECT @USER_DEPT = UDM.USER_DEPARTMENT_NAME FROM TB_M_PROCESS_MASTER PM  WITH (NOLOCK)
										JOIN TB_M_LINE_MASTER LM  WITH (NOLOCK) ON LM.PK_ID = PM.PK_ID_LINE
										JOIN TB_M_USER_DEPT_MASTER UDM  WITH (NOLOCK) ON UDM.PK_ID = LM.PK_ID_DEPT WHERE PM.PK_ID = @PK_ID_PROCESS
										IF EXISTS (
                                                    SELECT 1 
                                                    FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) 
                                                    WHERE 
                                                         PK_ID_PROCESS = @PK_ID_PROCESS 
                                                        AND DECLARATION_TYPE = @DECLARATION_TYPE 
                                                        AND IS_REOCCURED = 0
                                                        AND PK_ID_SUB_ASSY_PART = @PK_ID_SUB_ASSY_PART 
                                                        AND PK_ID_VEHICLE = @PK_ID_VEHICLE
                                                )
                                            BEGIN
                                                UPDATE TB_R_VEH_DEFECT_H SET IS_REOCCURED = 1,IS_CLOSED = 1 WHERE  PK_ID_SUB_ASSY_PART = @PK_ID_SUB_ASSY_PART  AND PK_ID_PROCESS = @PK_ID_PROCESS  
                                                AND DECLARATION_TYPE = @DECLARATION_TYPE AND IS_REOCCURED = 0 AND PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY
                                        END

                                        INSERT INTO TB_R_VEH_DEFECT_H(PK_ID_VEHICLE,PK_ID_PROCESS,DECLARATION_TYPE,DEFECT_SOURCE,PROCESS_CD,
                                        IS_CLOSED,CREATED_BY,CREATED_DATE,VEHICLE_ENTRY,IS_REOCCURED,SL_NO,INSPECTION_DEPT,PK_ID_DIVISION,PK_ID_SUB_ASSY_PART, PK_ID_SUBASSEMBLY
                                        )
                                        VALUES(@PK_ID_VEHICLE,@PK_ID_PROCESS,@DECLARATION_TYPE,@DEFECT_SOURCE,@PROCESS_CODE,@IS_CLOSED,@USER_ID,GETDATE(),@ENTRY_COUNT,0,@SL_NO,@USER_DEPT,@PK_ID_DIVISION,@PK_ID_SUB_ASSY_PART, @PK_ID_SUBASSEMBLY)

										SELECT @@IDENTITY PK_ID_DEFECT,@DECLARATION_TYPE DECLARATION_TYPE";
                                    foreach (DataRow dr in dtProcess.Rows)
                                    {
                                        decimal ProcessId = 0;
                                        decimal DivisionId = 0;
                                        string Process_Cd = string.Empty;
                                        int declaration_Type = 0;
                                        declaration_Type = 5;

                                        decimal.TryParse(dr["PK_ID_PROCESS"].ToString(), out ProcessId);
                                        decimal.TryParse(dr["PK_ID_DIVISION"].ToString(), out DivisionId);
                                        Process_Cd = dr["PROCESS_CODE"].ToString();
                                        TB_M_PROCESS_MASTER tB_M_PROCESS = new TB_M_PROCESS_MASTER();
                                        whereCondition = "  WHERE PK_ID = " + ProcessId;
                                        rc = dbc.Select(ref errorMessage, whereCondition, ref tB_M_PROCESS);
                                        if (rc < 0)
                                        {
                                            op.returnMessage = errorMessage;
                                            op.returnValue = -2;
                                            return rc;
                                        }

                                        TB_M_LINE_MASTER tB_M_LINE = new TB_M_LINE_MASTER();
                                        whereCondition = "  WHERE PK_ID = " + tB_M_PROCESS.PK_ID_LINE;
                                        rc = dbc.Select(ref errorMessage, whereCondition, ref tB_M_LINE);
                                        if (rc < 0)
                                        {
                                            op.returnMessage = errorMessage;
                                            op.returnValue = -2;
                                            return rc;
                                        }

                                        tmpSubAssyDefect = new List<TB_R_VEH_DEFECT_H>();
                                        PostVehicleApplicableIdDetailsIP ipd = new PostVehicleApplicableIdDetailsIP();
                                        ipd.process_Id = Convert.ToInt32(ProcessId);
                                        ipd.isSubAssy = true;
                                        ipd.vin = tmpVehicleDetails.VIN;
                                        ipd.sub_Assy_Part_No = tmpSubAssembly.SUB_ASSEMBLY_PART_NUMBER;
                                        ipd.SyncDataExpiryDays = 64;


                                        PostVehicleApplicableIdDetailsOP opd = new PostVehicleApplicableIdDetailsOP();
                                        VehicleApplicableIdBL bl1 = new VehicleApplicableIdBL(ref dbc);
                                        rca = bl1.PostUpdateApplicableId(ref ipd, ref opd);
                                        if (rca.returnValue < 0)
                                        {
                                            log.Error("Error: " + errorMessage);
                                            op.returnMessage = errorMessage;
                                            op.returnValue = -1;
                                            return rc;
                                        }
                                        var applicable_ID = rca.APPLICABLE_ID;
                                        op.IS_MOBILE_SYNC_PENDING = rca.IS_MOBILE_SYNC_APPLICABLE;
                                        op.SCAN_HISTORY_ENTRY = rca.SCAN_HISTORY_ENTRY;

                                        if (rc > 0 && op.SCAN_HISTORY_ENTRY)
                                        {


                                        }
                                        else
                                        {
                                            PostVehicleApplicableIdDetailsIP ipds = new PostVehicleApplicableIdDetailsIP();
                                            ipds.process_Id = Convert.ToInt32(ProcessId);
                                            ipds.isSubAssy = true;
                                            ipds.vin = tmpVehicleDetails.VIN;
                                            ipds.sub_Assy_Part_No = tmpSubAssembly.SUB_ASSEMBLY_PART_NUMBER;
                                            ipds.SyncDataExpiryDays = ip.SyncDataExpiryDays;
                                            whereCondition = " where PK_ID = " + ProcessId;
                                            TB_M_PROCESS_MASTER tbmProcessDetails1 = new TB_M_PROCESS_MASTER();
                                            rc = dbc.Select(ref errorMessage, whereCondition, ref tbmProcessDetails1);
                                            if (rc < 0)
                                            {
                                                op.returnMessage = errorMessage;
                                                op.returnValue = rc;
                                                return rc;
                                            }
                                            whereCondition = " where PK_ID = " + tbmProcessDetails1.PK_ID_LINE;
                                            TB_M_LINE_MASTER tbmLineDetails1 = new TB_M_LINE_MASTER();
                                            rc = dbc.Select(ref errorMessage, whereCondition, ref tbmLineDetails1);
                                            if (rc < 0)
                                            {
                                                op.returnMessage = errorMessage;
                                                op.returnValue = rc;
                                                return rc;
                                            }

                                            PostVehicleApplicableIdDetailsOP opds = new PostVehicleApplicableIdDetailsOP();

                                            rca = bl1.PostVehicleApplicableIdDetails(ref ipd, ref opd);
                                            if (rca.returnValue < 0)
                                            {
                                                log.Error("Error: " + errorMessage);
                                                op.returnMessage = errorMessage;
                                                op.returnValue = -1;
                                                return rca.returnValue;
                                            }
                                            else
                                            {
                                                string sqlScanHistoryTemplate = @"
                                                                                DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
                                                                                DECLARE @PK_ID_PROCESS NUMERIC(18,0)
                                                                                DECLARE @PK_ID_LINE NUMERIC(18,0)
                                                                                DECLARE @ENTRY_COUNT NUMERIC(18,0)
											                                    DECLARE @IS_RENTRY_CONFIRMED VARCHAR(20)
											                                    DECLARE @SCAN_HISTORY_ID NUMERIC(20,0)
											                                    DECLARE @ACTION_INITIATED NUMERIC(20,0)
											                                    DECLARE @LINE_CODE VARCHAR(20)
											                                    DECLARE @USER_ID VARCHAR(15)
                                                                                DECLARE @IS_MANDATORY BIT
                                                                                DECLARE @PK_ID_GROUP NUMERIC(18,0)
                                                                                DECLARE @IS_INLINEREPAIR BIT
                                                                                DECLARE @PK_ID_DIVISION NUMERIC(18,0)
                                                                                DECLARE @IS_SUB_ASSEMBLY BIT;
                                                                                DECLARE @PK_ID_SUBASSEMBLY NUMERIC(18,0);
                                                                                DECLARE @APPLICABLE_SCHEDULE_ID NUMERIC(18,0);
                                           

											                                    SET @USER_ID = '{0}'
											                                    SET @PK_ID_PROCESS = {1}
											                                    SET @IS_RENTRY_CONFIRMED = '{2}'
											                                    set @ACTION_INITIATED = {3}
											                                    SET @PK_ID_VEHICLE = {4}
											                                    SET @ENTRY_COUNT = {5}
                                                                                SET @PK_ID_LINE = {6}
                                                                                SET @LINE_CODE = '{7}'
                                                                                SET @PK_ID_GROUP = {8}
                                                                                SET @IS_INLINEREPAIR = {9}
                                                                                SET @PK_ID_DIVISION = {10}
                                                                                SET @PK_ID_SUBASSEMBLY = {11};
                                                                                SET @APPLICABLE_SCHEDULE_ID = {12};
                                               

                                
	                                                                                INSERT INTO TB_R_VEH_PR_SCAN_HIST(PK_ID_VEHICLE,PK_ID_SUBASSEMBLY,PK_ID_PROCESS,SCANNED_DATE,SCANNED_BY,VEHICLE_ENTRY,LINE_CODE,PK_ID_LINE,PK_ID_GROUP,PK_ID_DIVISION, SCAN_TYPE, APPLICABLE_SCHEDULE_ID)
	                                                                                VALUES(@PK_ID_VEHICLE,@PK_ID_SUBASSEMBLY,
                                                                                  @PK_ID_PROCESS,GETDATE(),@USER_ID,@ENTRY_COUNT + 1,@LINE_CODE,@PK_ID_LINE,@PK_ID_GROUP, @PK_ID_DIVISION, 'MOBILE',@APPLICABLE_SCHEDULE_ID)

                                         

												                                    SET @SCAN_HISTORY_ID = @@IDENTITY
												                                    SELECT 0 VEHICLE_ENTRY_COUNT,@SCAN_HISTORY_ID SCAN_HISTORY_ID
                                                                                
                                                                                
                                                                                ";

                                                List<string> sParams = new List<string>();
                                                DataTable tmpdtTable = new DataTable();
                                                sParams.Add(ip.userId);
                                                sParams.Add(ProcessId.ToString());
                                                sParams.Add("0");
                                                sParams.Add("0");
                                                sParams.Add(tmpVehicleDetails.PK_ID.ToString());
                                                sParams.Add("0");
                                                sParams.Add(tbmLineDetails1.PK_ID.ToString());
                                                sParams.Add(tbmLineDetails1.LINE_CODE);
                                                sParams.Add("0");
                                                sParams.Add(ip.is_Inline_Repair == true ? "1" : "0");
                                                sParams.Add(DivisionId.ToString());
                                                sParams.Add(tmpSubAssembly.PK_ID.ToString());
                                                sParams.Add(rca.APPLICABLE_ID.ToString());


                                                SqlQuery = string.Format(sqlScanHistoryTemplate, sParams.ToArray());



                                                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpdtTable);


                                                if (rc < 0)
                                                {
                                                    log.Error("Error: " + errorMessage);
                                                    op.returnValue = rc;
                                                    op.returnMessage = errorMessage;
                                                    return rc;
                                                }




                                            }

                                        }

                                        whereCondition = "  WHERE PK_ID_SUBASSEMBLY = " + tmpSubAssembly.PK_ID + " AND DECLARATION_TYPE NOT IN(3,4)  AND IS_CLOSED = 0 AND VEHICLE_ENTRY = " + tmpEntryCount.ENTRY_COUNT;
                                        rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSubAssyDefect);


                                        var defects = tmpSubAssyDefect.Where(x => x.PK_ID_AREA == 0 && x.DECLARATION_TYPE == 5 && x.PK_ID_PROCESS == ProcessId);

                                        if (defects == null || defects.Count() == 0)
                                        {
                                            sParamValues = new List<String>();
                                            oDtMasterDetails = new DataTable();
                                            SqlQuery = string.Empty;
                                            sParamValues.Add(ProcessId.ToString());
                                            sParamValues.Add(declaration_Type.ToString());
                                            sParamValues.Add("0");
                                            sParamValues.Add(ip.defectSource.ToString());
                                            sParamValues.Add(ip.userId);
                                            sParamValues.Add(Process_Cd);
                                            sParamValues.Add(tmpEntryCount.ENTRY_COUNT.ToString());
                                            sParamValues.Add(DivisionId.ToString());
                                            sParamValues.Add(item.subAssyPartID.ToString());
                                            sParamValues.Add(tmpVehicleDetails.PK_ID.ToString());
                                            sParamValues.Add(tmpSubAssembly.PK_ID.ToString());
                                            SqlQuery = string.Format(SqlInsertQueryTemplate, sParamValues.ToArray());

                                            QuerLists.Add(SqlQuery);

                                        }
                                    }
                                }
                                decimal processId = 0;
                                string scanHistoryEntry = @"
DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
DECLARE @PK_ID_PROCESS NUMERIC(18,0)
DECLARE @ENTRY_COUNT NUMERIC(18,0)
DECLARE @LINE_CODE VARCHAR(50)
DECLARE @PK_ID_LINE NUMERIC(18,0)
DECLARE @USER_ID VARCHAR(50)
DECLARE @SCAN_HISTORY_ID NUMERIC(20,0)
DECLARE @PK_ID_SUBASSEMBLY NUMERIC(18,0)
DECLARE @PK_ID_DIVISION NUMERIC(18,0)

SET @PK_ID_VEHICLE = {0}
SET @PK_ID_PROCESS = {1}
SET @USER_ID = '{2}'
SET @ENTRY_COUNT = {3}
SET @LINE_CODE = '{4}'
SET @PK_ID_LINE = {5}
SET @PK_ID_SUBASSEMBLY = {6}
SET @PK_ID_DIVISION = {7}

INSERT INTO TB_R_VEH_PR_SCAN_HIST
(
    PK_ID_VEHICLE,
    PK_ID_PROCESS,
    SCANNED_DATE,
    SCANNED_BY,
    VEHICLE_ENTRY,
    LINE_CODE,
    PK_ID_LINE,
    ACTION_INITIATED,
    PK_ID_SUBASSEMBLY,
    SCAN_TYPE,
    PK_ID_DIVISION
)
VALUES
(
    @PK_ID_VEHICLE,
    @PK_ID_PROCESS,
    GETDATE(),
    @USER_ID,
    @ENTRY_COUNT,
    @LINE_CODE,
    @PK_ID_LINE,
    1,
    @PK_ID_SUBASSEMBLY,
    'LINE END',
    @PK_ID_DIVISION
)

SET @SCAN_HISTORY_ID = @@IDENTITY
SELECT @SCAN_HISTORY_ID AS SCAN_HISTORY_ID
";

                                DataTable tmpdtTables = new DataTable();
                                List<string> sParam = new List<string>();

                                sParam.Add(ip.isSubAssy
                                    ? (tmpSubAssembly.PK_ID_VEHICLE == 0 ? "NULL" : tmpSubAssembly.PK_ID_VEHICLE.ToString())
                                    : tmpVehicleDetails.PK_ID.ToString());
                                sParam.Add(processId.ToString());
                                sParam.Add(ip.userId);
                                sParam.Add(tmpEntryCount.ENTRY_COUNT.ToString());

                                whereCondition = " WHERE PK_ID = " + tB_M_SUB_ASSEMBLY_PART_MASTER.PK_ID_LINE;
                                TB_M_LINE_MASTER tB_M_LINE_MASTER = new TB_M_LINE_MASTER();
                                rc = dbc.Select(ref errorMessage, whereCondition, ref tB_M_LINE_MASTER);

                                string lineCode = "";
                                if (rc > 0)
                                {
                                    lineCode = tB_M_LINE_MASTER.LINE_CODE;
                                }

                                sParam.Add(lineCode);
                                sParam.Add(tB_M_SUB_ASSEMBLY_PART_MASTER.PK_ID_LINE.ToString());
                                sParam.Add(tmpSubAssembly.PK_ID.ToString());
                                sParam.Add(ip.DivisionId.ToString());

                                scanHistoryEntry = string.Format(scanHistoryEntry, sParam.ToArray());

                                log.Info("Start : Rabbit Chase Scan History Entry () Execute query  UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);
                                rc = dbc.ExecuteSql(ref errorMessage, scanHistoryEntry, ref tmpdtTables);

                                if (rc < 0)
                                {
                                    log.Error("Scan history insert failed: " + errorMessage);
                                    op.returnValue = rc;
                                    op.returnMessage = errorMessage;
                                    return rc;
                                }

                                string updateEntryCount = $@"
UPDATE TB_R_VEH_ENTRY_COUNT 
SET IS_RE_ENTRY_CONFIRMED = 0, 
    ENTRY_COUNT = 1 
WHERE PK_ID_SUBASSEMBLY = {tmpSubAssembly.PK_ID} 
  AND PK_ID_LINE = {tB_M_SUB_ASSEMBLY_PART_MASTER.PK_ID_LINE}";

                                rc = dbc.ExecuteSql(ref errorMessage, updateEntryCount, ref tmpdtTables);

                                if (rc < 0)
                                {
                                    log.Error("Entry count update failed: " + errorMessage);
                                    op.returnValue = rc;
                                    op.returnMessage = errorMessage;
                                    return rc;
                                }
                            }

                            SqlQueryMasterDataTemplate = @"
										DECLARE @PK_ID_SUB_ASSY NUMERIC(18,0);
										DECLARE @PK_ID_VEHICLE NUMERIC(18,0);
										SET @PK_ID_SUB_ASSY = {0};
										SET @PK_ID_VEHICLE = {1};
                                        Update TB_R_VEHICLE_QUEUE set PK_ID_VEHICLE = @PK_ID_VEHICLE, IS_ACTIVE = 0 where PK_ID_SUBASSY = @PK_ID_SUB_ASSY;
                                        Update TB_R_VEH_DEFECT_H set PK_ID_VEHICLE = @PK_ID_VEHICLE where PK_ID_SUBASSEMBLY = @PK_ID_SUB_ASSY;
                                        Update TB_R_VEH_PR_SCAN_HIST set PK_ID_VEHICLE = @PK_ID_VEHICLE where  PK_ID_SUBASSEMBLY = @PK_ID_SUB_ASSY;
                                        Update TB_R_VEH_ENTRY_COUNT set PK_ID_VEHICLE = @PK_ID_VEHICLE where  PK_ID_SUBASSEMBLY = @PK_ID_SUB_ASSY;
                                        Update TB_R_HENKATEN_DETAILS set START_PK_ID_VEHICLE = @PK_ID_VEHICLE where START_PK_ID_SUB_ASSY = @PK_ID_SUB_ASSY;
                                        Update TB_R_HENKATEN_DETAILS set END_PK_ID_VEHICLE = @PK_ID_VEHICLE where END_PK_ID_SUB_ASSY = @PK_ID_SUB_ASSY;
                                        Update TB_R_HENKATEN_VEHICLE_MAP set PK_ID_VEHICLE = @PK_ID_VEHICLE  where PK_ID_SUBASSY = @PK_ID_SUB_ASSY;
                                        Update TB_R_SUBASSEMBLY set PK_ID_VEHICLE = @PK_ID_VEHICLE where PK_ID = @PK_ID_SUB_ASSY;;";

                            sParamValues = new List<String>();
                            oDtMasterDetails = new DataTable();
                            sParamValues.Add(tmpSubAssembly.PK_ID.ToString());
                            sParamValues.Add(tmpVehicleDetails.PK_ID.ToString());
                            SqlQuery = "";
                            SqlQuery = string.Format(SqlQueryMasterDataTemplate, sParamValues.ToArray());
                            QuerLists.Add(SqlQuery);
                        }
                        else
                        {
                            whereCondition = " WHERE PK_ID = " + tmpSubAssembly.PK_ID_VEHICLE;
                            TB_R_VEHICLE tB_R_VEHICLE = new TB_R_VEHICLE();
                            rc = dbc.Select(ref errorMessage, whereCondition, ref tB_R_VEHICLE);

                            item.defectDescription = "Sub Assy Part is already docked with " + tB_R_VEHICLE.VIN;
                            if (ip.IsFromInlineRepair)
                            {
                                op.returnMessage = "Sub Assy Part is already docked with " + tB_R_VEHICLE.VIN;
                                op.returnValue = -2;
                                return rc;
                            }
                            SqlQueryMasterDataTemplate = @"
                                            DECLARE @AREA_MAIN NVARCHAR(50)
											DECLARE @PK_ID_AREA_MAIN NUMERIC(18,0)
											DECLARE @ABNORMAL_CONDITION_NAME NVARCHAR(100)
                                            DECLARE @INSPECTION_DEPT NVARCHAR(100)
                                            DECLARE @PHOTO_PATH NVARCHAR(200)
                                            DECLARE @CATEGORY NVARCHAR(100)
											DECLARE @SHOP NVARCHAR(100)
											DECLARE @RANK NVARCHAR(100)
											DECLARE @PK_ID_DEFECT_RANK NUMERIC(18,0)
											DECLARE @PK_ID_DEFECT_RESP_SHOP NUMERIC(18,0)
											DECLARE @PK_ID_DEFECT_CATAGORY NUMERIC(18,0)
											DECLARE @PK_ID_INSPECTION_DEPT NUMERIC(18,0)
											DECLARE @PK_ID_CONDITION NUMERIC(18,0)
                                            DECLARE @PK_ID_SUB_ASSY_PART NUMERIC(18,0)
											DECLARE @PK_ID_DEFECT_FEEDBACK_LINE NUMERIC(18,0)
											DECLARE @PK_ID_DEFECT_FEEDBACK_PROCESS NUMERIC(18,0)
											DECLARE @PK_ID_VEHICLE_ZONE NUMERIC(18,0)
											DECLARE @VEHICLE_ZONE VARCHAR(50)

											SET @PK_ID_SUB_ASSY_PART = {0}
                                            SELECT @INSPECTION_DEPT = UDM.USER_DEPARTMENT_NAME,@PK_ID_INSPECTION_DEPT = UDM.PK_ID  FROM TB_M_PROCESS_MASTER PM WITH (NOLOCK)  
                                                JOIN TB_M_LINE_MASTER LM WITH (NOLOCK)   ON LM.PK_ID = PM.PK_ID_LINE
                                                JOIN TB_M_SUB_ASSEMBLY_PART_MASTER SM WITH (NOLOCK)   ON  SM.PK_ID_PROCESS_MASTER = PM.PK_ID
                                                JOIN TB_M_USER_DEPT_MASTER UDM WITH (NOLOCK)   ON UDM.PK_ID = LM.PK_ID_DEPT WHERE SM.PK_ID = @PK_ID_SUB_ASSY_PART

                                                SELECT @ABNORMAL_CONDITION_NAME = AC.ABNORMAL_CONDITION_NAME, @AREA_MAIN = AM.AREA_MAIN_NAME,
                                                @PHOTO_PATH = CGACM.PHOTO_PATH,@SHOP = DRM.DEFECT_RESP_SHOP_NAME,@RANK = DRAM.DEFECT_RANK_NAME
                                               ,@CATEGORY = DCM.DEFECT_CATAGORY_NAME, @VEHICLE_ZONE = ZM.ZONE_NAME,
												@PK_ID_DEFECT_RANK = DRAM.PK_ID,@PK_ID_DEFECT_RESP_SHOP = DRM.PK_ID, @PK_ID_AREA_MAIN = AM.PK_ID,
												@PK_ID_DEFECT_CATAGORY = DCM.PK_ID,@PK_ID_CONDITION = AC.PK_ID, @PK_ID_DEFECT_FEEDBACK_LINE = LM.PK_ID, @PK_ID_DEFECT_FEEDBACK_PROCESS = PM.PK_ID, @PK_ID_VEHICLE_ZONE = ZM.PK_ID
                                                FROM TB_M_SUB_ASSEMBLY_PART_MASTER CGACM
                                                LEFT JOIN TB_M_ABNORMAL_CONDITION AC WITH (NOLOCK) ON CGACM.PK_ID_ABNORMAL_CONDITION = AC.PK_ID
                                                LEFT JOIN TB_M_AREA_MAIN AM WITH (NOLOCK) ON CGACM.PK_ID_AREA_MAIN = AM.PK_ID
                                                LEFT JOIN TB_M_DEFECT_RESP_MASTER DRM WITH (NOLOCK) ON CGACM.PK_ID_DEFECT_RESPONSIBILITY = DRM.PK_ID
												LEFT JOIN TB_M_DEFECT_RANK_MASTER DRAM WITH (NOLOCK) ON CGACM.PK_ID_DEFECT_RANK = DRAM.PK_ID                                    
                                                LEFT JOIN TB_M_DEFECT_CATAGORY_MASTER DCM WITH (NOLOCK) ON CGACM.PK_ID_DEFECT_CATEGORY = DCM.PK_ID
												LEFT JOIN TB_M_PROCESS_MASTER PM WITH (NOLOCK) ON CGACM.PK_ID_PROCESS_MASTER = PM.PK_ID
												LEFT JOIN TB_M_LINE_MASTER LM WITH (NOLOCK) ON CGACM.PK_ID_LINE_MASTER = LM.PK_ID                                    
                                                LEFT JOIN TB_M_ZONE_MASTER ZM WITH (NOLOCK) ON CGACM.PK_ID_VEHICLE_ZONE = ZM.PK_ID
                                                WHERE CGACM.PK_ID = @PK_ID_SUB_ASSY_PART


											SELECT ISNULL(@ABNORMAL_CONDITION_NAME,'') ABNORMAL_CONDITION_NAME,ISNULL(@PHOTO_PATH,'') PHOTO_PATH,
											ISNULL(@INSPECTION_DEPT,'') INSPECTION_DEPT,ISNULL(@SHOP,'') SHOP,ISNULL(@RANK,'') RANK, ISNULL(@CATEGORY,'') CATEGORY,ISNULL(@VEHICLE_ZONE,'') VEHICLE_ZONE,ISNULL(@AREA_MAIN,'') AREA_MAIN,
											@PK_ID_DEFECT_RANK PK_ID_DEFECT_RANK,@PK_ID_DEFECT_RESP_SHOP PK_ID_DEFECT_RESP_SHOP,@PK_ID_DEFECT_CATAGORY PK_ID_DEFECT_CATAGORY,@PK_ID_VEHICLE_ZONE PK_ID_VEHICLE_ZONE,
											@PK_ID_INSPECTION_DEPT PK_ID_INSPECTION_DEPT,@PK_ID_CONDITION PK_ID_CONDITION, @PK_ID_DEFECT_FEEDBACK_LINE PK_ID_DEFECT_FEEDBACK_LINE, @PK_ID_DEFECT_FEEDBACK_PROCESS PK_ID_DEFECT_FEEDBACK_PROCESS, @PK_ID_AREA_MAIN PK_ID_AREA_MAIN


 ";

                            SqlInsertQueryTemplate = @"	
                                            DECLARE @NEXT_SEQNO INT
                                            DECLARE @DEFECT_NO NVARCHAR(30)
                                            DECLARE @CODE NVARCHAR(30)
											DECLARE @PK_ID_VEHICLE INT
                                            DECLARE @PK_ID_PROCESS INT
											DECLARE @USER_ID VARCHAR(50)
											DECLARE @PROCESS_CODE VARCHAR(50)
											DECLARE @DECLARATION_TYPE NUMERIC(18,0)
											DECLARE @DEFECT_SOURCE NUMERIC(18,0)
											DECLARE @IS_CLOSED NUMERIC(18,0)
											DECLARE @ENTRY_COUNT NUMERIC(18,0)
											DECLARE @ABNORMAL_CONDITION_NAME NVARCHAR(100)
                                            DECLARE @INSPECTION_DEPT NVARCHAR(100)
                                            DECLARE @PHOTO_PATH NVARCHAR(200)
											DECLARE @SHOP NVARCHAR(100)
											DECLARE @RANK NVARCHAR(100)
                                            DECLARE @CATEGORY NVARCHAR(100)
											DECLARE @AREA_MAIN NVARCHAR(100)
											DECLARE @GALC_DEFECTDESC VARCHAR(400)
											DECLARE @SL_NO NUMERIC(18,0)
											DECLARE @PK_ID_DEFECT_RANK NUMERIC(18,0)
											DECLARE @PK_ID_DEFECT_RESP_SHOP NUMERIC(18,0)
											DECLARE @PK_ID_DEFECT_CATAGORY NUMERIC(18,0)
											DECLARE @PK_ID_INSPECTION_DEPT NUMERIC(18,0)
											DECLARE @PK_ID_CONDITION NUMERIC(18,0)
                                            DECLARE @PK_ID_DIVISION NUMERIC(18,0)
                                            DECLARE @PK_ID_AREA NUMERIC(18,0)
                                            DECLARE @PK_ID_SUB_ASSY_PART NUMERIC(18,0)
                                            DECLARE @VEHICLE_ZONE NVARCHAR(100)
                                            DECLARE @PK_ID_ZONE NUMERIC(18,0)
                                            DECLARE @PK_ID_DEFECT_RESP_LINE NUMERIC(18,0)
                                            DECLARE @PK_ID_DEFECT_RESP_PROCESS NUMERIC(18,0)
                                        
                                            SET @CODE = '{0}'
											SET @PK_ID_VEHICLE = {1}
                                            SET @PK_ID_PROCESS = {2}
                                            SET @PROCESS_CODE = '{3}'
											SET @USER_ID = '{4}'
											SET @DECLARATION_TYPE = {5}
											SET @DEFECT_SOURCE = {6}
											SET @IS_CLOSED = {7}
											SET @ENTRY_COUNT = {8}
											SET @ABNORMAL_CONDITION_NAME = '{9}'
                                            SET @INSPECTION_DEPT = '{10}'
                                            SET @PHOTO_PATH = '{11}'
											SET @SHOP = '{12}'
											SET @RANK = '{13}'
                                            SET @CATEGORY = '{14}'
											SET @GALC_DEFECTDESC = '{15}'
											SET @PK_ID_DEFECT_RANK = {16}
											SET @PK_ID_DEFECT_RESP_SHOP = {17}
											SET @PK_ID_DEFECT_CATAGORY = {18}
											SET @PK_ID_INSPECTION_DEPT = {19}
											SET @PK_ID_CONDITION = {20}
											SET @AREA_MAIN = '{21}'
                                            SET @PK_ID_DIVISION = {22}
                                            SET @PK_ID_AREA = {23}
                                            SET @PK_ID_SUB_ASSY_PART = {24}
                                            SET @VEHICLE_ZONE = '{25}'
                                            SET @PK_ID_ZONE = {26}
                                            SET @PK_ID_DEFECT_RESP_LINE = {27}
                                            SET @PK_ID_DEFECT_RESP_PROCESS = {28}
                                          
                                           SELECT @DEFECT_NO = CONCAT(@CODE,'-',FORMAT(DAY(GETDATE()), '00'),FORMAT(MONTH(GETDATE()), '00'),YEAR(GETDATE()))
                                            

                                            IF EXISTS (
                                                    SELECT 1 
                                                    FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) 
                                                    WHERE 
                                                        PK_ID_PROCESS = @PK_ID_PROCESS 
                                                        AND PK_ID_SUB_ASSY_PART = @PK_ID_SUB_ASSY_PART 
                                                        AND DECLARATION_TYPE = @DECLARATION_TYPE 
                                                        AND IS_REOCCURED = 0
                                                        AND PK_ID_VEHICLE = @PK_ID_VEHICLE
                                                )
                                            BEGIN
                                                UPDATE TB_R_VEH_DEFECT_H SET IS_REOCCURED = 1,IS_CLOSED = 1 WHERE  PK_ID_PROCESS = @PK_ID_PROCESS AND PK_ID_VEHICLE = @PK_ID_VEHICLE AND
		                                        PK_ID_SUB_ASSY_PART = @PK_ID_SUB_ASSY_PART AND DECLARATION_TYPE = @DECLARATION_TYPE AND IS_REOCCURED = 0
                                            END

		                                    INSERT INTO TB_R_VEH_DEFECT_H(
											PK_ID_SUB_ASSY_PART,PK_ID_VEHICLE,PK_ID_PROCESS,DEFECT_NO,DECLARATION_TYPE,DEFECT_SOURCE,DEFECT_CATAGORY,
		                                    ABNORMILITY_CONDITION,DEFECT_PHOTO_PATH,DEFECT_RANK,DEFECT_RESP_SHOP,INSPECTION_DEPT,PROCESS_CD,IS_CLOSED,CREATED_BY,CREATED_DATE,VEHICLE_ENTRY,IS_REOCCURED,DEFECT_DESCRIPTION,SL_NO,
											PK_ID_DEFECT_RANK,PK_ID_DEFECT_RESP_SHOP,PK_ID_DEFECT_CATAGORY,PK_ID_INSPECTION_DEPT,PK_ID_CONDITION,TEMP_DEFECT_NO,VEHICLE_AREA,PK_ID_DIVISION, PK_ID_AREA, PK_ID_DEFECT_RESP_LINE, PK_ID_DEFECT_RESP_PROCESS, PK_ID_VEHICLE_ZONE, VEHICLE_ZONE
											)
		                                    values(@PK_ID_SUB_ASSY_PART,@PK_ID_VEHICLE,@PK_ID_PROCESS,@DEFECT_NO,@DECLARATION_TYPE,@DEFECT_SOURCE,@CATEGORY,
											@ABNORMAL_CONDITION_NAME,@PHOTO_PATH,@RANK,@SHOP,@INSPECTION_DEPT,@PROCESS_CODE,@IS_CLOSED,@USER_ID,GETDATE(),@ENTRY_COUNT,0,@GALC_DEFECTDESC,@SL_NO,
											@PK_ID_DEFECT_RANK,@PK_ID_DEFECT_RESP_SHOP,@PK_ID_DEFECT_CATAGORY,@PK_ID_INSPECTION_DEPT,@PK_ID_CONDITION,@DEFECT_NO,@AREA_MAIN,@PK_ID_DIVISION, @PK_ID_AREA, @PK_ID_DEFECT_RESP_LINE, @PK_ID_DEFECT_RESP_PROCESS,@PK_ID_ZONE, @VEHICLE_ZONE)
		                                   
										    SELECT @@IDENTITY PK_ID_DEFECT,@DECLARATION_TYPE DECLARATION_TYPE";
                            sParamValues = new List<String>();
                            var defects = tmpVehilceDefect.Where(x => x.PK_ID_SUB_ASSY_PART == item.subAssyPartID && x.DECLARATION_TYPE == 9);

                            if (defects == null || defects.Count() == 0)
                            {
                                sParamValues = new List<String>();
                                oDtMasterDetails = new DataTable();

                                sParamValues.Add(item.subAssyPartID.ToString());

                                SqlQuery = string.Format(SqlQueryMasterDataTemplate, sParamValues.ToArray());
                                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref oDtMasterDetails);

                                sParamValues = new List<string>();
                                SqlQuery = string.Empty;

                                int rankId = 0;
                                int shopId = 0;
                                int categoryId = 0;
                                int deptId = 0;
                                int conditionId = 0;
                                int areaId = 0;
                                int zoneId = 0;
                                int feedbackLineId = 0;
                                int feedbackProcessId = 0;
                                int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_RANK"].ToString(), out rankId);
                                int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_RESP_SHOP"].ToString(), out shopId);
                                int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_CATAGORY"].ToString(), out categoryId);
                                int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_INSPECTION_DEPT"].ToString(), out deptId);
                                int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_CONDITION"].ToString(), out conditionId);
                                int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_AREA_MAIN"].ToString(), out areaId);
                                int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_FEEDBACK_PROCESS"].ToString(), out feedbackProcessId);
                                int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_FEEDBACK_LINE"].ToString(), out feedbackLineId);
                                int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_VEHICLE_ZONE"].ToString(), out zoneId);
                                string Process_Code = string.Empty;
                                int Process_ID = 0;
                                Process_Code = tmpProcessDetails.PROCESS_CODE;
                                Process_ID = Convert.ToInt32(tmpProcessDetails.PK_ID);
                                sParamValues.Add(defectCode);
                                sParamValues.Add(tmpVehicleDetails.PK_ID.ToString());
                                sParamValues.Add(Process_ID.ToString());
                                sParamValues.Add(Process_Code);
                                sParamValues.Add(ip.userId);
                                sParamValues.Add(item.declarationType.ToString());
                                sParamValues.Add(ip.defectSource.ToString());
                                sParamValues.Add(item.isClosed.ToString());
                                sParamValues.Add(tmpEntryCount.ENTRY_COUNT.ToString());
                                sParamValues.Add(oDtMasterDetails.Rows[0]["ABNORMAL_CONDITION_NAME"].ToString().Replace("'", "''"));
                                sParamValues.Add(oDtMasterDetails.Rows[0]["INSPECTION_DEPT"].ToString().Replace("'", "''"));
                                sParamValues.Add(oDtMasterDetails.Rows[0]["PHOTO_PATH"].ToString().Replace("'", "''"));
                                sParamValues.Add(oDtMasterDetails.Rows[0]["SHOP"].ToString().Replace("'", "''"));
                                sParamValues.Add(oDtMasterDetails.Rows[0]["RANK"].ToString().Replace("'", "''"));
                                sParamValues.Add(oDtMasterDetails.Rows[0]["CATEGORY"].ToString().Replace("'", "''"));
                                sParamValues.Add(item.defectDescription);
                                sParamValues.Add(rankId.ToString());
                                sParamValues.Add(shopId.ToString());
                                sParamValues.Add(categoryId.ToString());
                                sParamValues.Add(deptId.ToString());
                                sParamValues.Add(conditionId.ToString());
                                sParamValues.Add(oDtMasterDetails.Rows[0]["AREA_MAIN"].ToString().Replace("'", "''"));
                                sParamValues.Add(divid.ToString());
                                sParamValues.Add(areaId.ToString());
                                sParamValues.Add(item.subAssyPartID.ToString());
                                sParamValues.Add(oDtMasterDetails.Rows[0]["VEHICLE_ZONE"].ToString().Replace("'", "''"));
                                sParamValues.Add(zoneId.ToString());
                                sParamValues.Add(feedbackLineId.ToString());
                                sParamValues.Add(feedbackProcessId.ToString());
                                SqlQuery = string.Format(SqlInsertQueryTemplate, sParamValues.ToArray());



                                QuerLists.Add(SqlQuery);
                            }

                        }

                    }
                    else
                    {
                        SqlQueryMasterDataTemplate = @"
                                            DECLARE @AREA_MAIN NVARCHAR(50)
											DECLARE @PK_ID_AREA_MAIN NUMERIC(18,0)
											DECLARE @ABNORMAL_CONDITION_NAME NVARCHAR(100)
                                            DECLARE @INSPECTION_DEPT NVARCHAR(100)
                                            DECLARE @PHOTO_PATH NVARCHAR(200)
                                            DECLARE @CATEGORY NVARCHAR(100)
											DECLARE @SHOP NVARCHAR(100)
											DECLARE @RANK NVARCHAR(100)
											DECLARE @PK_ID_DEFECT_RANK NUMERIC(18,0)
											DECLARE @PK_ID_DEFECT_RESP_SHOP NUMERIC(18,0)
											DECLARE @PK_ID_DEFECT_CATAGORY NUMERIC(18,0)
											DECLARE @PK_ID_INSPECTION_DEPT NUMERIC(18,0)
											DECLARE @PK_ID_CONDITION NUMERIC(18,0)
                                            DECLARE @PK_ID_SUB_ASSY_PART NUMERIC(18,0)
											DECLARE @PK_ID_DEFECT_FEEDBACK_LINE NUMERIC(18,0)
											DECLARE @PK_ID_DEFECT_FEEDBACK_PROCESS NUMERIC(18,0)
											DECLARE @PK_ID_VEHICLE_ZONE NUMERIC(18,0)
											DECLARE @VEHICLE_ZONE VARCHAR(50)

											SET @PK_ID_SUB_ASSY_PART = {0}
                                            SELECT @INSPECTION_DEPT = UDM.USER_DEPARTMENT_NAME,@PK_ID_INSPECTION_DEPT = UDM.PK_ID  FROM TB_M_PROCESS_MASTER PM 
                                                JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
                                                JOIN TB_M_SUB_ASSEMBLY_PART_MASTER SM ON  SM.PK_ID_PROCESS_MASTER = PM.PK_ID
                                                JOIN TB_M_USER_DEPT_MASTER UDM ON UDM.PK_ID = LM.PK_ID_DEPT WHERE SM.PK_ID = @PK_ID_SUB_ASSY_PART

                                                SELECT @ABNORMAL_CONDITION_NAME = AC.ABNORMAL_CONDITION_NAME, @AREA_MAIN = AM.AREA_MAIN_NAME,
                                                @PHOTO_PATH = CGACM.PHOTO_PATH,@SHOP = DRM.DEFECT_RESP_SHOP_NAME,@RANK = DRAM.DEFECT_RANK_NAME
                                               ,@CATEGORY = DCM.DEFECT_CATAGORY_NAME, @VEHICLE_ZONE = ZM.ZONE_NAME,
												@PK_ID_DEFECT_RANK = DRAM.PK_ID,@PK_ID_DEFECT_RESP_SHOP = DRM.PK_ID, @PK_ID_AREA_MAIN = AM.PK_ID,
												@PK_ID_DEFECT_CATAGORY = DCM.PK_ID,@PK_ID_CONDITION = AC.PK_ID, @PK_ID_DEFECT_FEEDBACK_LINE = LM.PK_ID, @PK_ID_DEFECT_FEEDBACK_PROCESS = PM.PK_ID, @PK_ID_VEHICLE_ZONE = ZM.PK_ID
                                                FROM TB_M_SUB_ASSEMBLY_PART_MASTER CGACM
                                                LEFT JOIN TB_M_ABNORMAL_CONDITION AC WITH (NOLOCK) ON CGACM.PK_ID_ABNORMAL_CONDITION = AC.PK_ID
                                                LEFT JOIN TB_M_AREA_MAIN AM WITH (NOLOCK) ON CGACM.PK_ID_AREA_MAIN = AM.PK_ID
                                                LEFT JOIN TB_M_DEFECT_RESP_MASTER DRM WITH (NOLOCK) ON CGACM.PK_ID_DEFECT_RESPONSIBILITY = DRM.PK_ID
												LEFT JOIN TB_M_DEFECT_RANK_MASTER DRAM WITH (NOLOCK) ON CGACM.PK_ID_DEFECT_RANK = DRAM.PK_ID                                    
                                                LEFT JOIN TB_M_DEFECT_CATAGORY_MASTER DCM WITH (NOLOCK) ON CGACM.PK_ID_DEFECT_CATEGORY = DCM.PK_ID
												LEFT JOIN TB_M_PROCESS_MASTER PM WITH (NOLOCK) ON CGACM.PK_ID_PROCESS_MASTER = PM.PK_ID
												LEFT JOIN TB_M_LINE_MASTER LM WITH (NOLOCK) ON CGACM.PK_ID_LINE_MASTER = LM.PK_ID                                    
                                                LEFT JOIN TB_M_ZONE_MASTER ZM WITH (NOLOCK) ON CGACM.PK_ID_VEHICLE_ZONE = ZM.PK_ID
                                                WHERE CGACM.PK_ID = @PK_ID_SUB_ASSY_PART


											SELECT ISNULL(@ABNORMAL_CONDITION_NAME,'') ABNORMAL_CONDITION_NAME,ISNULL(@PHOTO_PATH,'') PHOTO_PATH,
											ISNULL(@INSPECTION_DEPT,'') INSPECTION_DEPT,ISNULL(@SHOP,'') SHOP,ISNULL(@RANK,'') RANK, ISNULL(@CATEGORY,'') CATEGORY,ISNULL(@VEHICLE_ZONE,'') VEHICLE_ZONE,ISNULL(@AREA_MAIN,'') AREA_MAIN,
											@PK_ID_DEFECT_RANK PK_ID_DEFECT_RANK,@PK_ID_DEFECT_RESP_SHOP PK_ID_DEFECT_RESP_SHOP,@PK_ID_DEFECT_CATAGORY PK_ID_DEFECT_CATAGORY,@PK_ID_VEHICLE_ZONE PK_ID_VEHICLE_ZONE,
											@PK_ID_INSPECTION_DEPT PK_ID_INSPECTION_DEPT,@PK_ID_CONDITION PK_ID_CONDITION, @PK_ID_DEFECT_FEEDBACK_LINE PK_ID_DEFECT_FEEDBACK_LINE, @PK_ID_DEFECT_FEEDBACK_PROCESS PK_ID_DEFECT_FEEDBACK_PROCESS, @PK_ID_AREA_MAIN PK_ID_AREA_MAIN


 ";

                        SqlInsertQueryTemplate = @"	
                                            DECLARE @NEXT_SEQNO INT;
                                            DECLARE @DEFECT_NO NVARCHAR(30);
                                            DECLARE @CODE NVARCHAR(30);
											DECLARE @PK_ID_VEHICLE INT;
                                            DECLARE @PK_ID_PROCESS INT;
											DECLARE @USER_ID VARCHAR(50);
											DECLARE @PROCESS_CODE VARCHAR(50);
											DECLARE @DECLARATION_TYPE NUMERIC(18,0);
											DECLARE @DEFECT_SOURCE NUMERIC(18,0);
											DECLARE @IS_CLOSED NUMERIC(18,0);
											DECLARE @ENTRY_COUNT NUMERIC(18,0);
											DECLARE @ABNORMAL_CONDITION_NAME NVARCHAR(100);
                                            DECLARE @INSPECTION_DEPT NVARCHAR(100);
                                            DECLARE @PHOTO_PATH NVARCHAR(200);
											DECLARE @SHOP NVARCHAR(100);
											DECLARE @RANK NVARCHAR(100);
                                            DECLARE @CATEGORY NVARCHAR(100);
											DECLARE @AREA_MAIN NVARCHAR(100);
											DECLARE @GALC_DEFECTDESC VARCHAR(400);
											DECLARE @SL_NO NUMERIC(18,0);
											DECLARE @PK_ID_DEFECT_RANK NUMERIC(18,0);
											DECLARE @PK_ID_DEFECT_RESP_SHOP NUMERIC(18,0);
											DECLARE @PK_ID_DEFECT_CATAGORY NUMERIC(18,0);
											DECLARE @PK_ID_INSPECTION_DEPT NUMERIC(18,0);
											DECLARE @PK_ID_CONDITION NUMERIC(18,0);
                                            DECLARE @PK_ID_DIVISION NUMERIC(18,0);
                                            DECLARE @PK_ID_AREA NUMERIC(18,0);
                                            DECLARE @PK_ID_SUB_ASSY_PART NUMERIC(18,0);
                                            DECLARE @VEHICLE_ZONE NVARCHAR(100);
                                            DECLARE @PK_ID_ZONE NUMERIC(18,0);
                                            DECLARE @PK_ID_DEFECT_RESP_LINE NUMERIC(18,0);
                                            DECLARE @PK_ID_DEFECT_RESP_PROCESS NUMERIC(18,0);
                                        
                                            SET @CODE = '{0}'
											SET @PK_ID_VEHICLE = {1}
                                            SET @PK_ID_PROCESS = {2}
                                            SET @PROCESS_CODE = '{3}'
											SET @USER_ID = '{4}'
											SET @DECLARATION_TYPE = {5}
											SET @DEFECT_SOURCE = {6}
											SET @IS_CLOSED = {7}
											SET @ENTRY_COUNT = {8}
											SET @ABNORMAL_CONDITION_NAME = '{9}'
                                            SET @INSPECTION_DEPT = '{10}'
                                            SET @PHOTO_PATH = '{11}'
											SET @SHOP = '{12}'
											SET @RANK = '{13}'
                                            SET @CATEGORY = '{14}'
											SET @GALC_DEFECTDESC = '{15}'
											SET @PK_ID_DEFECT_RANK = {16}
											SET @PK_ID_DEFECT_RESP_SHOP = {17}
											SET @PK_ID_DEFECT_CATAGORY = {18}
											SET @PK_ID_INSPECTION_DEPT = {19}
											SET @PK_ID_CONDITION = {20}
											SET @AREA_MAIN = '{21}'
                                            SET @PK_ID_DIVISION = {22}
                                            SET @PK_ID_AREA = {23}
                                            SET @PK_ID_SUB_ASSY_PART = {24}
                                            SET @VEHICLE_ZONE = '{25}'
                                            SET @PK_ID_ZONE = {26}
                                            SET @PK_ID_DEFECT_RESP_LINE = {27}
                                            SET @PK_ID_DEFECT_RESP_PROCESS = {28}
                                          
                                           SELECT @DEFECT_NO = CONCAT(@CODE,'-',FORMAT(DAY(GETDATE()), '00'),FORMAT(MONTH(GETDATE()), '00'),YEAR(GETDATE()))
                                            

                                            IF EXISTS (
                                                    SELECT 1 
                                                    FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) 
                                                    WHERE 
                                                        PK_ID_PROCESS = @PK_ID_PROCESS 
                                                        AND PK_ID_SUB_ASSY_PART = @PK_ID_SUB_ASSY_PART 
                                                        AND DECLARATION_TYPE = @DECLARATION_TYPE 
                                                        AND IS_REOCCURED = 0
                                                        AND PK_ID_VEHICLE = @PK_ID_VEHICLE
                                                )
                                            BEGIN
                                                UPDATE TB_R_VEH_DEFECT_H SET IS_REOCCURED = 1,IS_CLOSED = 1 WHERE  PK_ID_PROCESS = @PK_ID_PROCESS AND PK_ID_VEHICLE = @PK_ID_VEHICLE AND
		                                        PK_ID_SUB_ASSY_PART = @PK_ID_SUB_ASSY_PART AND DECLARATION_TYPE = @DECLARATION_TYPE AND IS_REOCCURED = 0
                                            END

		                                    INSERT INTO TB_R_VEH_DEFECT_H(
											PK_ID_SUB_ASSY_PART,PK_ID_VEHICLE,PK_ID_PROCESS,DEFECT_NO,DECLARATION_TYPE,DEFECT_SOURCE,DEFECT_CATAGORY,
		                                    ABNORMILITY_CONDITION,DEFECT_PHOTO_PATH,DEFECT_RANK,DEFECT_RESP_SHOP,INSPECTION_DEPT,PROCESS_CD,IS_CLOSED,CREATED_BY,CREATED_DATE,VEHICLE_ENTRY,IS_REOCCURED,DEFECT_DESCRIPTION,SL_NO,
											PK_ID_DEFECT_RANK,PK_ID_DEFECT_RESP_SHOP,PK_ID_DEFECT_CATAGORY,PK_ID_INSPECTION_DEPT,PK_ID_CONDITION,TEMP_DEFECT_NO,VEHICLE_AREA,PK_ID_DIVISION, PK_ID_AREA, PK_ID_DEFECT_RESP_LINE, PK_ID_DEFECT_RESP_PROCESS, PK_ID_VEHICLE_ZONE, VEHICLE_ZONE
											)
		                                    values(@PK_ID_SUB_ASSY_PART,@PK_ID_VEHICLE,@PK_ID_PROCESS,@DEFECT_NO,@DECLARATION_TYPE,@DEFECT_SOURCE,@CATEGORY,
											@ABNORMAL_CONDITION_NAME,@PHOTO_PATH,@RANK,@SHOP,@INSPECTION_DEPT,@PROCESS_CODE,@IS_CLOSED,@USER_ID,GETDATE(),@ENTRY_COUNT,0,@GALC_DEFECTDESC,@SL_NO,
											@PK_ID_DEFECT_RANK,@PK_ID_DEFECT_RESP_SHOP,@PK_ID_DEFECT_CATAGORY,@PK_ID_INSPECTION_DEPT,@PK_ID_CONDITION,@DEFECT_NO,@AREA_MAIN,@PK_ID_DIVISION, @PK_ID_AREA, @PK_ID_DEFECT_RESP_LINE, @PK_ID_DEFECT_RESP_PROCESS,@PK_ID_ZONE, @VEHICLE_ZONE)
		                                   
										    SELECT @@IDENTITY PK_ID_DEFECT,@DECLARATION_TYPE DECLARATION_TYPE;";
                        sParamValues = new List<String>();
                        var defects = tmpVehilceDefect.Where(x => x.PK_ID_SUB_ASSY_PART == item.subAssyPartID && x.DECLARATION_TYPE == 9);

                        if (defects == null || defects.Count() == 0)
                        {
                            sParamValues = new List<String>();
                            oDtMasterDetails = new DataTable();

                            sParamValues.Add(item.subAssyPartID.ToString());

                            SqlQuery = string.Format(SqlQueryMasterDataTemplate, sParamValues.ToArray());
                            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref oDtMasterDetails);

                            sParamValues = new List<string>();
                            SqlQuery = string.Empty;

                            int rankId = 0;
                            int shopId = 0;
                            int categoryId = 0;
                            int deptId = 0;
                            int conditionId = 0;
                            int areaId = 0;
                            int zoneId = 0;
                            int feedbackLineId = 0;
                            int feedbackProcessId = 0;
                            int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_RANK"].ToString(), out rankId);
                            int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_RESP_SHOP"].ToString(), out shopId);
                            int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_CATAGORY"].ToString(), out categoryId);
                            int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_INSPECTION_DEPT"].ToString(), out deptId);
                            int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_CONDITION"].ToString(), out conditionId);
                            int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_AREA_MAIN"].ToString(), out areaId);
                            int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_FEEDBACK_PROCESS"].ToString(), out feedbackProcessId);
                            int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_FEEDBACK_LINE"].ToString(), out feedbackLineId);
                            int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_VEHICLE_ZONE"].ToString(), out zoneId);
                            string Process_Code = string.Empty;
                            int Process_ID = 0;
                            Process_Code = tmpProcessDetails.PROCESS_CODE;
                            Process_ID = Convert.ToInt32(tmpProcessDetails.PK_ID);
                            sParamValues.Add(defectCode);
                            sParamValues.Add(tmpVehicleDetails.PK_ID.ToString());
                            sParamValues.Add(Process_ID.ToString());
                            sParamValues.Add(Process_Code);
                            sParamValues.Add(ip.userId);
                            sParamValues.Add(item.declarationType.ToString());
                            sParamValues.Add(ip.defectSource.ToString());
                            sParamValues.Add(item.isClosed.ToString());
                            sParamValues.Add(tmpEntryCount.ENTRY_COUNT.ToString());
                            sParamValues.Add(oDtMasterDetails.Rows[0]["ABNORMAL_CONDITION_NAME"].ToString().Replace("'", "''"));
                            sParamValues.Add(oDtMasterDetails.Rows[0]["INSPECTION_DEPT"].ToString().Replace("'", "''"));
                            sParamValues.Add(oDtMasterDetails.Rows[0]["PHOTO_PATH"].ToString().Replace("'", "''"));
                            sParamValues.Add(oDtMasterDetails.Rows[0]["SHOP"].ToString().Replace("'", "''"));
                            sParamValues.Add(oDtMasterDetails.Rows[0]["RANK"].ToString().Replace("'", "''"));
                            sParamValues.Add(oDtMasterDetails.Rows[0]["CATEGORY"].ToString().Replace("'", "''"));
                            sParamValues.Add(item.defectDescription);
                            sParamValues.Add(rankId.ToString());
                            sParamValues.Add(shopId.ToString());
                            sParamValues.Add(categoryId.ToString());
                            sParamValues.Add(deptId.ToString());
                            sParamValues.Add(conditionId.ToString());
                            sParamValues.Add(oDtMasterDetails.Rows[0]["AREA_MAIN"].ToString().Replace("'", "''"));
                            sParamValues.Add(divid.ToString());
                            sParamValues.Add(areaId.ToString());
                            sParamValues.Add(item.subAssyPartID.ToString());
                            sParamValues.Add(oDtMasterDetails.Rows[0]["VEHICLE_ZONE"].ToString().Replace("'", "''"));
                            sParamValues.Add(zoneId.ToString());
                            sParamValues.Add(feedbackLineId.ToString());
                            sParamValues.Add(feedbackProcessId.ToString());
                            SqlQuery = string.Format(SqlInsertQueryTemplate, sParamValues.ToArray());

                            QuerLists.Add(SqlQuery);
                        }

                    }
                }

            }
            #endregion

            if (ip.subAssyMarriagePendingDefects != null && ip.subAssyMarriagePendingDefects.Count > 0)
            {
                SqlQueryMasterDataTemplate = @"
                                            DECLARE @AREA_MAIN NVARCHAR(50)
											DECLARE @PK_ID_AREA_MAIN NUMERIC(18,0)
											DECLARE @ABNORMAL_CONDITION_NAME NVARCHAR(100)
                                            DECLARE @INSPECTION_DEPT NVARCHAR(100)
                                            DECLARE @PHOTO_PATH NVARCHAR(200)
                                            DECLARE @CATEGORY NVARCHAR(100)
											DECLARE @SHOP NVARCHAR(100)
											DECLARE @RANK NVARCHAR(100)
											DECLARE @PK_ID_DEFECT_RANK NUMERIC(18,0)
											DECLARE @PK_ID_DEFECT_RESP_SHOP NUMERIC(18,0)
											DECLARE @PK_ID_DEFECT_CATAGORY NUMERIC(18,0)
											DECLARE @PK_ID_INSPECTION_DEPT NUMERIC(18,0)
											DECLARE @PK_ID_CONDITION NUMERIC(18,0)
                                            DECLARE @PK_ID_SUB_ASSY_PART NUMERIC(18,0)
											DECLARE @PK_ID_DEFECT_FEEDBACK_LINE NUMERIC(18,0)
											DECLARE @PK_ID_DEFECT_FEEDBACK_PROCESS NUMERIC(18,0)
											DECLARE @PK_ID_VEHICLE_ZONE NUMERIC(18,0)
											DECLARE @VEHICLE_ZONE VARCHAR(50)

											SET @PK_ID_SUB_ASSY_PART = {0}
                                            SELECT @INSPECTION_DEPT = UDM.USER_DEPARTMENT_NAME,@PK_ID_INSPECTION_DEPT = UDM.PK_ID  FROM TB_M_PROCESS_MASTER PM 
                                                JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
                                                JOIN TB_M_SUB_ASSEMBLY_PART_MASTER SM ON  SM.PK_ID_PROCESS_MASTER = PM.PK_ID
                                                JOIN TB_M_USER_DEPT_MASTER UDM ON UDM.PK_ID = LM.PK_ID_DEPT WHERE SM.PK_ID = @PK_ID_SUB_ASSY_PART

                                                SELECT @ABNORMAL_CONDITION_NAME = AC.ABNORMAL_CONDITION_NAME, @AREA_MAIN = AM.AREA_MAIN_NAME,
                                                @PHOTO_PATH = CGACM.PHOTO_PATH,@SHOP = DRM.DEFECT_RESP_SHOP_NAME,@RANK = DRAM.DEFECT_RANK_NAME
                                               ,@CATEGORY = DCM.DEFECT_CATAGORY_NAME, @VEHICLE_ZONE = ZM.ZONE_NAME,
												@PK_ID_DEFECT_RANK = DRAM.PK_ID,@PK_ID_DEFECT_RESP_SHOP = DRM.PK_ID, @PK_ID_AREA_MAIN = AM.PK_ID,
												@PK_ID_DEFECT_CATAGORY = DCM.PK_ID,@PK_ID_CONDITION = AC.PK_ID, @PK_ID_DEFECT_FEEDBACK_LINE = LM.PK_ID, @PK_ID_DEFECT_FEEDBACK_PROCESS = PM.PK_ID, @PK_ID_VEHICLE_ZONE = ZM.PK_ID
                                                FROM TB_M_SUB_ASSEMBLY_PART_MASTER CGACM
                                                LEFT JOIN TB_M_ABNORMAL_CONDITION AC WITH (NOLOCK) ON CGACM.PK_ID_ABNORMAL_CONDITION = AC.PK_ID
                                                LEFT JOIN TB_M_AREA_MAIN AM WITH (NOLOCK) ON CGACM.PK_ID_AREA_MAIN = AM.PK_ID
                                                LEFT JOIN TB_M_DEFECT_RESP_MASTER DRM WITH (NOLOCK) ON CGACM.PK_ID_DEFECT_RESPONSIBILITY = DRM.PK_ID
												LEFT JOIN TB_M_DEFECT_RANK_MASTER DRAM WITH (NOLOCK) ON CGACM.PK_ID_DEFECT_RANK = DRAM.PK_ID                                    
                                                LEFT JOIN TB_M_DEFECT_CATAGORY_MASTER DCM WITH (NOLOCK) ON CGACM.PK_ID_DEFECT_CATEGORY = DCM.PK_ID
												LEFT JOIN TB_M_PROCESS_MASTER PM WITH (NOLOCK) ON CGACM.PK_ID_PROCESS_MASTER = PM.PK_ID
												LEFT JOIN TB_M_LINE_MASTER LM WITH (NOLOCK) ON CGACM.PK_ID_LINE_MASTER = LM.PK_ID                                    
                                                LEFT JOIN TB_M_ZONE_MASTER ZM WITH (NOLOCK) ON CGACM.PK_ID_VEHICLE_ZONE = ZM.PK_ID
                                                WHERE CGACM.PK_ID = @PK_ID_SUB_ASSY_PART


											SELECT ISNULL(@ABNORMAL_CONDITION_NAME,'') ABNORMAL_CONDITION_NAME,ISNULL(@PHOTO_PATH,'') PHOTO_PATH,
											ISNULL(@INSPECTION_DEPT,'') INSPECTION_DEPT,ISNULL(@SHOP,'') SHOP,ISNULL(@RANK,'') RANK, ISNULL(@CATEGORY,'') CATEGORY,ISNULL(@VEHICLE_ZONE,'') VEHICLE_ZONE,ISNULL(@AREA_MAIN,'') AREA_MAIN,
											@PK_ID_DEFECT_RANK PK_ID_DEFECT_RANK,@PK_ID_DEFECT_RESP_SHOP PK_ID_DEFECT_RESP_SHOP,@PK_ID_DEFECT_CATAGORY PK_ID_DEFECT_CATAGORY,@PK_ID_VEHICLE_ZONE PK_ID_VEHICLE_ZONE,
											@PK_ID_INSPECTION_DEPT PK_ID_INSPECTION_DEPT,@PK_ID_CONDITION PK_ID_CONDITION, @PK_ID_DEFECT_FEEDBACK_LINE PK_ID_DEFECT_FEEDBACK_LINE, @PK_ID_DEFECT_FEEDBACK_PROCESS PK_ID_DEFECT_FEEDBACK_PROCESS, @PK_ID_AREA_MAIN PK_ID_AREA_MAIN


 ";
                SqlInsertQueryTemplate = @"	
                                            DECLARE @NEXT_SEQNO INT
                                            DECLARE @DEFECT_NO NVARCHAR(30)
                                            DECLARE @CODE NVARCHAR(30)
                                            DECLARE @PK_ID_PROCESS INT
											DECLARE @USER_ID VARCHAR(50)
											DECLARE @PROCESS_CODE VARCHAR(50)
											DECLARE @DECLARATION_TYPE NUMERIC(18,0)
											DECLARE @DEFECT_SOURCE NUMERIC(18,0)
											DECLARE @IS_CLOSED NUMERIC(18,0)
											DECLARE @ENTRY_COUNT NUMERIC(18,0)
											DECLARE @ABNORMAL_CONDITION_NAME NVARCHAR(100)
                                            DECLARE @INSPECTION_DEPT NVARCHAR(100)
                                            DECLARE @PHOTO_PATH NVARCHAR(200)
											DECLARE @SHOP NVARCHAR(100)
											DECLARE @RANK NVARCHAR(100)
                                            DECLARE @CATEGORY NVARCHAR(100)
											DECLARE @AREA_MAIN NVARCHAR(100)
											DECLARE @SL_NO NUMERIC(18,0)
											DECLARE @PK_ID_DEFECT_RANK NUMERIC(18,0)
											DECLARE @PK_ID_DEFECT_RESP_SHOP NUMERIC(18,0)
											DECLARE @PK_ID_DEFECT_CATAGORY NUMERIC(18,0)
											DECLARE @PK_ID_INSPECTION_DEPT NUMERIC(18,0)
											DECLARE @PK_ID_CONDITION NUMERIC(18,0)
                                            DECLARE @PK_ID_DIVISION NUMERIC(18,0)
                                            DECLARE @PK_ID_AREA NUMERIC(18,0)
                                            DECLARE @PK_ID_SUB_ASSY_PART NUMERIC(18,0)
                                            DECLARE @PK_ID_REASON NUMERIC(18,0)
                                            DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
                                            DECLARE @VEHICLE_ZONE NVARCHAR(100)
                                            DECLARE @PK_ID_ZONE NUMERIC(18,0)
                                            DECLARE @PK_ID_DEFECT_RESP_LINE NUMERIC(18,0)
                                            DECLARE @PK_ID_DEFECT_RESP_PROCESS NUMERIC(18,0)
                                        
                                            SET @CODE = '{0}'
                                            SET @PK_ID_VEHICLE = {1}
                                            SET @PK_ID_PROCESS = {2}
                                            SET @PROCESS_CODE = '{3}'
											SET @USER_ID = '{4}'
											SET @DECLARATION_TYPE = {5}
											SET @DEFECT_SOURCE = {6}
											SET @IS_CLOSED = {7}
											SET @ENTRY_COUNT = {8}
											SET @ABNORMAL_CONDITION_NAME = '{9}'
                                            SET @INSPECTION_DEPT = '{10}'
                                            SET @PHOTO_PATH = '{11}'
											SET @SHOP = '{12}'
											SET @RANK = '{13}'
                                            SET @CATEGORY = '{14}'										
											SET @PK_ID_DEFECT_RANK = {15}
											SET @PK_ID_DEFECT_RESP_SHOP = {16}
											SET @PK_ID_DEFECT_CATAGORY = {17}
											SET @PK_ID_INSPECTION_DEPT = {18}
											SET @PK_ID_CONDITION = {19}
											SET @AREA_MAIN = '{20}'
                                            SET @PK_ID_DIVISION = {21}
                                            SET @PK_ID_AREA = {22}
                                            SET @PK_ID_SUB_ASSY_PART = {23}
                                            SET @PK_ID_REASON = {24}
                                            SET @VEHICLE_ZONE = '{25}'
                                            SET @PK_ID_ZONE = {26}
                                            SET @PK_ID_DEFECT_RESP_LINE = {27}
                                            SET @PK_ID_DEFECT_RESP_PROCESS = {28}
                                          
                                           -- SELECT @DEFECT_NO = CONCAT(@CODE,'-',FORMAT(DAY(GETDATE()), '00'),FORMAT(MONTH(GETDATE()), '00'),YEAR(GETDATE()))

                                            IF EXISTS (
                                                    SELECT 1 
                                                    FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) 
                                                    WHERE 
                                                        PK_ID_PROCESS = @PK_ID_PROCESS 
                                                        AND PK_ID_SUB_ASSY_PART = @PK_ID_SUB_ASSY_PART 
                                                        AND DECLARATION_TYPE = @DECLARATION_TYPE 
                                                        AND IS_REOCCURED = 0
                                                        AND PK_ID_VEHICLE = @PK_ID_VEHICLE
                                                )
                                            BEGIN
                                                UPDATE TB_R_VEH_DEFECT_H SET IS_REOCCURED = 1,IS_CLOSED = 1 WHERE  PK_ID_PROCESS = @PK_ID_PROCESS AND PK_ID_VEHICLE = @PK_ID_VEHICLE AND
		                                        PK_ID_SUB_ASSY_PART = @PK_ID_SUB_ASSY_PART AND DECLARATION_TYPE = @DECLARATION_TYPE AND IS_REOCCURED = 0
                                            END

		                                    INSERT INTO TB_R_VEH_DEFECT_H(
											PK_ID_SUB_ASSY_PART,PK_ID_VEHICLE,PK_ID_PROCESS,DEFECT_NO,DECLARATION_TYPE,DEFECT_SOURCE,DEFECT_CATAGORY,
		                                    ABNORMILITY_CONDITION,DEFECT_PHOTO_PATH,DEFECT_RANK,DEFECT_RESP_SHOP,INSPECTION_DEPT,PROCESS_CD,IS_CLOSED,CREATED_BY,CREATED_DATE,VEHICLE_ENTRY,IS_REOCCURED,SL_NO,
											PK_ID_DEFECT_RANK,PK_ID_DEFECT_RESP_SHOP,PK_ID_DEFECT_CATAGORY,PK_ID_INSPECTION_DEPT,PK_ID_CONDITION,TEMP_DEFECT_NO,VEHICLE_AREA,PK_ID_DIVISION, PK_ID_AREA, PK_ID_DEFECT_RESP_LINE, PK_ID_DEFECT_RESP_PROCESS, PK_ID_VEHICLE_ZONE, VEHICLE_ZONE, PK_ID_REASON
											)
		                                    values(@PK_ID_SUB_ASSY_PART,@PK_ID_VEHICLE,@PK_ID_PROCESS,NULL,@DECLARATION_TYPE,@DEFECT_SOURCE,@CATEGORY,
											@ABNORMAL_CONDITION_NAME,@PHOTO_PATH,@RANK,@SHOP,@INSPECTION_DEPT,@PROCESS_CODE,@IS_CLOSED,@USER_ID,GETDATE(),@ENTRY_COUNT,0,@SL_NO,
											@PK_ID_DEFECT_RANK,@PK_ID_DEFECT_RESP_SHOP,@PK_ID_DEFECT_CATAGORY,@PK_ID_INSPECTION_DEPT,@PK_ID_CONDITION,@DEFECT_NO,@AREA_MAIN,@PK_ID_DIVISION, @PK_ID_AREA, @PK_ID_DEFECT_RESP_LINE, @PK_ID_DEFECT_RESP_PROCESS,@PK_ID_ZONE, @VEHICLE_ZONE,@PK_ID_REASON)
		                                   
										    SELECT @@IDENTITY PK_ID_DEFECT,@DECLARATION_TYPE DECLARATION_TYPE";
                foreach (var item in ip.subAssyMarriagePendingDefects)
                {
                    PendingMarriageId.Add(item.subAssyPartID);
                    var defects = tmpVehilceDefect.Where(x => x.PK_ID_SUB_ASSY_PART == item.subAssyPartID && x.DECLARATION_TYPE == 11);

                    if (defects == null || defects.Count() == 0)
                    {
                        sParamValues = new List<String>();
                        oDtMasterDetails = new DataTable();

                        sParamValues.Add(item.subAssyPartID.ToString());

                        SqlQuery = string.Format(SqlQueryMasterDataTemplate, sParamValues.ToArray());
                        rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref oDtMasterDetails);

                        sParamValues = new List<string>();
                        SqlQuery = string.Empty;


                        int rankId = 0;
                        int shopId = 0;
                        int categoryId = 0;
                        int deptId = 0;
                        int conditionId = 0;
                        int areaId = 0;
                        int zoneId = 0;
                        int feedbackLineId = 0;
                        int feedbackProcessId = 0;
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_RANK"].ToString(), out rankId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_RESP_SHOP"].ToString(), out shopId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_CATAGORY"].ToString(), out categoryId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_INSPECTION_DEPT"].ToString(), out deptId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_CONDITION"].ToString(), out conditionId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_AREA_MAIN"].ToString(), out areaId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_FEEDBACK_PROCESS"].ToString(), out feedbackProcessId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_FEEDBACK_LINE"].ToString(), out feedbackLineId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_VEHICLE_ZONE"].ToString(), out zoneId);
                        string Process_Code = string.Empty;
                        int Process_ID = 0;
                        Process_Code = tmpProcessDetails.PROCESS_CODE;
                        Process_ID = Convert.ToInt32(tmpProcessDetails.PK_ID);
                        sParamValues.Add(defectCode);
                        sParamValues.Add(tmpVehicleDetails.PK_ID.ToString());
                        sParamValues.Add(Process_ID.ToString());
                        sParamValues.Add(Process_Code);
                        sParamValues.Add(ip.userId);
                        sParamValues.Add(item.declarationType.ToString());
                        sParamValues.Add(ip.defectSource.ToString());
                        sParamValues.Add(item.isClosed.ToString());

                        sParamValues.Add(tmpEntryCount.ENTRY_COUNT.ToString());
                        sParamValues.Add(oDtMasterDetails.Rows[0]["ABNORMAL_CONDITION_NAME"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["INSPECTION_DEPT"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["PHOTO_PATH"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["SHOP"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["RANK"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["CATEGORY"].ToString().Replace("'", "''"));

                        sParamValues.Add(rankId.ToString());
                        sParamValues.Add(shopId.ToString());
                        sParamValues.Add(categoryId.ToString());
                        sParamValues.Add(deptId.ToString());
                        sParamValues.Add(conditionId.ToString());
                        sParamValues.Add(oDtMasterDetails.Rows[0]["AREA_MAIN"].ToString().Replace("'", "''"));
                        sParamValues.Add(divid.ToString());
                        sParamValues.Add(areaId.ToString());
                        sParamValues.Add(item.subAssyPartID.ToString());
                        sParamValues.Add(item.reasonId.ToString());
                        sParamValues.Add(oDtMasterDetails.Rows[0]["VEHICLE_ZONE"].ToString().Replace("'", "''"));
                        sParamValues.Add(zoneId.ToString());
                        sParamValues.Add(feedbackLineId.ToString());
                        sParamValues.Add(feedbackProcessId.ToString());
                        SqlQuery = string.Format(SqlInsertQueryTemplate, sParamValues.ToArray());



                        QuerLists.Add(SqlQuery);
                    }
                }

            }

            #region Pending Areas
            if (ip.pendingAreaInspectionDetails != null && ip.pendingAreaInspectionDetails.Count > 0 && !ip.is_Inspection_Not_Managed)
            {
                sParamValues = new List<String>();
                SqlQueryMasterDataTemplate = @"DECLARE @AREA_NAME NVARCHAR(50)
										DECLARE @DEFECT_DESCRIPTION VARCHAR(150)
                                        DECLARE @SHOP_NAME NVARCHAR(100)
										DECLARE @AREA_ID NUMERIC(18,0)
										DECLARE @PK_ID_REASON NUMERIC(18,0)
										DECLARE @PK_ID_DEFECT_RESP_SHOP NUMERIC(18,0)

										SET @AREA_ID = {0}
										SET @PK_ID_REASON = {1}

                                        SELECT @AREA_NAME = AREA_NAME FROM TB_M_AREA_MASTER WITH (NOLOCK) WHERE PK_ID = @AREA_ID
										SELECT @DEFECT_DESCRIPTION = RM.REASON,@SHOP_NAME = DRM.DEFECT_RESP_SHOP_NAME,@PK_ID_DEFECT_RESP_SHOP = DRM.PK_ID FROM TB_M_REASON_MASTER RM WITH (NOLOCK)
                                        LEFT JOIN TB_M_DEFECT_RESP_MASTER DRM WITH (NOLOCK) ON DRM.PK_ID = RM.PK_ID_DEFECT_RESPONSIBILITY
                                        WHERE RM.PK_ID = @PK_ID_REASON

										SELECT ISNULL(@AREA_NAME,'') AREA_NAME,ISNULL(@DEFECT_DESCRIPTION,'') DEFECT_DESCRIPTION,ISNULL(@SHOP_NAME,'') SHOP_NAME,@PK_ID_DEFECT_RESP_SHOP PK_ID_DEFECT_RESP_SHOP";

                SqlInsertQueryTemplate = @"DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
                                        DECLARE @PK_ID_PROCESS NUMERIC(18,0)
                                        DECLARE @AREA_ID NUMERIC(18,0)
                                        DECLARE @DECLARATION_TYPE NUMERIC(18,0)
                                        DECLARE @IS_CLOSED NUMERIC(18,0)
                                        DECLARE @DEFECT_SOURCE NUMERIC(18,0)
                                        DECLARE @PK_ID_REASON NUMERIC(18,0)
                                        DECLARE @AREA_NAME NVARCHAR(50)
                                        DECLARE @USER_DEPT VARCHAR(100)
                                        DECLARE @DEFECT_DESCRIPTION VARCHAR(150)
                                        DECLARE @USER_ID VARCHAR(50)
                                        DECLARE @PROCESS_CODE VARCHAR(50)
                                        DECLARE @SHOP_NAME NVARCHAR(100)
                                        DECLARE @ENTRY_COUNT NUMERIC(18,0)
                                        DECLARE @SL_NO NUMERIC(18,0)
                                        DECLARE @PK_ID_DEFECT_RESP_SHOP NUMERIC(18,0)
                                        DECLARE @PK_ID_DIVISION NUMERIC(18,0)
                                        DECLARE @PK_ID_SUBASSEMBLY NUMERIC(18,0)
                                        DECLARE @ISSUBASSY BIT


                                        SET @PK_ID_VEHICLE = {0}
                                        SET @PK_ID_PROCESS = {1}
                                        SET @AREA_ID = {2}
                                        SET @DECLARATION_TYPE = {3}
                                        SET @IS_CLOSED = {4}
                                        SET @DEFECT_SOURCE = {5}
                                        SET @PK_ID_REASON = {6}
                                        SET @AREA_NAME = '{7}'
                                        SET @DEFECT_DESCRIPTION = '{8}'
                                        SET @USER_ID = '{9}'
                                        SET @PROCESS_CODE = '{10}'
                                        SET @SHOP_NAME = '{11}'
                                        SET @ENTRY_COUNT = {12}
                                        SET @PK_ID_DEFECT_RESP_SHOP = {13}
                                        SET @PK_ID_DIVISION = {14}
                                        SET @PK_ID_SUBASSEMBLY = {15}
                                        SET @ISSUBASSY = {16}


                                        SELECT @USER_DEPT = UDM.USER_DEPARTMENT_NAME 
                                        FROM TB_M_PROCESS_MASTER PM  WITH (NOLOCK)
                                        JOIN TB_M_LINE_MASTER LM  WITH (NOLOCK) ON LM.PK_ID = PM.PK_ID_LINE
                                        JOIN TB_M_USER_DEPT_MASTER UDM  WITH (NOLOCK) ON UDM.PK_ID = LM.PK_ID_DEPT 
                                        WHERE PM.PK_ID = @PK_ID_PROCESS


                                        IF @ISSUBASSY = 1
                                        BEGIN
                                            IF EXISTS (
                                                SELECT 1 
                                                FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) 
                                                WHERE PK_ID_PROCESS = @PK_ID_PROCESS 
                                                  AND PK_ID_AREA = @AREA_ID 
                                                  AND DECLARATION_TYPE = @DECLARATION_TYPE 
                                                  AND IS_REOCCURED = 0
                                                  AND PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY
                                                  AND (@PK_ID_VEHICLE IS NULL OR PK_ID_VEHICLE = @PK_ID_VEHICLE)
                                            )
                                            BEGIN
                                                UPDATE TB_R_VEH_DEFECT_H 
                                                SET IS_REOCCURED = 1, IS_CLOSED = 1 
                                                WHERE PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY
                                                  AND (@PK_ID_VEHICLE IS NULL OR PK_ID_VEHICLE = @PK_ID_VEHICLE)
                                                  AND PK_ID_PROCESS = @PK_ID_PROCESS 
                                                  AND PK_ID_AREA = @AREA_ID 
                                                  AND DECLARATION_TYPE = @DECLARATION_TYPE 
                                                  AND IS_REOCCURED = 0;
                                            END
                                        END
                                        ELSE
                                        BEGIN
                                            IF EXISTS (
                                                SELECT 1 
                                                FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) 
                                                WHERE PK_ID_PROCESS = @PK_ID_PROCESS 
                                                  AND PK_ID_AREA = @AREA_ID 
                                                  AND DECLARATION_TYPE = @DECLARATION_TYPE 
                                                  AND IS_REOCCURED = 0
                                                  AND PK_ID_VEHICLE = @PK_ID_VEHICLE
                                            )
                                            BEGIN
                                                UPDATE TB_R_VEH_DEFECT_H 
                                                SET IS_REOCCURED = 1, IS_CLOSED = 1 
                                                WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE
                                                  AND PK_ID_PROCESS = @PK_ID_PROCESS 
                                                  AND PK_ID_AREA = @AREA_ID 
                                                  AND DECLARATION_TYPE = @DECLARATION_TYPE 
                                                  AND IS_REOCCURED = 0;
                                            END
                                        END


                                        INSERT INTO TB_R_VEH_DEFECT_H
                                        (
                                            PK_ID_VEHICLE, PK_ID_PROCESS, DECLARATION_TYPE, DEFECT_SOURCE, PK_ID_AREA, VEHICLE_AREA, 
                                            DEFECT_DESCRIPTION, PROCESS_CD, DEFECT_RESP_SHOP, IS_CLOSED, CREATED_BY, CREATED_DATE, 
                                            VEHICLE_ENTRY, IS_REOCCURED, PK_ID_REASON, SL_NO, PK_ID_DEFECT_RESP_SHOP, 
                                            INSPECTION_DEPT, PK_ID_DIVISION, PK_ID_SUBASSEMBLY
                                        )
                                        VALUES
                                        (
                                            @PK_ID_VEHICLE, @PK_ID_PROCESS, @DECLARATION_TYPE, @DEFECT_SOURCE, @AREA_ID, @AREA_NAME, 
                                            @DEFECT_DESCRIPTION, @PROCESS_CODE, @SHOP_NAME, @IS_CLOSED, @USER_ID, GETDATE(), 
                                            @ENTRY_COUNT, 0, @PK_ID_REASON, @SL_NO, @PK_ID_DEFECT_RESP_SHOP, 
                                            @USER_DEPT, @PK_ID_DIVISION, @PK_ID_SUBASSEMBLY
                                        );

                                        SELECT @@IDENTITY PK_ID_DEFECT, @DECLARATION_TYPE DECLARATION_TYPE;
                                        ";


                foreach (PendingAreaInspectionDetails oAreaDetails in ip.pendingAreaInspectionDetails)
                {
                    PendingAreas.Add(oAreaDetails.areaId);
                    var defects = tmpVehilceDefect.Where(x => x.PK_ID_AREA == oAreaDetails.areaId && x.DECLARATION_TYPE == 5);

                    if (defects == null || defects.Count() == 0)
                    {
                        sParamValues = new List<String>();
                        oDtMasterDetails = new DataTable();

                        sParamValues.Add(oAreaDetails.areaId.ToString());
                        sParamValues.Add(oAreaDetails.reasonId.ToString());
                        SqlQuery = string.Format(SqlQueryMasterDataTemplate, sParamValues.ToArray());
                        rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref oDtMasterDetails);

                        sParamValues = new List<string>();
                        SqlQuery = string.Empty;

                        int shopId = 0;
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_RESP_SHOP"].ToString(), out shopId);

                        if (ip.isSubAssy)
                        {
                            // Set parameter value directly as NULL if PK_ID_VEHICLE is 0
                            sParamValues.Add(tmpSubAssembly.PK_ID_VEHICLE == 0 ? "NULL" : tmpSubAssembly.PK_ID_VEHICLE.ToString());
                        }
                        else
                        {
                            sParamValues.Add(tmpVehicleDetails.PK_ID.ToString());
                        }
                        sParamValues.Add(tmpProcessDetails.PK_ID.ToString());
                        sParamValues.Add(oAreaDetails.areaId.ToString());
                        sParamValues.Add(oAreaDetails.declarationType.ToString());
                        sParamValues.Add(oAreaDetails.isClosed.ToString());
                        sParamValues.Add(ip.defectSource.ToString());
                        sParamValues.Add(oAreaDetails.reasonId.ToString());
                        sParamValues.Add(oDtMasterDetails.Rows[0]["AREA_NAME"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["DEFECT_DESCRIPTION"].ToString().Replace("'", "''"));
                        sParamValues.Add(ip.userId);
                        sParamValues.Add(tmpProcessDetails.PROCESS_CODE);
                        sParamValues.Add(oDtMasterDetails.Rows[0]["SHOP_NAME"].ToString().Replace("'", "''"));
                        sParamValues.Add(tmpEntryCount.ENTRY_COUNT.ToString());
                        sParamValues.Add(shopId.ToString());
                        sParamValues.Add(divid.ToString());
                        sParamValues.Add(tmpSubAssembly.PK_ID.ToString());
                       sParamValues.Add(ip.isSubAssy ? "1" : "0");
                        SqlQuery = string.Format(SqlInsertQueryTemplate, sParamValues.ToArray());

                        QuerLists.Add(SqlQuery);
                        //log.Info("Pending Area defect Query: " + SqlQuery);
                    }
                }
            }
            #endregion

            #region Pending Specs
            if (ip.pendingSpecInspectionDetails != null && ip.pendingSpecInspectionDetails.Count > 0 && !ip.is_Inspection_Not_Managed)
            {
                sParamValues = new List<String>();
                SqlQueryMasterDataTemplate = @"DECLARE @PK_ID_REASON NUMERIC(18,0)
										DECLARE @INSPECTION_CHECK_ITEM NVARCHAR(100)
                                        DECLARE @INSPECTION_DEPT NVARCHAR(100)
										DECLARE @SHOP NVARCHAR(100)
										DECLARE @RANK NVARCHAR(100)
										DECLARE @ZONE NVARCHAR(100)
										DECLARE @PRIORITY NVARCHAR(100)
										DECLARE @AREA_MAIN NVARCHAR(100)
										DECLARE @SPEC_ID NUMERIC(18,0)
										DECLARE @PK_ID_DEFECT_RANK NUMERIC(18,0)
										DECLARE @PK_ID_DEFECT_PROIRITY NUMERIC(18,0)
										DECLARE @PK_ID_DEFECT_RESP_SHOP NUMERIC(18,0)
										DECLARE @PK_ID_INSPECTION_DEPT NUMERIC(18,0)
										DECLARE @PK_ID_VEHICLE_ZONE NUMERIC(18,0)
										DECLARE @PK_ID_CHECKITEM NUMERIC(18,0)

										SET @SPEC_ID = {0}
										SET @PK_ID_REASON = {1}

										IF @PK_ID_REASON = 0
										BEGIN
											SELECT @PK_ID_REASON = RM.PK_ID,@PK_ID_DEFECT_RESP_SHOP = DRM.PK_ID,@SHOP = DRM.DEFECT_RESP_SHOP_NAME FROM TB_M_REASON_MASTER RM
											LEFT JOIN TB_M_DEFECT_RESP_MASTER DRM WITH (NOLOCK) ON DRM.PK_ID = RM.PK_ID_DEFECT_RESPONSIBILITY 
											WHERE RM.REASON = 'INSPECTION MISS'
										END
										ELSE
										BEGIN
											SELECT @PK_ID_REASON = RM.PK_ID,@PK_ID_DEFECT_RESP_SHOP = DRM.PK_ID,@SHOP = DRM.DEFECT_RESP_SHOP_NAME FROM TB_M_REASON_MASTER RM
											LEFT JOIN TB_M_DEFECT_RESP_MASTER DRM WITH (NOLOCK) ON DRM.PK_ID = RM.PK_ID_DEFECT_RESPONSIBILITY 
											WHERE RM.PK_ID = @PK_ID_REASON
										END

                                        SELECT @INSPECTION_CHECK_ITEM = SCMTR.SPEC_CHECK_ITEM_NAME,@INSPECTION_DEPT = UDM.USER_DEPARTMENT_NAME, 
										@RANK = DRAM.DEFECT_RANK_NAME,@ZONE = ZM.ZONE_NAME,@PRIORITY = DPM.DEFECT_PRIORITY_NAME,
										@PK_ID_DEFECT_RANK = DRAM.PK_ID,@PK_ID_DEFECT_PROIRITY = DPM.PK_ID,@AREA_MAIN = AM.AREA_MAIN_NAME,
										@PK_ID_INSPECTION_DEPT = UDM.PK_ID,@PK_ID_VEHICLE_ZONE = ZM.PK_ID,@PK_ID_CHECKITEM = SCMTR.PK_ID
										FROM TB_M_SPEC_CHECKLIST_MAPPING SCM WITH (NOLOCK)
                                        JOIN TB_M_SPEC_CHECKLIST_MASTER SCMTR WITH (NOLOCK) ON SCM.PK_ID_SPEC_CHECK_ITEM = SCMTR.PK_ID
										LEFT JOIN TB_M_DEFECT_RANK_MASTER DRAM WITH (NOLOCK) ON SCMTR.PK_ID_DEFECT_RANK = DRAM.PK_ID
										LEFT JOIN TB_M_DEFECT_PRIORITY_MASTER DPM WITH (NOLOCK) ON SCMTR.PK_ID_DEFECT_PRIORITY = DPM.PK_ID
										LEFT JOIN TB_M_ZONE_MASTER ZM WITH (NOLOCK) ON ZM.PK_ID = SCMTR.PK_ID_VEHICLE_ZONE
                                        LEFT JOIN TB_M_USER_DEPT_MASTER UDM WITH (NOLOCK) ON SCMTR.PK_ID_DEPARTMENT = UDM.PK_ID 
										LEFT JOIN TB_M_AREA_MAIN AM ON AM.PK_ID = SCMTR.PK_ID_AREA_MAIN WHERE SCM.PK_ID = @SPEC_ID


										SELECT ISNULL(@PK_ID_REASON,0) PK_ID_REASON,ISNULL(@INSPECTION_CHECK_ITEM,'') INSPECTION_CHECK_ITEM,ISNULL(@INSPECTION_DEPT,'') INSPECTION_DEPT, 
										ISNULL(@SHOP,'') SHOP,ISNULL(@RANK,'') RANK,ISNULL(@ZONE,'') ZONE,ISNULL(@PRIORITY,'') PRIORITY,ISNULL(@AREA_MAIN,'') AREA_MAIN,
										@PK_ID_DEFECT_RANK PK_ID_DEFECT_RANK,@PK_ID_DEFECT_PROIRITY PK_ID_DEFECT_PROIRITY,@PK_ID_DEFECT_RESP_SHOP PK_ID_DEFECT_RESP_SHOP,
										@PK_ID_INSPECTION_DEPT PK_ID_INSPECTION_DEPT,@PK_ID_VEHICLE_ZONE PK_ID_VEHICLE_ZONE,@PK_ID_CHECKITEM PK_ID_CHECKITEM";

                SqlInsertQueryTemplate = @"DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
                                        DECLARE @PK_ID_PROCESS NUMERIC(18,0)
                                        DECLARE @SPEC_ID NUMERIC(18,0)
                                        DECLARE @INSPECTION_CHECK_ITEM NVARCHAR(100)
                                        DECLARE @INSPECTION_DEPT NVARCHAR(100)
                                        DECLARE @SHOP NVARCHAR(100)
                                        DECLARE @RANK NVARCHAR(100)
                                        DECLARE @ZONE NVARCHAR(100)
                                        DECLARE @PRIORITY NVARCHAR(100)
                                        DECLARE @AREA_MAIN NVARCHAR(100)
                                        DECLARE @DEFECT_DESCRIPTION VARCHAR(150)
                                        DECLARE @DECLARATION_TYPE NUMERIC(18,0)
                                        DECLARE @IS_CLOSED NUMERIC(18,0)
                                        DECLARE @DEFECT_SOURCE NUMERIC(18,0)
                                        DECLARE @PROCESS_CODE VARCHAR(100)
                                        DECLARE @PK_ID_REASON NUMERIC(18,0)
                                        DECLARE @USER_ID VARCHAR(100)
                                        DECLARE @ENTRY_COUNT NUMERIC(18,0)
                                        DECLARE @SL_NO NUMERIC(18,0)
                                        DECLARE @PK_ID_DEFECT_RANK NUMERIC(18,0)
                                        DECLARE @PK_ID_DEFECT_PROIRITY NUMERIC(18,0)
                                        DECLARE @PK_ID_DEFECT_RESP_SHOP NUMERIC(18,0)
                                        DECLARE @PK_ID_INSPECTION_DEPT NUMERIC(18,0)
                                        DECLARE @PK_ID_VEHICLE_ZONE NUMERIC(18,0)
                                        DECLARE @PK_ID_CHECKITEM NUMERIC(18,0)
                                        DECLARE @PK_ID_DIVISION NUMERIC(18,0)
                                        DECLARE @PK_ID_SUBASSEMBLY NUMERIC(18,0)
                                        DECLARE @ISSUBASSY BIT

                                        SET @PK_ID_VEHICLE = {0}
                                        SET @PK_ID_PROCESS = {1}
                                        SET @SPEC_ID = {2}
                                        SET @INSPECTION_CHECK_ITEM = '{3}'
                                        SET @INSPECTION_DEPT = '{4}'
                                        SET @SHOP = '{5}'
                                        SET @RANK = '{6}'
                                        SET @ZONE = '{7}'
                                        SET @PRIORITY = '{8}'
                                        SET @DEFECT_DESCRIPTION = '{9}'
                                        SET @DECLARATION_TYPE = {10}
                                        SET @IS_CLOSED = {11}
                                        SET @DEFECT_SOURCE = {12}
                                        SET @PROCESS_CODE = '{13}'
                                        SET @PK_ID_REASON = {14}
                                        SET @USER_ID = '{15}'
                                        SET @ENTRY_COUNT = {16}
                                        SET @PK_ID_DEFECT_RANK = {17}
                                        SET @PK_ID_DEFECT_PROIRITY = {18}
                                        SET @PK_ID_DEFECT_RESP_SHOP = {19}
                                        SET @PK_ID_INSPECTION_DEPT = {20}
                                        SET @PK_ID_VEHICLE_ZONE = {21}
                                        SET @PK_ID_CHECKITEM = {22}
                                        SET @AREA_MAIN = '{23}'
                                        SET @PK_ID_DIVISION = {24}
                                        SET @PK_ID_SUBASSEMBLY = {25}
                                        SET @ISSUBASSY = {26}       


                                        IF @ISSUBASSY = 0
                                        BEGIN
                                            IF EXISTS (
                                                SELECT 1 
                                                FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) 
                                                WHERE PK_ID_PROCESS = @PK_ID_PROCESS 
                                                  AND PK_ID_SPEC_CHECK_ITEM_MAP = @SPEC_ID 
                                                  AND DECLARATION_TYPE = @DECLARATION_TYPE 
                                                  AND IS_REOCCURED = 0
                                                  AND PK_ID_VEHICLE = @PK_ID_VEHICLE
                                            )
                                            BEGIN
                                                UPDATE TB_R_VEH_DEFECT_H
                                                SET IS_REOCCURED = 1,
                                                    IS_CLOSED = 1
                                                WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE
                                                  AND PK_ID_PROCESS = @PK_ID_PROCESS
                                                  AND PK_ID_SPEC_CHECK_ITEM_MAP = @SPEC_ID
                                                  AND DECLARATION_TYPE = @DECLARATION_TYPE
                                                  AND IS_REOCCURED = 0
                                            END
                                        END
                                        ELSE
                                        BEGIN
                                            IF EXISTS (
                                                SELECT 1 
                                                FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) 
                                                WHERE PK_ID_PROCESS = @PK_ID_PROCESS 
                                                  AND PK_ID_SPEC_CHECK_ITEM_MAP = @SPEC_ID 
                                                  AND DECLARATION_TYPE = @DECLARATION_TYPE 
                                                  AND IS_REOCCURED = 0
                                                  AND PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY
                                                  AND (@PK_ID_VEHICLE IS NULL OR PK_ID_VEHICLE = @PK_ID_VEHICLE)
                                            )
                                            BEGIN
                                                UPDATE TB_R_VEH_DEFECT_H
                                                SET IS_REOCCURED = 1,
                                                    IS_CLOSED = 1
                                                WHERE PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY
                                                  AND (@PK_ID_VEHICLE IS NULL OR PK_ID_VEHICLE = @PK_ID_VEHICLE)
                                                  AND PK_ID_PROCESS = @PK_ID_PROCESS
                                                  AND PK_ID_SPEC_CHECK_ITEM_MAP = @SPEC_ID
                                                  AND DECLARATION_TYPE = @DECLARATION_TYPE
                                                  AND IS_REOCCURED = 0
                                            END
                                        END


                                        INSERT INTO TB_R_VEH_DEFECT_H (
                                            PK_ID_SPEC_CHECK_ITEM_MAP,PK_ID_VEHICLE,PK_ID_PROCESS,DECLARATION_TYPE,DEFECT_SOURCE,DEFECT_PROIRITY,
                                            INSPECTION_CHECK_ITEM,INSPECTION_DEPT,DEFECT_DESCRIPTION,PROCESS_CD,IS_CLOSED,DEFECT_RANK,DEFECT_RESP_SHOP,VEHICLE_ZONE,PK_ID_REASON,
                                            CREATED_BY,CREATED_DATE,VEHICLE_ENTRY,IS_REOCCURED,SL_NO,
                                            PK_ID_DEFECT_RANK,PK_ID_DEFECT_PROIRITY,PK_ID_DEFECT_RESP_SHOP,PK_ID_INSPECTION_DEPT,PK_ID_VEHICLE_ZONE,PK_ID_CHECKITEM,VEHICLE_AREA,PK_ID_DIVISION,PK_ID_SUBASSEMBLY
                                        )
                                        VALUES (
                                            @SPEC_ID,@PK_ID_VEHICLE,@PK_ID_PROCESS,@DECLARATION_TYPE,@DEFECT_SOURCE,@PRIORITY,@INSPECTION_CHECK_ITEM,@INSPECTION_DEPT,
                                            @DEFECT_DESCRIPTION,@PROCESS_CODE,@IS_CLOSED,@RANK,@SHOP,@ZONE,@PK_ID_REASON,@USER_ID,GETDATE(),@ENTRY_COUNT,0,@SL_NO,
                                            @PK_ID_DEFECT_RANK,@PK_ID_DEFECT_PROIRITY,@PK_ID_DEFECT_RESP_SHOP,@PK_ID_INSPECTION_DEPT,@PK_ID_VEHICLE_ZONE,@PK_ID_CHECKITEM,@AREA_MAIN,@PK_ID_DIVISION,@PK_ID_SUBASSEMBLY
                                        )

                                        SELECT @@IDENTITY PK_ID_DEFECT,@DECLARATION_TYPE DECLARATION_TYPE
                                        ";

                //List<TB_R_VEH_DEFECT_H> tmpVehilceDefect = new List<TB_R_VEH_DEFECT_H>();
                //tmpVehilceDefect = new List<TB_R_VEH_DEFECT_H>();
                //string specIDs = string.Join(",", ip.pendingSpecInspectionDetails.Select(x => x.specId).ToArray());

                //whereCondition = " WHERE PK_ID_VEHICLE = " + tmpVehicleDetails.PK_ID + " AND PK_ID_PROCESS = " + tmpProcessDetails.PK_ID + " AND PK_ID_SPEC_CHECK_ITEM_MAP IN(" + specIDs + ") AND DECLARATION_TYPE = 6 AND IS_CLOSED = 0 AND VEHICLE_ENTRY = " + tmpEntryCount.ENTRY_COUNT;
                //rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehilceDefect);
                //if (rc < 0)
                //{
                //    op.returnMessage = errorMessage;
                //    op.returnValue = rc;
                //    return rc;
                //}
                foreach (PendingSpecInspectionDetails oSpecDetails in ip.pendingSpecInspectionDetails)
                {
                    PendingSpecs.Add(oSpecDetails.specId);
                    var defects = tmpVehilceDefect.Where(x => x.PK_ID_SPEC_CHECK_ITEM_MAP == oSpecDetails.specId && x.DECLARATION_TYPE == 6 && x.IS_CLOSED == false);

                    if (defects == null || defects.Count() == 0)
                    {
                        sParamValues = new List<String>();
                        oDtMasterDetails = new DataTable();

                        sParamValues.Add(oSpecDetails.specId.ToString());
                        sParamValues.Add(oSpecDetails.reasonId.ToString());
                        SqlQuery = string.Format(SqlQueryMasterDataTemplate, sParamValues.ToArray());
                        rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref oDtMasterDetails);

                        sParamValues = new List<string>();
                        SqlQuery = string.Empty;

                        int reasonId = 0;
                        int rankId = 0;
                        int priorityId = 0;
                        int shopId = 0;
                        int deptId = 0;
                        int zoneId = 0;
                        int checkItemId = 0;
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_RANK"].ToString(), out rankId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_PROIRITY"].ToString(), out priorityId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_RESP_SHOP"].ToString(), out shopId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_INSPECTION_DEPT"].ToString(), out deptId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_VEHICLE_ZONE"].ToString(), out zoneId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_CHECKITEM"].ToString(), out checkItemId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_REASON"].ToString(), out reasonId);
                        string Process_Code = string.Empty;
                        int Process_ID = 0;
                        Process_Code = !string.IsNullOrWhiteSpace(oSpecDetails.PROCESS_CODE) ? oSpecDetails.PROCESS_CODE : tmpProcessDetails.PROCESS_CODE;
                        Process_ID = oSpecDetails.PROCESS_ID != 0 ? oSpecDetails.PROCESS_ID : Convert.ToInt32(tmpProcessDetails.PK_ID);

                        if (ip.isSubAssy)
                        {
                            // Set parameter value directly as NULL if PK_ID_VEHICLE is 0
                            sParamValues.Add(tmpSubAssembly.PK_ID_VEHICLE == 0 ? "NULL" : tmpSubAssembly.PK_ID_VEHICLE.ToString());
                        }
                        else
                        {
                            sParamValues.Add(tmpVehicleDetails.PK_ID.ToString());
                        }
                        sParamValues.Add(Process_ID.ToString());
                        sParamValues.Add(oSpecDetails.specId.ToString());
                        sParamValues.Add(oDtMasterDetails.Rows[0]["INSPECTION_CHECK_ITEM"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["INSPECTION_DEPT"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["SHOP"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["RANK"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["ZONE"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["PRIORITY"].ToString().Replace("'", "''"));
                        sParamValues.Add(oSpecDetails.defectDescription.Replace("'", "''"));
                        sParamValues.Add(oSpecDetails.declarationType.ToString());
                        sParamValues.Add(oSpecDetails.isClosed.ToString());
                        sParamValues.Add(ip.defectSource.ToString());
                        sParamValues.Add(Process_Code);
                        sParamValues.Add(reasonId.ToString());
                        sParamValues.Add(ip.userId);
                        sParamValues.Add(tmpEntryCount.ENTRY_COUNT.ToString());
                        sParamValues.Add(rankId.ToString());
                        sParamValues.Add(priorityId.ToString());
                        sParamValues.Add(shopId.ToString());
                        sParamValues.Add(deptId.ToString());
                        sParamValues.Add(zoneId.ToString());
                        sParamValues.Add(checkItemId.ToString());
                        sParamValues.Add(oDtMasterDetails.Rows[0]["AREA_MAIN"].ToString().Replace("'", "''"));
                        sParamValues.Add(divid.ToString());
                        sParamValues.Add(tmpSubAssembly.PK_ID.ToString());
                       sParamValues.Add(ip.isSubAssy ? "1" : "0");
                        SqlQuery = string.Format(SqlInsertQueryTemplate, sParamValues.ToArray());

                        QuerLists.Add(SqlQuery);
                        //log.Info("Pending Spec defect Query: " + SqlQuery);
                    }
                }
            }
            #endregion

            #region Pending MarriageDefects Auto close
            string PendingMarriageClose = @"
                                    DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
                                    DECLARE @PK_ID_PROCESS NUMERIC(18,0)
                                    DECLARE @PK_ID_SUB_ASSY_PART NUMERIC(18,0)
                                    DECLARE @PK_ID_LINE NUMERIC(18,0)
									DECLARE @USER_ID VARCHAR(50)

                                    SET @PK_ID_VEHICLE = {0}
                                    SET @PK_ID_PROCESS = {1}
                                    SET @PK_ID_SUB_ASSY_PART = {2}
                                    SET @PK_ID_LINE = {3}
									SET @USER_ID = '{4}'

                                    IF EXISTS(SELECT PK_ID FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS AND 
		                            PK_ID_SUB_ASSY_PART = @PK_ID_SUB_ASSY_PART AND DECLARATION_TYPE = 11 AND IS_CLOSED = 0)
                                    BEGIN
									DECLARE @PK_ID_DEFECT NUMERIC(18,0) 

									SET @PK_ID_DEFECT = (SELECT TOP 1 PK_ID FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS AND 
		                            PK_ID_SUB_ASSY_PART = @PK_ID_SUB_ASSY_PART AND DECLARATION_TYPE = 11 AND IS_CLOSED = 0)

									INSERT INTO TB_R_VEH_DEFECT_D(PK_ID_VEH_DEFECT,PK_ID_LINE,REINSPECTION_DECISION,CREATED_BY,CREATED_DATE,UPDATE_BY,UPDATE_DATE)
									VALUES(@PK_ID_DEFECT,@PK_ID_LINE,'RE-INSPECTION COMPLETE',@USER_ID,GETDATE(),@USER_ID,GETDATE())

                                    UPDATE TB_R_VEH_DEFECT_H SET IS_CLOSED = 1,UPDATE_BY = @USER_ID,UPDATE_DATE = GETDATE() WHERE PK_ID = @PK_ID_DEFECT

                                    END";

            tmpVehilceDefect = new List<TB_R_VEH_DEFECT_H>();


            whereCondition = " WHERE PK_ID_VEHICLE = " + tmpVehicleDetails.PK_ID + " AND DECLARATION_TYPE IN(11) AND PK_ID_PROCESS = " + tmpProcessDetails.PK_ID + " AND IS_CLOSED = 0";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehilceDefect);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if (ip.subAssyMarriageDefects != null && ip.subAssyMarriageDefects.Count > 0)
            {
                List<int> specIds = new List<int>();
                foreach (SubAssyMarriageDefectDetails specDtls in ip.subAssyMarriageDefects)
                {
                    specIds.Add(specDtls.subAssyPartID);
                }
                foreach (TB_R_VEH_DEFECT_H ospecItem in tmpVehilceDefect)
                {
                    if (specIds.Contains(Convert.ToInt32(ospecItem.PK_ID_SUB_ASSY_PART)))
                    {
                        sParamValues = new List<string>();
                        sParamValues.Add(tmpVehicleDetails.PK_ID.ToString());
                        sParamValues.Add(tmpProcessDetails.PK_ID.ToString());
                        sParamValues.Add(ospecItem.PK_ID_SUB_ASSY_PART.ToString());
                        sParamValues.Add(tmpProcessDetails.PK_ID_LINE.ToString());
                        sParamValues.Add(ip.userId);
                        string query = string.Format(PendingMarriageClose, sParamValues.ToArray());

                        rc = dbc.ExecuteSql(ref errorMessage, query);
                    }
                }
            }
            //else
            //{
            //    foreach (TB_R_VEH_DEFECT_H ospecItem in tmpVehilceDefect)
            //    {
            //        if (!PendingMarriageId.Contains(Convert.ToInt32(ospecItem.PK_ID_SUB_ASSY_PART)))
            //        {
            //            sParamValues = new List<string>();
            //            sParamValues.Add(tmpVehicleDetails.PK_ID.ToString());
            //            sParamValues.Add(tmpProcessDetails.PK_ID.ToString());
            //            sParamValues.Add(ospecItem.PK_ID_SUB_ASSY_PART.ToString());
            //            sParamValues.Add(tmpProcessDetails.PK_ID_LINE.ToString());
            //            sParamValues.Add(ip.userId);
            //            string query = string.Format(PendingMarriageClose, sParamValues.ToArray());

            //            rc = dbc.ExecuteSql(ref errorMessage, query);
            //        }
            //    }
            //}
            #endregion
            if (QuerLists.Count > 0)
            {
                rc = dbc.ExecuteSql(ref errorMessage, QuerLists, ref oDsResults);
            }

            #region Process Defect Status Update

            if (oDsResults != null && oDsResults.Tables != null && oDsResults.Tables.Count > 0 && ip.DivisionId != ip.QIdivisionId)
            {
                declarationPkIds = new List<decimal>();
                int totalTables = oDsResults.Tables.Count;

                for (int itr = 0; itr < totalTables; itr++)
                {
                    if (oDsResults.Tables[itr].Rows != null && oDsResults.Tables[itr].Rows.Count > 0)
                    {
                        DataRow row = oDsResults.Tables[itr].Rows[0];

                        int declarationType = Convert.ToInt32(row["DECLARATION_TYPE"]);
                        decimal defectId = Convert.ToInt64(row["PK_ID_DEFECT"]);
                        declarationPkIds.Add(defectId);
                        string errorMessage = string.Empty;
                        if(declarationType == 7)
                        {
                            op.IS_QHOLD_DEFECT_CREATED = true;
                        }
                        if (new[] { 1, 2, 3, 4, 9 }.Contains(declarationType))
                        {
                            DataTable dtProcess = new DataTable();
                            string processQuery = $@"SELECT PK_ID_LINE 
                                                    FROM TB_M_PROCESS_MASTER WITH(NOLOCK) 
                                                    WHERE PROCESS_CODE = '{ip.processCode}'";

                            int result = dbc.ExecuteSql(ref errorMessage, processQuery, ref dtProcess);
                            if (result >= 0 && dtProcess.Rows.Count > 0)
                            {
                                int lineId = Convert.ToInt32(dtProcess.Rows[0]["PK_ID_LINE"]);

                                DataTable dtLineInfo = new DataTable();
                                string lineInfoQuery = $@"SELECT IS_DEFECT_STATUS_CHANGED, CHANGE_DEFECT_STATUS_TO 
                                                        FROM TB_M_LINE_MASTER WITH(NOLOCK) 
                                                        WHERE PK_ID = {lineId}";

                                result = dbc.ExecuteSql(ref errorMessage, lineInfoQuery, ref dtLineInfo);
                                if (result >= 0 && dtLineInfo.Rows.Count > 0)
                                {
                                    bool isChanged = Convert.ToBoolean(dtLineInfo.Rows[0]["IS_DEFECT_STATUS_CHANGED"]);
                                    string repairDecision = dtLineInfo.Rows[0]["CHANGE_DEFECT_STATUS_TO"]?.ToString();

                                    if (isChanged)
                                    {
                                        DataTable dtDefectH = new DataTable();
                                        string defectHQuery = $@" SELECT PK_ID_DEFECT_RESP_SHOP, PK_ID_DEFECT_RANK
                                                                FROM TB_R_VEH_DEFECT_H WITH(NOLOCK) 
                                                                WHERE PK_ID = {defectId}";

                                        result = dbc.ExecuteSql(ref errorMessage, defectHQuery, ref dtDefectH);
                                        if (result >= 0 && dtDefectH.Rows.Count > 0)
                                        {
                                            int respShopId = Convert.ToInt32(dtDefectH.Rows[0]["PK_ID_DEFECT_RESP_SHOP"]);
                                            int defectRankId = Convert.ToInt32(dtDefectH.Rows[0]["PK_ID_DEFECT_RANK"]);

                                            string insertSql = $@"INSERT INTO TB_R_VEH_DEFECT_D 
                                                                (PK_ID_VEH_DEFECT, PK_ID_LINE, REINSPECTION_DECISION, CREATED_BY, CREATED_DATE, 
                                                                 PK_ID_RESP_SHOP, PK_ID_RANK,UPDATE_BY,UPDATE_DATE)
                                                                VALUES ({defectId}, {lineId}, '{repairDecision}', '{ip.userId}', GETDATE(), 
                                                                        {respShopId}, {defectRankId},'{ip.userId}', GETDATE())";

                                            result = dbc.ExecuteSql(ref errorMessage, insertSql);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            #endregion

            List<int> photoGridIds = new List<int>();

            if (rc >= 0)
            {
                int areaCount = ip.areaInspectionDetails.Where(x => x.isPhotoGrid == true).Count();

                if (oDsResults != null && oDsResults.Tables != null && oDsResults.Tables.Count > 0)
                {
                    for (int itr = 0; itr < ip.defects.Count + areaCount; itr++)
                    {
                        if (oDsResults.Tables[itr].Rows != null && oDsResults.Tables[0].Rows.Count > 0)
                        {
                            pk_id = 0;
                            int.TryParse(oDsResults.Tables[itr].Rows[0]["PK_ID_DEFECT"].ToString(), out pk_id);
                            insertedPkIds.Add(pk_id);
                            int DecType = 0;
                            int.TryParse(oDsResults.Tables[itr].Rows[0]["DECLARATION_TYPE"].ToString(), out DecType);

                            string defectNo = pk_id.ToString();
                            oTempFilePath = oDsResults.Tables[itr].Rows[0]["TEMP_PATH"].ToString();
                            if (!string.IsNullOrWhiteSpace(oTempFilePath))
                            {
                                System.IO.FileInfo defectFile = new System.IO.FileInfo(oTempFilePath);
                                // Check if file is there  
                                if (defectFile.Exists)
                                {
                                    System.IO.FileInfo ActualFile = new System.IO.FileInfo(ip.defectImagePath + defectNo + ".jpg");
                                    if (!ActualFile.Exists)
                                    {
                                        //ActualFile.Delete();
                                        string OrgFilepath = ip.defectImagePath + defectNo + ".jpg";
                                        defectFile.MoveTo(OrgFilepath);
                                        if (DecType == 1)
                                        {
                                            photoGridIds.Add(pk_id);
                                        }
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
                    File.Delete(oSql);
                }
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if (rc >= 0)
            {
                if (oDsResults != null && oDsResults.Tables != null)
                {
                    for (int itr = 0; itr < oDsResults.Tables.Count; itr++)
                    {
                        if (oDsResults.Tables[itr].Rows != null && oDsResults.Tables[itr].Rows.Count > 0)
                        {
                            pk_id = 0;
                            int.TryParse(oDsResults.Tables[itr].Rows[0]["PK_ID_DEFECT"].ToString(), out pk_id);
                            insertedPkIds.Add(pk_id);
                            int DecType = 0;
                            int.TryParse(oDsResults.Tables[itr].Rows[0]["DECLARATION_TYPE"].ToString(), out DecType);
                            if (DecType == 1 || DecType == 2 || DecType == 3 || DecType == 4 || DecType == 9)
                            {
                                try
                                {
                                    FirebaseNotificationService firebaseNotificationService = new FirebaseNotificationService();
                                    string SqlFirebaseQuery = string.Empty;
                                    SqlFirebaseQuery = @"DECLARE @PK_ID_VEH_DEFECT_H NUMERIC(18,0)
                                                        SET @PK_ID_VEH_DEFECT_H = {0};

                                                        SELECT DISTINCT D.PK_ID, D.DEFECT_DESCRIPTION, FT.DEVICE_ID, FT.DEVICE_TOKEN, 
                                                               CASE 
                                                                   WHEN D.DECLARATION_TYPE = 1 THEN 'From Feedback Communication' 
                                                                   WHEN D.DECLARATION_TYPE = 2 THEN 'From Spec Condition Map' 
                                                                   WHEN D.DECLARATION_TYPE = 3 OR D.DECLARATION_TYPE = 4 OR D.DECLARATION_TYPE = 9 THEN 
                                                                       CASE 
                                                                           WHEN D.PK_ID_DEFECT_RESP_PROCESS IS NOT NULL AND D.PK_ID_DEFECT_RESP_PROCESS <> 0 THEN 'From PK_ID_DEFECT_RESP_PROCESS'
                                                                           WHEN D.PK_ID_DEFECT_RESP_LINE IS NOT NULL AND (D.PK_ID_DEFECT_RESP_PROCESS IS NULL OR D.PK_ID_DEFECT_RESP_PROCESS = 0) THEN 'From PK_ID_DEFECT_RESP_LINE'
                                                                           ELSE 'From PK_ID_DEFECT_RESP_SHOP'
                                                                       END
                                                                   ELSE 'Fallback' 
                                                               END AS Source
                                                        FROM TB_R_VEH_DEFECT_H D  WITH (NOLOCK) 
                                                        LEFT JOIN TB_M_PROCESS_AB_COND_MAP F  WITH (NOLOCK) 
                                                               ON D.PK_ID_CHECKITEM = F.PK_ID_CHECK_ITEM 
                                                              AND D.PK_ID_CONDITION = F.PK_ID_ABNORMAL_CONDITION
                                                        LEFT JOIN TB_M_PROCESS_SPEC_CONDITION_MAP S  WITH (NOLOCK) 
                                                               ON D.PK_ID_CHECKITEM = S.PK_ID_SPEC_CHECK_ITEM 
                                                              AND D.PK_ID_CONDITION = S.PK_ID_SPEC_CONDITION
                                                        LEFT JOIN TB_M_PROCESS_GROUP_MAP PG  WITH (NOLOCK) 
                                                               ON (F.PK_ID_PROCESS = PG.PK_ID_PROCESS OR S.PK_ID_PROCESS = PG.PK_ID_PROCESS) 
                                                        LEFT JOIN TB_M_FIREBASE_TOKEN FT  WITH (NOLOCK) 
                                                               ON (PG.PK_ID_GROUP = FT.PK_ID_GROUP)
                                                              OR (F.PK_ID_PROCESS = FT.PK_ID_PROCESS OR S.PK_ID_PROCESS = FT.PK_ID_PROCESS)
                                                              OR (S.PK_ID_LINE = FT.PK_ID_LINE OR F.PK_ID_LINE = FT.PK_ID_LINE)
                                                              OR (D.DECLARATION_TYPE IN (3, 4, 9) AND D.PK_ID_DEFECT_RESP_PROCESS = FT.PK_ID_PROCESS)
                                                              OR (D.DECLARATION_TYPE IN (3, 4, 9) AND D.PK_ID_DEFECT_RESP_LINE = FT.PK_ID_LINE AND (D.PK_ID_DEFECT_RESP_PROCESS IS NULL OR D.PK_ID_DEFECT_RESP_PROCESS = 0))
                                                              OR (D.DECLARATION_TYPE IN (3, 4, 9) AND D.PK_ID_DEFECT_RESP_PROCESS IS NULL AND D.PK_ID_DEFECT_RESP_LINE IS NULL AND D.PK_ID_DEFECT_RESP_SHOP = FT.PK_ID_USER_SHOP)
                                                              OR (D.PK_ID_DEFECT_RESP_SHOP = FT.PK_ID_USER_SHOP AND 
                                                                  (F.PK_ID_CHECK_ITEM IS NULL AND S.PK_ID_SPEC_CHECK_ITEM IS NULL))
                                                        WHERE D.PK_ID = @PK_ID_VEH_DEFECT_H AND FT.IS_ACTIVE = 1
                                                          AND (F.PK_ID_CHECK_ITEM IS NOT NULL OR S.PK_ID_SPEC_CHECK_ITEM IS NOT NULL
                                                           OR D.PK_ID_DEFECT_RESP_SHOP IS NOT NULL);
                                                        ";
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

                            }

                        }
                    }
                }
            }

            String SqlQueryCriteriaData = String.Empty;
             sCriteriaParamValues = new List<String>();
                List<String> CriteriaQueryLists = new List<String>();
                SqlQueryCriteriaData = @"DECLARE @PK_ID_VEHICLE        NUMERIC(18,0);
                                        DECLARE @USER_ID              VARCHAR(100);
                                        DECLARE @PK_ID_PROCESS        NUMERIC(18,0);
                                        DECLARE @IS_SKIP_INSPECTION   BIT;
                                        DECLARE @IS_PENDING_INSPECTION BIT;
                                        DECLARE @PK_ID_CHECKITEM      NUMERIC(18,0);
                                        DECLARE @PK_ID_SUBASSY        NUMERIC(18,0);
                                        DECLARE @ISSUBASSY            BIT;

                                        SET @PK_ID_VEHICLE        = {0};
                                        SET @USER_ID              = '{1}';
                                        SET @PK_ID_PROCESS        = {2};
                                        SET @IS_SKIP_INSPECTION   = {3};
                                        SET @IS_PENDING_INSPECTION = {4};
                                        SET @PK_ID_CHECKITEM      = {5};
                                        SET @PK_ID_SUBASSY        = {6};
                                        SET @ISSUBASSY            = {7};

                                       
                                        IF @IS_SKIP_INSPECTION = 1
                                        BEGIN
                                            IF @IS_PENDING_INSPECTION = 0
                                            BEGIN
                                                IF @ISSUBASSY = 0
                                                BEGIN
                                                   
                                                    UPDATE TB_R_CRITICAL_CHECKITEMS
                                                    SET IS_PENDING_DECLARED = 1
                                                    WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE
                                                      AND PK_ID_PROCESS = @PK_ID_PROCESS
                                                      AND PK_ID_CHEKITEM_GR_ABR_CON NOT IN (
                                                            SELECT PK_ID_CHEKITEM_GR_ABR_CON
                                                            FROM TB_R_VEH_DEFECT_H
                                                            WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE
                                                              AND DECLARATION_TYPE = 1
                                                              AND IS_CLOSED = 0
                                                      );

                                                    UPDATE TB_R_CRITICAL_CHECKITEMS
                                                    SET INSPECTED_BY = @USER_ID,
                                                        INSPECTED_DATE = GETDATE()
                                                    WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE
                                                      AND PK_ID_PROCESS = @PK_ID_PROCESS
                                                      AND PK_ID_CHEKITEM_GR_ABR_CON IN (
                                                            SELECT PK_ID_CHEKITEM_GR_ABR_CON
                                                            FROM TB_R_VEH_DEFECT_H
                                                            WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE
                                                              AND DECLARATION_TYPE = 1
                                                              AND IS_CLOSED = 0
                                                      );
                                                END
                                                ELSE
                                                BEGIN
                                                  
                                                    UPDATE TB_R_CRITICAL_CHECKITEMS
                                                    SET IS_PENDING_DECLARED = 1
                                                    WHERE PK_ID_SUB_ASSY = @PK_ID_SUBASSY
                                                      AND PK_ID_PROCESS = @PK_ID_PROCESS
                                                      AND PK_ID_CHEKITEM_GR_ABR_CON NOT IN (
                                                            SELECT PK_ID_CHEKITEM_GR_ABR_CON
                                                            FROM TB_R_VEH_DEFECT_H
                                                            WHERE PK_ID_SUB_ASSY = @PK_ID_SUBASSY
                                                              AND DECLARATION_TYPE = 1
                                                              AND IS_CLOSED = 0
                                                      );

                                                    UPDATE TB_R_CRITICAL_CHECKITEMS
                                                    SET INSPECTED_BY = @USER_ID,
                                                        INSPECTED_DATE = GETDATE()
                                                    WHERE PK_ID_SUB_ASSY = @PK_ID_SUBASSY
                                                      AND PK_ID_PROCESS = @PK_ID_PROCESS
                                                      AND PK_ID_CHEKITEM_GR_ABR_CON IN (
                                                            SELECT PK_ID_CHEKITEM_GR_ABR_CON
                                                            FROM TB_R_VEH_DEFECT_H
                                                            WHERE PK_ID_SUB_ASSY = @PK_ID_SUBASSY
                                                              AND DECLARATION_TYPE = 1
                                                              AND IS_CLOSED = 0
                                                      );
                                                END
                                            END
                                            ELSE
                                            BEGIN
                                               
                                                IF @ISSUBASSY = 0
                                                BEGIN
                                                    UPDATE TB_R_CRITICAL_CHECKITEMS
                                                    SET IS_PENDING_DECLARED = 1
                                                    WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE
                                                      AND PK_ID_PROCESS = @PK_ID_PROCESS
                                                      AND PK_ID_CHECKITEM = @PK_ID_CHECKITEM
                                                      AND PK_ID_CHEKITEM_GR_ABR_CON NOT IN (
                                                            SELECT PK_ID_CHEKITEM_GR_ABR_CON
                                                            FROM TB_R_VEH_DEFECT_H
                                                            WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE
                                                              AND DECLARATION_TYPE = 1
                                                              AND IS_CLOSED = 0
                                                      );

                                                    UPDATE TB_R_CRITICAL_CHECKITEMS
                                                    SET INSPECTED_BY = @USER_ID,
                                                        INSPECTED_DATE = GETDATE()
                                                    WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE
                                                      AND PK_ID_PROCESS = @PK_ID_PROCESS
                                                      AND PK_ID_CHECKITEM = @PK_ID_CHECKITEM
                                                      AND PK_ID_CHEKITEM_GR_ABR_CON IN (
                                                            SELECT PK_ID_CHEKITEM_GR_ABR_CON
                                                            FROM TB_R_VEH_DEFECT_H
                                                            WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE
                                                              AND DECLARATION_TYPE = 1
                                                              AND IS_CLOSED = 0
                                                      );
                                                END
                                                ELSE
                                                BEGIN
                                                    UPDATE TB_R_CRITICAL_CHECKITEMS
                                                    SET IS_PENDING_DECLARED = 1
                                                    WHERE PK_ID_SUB_ASSY = @PK_ID_SUBASSY
                                                      AND PK_ID_PROCESS = @PK_ID_PROCESS
                                                      AND PK_ID_CHECKITEM = @PK_ID_CHECKITEM
                                                      AND PK_ID_CHEKITEM_GR_ABR_CON NOT IN (
                                                            SELECT PK_ID_CHEKITEM_GR_ABR_CON
                                                            FROM TB_R_VEH_DEFECT_H
                                                            WHERE PK_ID_SUB_ASSY = @PK_ID_SUBASSY
                                                              AND DECLARATION_TYPE = 1
                                                              AND IS_CLOSED = 0
                                                      );

                                                    UPDATE TB_R_CRITICAL_CHECKITEMS
                                                    SET INSPECTED_BY = @USER_ID,
                                                        INSPECTED_DATE = GETDATE()
                                                    WHERE PK_ID_SUB_ASSY = @PK_ID_SUBASSY
                                                      AND PK_ID_PROCESS = @PK_ID_PROCESS
                                                      AND PK_ID_CHECKITEM = @PK_ID_CHECKITEM
                                                      AND PK_ID_CHEKITEM_GR_ABR_CON IN (
                                                            SELECT PK_ID_CHEKITEM_GR_ABR_CON
                                                            FROM TB_R_VEH_DEFECT_H
                                                            WHERE PK_ID_SUB_ASSY = @PK_ID_SUBASSY
                                                              AND DECLARATION_TYPE = 1
                                                              AND IS_CLOSED = 0
                                                      );
                                                END
                                            END
                                        END
                                        ELSE
                                        BEGIN
                                    
                                            IF @PK_ID_CHECKITEM <> 0
                                            BEGIN
                                                UPDATE TB_R_CRITICAL_CHECKITEMS
                                                SET INSPECTED_BY = @USER_ID,
                                                    INSPECTED_DATE = GETDATE()
                                                WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE
                                                  AND PK_ID_PROCESS = @PK_ID_PROCESS
                                                  AND PK_ID_CHECKITEM = @PK_ID_CHECKITEM;
                                            END
                                            ELSE
                                            BEGIN
                                                UPDATE TB_R_CRITICAL_CHECKITEMS
                                                SET INSPECTED_BY = @USER_ID,
                                                    INSPECTED_DATE = GETDATE()
                                                WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE
                                                  AND PK_ID_PROCESS = @PK_ID_PROCESS;
                                            END
                                        END;
     
                                                            ";

                sCriteriaParamValues.Add(ip.isSubAssy == false ? tmpVehicleDetails.PK_ID.ToString(): tbrSubAssyDtls.PK_ID.ToString());
                sCriteriaParamValues.Add(ip.userId);
                sCriteriaParamValues.Add(tmpProcessDetails.PK_ID.ToString());
                sCriteriaParamValues.Add(ip.isSkipInspection ? "1" : "0");
                sCriteriaParamValues.Add(ip.isPendingInspection ? "1" : "0");
                sCriteriaParamValues.Add(ip.checkItemId.ToString());
                sCriteriaParamValues.Add(tbrSubAssyDtls.PK_ID.ToString());
                sCriteriaParamValues.Add(ip.isSubAssy ? "1": "0");
            SqlQueryCriteriaData = string.Format(SqlQueryCriteriaData, sCriteriaParamValues.ToArray());
                int rc1 = dbc.ExecuteSql(ref errorMessage, SqlQueryCriteriaData);
                if (rc1 < 0)
                {
                    log.Error("Error - Executing: " + errorMessage);
                    op.returnValue = rc1;
                    op.returnMessage = errorMessage;
                    return rc1;
                }






            #region Pending Criteria 
            if (ip.isSkipInspection && !ip.is_Inspection_Not_Managed)
            {

                if (!ip.isPendingInspection)
                {
                    SqlQuerySkipDataTemplate = @"DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
                                                DECLARE @PK_ID_PROCESS NUMERIC(18,0)
                                                DECLARE @USER_ID VARCHAR(100)
                                                DECLARE @PK_ID_SUBASSEMBLY NUMERIC(18,0)
                                                DECLARE @ISSUBASSY BIT

                                                SET @PK_ID_VEHICLE = {0}
                                                SET @PK_ID_PROCESS = {1}
                                                SET @USER_ID = '{2}'
                                                SET @PK_ID_SUBASSEMBLY = {4}
                                                SET @ISSUBASSY = {5}

                                                IF (@ISSUBASSY = 1)
                                                BEGIN
                                                    SELECT * 
                                                    FROM TB_R_CRITICAL_CHECKITEMS WITH (NOLOCK) 
                                                    WHERE 
                                                        PK_ID_SUB_ASSY = @PK_ID_SUBASSEMBLY
                                                        AND PK_ID_PROCESS = @PK_ID_PROCESS
                                                        AND IS_SPEC_ITEM = 0
                                                        AND IS_ACTIVE = 1
                                                        AND PK_ID_HENKATEN IS NOT NULL 
                                                        AND PK_ID_HENKATEN <> 0
                                                        AND PK_ID_CHEKITEM_GR_ABR_CON NOT IN (select PK_ID_CHEKITEM_GR_ABR_CON from TB_R_VEH_DEFECT_H where PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY  and DECLARATION_TYPE = 1 and IS_CLOSED = 0)
                                                END
                                                ELSE
                                                BEGIN
                                                    SELECT * 
                                                    FROM TB_R_CRITICAL_CHECKITEMS WITH (NOLOCK) 
                                                    WHERE 
                                                        PK_ID_VEHICLE = @PK_ID_VEHICLE
                                                        AND PK_ID_PROCESS = @PK_ID_PROCESS
                                                        AND IS_SPEC_ITEM = 0
                                                        AND IS_ACTIVE = 1
                                                        AND PK_ID_HENKATEN IS NOT NULL 
                                                        AND PK_ID_HENKATEN <> 0
                                                        AND PK_ID_CHEKITEM_GR_ABR_CON NOT IN (select PK_ID_CHEKITEM_GR_ABR_CON from TB_R_VEH_DEFECT_H where PK_ID_VEHICLE = @PK_ID_VEHICLE  and DECLARATION_TYPE = 1 and IS_CLOSED = 0)
                                                        
                                                END
                                                ";
                }
                else
                {
                    SqlQuerySkipDataTemplate = @"DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
                                                DECLARE @PK_ID_PROCESS NUMERIC(18,0)
                                                DECLARE @USER_ID VARCHAR(100)
                                                DECLARE @PK_ID_CHECKITEM NUMERIC(18,0)
                                                DECLARE @PK_ID_SUBASSEMBLY NUMERIC(18,0)
                                                DECLARE @ISSUBASSY BIT

                                                SET @PK_ID_VEHICLE = {0}
                                                SET @PK_ID_PROCESS = {1}
                                                SET @USER_ID = '{2}'
                                                SET @PK_ID_CHECKITEM = {3}
                                                SET @PK_ID_SUBASSEMBLY = {4}
                                                SET @ISSUBASSY = {5}

                                                IF (@ISSUBASSY = 1)
                                                BEGIN
                                                    SELECT * 
                                                    FROM TB_R_CRITICAL_CHECKITEMS WITH (NOLOCK) 
                                                    WHERE 
                                                        PK_ID_SUB_ASSY = @PK_ID_SUBASSEMBLY
                                                        AND PK_ID_PROCESS = @PK_ID_PROCESS
                                                        AND IS_SPEC_ITEM = 0
                                                        AND IS_ACTIVE = 1
                                                        AND PK_ID_HENKATEN IS NOT NULL 
                                                        AND PK_ID_HENKATEN <> 0
                                                        AND PK_ID_CHECKITEM = @PK_ID_CHECKITEM
                                                        AND PK_ID_CHEKITEM_GR_ABR_CON NOT IN (select PK_ID_CHEKITEM_GR_ABR_CON from TB_R_VEH_DEFECT_H where PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY  and DECLARATION_TYPE = 1 and IS_CLOSED = 0);
                                                END
                                                ELSE
                                                BEGIN
                                                    SELECT * 
                                                    FROM TB_R_CRITICAL_CHECKITEMS WITH (NOLOCK) 
                                                    WHERE 
                                                        PK_ID_VEHICLE = @PK_ID_VEHICLE
                                                        AND PK_ID_PROCESS = @PK_ID_PROCESS
                                                        AND IS_SPEC_ITEM = 0
                                                        AND IS_ACTIVE = 1
                                                        AND PK_ID_HENKATEN IS NOT NULL 
                                                        AND PK_ID_HENKATEN <> 0
                                                        AND PK_ID_CHECKITEM = @PK_ID_CHECKITEM
                                                        AND PK_ID_CHEKITEM_GR_ABR_CON NOT IN (select PK_ID_CHEKITEM_GR_ABR_CON from TB_R_VEH_DEFECT_H where PK_ID_VEHICLE = @PK_ID_VEHICLE  and DECLARATION_TYPE = 1 and IS_CLOSED = 0);
                                                END
                                                ";
                }
                sSkipParamValues = new List<string>();
                sSkipParamValues.Add(tmpVehicleDetails.PK_ID.ToString());
                sSkipParamValues.Add(tmpProcessDetails.PK_ID.ToString());
                sSkipParamValues.Add(ip.userId);
                sSkipParamValues.Add(ip.checkItemId.ToString());
                sSkipParamValues.Add(tmpSubAssembly.PK_ID.ToString());
                sSkipParamValues.Add(ip.isSubAssy ? "1" : "0");
                SqlQuerySkipDataTemplate = string.Format(SqlQuerySkipDataTemplate, sSkipParamValues.ToArray());
                rc = dbc.ExecuteSql(ref errorMessage, SqlQuerySkipDataTemplate, ref oDtSkipDetails);
                if (rc < 0)
                {
                    log.Error("Error - Executing: " + errorMessage);
                    op.returnValue = rc;
                    op.returnMessage = errorMessage;
                    return rc;
                }
                SqlQuerySkipDataTemplate = String.Empty;
                SkipQuerLists = new List<String>();
                foreach (DataRow row in oDtSkipDetails.Rows)
                {
                    var pkIdVehicle = row["PK_ID_VEHICLE"].ToString();
                    var pkIdProcess = row["PK_ID_PROCESS"].ToString();
                    var pkIdCheckItem = row["PK_ID_CHECKITEM"].ToString();
                    var pkIdCondition = row["PK_ID_ABNORMAL_CONDITION"].ToString();
                    var pkIdHenkaten = row["PK_ID_HENKATEN"].ToString();
                    var pkIdProblemSource = row["PK_ID_PROBLEM_SOURCE"].ToString();
                    var pkIdDivision = row["PK_ID_DIVISION"].ToString();
                    int declarationType = (int)Enumerators.VehicleInspection.DeclarationType.PendingCriteriaInspection;
                    int isClose = 0;



                    SqlQuerySkipDataTemplate = @"
DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
DECLARE @PK_ID_SUB_ASSY NUMERIC(18,0)
DECLARE @PK_ID_PROCESS NUMERIC(18,0)
DECLARE @PK_ID_CHECKITEM NUMERIC(18,0)
DECLARE @PK_ID_CONDITION NUMERIC(18,0)
DECLARE @PK_ID_DIVISION NUMERIC(18,0)
DECLARE @AREA_ID NUMERIC(18,0)
DECLARE @AREA_NAME NVARCHAR(100)
DECLARE @DECLARATION_TYPE NUMERIC(18,0)
DECLARE @IS_CLOSED NUMERIC(18,0)
DECLARE @DEFECT_SOURCE NUMERIC(18,0)
DECLARE @USER_DEPT NVARCHAR(100)
DECLARE @VEHICLE_INSPECTION_CHECK_ITEM NVARCHAR(100)
DECLARE @USER_ID NVARCHAR(50)
DECLARE @PROCESS_CODE NVARCHAR(50)
DECLARE @PK_ID_HENKATEN NUMERIC(18,0)
DECLARE @PK_ID_PROBLEM_SRC NUMERIC(18,0)
DECLARE @IS_SUB_ASSY BIT

SET @PK_ID_SUB_ASSY = {0}
SET @PK_ID_VEHICLE = {1}
SET @PK_ID_PROCESS = {2}
SET @DECLARATION_TYPE = {3}
SET @IS_CLOSED = {4}
SET @DEFECT_SOURCE = {5}
SET @USER_ID = '{6}'
SET @PROCESS_CODE = '{7}'
SET @PK_ID_DIVISION = {8}
SET @PK_ID_CHECKITEM = {9}
SET @PK_ID_CONDITION = {10}
SET @PK_ID_HENKATEN = {11}
SET @PK_ID_PROBLEM_SRC = {12}

-- Get whether line is subline
SELECT @IS_SUB_ASSY = LM.IS_SUBLINE
FROM TB_M_PROCESS_MASTER PM
JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
WHERE PM.PK_ID = @PK_ID_PROCESS

-- Get Area Info
SELECT 
    @AREA_ID = AREA.PK_ID,
    @AREA_NAME = AREA.AREA_NAME
FROM TB_M_INSP_CHECKITEM ITEM
JOIN TB_M_AREA_MASTER AREA ON ITEM.PK_ID_VEHICLE_AREA = AREA.PK_ID
WHERE ITEM.PK_ID = @PK_ID_CHECKITEM

-- Get Check Item Name
SELECT 
    @VEHICLE_INSPECTION_CHECK_ITEM = VEHICLE_INSPECTION_CHECK_ITEM
FROM TB_M_INSP_CHECKITEM
WHERE PK_ID = @PK_ID_CHECKITEM

-- Get User Dept
SELECT @USER_DEPT = UDM.USER_DEPARTMENT_NAME 
FROM TB_M_PROCESS_MASTER PM 
JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
JOIN TB_M_USER_DEPT_MASTER UDM ON UDM.PK_ID = LM.PK_ID_DEPT 
WHERE PM.PK_ID = @PK_ID_PROCESS

-- Insert if not exists
IF NOT EXISTS (
    SELECT 1
    FROM TB_R_VEH_DEFECT_H
    WHERE 
        (PK_ID_VEHICLE = CASE WHEN @IS_SUB_ASSY = 0 THEN @PK_ID_VEHICLE ELSE NULL END
         OR PK_ID_SUBASSEMBLY = CASE WHEN @IS_SUB_ASSY = 1 THEN @PK_ID_SUB_ASSY ELSE NULL END)
        AND PK_ID_PROCESS = @PK_ID_PROCESS
        AND PK_ID_CHECKITEM = @PK_ID_CHECKITEM
        AND DECLARATION_TYPE = @DECLARATION_TYPE
        AND IS_CLOSED = 0
)
BEGIN
    INSERT INTO TB_R_VEH_DEFECT_H(
        PK_ID_VEHICLE,
        PK_ID_SUBASSEMBLY,
        PK_ID_PROCESS,
        DECLARATION_TYPE,
        DEFECT_SOURCE,
        PK_ID_AREA,
        VEHICLE_AREA,
        INSPECTION_CHECK_ITEM,
        PROCESS_CD,
        IS_CLOSED,
        CREATED_BY,
        CREATED_DATE,
        IS_REOCCURED,
        INSPECTION_DEPT,
        PK_ID_DIVISION,
        PK_ID_CHECKITEM,
        VEHICLE_ENTRY,
        PK_ID_HENKATEN,
        PK_ID_PROBLEM_SRC
    )
    VALUES (
        CASE WHEN @IS_SUB_ASSY = 0 THEN @PK_ID_VEHICLE ELSE NULL END,
        CASE WHEN @IS_SUB_ASSY = 1 THEN @PK_ID_SUB_ASSY ELSE NULL END,
        @PK_ID_PROCESS,
        @DECLARATION_TYPE,
        @DEFECT_SOURCE,
        @AREA_ID,
        @AREA_NAME,
        @VEHICLE_INSPECTION_CHECK_ITEM,
        @PROCESS_CODE,
        @IS_CLOSED,
        @USER_ID,
        GETDATE(),
        0,
        @USER_DEPT,
        @PK_ID_DIVISION,
        @PK_ID_CHECKITEM,
        1,
        @PK_ID_HENKATEN,
        @PK_ID_PROBLEM_SRC
    )
END
";

                    sSkipParamValues = new List<String>();
                    sSkipParamValues.Add(tmpSubAssembly.PK_ID.ToString());
                    sSkipParamValues.Add(string.IsNullOrWhiteSpace(pkIdVehicle) || pkIdVehicle == "0" ? "NULL" : pkIdVehicle);
                    sSkipParamValues.Add(pkIdProcess);
                    sSkipParamValues.Add(declarationType.ToString());
                    sSkipParamValues.Add(isClose.ToString());
                    sSkipParamValues.Add(ip.defectSource.ToString());
                    sSkipParamValues.Add(ip.userId);
                    sSkipParamValues.Add(tmpProcessDetails.PROCESS_CODE);
                    sSkipParamValues.Add(pkIdDivision);
                    //sSkipParamValues.Add(pkIdReason.ToString());
                    sSkipParamValues.Add(pkIdCheckItem);
                    sSkipParamValues.Add(pkIdCondition);
                    sSkipParamValues.Add(pkIdHenkaten);
                    sSkipParamValues.Add(pkIdProblemSource);
                    SqlQuerySkipDataTemplate = string.Format(SqlQuerySkipDataTemplate, sSkipParamValues.ToArray());
                    SkipQuerLists.Add(SqlQuerySkipDataTemplate);
                }
                DataSet oDtSkipDetail = new DataSet();
                rc = dbc.ExecuteSql(ref errorMessage, SkipQuerLists, ref oDtSkipDetail);
                if (rc < 0)
                {
                    log.Error("Error - Executing: " + errorMessage);
                    op.returnValue = rc;
                    op.returnMessage = errorMessage;
                    return rc;
                }
                if (oDtSkipDetails != null && oDtSkipDetails.Rows.Count > 0)
                {


                    FirebaseNotificationService firebaseNotificationService = new FirebaseNotificationService();
                    string SqlFirebaseQuery = string.Empty;
                    SqlFirebaseQuery = @"DECLARE @PK_ID_PROCESS INT = {0};
                                    DECLARE @PK_ID_LINE INT = {1};

                                    DECLARE @PK_ID_GROUP INT = (
                                        SELECT TOP 1 PK_ID_GROUP
                                        FROM TB_M_PROCESS_GROUP_MAP WITH (NOLOCK)
                                        WHERE PK_ID_PROCESS = @PK_ID_PROCESS
                                          AND IS_ACTIVE = 1
                                    );

                                    SELECT DEVICE_TOKEN
                                    FROM TB_M_FIREBASE_TOKEN WITH (NOLOCK)
                                    WHERE 
                                        (
                                            PK_ID_PROCESS = @PK_ID_PROCESS
                                            OR PK_ID_LINE = @PK_ID_LINE
                                            OR PK_ID_GROUP = @PK_ID_GROUP
                                        )
                                        AND IS_ACTIVE = 1
                                        ;
                                    ";
                    sParamValues = new List<String>();
                    DataTable dataTable = new DataTable();
                    List<string> deviceTokens = new List<string>();
                    sParamValues.Add(tbmProcessDtls.PK_ID.ToString());
                    sParamValues.Add(tbmProcessDtls.PK_ID_LINE.ToString());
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
                            ip.deviceTokenS = deviceTokens;
                            ip.Process_Name = tmpProcessDetails.PROCESS_NAME;
                            ip.critical_Notification = true;
                        }
                    }
                }
        }

            if (ip.is_Inspection_Not_Managed && !ip.isPendingInspection)
            {
                sParamValues = new List<String>();
                string SqlInsertQuery = string.Empty;
                SqlInsertQuery = @"DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
                                                           DECLARE @PK_ID_SUBASSEMBLY NUMERIC(18,0)
                                                            DECLARE @PK_ID_PROCESS NUMERIC(18,0)  
										                    DECLARE @USER_DEPT VARCHAR(100)
                                                            DECLARE @USER_ID VARCHAR(50)
                                                            DECLARE @PROCESS_CODE VARCHAR(50)
                                                            DECLARE @ENTRY_COUNT NUMERIC(18,0)
										                    DECLARE @SL_NO NUMERIC(18,0)
                                                            DECLARE @PK_ID_DIVISION NUMERIC(18,0)
                                                            

                                                            SET @PK_ID_VEHICLE = {0}
                                                            SET @PK_ID_SUBASSEMBLY = {1}
                                                            SET @PK_ID_PROCESS = {2}
                                                            SET @USER_ID = '{3}'
                                                            SET @PROCESS_CODE = '{4}'
                                                            SET @ENTRY_COUNT = {5}
                                                            SET @PK_ID_DIVISION = {6}
                                                            

										                    SELECT @USER_DEPT = UDM.USER_DEPARTMENT_NAME FROM TB_M_PROCESS_MASTER PM 
										                    JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
										                    JOIN TB_M_USER_DEPT_MASTER UDM ON UDM.PK_ID = LM.PK_ID_DEPT WHERE PM.PK_ID = @PK_ID_PROCESS
										
                                                            IF EXISTS(SELECT 1 FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) WHERE (@PK_ID_VEHICLE IS NOT NULL AND PK_ID_VEHICLE = @PK_ID_VEHICLE) 
            OR (@PK_ID_SUBASSEMBLY IS NOT NULL AND PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY) AND PK_ID_PROCESS = @PK_ID_PROCESS AND 
                                                            (PK_ID_AREA IS NULL OR PK_ID_AREA = 0) AND DECLARATION_TYPE = 5 AND IS_REOCCURED = 0)
                                                                BEGIN
                                                                    UPDATE TB_R_VEH_DEFECT_H SET IS_REOCCURED = 1,IS_CLOSED = 1 WHERE (@PK_ID_VEHICLE IS NOT NULL AND PK_ID_VEHICLE = @PK_ID_VEHICLE) 
            OR (@PK_ID_SUBASSEMBLY IS NOT NULL AND PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY) AND PK_ID_PROCESS = @PK_ID_PROCESS AND 
                                                                (PK_ID_AREA IS NULL OR PK_ID_AREA = 0) AND DECLARATION_TYPE = 5 AND IS_REOCCURED = 0
                                                            END

                                                            INSERT INTO TB_R_VEH_DEFECT_H(PK_ID_VEHICLE,PK_ID_SUBASSEMBLY,PK_ID_PROCESS,DECLARATION_TYPE,DEFECT_SOURCE,PROCESS_CD,
                                                            IS_CLOSED,CREATED_BY,CREATED_DATE,VEHICLE_ENTRY,IS_REOCCURED,SL_NO,INSPECTION_DEPT,PK_ID_DIVISION
                                                            )
                                                            VALUES(@PK_ID_VEHICLE,@PK_ID_SUBASSEMBLY,@PK_ID_PROCESS,5,1,@PROCESS_CODE,0,@USER_ID,GETDATE(),@ENTRY_COUNT,0,@SL_NO,@USER_DEPT,@PK_ID_DIVISION)

										                    IF @PK_ID_VEHICLE IS NOT NULL
                                                            BEGIN
                                                                SELECT 
                                                                    DEFECT.PK_ID,
                                                                    VEH.VIN AS VIN
                                                                FROM 
                                                                    TB_R_VEH_DEFECT_H DEFECT
                                                                JOIN 
                                                                    TB_R_VEHICLE VEH ON DEFECT.PK_ID_VEHICLE = VEH.PK_ID
                                                                WHERE 
                                                                    DEFECT.PK_ID_VEHICLE = @PK_ID_VEHICLE
                                                            END
                                                            ELSE IF @PK_ID_SUBASSEMBLY IS NOT NULL
                                                            BEGIN
                                                                SELECT 
                                                                    DEFECT.PK_ID,
                                                                    SUB.SUB_ASSEMBLY_PART_NUMBER  AS VIN
                                                                FROM 
                                                                    TB_R_VEH_DEFECT_H DEFECT
                                                                JOIN 
                                                                    TB_R_SUBASSEMBLY SUB ON DEFECT.PK_ID_SUBASSEMBLY = SUB.PK_ID
                                                                WHERE 
                                                                    DEFECT.PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY
                                                            END";
                   var defects = ip.isSubAssy ? 
                    (tmpVehilceDefect.Where(x => x.PK_ID_SUBASSEMBLY == tmpSubAssembly.PK_ID && x.DECLARATION_TYPE == 5 && x.IS_CLOSED == false && x.PK_ID_PROCESS == tmpProcessDetails.PK_ID && x.PK_ID_AREA == 0)):
                    ( tmpVehilceDefect.Where(x => x.PK_ID_VEHICLE == tmpVehicleDetails.PK_ID && x.DECLARATION_TYPE == 5 && x.IS_CLOSED == false && x.PK_ID_PROCESS == tmpProcessDetails.PK_ID && x.PK_ID_AREA == 0));

              
                
                if (defects == null || defects.Count() == 0)
                {
                    sParamValues = new List<string>();
                    SqlQuery = string.Empty;
                    if (ip.isSubAssy)
                    {
                        sParamValues.Add(tmpSubAssembly.PK_ID_VEHICLE == 0 ? "NULL" : tmpSubAssembly.PK_ID_VEHICLE.ToString());
                        sParamValues.Add(tmpSubAssembly.PK_ID.ToString() ?? "NULL");
                    }
                    else
                    {
                        sParamValues.Add(tmpVehicleDetails.PK_ID == 0 ? "NULL" : tmpVehicleDetails.PK_ID.ToString());
                        sParamValues.Add( "NULL");
                    }

                    sParamValues.Add(tmpProcessDetails.PK_ID.ToString());
                    sParamValues.Add(ip.userId.ToString());
                    sParamValues.Add(tmpProcessDetails.PROCESS_CODE);
                    sParamValues.Add(tmpEntryCount.ENTRY_COUNT.ToString());
                    sParamValues.Add(ip.DivisionId.ToString());
                    SqlQuery = string.Format(SqlInsertQuery, sParamValues.ToArray());
                    rc = dbc.ExecuteSql(ref errorMessage, SqlQuery);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnValue = rc;
                        op.returnMessage = errorMessage;
                        return rc;
                    }



                }

            }

            #endregion

            #region Pending Area Auto close
            string PendingAreaClose = @"DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
                                        DECLARE @PK_ID_PROCESS NUMERIC(18,0)
                                        DECLARE @AREA_ID NUMERIC(18,0)
                                        DECLARE @PK_ID_LINE NUMERIC(18,0)
                                        DECLARE @USER_ID VARCHAR(50)
                                        DECLARE @PK_ID_SUBASSEMBLY NUMERIC(18,0)
                                        DECLARE @ISSUBASSY BIT
                                        DECLARE @PK_ID_DEFECT NUMERIC(18,0)

                                        SET @PK_ID_VEHICLE     = {0}
                                        SET @PK_ID_PROCESS     = {1}
                                        SET @AREA_ID           = {2}
                                        SET @PK_ID_LINE        = {3}
                                        SET @USER_ID           = '{4}'
                                        SET @PK_ID_SUBASSEMBLY = {5}
                                        SET @ISSUBASSY         = {6}

                                        -- Separate IF/ELSE based on @ISSUBASSY
                                        IF (@ISSUBASSY = 1)
                                        BEGIN
                                            IF EXISTS (
                                                SELECT PK_ID
                                                FROM TB_R_VEH_DEFECT_H WITH (NOLOCK)
                                                WHERE 
                                                    PK_ID_PROCESS = @PK_ID_PROCESS
                                                    AND PK_ID_AREA = @AREA_ID
                                                    AND DECLARATION_TYPE IN (5, 8)  -- Added declaration type 8
                                                    AND IS_CLOSED = 0
                                                    AND PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY
                                                    AND (@PK_ID_VEHICLE IS NULL OR PK_ID_VEHICLE = @PK_ID_VEHICLE)
                                            )
                                            BEGIN
                                                

                                                SET @PK_ID_DEFECT = (
                                                    SELECT TOP 1 PK_ID
                                                    FROM TB_R_VEH_DEFECT_H WITH (NOLOCK)
                                                    WHERE 
                                                        PK_ID_PROCESS = @PK_ID_PROCESS
                                                        AND PK_ID_AREA = @AREA_ID
                                                        AND DECLARATION_TYPE IN (5, 8)
                                                        AND IS_CLOSED = 0
                                                        AND PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY
                                                        AND (@PK_ID_VEHICLE IS NULL OR PK_ID_VEHICLE = @PK_ID_VEHICLE)
                                                )

                                                INSERT INTO TB_R_VEH_DEFECT_D
                                                    (PK_ID_VEH_DEFECT, PK_ID_LINE, REINSPECTION_DECISION, CREATED_BY, CREATED_DATE, UPDATE_BY, UPDATE_DATE)
                                                VALUES
                                                    (@PK_ID_DEFECT, @PK_ID_LINE, 'RE-INSPECTION COMPLETE', @USER_ID, GETDATE(), @USER_ID, GETDATE())

                                                UPDATE TB_R_VEH_DEFECT_H
                                                SET IS_CLOSED = 1,
                                                    UPDATE_BY = @USER_ID,
                                                    UPDATE_DATE = GETDATE()
                                                WHERE PK_ID = @PK_ID_DEFECT
                                            END
                                        END
                                        ELSE -- @ISSUBASSY = 0
                                        BEGIN
                                            IF EXISTS (
                                                SELECT PK_ID
                                                FROM TB_R_VEH_DEFECT_H WITH (NOLOCK)
                                                WHERE 
                                                    PK_ID_PROCESS = @PK_ID_PROCESS
                                                    AND PK_ID_AREA = @AREA_ID
                                                    AND DECLARATION_TYPE IN (5, 8)
                                                    AND IS_CLOSED = 0
                                                    AND PK_ID_VEHICLE = @PK_ID_VEHICLE
                                            )
                                            BEGIN
                                                

                                                SET @PK_ID_DEFECT = (
                                                    SELECT TOP 1 PK_ID
                                                    FROM TB_R_VEH_DEFECT_H WITH (NOLOCK)
                                                    WHERE 
                                                        PK_ID_PROCESS = @PK_ID_PROCESS
                                                        AND PK_ID_AREA = @AREA_ID
                                                        AND DECLARATION_TYPE IN (5, 8)
                                                        AND IS_CLOSED = 0
                                                        AND PK_ID_VEHICLE = @PK_ID_VEHICLE
                                                )

                                                INSERT INTO TB_R_VEH_DEFECT_D
                                                    (PK_ID_VEH_DEFECT, PK_ID_LINE, REINSPECTION_DECISION, CREATED_BY, CREATED_DATE, UPDATE_BY, UPDATE_DATE)
                                                VALUES
                                                    (@PK_ID_DEFECT, @PK_ID_LINE, 'RE-INSPECTION COMPLETE', @USER_ID, GETDATE(), @USER_ID, GETDATE())

                                                UPDATE TB_R_VEH_DEFECT_H
                                                SET IS_CLOSED = 1,
                                                    UPDATE_BY = @USER_ID,
                                                    UPDATE_DATE = GETDATE()
                                                WHERE PK_ID = @PK_ID_DEFECT
                                            END
                                        END
                                        ";


            tmpVehilceDefect = new List<TB_R_VEH_DEFECT_H>();

            if (ip.isPendingInspection)
            {
                decimal areaId = 0;

                // Check areaInspectionDetails first
                if (ip.areaInspectionDetails != null && ip.areaInspectionDetails.Count > 0)
                {
                    areaId = ip.areaInspectionDetails[0].areaId; // Get the areaId from the first item
                }
                // If areaInspectionDetails is null or has no valid value, check ip.areaId
                else if (ip.areaId > 0 && ip.checkItemId == 0)
                {
                    areaId = ip.areaId;
                }
                if (ip.isSubAssy)
                {
                    // Update whereCondition to include areaId if it is valid
                    whereCondition = " WHERE PK_ID_SUBASSEMBLY  = " + tmpSubAssembly.PK_ID +
                                 " AND DECLARATION_TYPE IN(5) " +
                                 " AND PK_ID_PROCESS = " + tmpProcessDetails.PK_ID +
                                 " AND IS_CLOSED = 0" +
                                 " AND PK_ID_AREA = " + areaId ;

                }
                else
                {
                    whereCondition = " WHERE PK_ID_VEHICLE = " + tmpVehicleDetails.PK_ID +
                                 " AND DECLARATION_TYPE IN(5) " +
                                 " AND PK_ID_PROCESS = " + tmpProcessDetails.PK_ID +
                                 " AND IS_CLOSED = 0" +
                                 " AND PK_ID_AREA = " + areaId ;
                }
                // Include PK_ID_AREA if areaId is valid
            }
            else
            {
                if (ip.isSubAssy)
                {
                    // Update whereCondition to include areaId if it is valid
                    whereCondition = " WHERE PK_ID_SUBASSEMBLY  = " + tmpSubAssembly.PK_ID + " AND DECLARATION_TYPE IN(5) AND PK_ID_PROCESS = " + tmpProcessDetails.PK_ID + " AND IS_CLOSED = 0";


                }
                else
                {
                    whereCondition = " WHERE PK_ID_VEHICLE = " + tmpVehicleDetails.PK_ID + " AND DECLARATION_TYPE IN(5) AND PK_ID_PROCESS = " + tmpProcessDetails.PK_ID + " AND IS_CLOSED = 0";
                }
            }
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehilceDefect);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            foreach (TB_R_VEH_DEFECT_H ocheckItem in tmpVehilceDefect)
            {
                if (!PendingAreas.Contains(Convert.ToInt32(ocheckItem.PK_ID_AREA)))
                {
                    sParamValues = new List<string>();
                    if (ip.isSubAssy)
                    {
                        // Set parameter value directly as NULL if PK_ID_VEHICLE is 0
                        sParamValues.Add(tmpSubAssembly.PK_ID_VEHICLE == 0 ? "NULL" : tmpSubAssembly.PK_ID_VEHICLE.ToString());
                    }
                    else
                    {
                        sParamValues.Add(tmpVehicleDetails.PK_ID.ToString());
                    }
                    sParamValues.Add(tmpProcessDetails.PK_ID.ToString());
                    sParamValues.Add(ocheckItem.PK_ID_AREA.ToString());
                    sParamValues.Add(tmpProcessDetails.PK_ID_LINE.ToString());
                    sParamValues.Add(ip.userId);
                    sParamValues.Add(tmpSubAssembly.PK_ID.ToString());
                   sParamValues.Add(ip.isSubAssy ? "1" : "0");
                    string query = string.Format(PendingAreaClose, sParamValues.ToArray());

                    rc = dbc.ExecuteSql(ref errorMessage, query);
                }
            }
            #endregion


            #region Pending CheckItem Auto Close
            if (!ip.isSkipInspection)
            {


                string PendingCheckItemClose = @"
DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
DECLARE @PK_ID_PROCESS NUMERIC(18,0)
DECLARE @PK_ID_PROBLEM_SRC NUMERIC(18,0)
DECLARE @PK_ID_CHECKITEM NUMERIC(18,0)
DECLARE @PK_ID_LINE NUMERIC(18,0)
DECLARE @USER_ID VARCHAR(50)
DECLARE @PK_ID_SUBASSEMBLY NUMERIC(18,0)
DECLARE @ISSUBASSY BIT

SET @PK_ID_VEHICLE = {0}
SET @PK_ID_PROCESS = {1}
SET @PK_ID_PROBLEM_SRC = {2}
SET @PK_ID_CHECKITEM = {3}
SET @PK_ID_LINE = {4}
SET @USER_ID = '{5}'
SET @PK_ID_SUBASSEMBLY = {6}
SET @ISSUBASSY = {7}

IF EXISTS (
    SELECT PK_ID
    FROM TB_R_VEH_DEFECT_H WITH (NOLOCK)
    WHERE 
        PK_ID_PROCESS = @PK_ID_PROCESS
        AND DECLARATION_TYPE = 8
        AND IS_CLOSED = 0
         AND (
            (@ISSUBASSY = 1 AND PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY 
                AND (@PK_ID_VEHICLE IS NULL OR PK_ID_VEHICLE = @PK_ID_VEHICLE))
            OR (@ISSUBASSY = 0 AND PK_ID_VEHICLE = @PK_ID_VEHICLE)
        )
        AND (
            (@PK_ID_PROBLEM_SRC IS NULL AND PK_ID_PROBLEM_SRC IS NULL)
            OR (PK_ID_PROBLEM_SRC = @PK_ID_PROBLEM_SRC)
        )
        AND (PK_ID_CHECKITEM = @PK_ID_CHECKITEM)
)
BEGIN
    DECLARE @PK_ID_DEFECT NUMERIC(18,0)

    SET @PK_ID_DEFECT = (
        SELECT TOP 1 PK_ID
        FROM TB_R_VEH_DEFECT_H WITH (NOLOCK)
        WHERE 
            PK_ID_PROCESS = @PK_ID_PROCESS
            AND DECLARATION_TYPE = 8
            AND IS_CLOSED = 0
             AND (
            (@ISSUBASSY = 1 AND PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY 
                AND (@PK_ID_VEHICLE IS NULL OR PK_ID_VEHICLE = @PK_ID_VEHICLE))
            OR (@ISSUBASSY = 0 AND PK_ID_VEHICLE = @PK_ID_VEHICLE)
        )
        AND (
            (@PK_ID_PROBLEM_SRC IS NULL AND PK_ID_PROBLEM_SRC IS NULL)
            OR (PK_ID_PROBLEM_SRC = @PK_ID_PROBLEM_SRC)
        )
        AND (PK_ID_CHECKITEM = @PK_ID_CHECKITEM)
    )

    INSERT INTO TB_R_VEH_DEFECT_D(PK_ID_VEH_DEFECT, PK_ID_LINE, REINSPECTION_DECISION, CREATED_BY, CREATED_DATE,UPDATE_BY,UPDATE_DATE)
    VALUES (@PK_ID_DEFECT, @PK_ID_LINE, 'RE-INSPECTION COMPLETE', @USER_ID, GETDATE(),@USER_ID,GETDATE())

    UPDATE TB_R_VEH_DEFECT_H 
    SET IS_CLOSED = 1, UPDATE_BY = @USER_ID, UPDATE_DATE = GETDATE() 
    WHERE PK_ID = @PK_ID_DEFECT
    
      UPDATE TB_R_CRITICAL_CHECKITEMS
    SET IS_PENDING_DECLARED = 0
    WHERE 
        PK_ID_VEHICLE = @PK_ID_VEHICLE AND 
        PK_ID_PROCESS = @PK_ID_PROCESS AND 
        PK_ID_CHECKITEM = @PK_ID_CHECKITEM
END";

                tmpVehilceDefect = new List<TB_R_VEH_DEFECT_H>();

                if (ip.isPendingInspection)
                {
                    decimal checkitemId = ip.checkItemId > 0 ? ip.checkItemId : 0;
                    decimal prblmsrcId = ip.prblmSrcId > 0 ? ip.prblmSrcId : 0;

                    if (ip.isSubAssy)
                    {
                        whereCondition = " WHERE PK_ID_SUBASSEMBLY = " + tmpSubAssembly.PK_ID +
                                         " AND DECLARATION_TYPE IN(8) " +
                                         " AND PK_ID_PROCESS = " + tmpProcessDetails.PK_ID +
                                         " AND IS_CLOSED = 0" +
                                         (prblmsrcId > 0 ? " AND PK_ID_PROBLEM_SRC = " + prblmsrcId : "") +
                                         (checkitemId > 0 ? " AND PK_ID_CHECKITEM = " + checkitemId : "");
                    }
                    else
                    {
                        whereCondition = " WHERE PK_ID_VEHICLE = " + tmpVehicleDetails.PK_ID +
                                         " AND DECLARATION_TYPE IN(8) " +
                                         " AND PK_ID_PROCESS = " + tmpProcessDetails.PK_ID +
                                         " AND IS_CLOSED = 0" +
                                         (prblmsrcId > 0 ? " AND PK_ID_PROBLEM_SRC = " + prblmsrcId : "") +
                                         (checkitemId > 0 ? " AND PK_ID_CHECKITEM = " + checkitemId : "");
                    }
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehilceDefect);
                    if (rc < 0)
                    {
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    foreach (TB_R_VEH_DEFECT_H ocheckItem in tmpVehilceDefect)
                    {
                        sParamValues = new List<string>();
                        if (ip.isSubAssy)
                        {
                            sParamValues.Add(tmpSubAssembly.PK_ID_VEHICLE == 0 ? "NULL" : tmpSubAssembly.PK_ID_VEHICLE.ToString());
                        }
                        else
                        {
                            sParamValues.Add(tmpVehicleDetails.PK_ID.ToString());
                        }
                        sParamValues.Add(tmpProcessDetails.PK_ID.ToString());
                        sParamValues.Add(prblmsrcId > 0 ? prblmsrcId.ToString() : "NULL");
                        sParamValues.Add(checkitemId > 0 ? checkitemId.ToString() : "NULL");
                        sParamValues.Add(tmpProcessDetails.PK_ID_LINE.ToString());
                        sParamValues.Add(ip.userId);
                        sParamValues.Add(tmpSubAssembly.PK_ID.ToString());
                        sParamValues.Add(ip.isSubAssy ? "1" : "0");

                        string query = string.Format(PendingCheckItemClose, sParamValues.ToArray());
                        rc = dbc.ExecuteSql(ref errorMessage, query);
                    }
                }
            }
            #endregion





            #region Pending Spec Auto close
            string PendingSpecClose = @"DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
                                        DECLARE @PK_ID_PROCESS NUMERIC(18,0)
                                        DECLARE @SPEC_CHECK_ITEM_MAP_ID NUMERIC(18,0)
                                        DECLARE @PK_ID_LINE NUMERIC(18,0)
                                        DECLARE @USER_ID VARCHAR(50)
                                        DECLARE @PK_ID_SUBASSEMBLY NUMERIC(18,0)
                                        DECLARE @ISSUBASSY BIT
                                        DECLARE @PK_ID_DEFECT NUMERIC(18,0)

                                        SET @PK_ID_VEHICLE        = {0}
                                        SET @PK_ID_PROCESS        = {1}
                                        SET @SPEC_CHECK_ITEM_MAP_ID = {2}
                                        SET @PK_ID_LINE           = {3}
                                        SET @USER_ID              = '{4}'
                                        SET @PK_ID_SUBASSEMBLY    = {5}
                                        SET @ISSUBASSY            = {6}

                                        -- Check for Subassembly case
                                        IF (@ISSUBASSY = 1)
                                        BEGIN
                                            IF EXISTS (
                                                SELECT PK_ID 
                                                FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) 
                                                WHERE 
                                                    PK_ID_PROCESS = @PK_ID_PROCESS 
                                                    AND PK_ID_SPEC_CHECK_ITEM_MAP = @SPEC_CHECK_ITEM_MAP_ID 
                                                    AND DECLARATION_TYPE = 6 
                                                    AND IS_CLOSED = 0
                                                    AND PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY
                                                    AND (PK_ID_VEHICLE IS NULL OR PK_ID_VEHICLE = @PK_ID_VEHICLE)
                                            )
                                            BEGIN
                                               

                                                SET @PK_ID_DEFECT = (
                                                    SELECT TOP 1 PK_ID 
                                                    FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) 
                                                    WHERE 
                                                        PK_ID_PROCESS = @PK_ID_PROCESS 
                                                        AND PK_ID_SPEC_CHECK_ITEM_MAP = @SPEC_CHECK_ITEM_MAP_ID 
                                                        AND DECLARATION_TYPE = 6 
                                                        AND IS_CLOSED = 0
                                                        AND PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY
                                                        AND (PK_ID_VEHICLE IS NULL OR PK_ID_VEHICLE = @PK_ID_VEHICLE)
                                                )

                                                INSERT INTO TB_R_VEH_DEFECT_D
                                                    (PK_ID_VEH_DEFECT, PK_ID_LINE, REINSPECTION_DECISION, CREATED_BY, CREATED_DATE, UPDATE_BY, UPDATE_DATE)
                                                VALUES
                                                    (@PK_ID_DEFECT, @PK_ID_LINE, 'RE-INSPECTION COMPLETE', @USER_ID, GETDATE(), @USER_ID, GETDATE())

                                                UPDATE TB_R_VEH_DEFECT_H
                                                SET 
                                                    IS_CLOSED   = 1,
                                                    UPDATE_BY   = @USER_ID,
                                                    UPDATE_DATE = GETDATE()
                                                WHERE PK_ID = @PK_ID_DEFECT
                                            END
                                        END
                                        ELSE 
                                        BEGIN
                                            IF EXISTS (
                                                SELECT PK_ID 
                                                FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) 
                                                WHERE 
                                                    PK_ID_PROCESS = @PK_ID_PROCESS 
                                                    AND PK_ID_SPEC_CHECK_ITEM_MAP = @SPEC_CHECK_ITEM_MAP_ID 
                                                    AND DECLARATION_TYPE = 6 
                                                    AND IS_CLOSED = 0
                                                    AND PK_ID_VEHICLE = @PK_ID_VEHICLE
                                            )
                                            BEGIN

                                                SET @PK_ID_DEFECT = (
                                                    SELECT TOP 1 PK_ID 
                                                    FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) 
                                                    WHERE 
                                                        PK_ID_PROCESS = @PK_ID_PROCESS 
                                                        AND PK_ID_SPEC_CHECK_ITEM_MAP = @SPEC_CHECK_ITEM_MAP_ID 
                                                        AND DECLARATION_TYPE = 6 
                                                        AND IS_CLOSED = 0
                                                        AND PK_ID_VEHICLE = @PK_ID_VEHICLE
                                                )

                                                INSERT INTO TB_R_VEH_DEFECT_D
                                                    (PK_ID_VEH_DEFECT, PK_ID_LINE, REINSPECTION_DECISION, CREATED_BY, CREATED_DATE, UPDATE_BY, UPDATE_DATE)
                                                VALUES
                                                    (@PK_ID_DEFECT, @PK_ID_LINE, 'RE-INSPECTION COMPLETE', @USER_ID, GETDATE(), @USER_ID, GETDATE())

                                                UPDATE TB_R_VEH_DEFECT_H
                                                SET 
                                                    IS_CLOSED   = 1,
                                                    UPDATE_BY   = @USER_ID,
                                                    UPDATE_DATE = GETDATE()
                                                WHERE PK_ID = @PK_ID_DEFECT
                                            END
                                        END
                                        ";

            tmpVehilceDefect = new List<TB_R_VEH_DEFECT_H>();

            if (ip.isPendingInspection)
            {
                decimal specCheckItemMapId = 0;

                // Check specInspectionDetails first, then check pendingSpecInspectionDetails if needed
                if (ip.specInspectionDetails != null && ip.specInspectionDetails.Count > 0)
                {
                    specCheckItemMapId = ip.specInspectionDetails[0].specCheckItemMapId;
                }
                else if (ip.pendingSpecInspectionDetails != null && ip.pendingSpecInspectionDetails.Count > 0)
                {
                    specCheckItemMapId = ip.pendingSpecInspectionDetails[0].specId;
                }
                else if (ip.specCheckItemMapId > 0)
                {
                    specCheckItemMapId = ip.specCheckItemMapId;
                }
             
                    if (ip.isSubAssy)
                    {
                        whereCondition = " WHERE PK_ID_SUBASSEMBLY = " + tmpSubAssembly.PK_ID +
     " AND DECLARATION_TYPE IN(6)" +
     " AND PK_ID_PROCESS = " + tmpProcessDetails.PK_ID +
     " AND IS_CLOSED = 0" +
     " AND PK_ID_SPEC_CHECK_ITEM_MAP = " + specCheckItemMapId;

                    }
                    // Add the condition in whereClause
                    else
                    {
                        whereCondition = " WHERE PK_ID_VEHICLE = " + tmpVehicleDetails.PK_ID +
                                    " AND DECLARATION_TYPE IN(6)" +
                                    " AND PK_ID_PROCESS = " + tmpProcessDetails.PK_ID +
                                    " AND IS_CLOSED = 0" +
" AND PK_ID_SPEC_CHECK_ITEM_MAP = " + specCheckItemMapId;
                    }
                

            }
            else
            {
                if (ip.isSubAssy)
                {
                    whereCondition = " WHERE PK_ID_SUBASSEMBLY = " + tmpSubAssembly.PK_ID + " AND DECLARATION_TYPE IN(6) AND PK_ID_PROCESS = " + tmpProcessDetails.PK_ID + " AND IS_CLOSED = 0";

                }
                else
                {
                    whereCondition = " WHERE PK_ID_VEHICLE = " + tmpVehicleDetails.PK_ID + " AND DECLARATION_TYPE IN(6) AND PK_ID_PROCESS = " + tmpProcessDetails.PK_ID + " AND IS_CLOSED = 0";

                }

            }
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehilceDefect);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if (ip.defectSource == (int)Enumerators.VehicleInspection.DefectSource.WebDeclared && ip.specInspectionDetails != null && ip.specInspectionDetails.Count > 0)
            {
                List<int> specIds = new List<int>();
                foreach (SpecificationDetails specDtls in ip.specInspectionDetails)
                {
                    specIds.Add(specDtls.specCheckItemMapId);
                }
                foreach (TB_R_VEH_DEFECT_H ospecItem in tmpVehilceDefect)
                {
                    if (specIds.Contains(Convert.ToInt32(ospecItem.PK_ID_SPEC_CHECK_ITEM_MAP)))
                    {
                        sParamValues = new List<string>();
                        if (ip.isSubAssy)
                        {
                            // Set parameter value directly as NULL if PK_ID_VEHICLE is 0
                            sParamValues.Add(tmpSubAssembly.PK_ID_VEHICLE == 0 ? "NULL" : tmpSubAssembly.PK_ID_VEHICLE.ToString());
                        }
                        else
                        {
                            sParamValues.Add(tmpVehicleDetails.PK_ID.ToString());
                        }
                        sParamValues.Add(tmpProcessDetails.PK_ID.ToString());
                        sParamValues.Add(ospecItem.PK_ID_SPEC_CHECK_ITEM_MAP.ToString());
                        sParamValues.Add(tmpProcessDetails.PK_ID_LINE.ToString());
                        sParamValues.Add(ip.userId);
                        sParamValues.Add(tmpSubAssembly.PK_ID.ToString());
                       sParamValues.Add(ip.isSubAssy ? "1" : "0");
                        string query = string.Format(PendingSpecClose, sParamValues.ToArray());

                        rc = dbc.ExecuteSql(ref errorMessage, query);
                    }
                }
            }
            else
            {
                foreach (TB_R_VEH_DEFECT_H ospecItem in tmpVehilceDefect)
                {
                    if (!PendingSpecs.Contains(Convert.ToInt32(ospecItem.PK_ID_SPEC_CHECK_ITEM_MAP)))
                    {
                        sParamValues = new List<string>();
                        if (ip.isSubAssy)
                        {
                            // Set parameter value directly as NULL if PK_ID_VEHICLE is 0
                            sParamValues.Add(tmpSubAssembly.PK_ID_VEHICLE == 0 ? "NULL" : tmpSubAssembly.PK_ID_VEHICLE.ToString());
                        }
                        else
                        {
                            sParamValues.Add(tmpVehicleDetails.PK_ID.ToString());
                        }
                        sParamValues.Add(tmpProcessDetails.PK_ID.ToString());
                        sParamValues.Add(ospecItem.PK_ID_SPEC_CHECK_ITEM_MAP.ToString());
                        sParamValues.Add(tmpProcessDetails.PK_ID_LINE.ToString());
                        sParamValues.Add(ip.userId);
                        sParamValues.Add(tmpSubAssembly.PK_ID.ToString());
                       sParamValues.Add(ip.isSubAssy ? "1" : "0");
                        string query = string.Format(PendingSpecClose, sParamValues.ToArray());

                        rc = dbc.ExecuteSql(ref errorMessage, query);
                    }
                }
            }
            #endregion

            #region Pending Process Auto close
            string PendingProcessClose = @"DECLARE @PK_ID_VEHICLE         NUMERIC(18,0);
                                            DECLARE @PK_ID_PROCESS         NUMERIC(18,0);
                                            DECLARE @SPEC_CHECK_ITEM_MAP_ID NUMERIC(18,0);
                                            DECLARE @PK_ID_LINE            NUMERIC(18,0);
                                            DECLARE @USER_ID               VARCHAR(50);
                                            DECLARE @PK_ID_SUBASSEMBLY     NUMERIC(18,0);
                                            DECLARE @ISSUBASSY             BIT;
                                            DECLARE @PK_ID_DEFECT NUMERIC(18,0);

                                            SET @PK_ID_VEHICLE     = {0};
                                            SET @PK_ID_PROCESS     = {1};
                                            SET @PK_ID_LINE        = {2};
                                            SET @USER_ID           = '{3}';
                                            SET @PK_ID_SUBASSEMBLY = {4};
                                            SET @ISSUBASSY         = {5};

                                            IF (@ISSUBASSY = 1)  
                                            BEGIN
                                                IF EXISTS (
                                                    SELECT 1
                                                    FROM TB_R_VEH_DEFECT_H WITH (NOLOCK)
                                                    WHERE PK_ID_PROCESS = @PK_ID_PROCESS
                                                      AND PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY
                                                      AND (PK_ID_VEHICLE IS NULL OR PK_ID_VEHICLE = @PK_ID_VEHICLE)
                                                      AND (
                                                            (ISNULL(PK_ID_AREA, 0) = 0 AND DECLARATION_TYPE = 5)
                                                         OR (ISNULL(PK_ID_SPEC_CHECK_ITEM_MAP, 0) = 0 AND DECLARATION_TYPE = 6)
                                                      )
                                                      AND IS_CLOSED = 0
                                                )
                                                BEGIN
                                                    

                                                    SET @PK_ID_DEFECT = (
                                                        SELECT TOP 1 PK_ID
                                                        FROM TB_R_VEH_DEFECT_H WITH (NOLOCK)
                                                        WHERE PK_ID_PROCESS = @PK_ID_PROCESS
                                                          AND PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY
                                                          AND (PK_ID_VEHICLE IS NULL OR PK_ID_VEHICLE = @PK_ID_VEHICLE)
                                                          AND (
                                                                (ISNULL(PK_ID_AREA, 0) = 0 AND DECLARATION_TYPE = 5)
                                                             OR (ISNULL(PK_ID_SPEC_CHECK_ITEM_MAP, 0) = 0 AND DECLARATION_TYPE = 6)
                                                          )
                                                          AND IS_CLOSED = 0
                                                    );

                                                    INSERT INTO TB_R_VEH_DEFECT_D
                                                    (
                                                        PK_ID_VEH_DEFECT,
                                                        PK_ID_LINE,
                                                        REINSPECTION_DECISION,
                                                        CREATED_BY,
                                                        CREATED_DATE,
                                                        UPDATE_BY,
                                                        UPDATE_DATE
                                                    )
                                                    VALUES
                                                    (
                                                        @PK_ID_DEFECT,
                                                        @PK_ID_LINE,
                                                        'RE-INSPECTION COMPLETE',
                                                        @USER_ID,
                                                        GETDATE(),
                                                        @USER_ID,
                                                        GETDATE()
                                                    );

                                                    UPDATE TB_R_VEH_DEFECT_H
                                                    SET IS_CLOSED   = 1,
                                                        UPDATE_BY   = @USER_ID,
                                                        UPDATE_DATE = GETDATE(),
                                                        PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY
                                                    WHERE PK_ID = @PK_ID_DEFECT;
                                                END
                                            END
                                            ELSE   
                                            BEGIN
                                                IF EXISTS (
                                                    SELECT 1
                                                    FROM TB_R_VEH_DEFECT_H WITH (NOLOCK)
                                                    WHERE PK_ID_PROCESS = @PK_ID_PROCESS
                                                      AND PK_ID_VEHICLE = @PK_ID_VEHICLE
                                                      AND (
                                                            (ISNULL(PK_ID_AREA, 0) = 0 AND DECLARATION_TYPE = 5)
                                                         OR (ISNULL(PK_ID_SPEC_CHECK_ITEM_MAP, 0) = 0 AND DECLARATION_TYPE = 6)
                                                      )
                                                      AND IS_CLOSED = 0
                                                )
                                                BEGIN
                                                   

                                                    SET @PK_ID_DEFECT = (
                                                        SELECT TOP 1 PK_ID
                                                        FROM TB_R_VEH_DEFECT_H WITH (NOLOCK)
                                                        WHERE PK_ID_PROCESS = @PK_ID_PROCESS
                                                          AND PK_ID_VEHICLE = @PK_ID_VEHICLE
                                                          AND (
                                                                (ISNULL(PK_ID_AREA, 0) = 0 AND DECLARATION_TYPE = 5)
                                                             OR (ISNULL(PK_ID_SPEC_CHECK_ITEM_MAP, 0) = 0 AND DECLARATION_TYPE = 6)
                                                          )
                                                          AND IS_CLOSED = 0
                                                    );

                                                    INSERT INTO TB_R_VEH_DEFECT_D
                                                    (
                                                        PK_ID_VEH_DEFECT,
                                                        PK_ID_LINE,
                                                        REINSPECTION_DECISION,
                                                        CREATED_BY,
                                                        CREATED_DATE,
                                                        UPDATE_BY,
                                                        UPDATE_DATE
                                                    )
                                                    VALUES
                                                    (
                                                        @PK_ID_DEFECT,
                                                        @PK_ID_LINE,
                                                        'RE-INSPECTION COMPLETE',
                                                        @USER_ID,
                                                        GETDATE(),
                                                        @USER_ID,
                                                        GETDATE()
                                                    );

                                                    UPDATE TB_R_VEH_DEFECT_H
                                                    SET IS_CLOSED   = 1,
                                                        UPDATE_BY   = @USER_ID,
                                                        UPDATE_DATE = GETDATE()
                                                    WHERE PK_ID = @PK_ID_DEFECT;
                                                END
                                            END;
                                             ";

            sParamValues = new List<string>();
            if (ip.isSubAssy)
            {
                // Set parameter value directly as NULL if PK_ID_VEHICLE is 0
                sParamValues.Add(tmpSubAssembly.PK_ID_VEHICLE == 0 ? "NULL" : tmpSubAssembly.PK_ID_VEHICLE.ToString());
            }
            else
            {
                sParamValues.Add(tmpVehicleDetails.PK_ID.ToString());
            }
            sParamValues.Add(tmpProcessDetails.PK_ID.ToString());
            sParamValues.Add(tmpProcessDetails.PK_ID_LINE.ToString());
            sParamValues.Add(ip.userId);
            sParamValues.Add(tmpSubAssembly.PK_ID.ToString());
           sParamValues.Add(ip.isSubAssy ? "1" : "0");
            string processquery = string.Format(PendingProcessClose, sParamValues.ToArray());

            rc = dbc.ExecuteSql(ref errorMessage, processquery);
            #endregion
            if (!ip.IsDeclaredDefectsFromShop && !ip.IsMobileSyncPending)
            {
                string ScanHistoryUpdtQuer = "UPDATE TB_R_VEH_PR_SCAN_HIST SET ACTION_INITIATED = 1 WHERE PK_ID = " + ip.scanHistoryId;

                rc = dbc.ExecuteSql(ref errorMessage, ScanHistoryUpdtQuer);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnValue = rc;
                    op.returnMessage = errorMessage;
                    return rc;
                }
            }


            if ((ip.defectSource == (int)Enumerators.VehicleInspection.DefectSource.WebDeclared && string.IsNullOrEmpty(ip.Inspection_Decision)) ||
    (ip.isPendingInspection && ip.defectSource != (int)Enumerators.VehicleInspection.DefectSource.WebDeclared))

            {
                int newScanHistoryId = 0;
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
                                            VALUES(@PK_ID_VEHICLE,@PK_ID_PROCESS,GETDATE(),@USER_ID,@ENTRY_COUNT + 1,@LINE_CODE,@PK_ID_LINE,1,@PK_ID_DIVISION,@PK_ID_SUBASSEMBLY,@SCAN_TYPE)
                                            SELECT SCOPE_IDENTITY() AS NEW_SCANHISTORY_ID;";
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
                sParam.Add(ip.qHoldInspectionDetails.Count > 0 ? tmpProcessDetails1.Rows[0]["PK_ID"].ToString() : tmpProcessDetails.PK_ID.ToString());
                sParam.Add(ip.userId);
                sParam.Add(tmpEntryCount.ENTRY_COUNT.ToString());
                sParam.Add(ip.qHoldInspectionDetails.Count > 0
                ? tmpLineDetails.Rows[0]["LINE_CODE"].ToString()
                : ip.lineCode);

                sParam.Add(ip.qHoldInspectionDetails.Count > 0
                ? tmpLineDetails.Rows[0]["PK_ID"].ToString()
                : tmpProcessDetails.PK_ID_LINE.ToString());
                sParam.Add(divid.ToString());
                sParam.Add(tmpSubAssembly.PK_ID.ToString());
                if (ip.defectSource == (int)Enumerators.VehicleInspection.DefectSource.WebDeclared)
                    sParam.Add("WEB");
                else
                    sParam.Add("MOBILE");
                scanHistoryEntry = string.Format(scanHistoryEntry, sParam.ToArray());

                rc = dbc.ExecuteSql(ref errorMessage, scanHistoryEntry, ref tmpisTable);

                if (rc < 0)
                {
                    op.returnValue = -2;
                    op.returnMessage = errorMessage;
                    return rc;
                }

                if (tmpisTable.Rows != null && tmpisTable.Rows.Count > 0)
                {
                    foreach (DataRow row in tmpisTable.Rows)
                    {
                         newScanHistoryId = row["NEW_SCANHISTORY_ID"] != DBNull.Value ? Convert.ToInt32(row["NEW_SCANHISTORY_ID"]) : 0;
                    }
                }
                
                #region Update Applicable schedule ID

                if (ip.defectSource == (int)Enumerators.VehicleInspection.DefectSource.WebDeclared)
                {
                    DataTable scheduleData = new DataTable();
                    int processID = ip.qHoldInspectionDetails.Count > 0 ? Convert.ToInt32(tmpProcessDetails1.Rows[0]["PK_ID"]) : Convert.ToInt32(tmpProcessDetails.PK_ID);
                    string scantype = ip.DivisionId == ip.QIdivisionId ? "LINE END" : "WEB";
                    string query = @"  DECLARE @APPLICABLE_SCHEDULE_ID INT
                                DECLARE @PK_ID_VEHICLE INT = " + tmpVehicleDetails.PK_ID + @"
                                DECLARE @PK_ID_PROCESS INT =" + processID + @"
                                DECLARE @IMPLEMENTED_DATETIME DATETIME
                                DECLARE @SCANNED_DATETIME DATETIME = GETDATE()
                                DECLARE @MODELID INT
                                DECLARE @IMPLEMENT_TIME TIME
                                DECLARE @IMPLEMENTVEHICLE INT
                                DECLARE @VEHICLESCANNEDTIME DATETIME
                                DECLARE @CREATED_BY VARCHAR(20)='" + ip.userId + @"'
                                DECLARE @SCANTYPE VARCHAR(50) = '" + scantype + @"'
                                SELECT TOP 1 @APPLICABLE_SCHEDULE_ID = APPLICABLE_SCHEDULE_ID, @VEHICLESCANNEDTIME = SCANNED_DATE FROM TB_R_VEH_PR_SCAN_HIST WITH (NOLOCK)
                                WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS AND ISNULL(APPLICABLE_SCHEDULE_ID,0) <> 0; -- APPLICABLE_SCHEDULE_ID IS NOT NULL AND APPLICABLE_SCHEDULE_ID <>0;
								DECLARE @PLANTCODE VARCHAR(30)
								DECLARE @PK_ID_DIVISION NUMERIC(18,0)
								SELECT @PLANTCODE=PLANT_CD FROM TB_M_PLANT_MASTER WHERE PK_ID IN (SELECT PK_ID_PLANT FROM TB_M_SCHEDULE WHERE PK_ID=@APPLICABLE_SCHEDULE_ID)

                                IF ISNULL(@APPLICABLE_SCHEDULE_ID,0) <> 0 
                                BEGIN
                                    SELECT TOP 1 @IMPLEMENTED_DATETIME = CAST(CAST(SCHEDULE_IMPLIMENT_DATE AS DATETIME) + CAST(ISNULL(SCHEDULE_IMPLIMENT_TIME, '00:00:00') AS DATETIME)AS DATETIME),
                                    @IMPLEMENT_TIME = SCHEDULE_IMPLIMENT_TIME,@IMPLEMENTVEHICLE = PK_ID_VEHICLE,@MODELID=PK_ID_MODEL,@PK_ID_DIVISION=PK_ID_DIVISION FROM TB_M_SCHEDULE  WITH (NOLOCK)
                                    WHERE PK_ID = @APPLICABLE_SCHEDULE_ID AND PK_ID_PROCESS = @PK_ID_PROCESS AND IS_ACTIVE = 1 ;

									DECLARE @EXPIREDDATETIME DATETIME

									SELECT TOP 1 @EXPIREDDATETIME = CAST(CAST(SCHEDULE_IMPLIMENT_DATE AS DATETIME) + CAST(ISNULL(SCHEDULE_IMPLIMENT_TIME, '00:00:00') AS DATETIME)AS DATETIME)
									FROM TB_M_SCHEDULE WHERE PK_ID > @APPLICABLE_SCHEDULE_ID AND PK_ID_PROCESS = @PK_ID_PROCESS AND PK_ID_MODEL=@MODELID AND IS_ACTIVE = 1 AND SCHEDULE_IMPLIMENT_DATE IS NOT NULL
									ORDER BY PK_ID ASC

                                    IF DATEDIFF(DAY, @EXPIREDDATETIME, @SCANNED_DATETIME) >= 64
                                    BEGIN
                                        SELECT TOP 1 @APPLICABLE_SCHEDULE_ID = PK_ID FROM TB_M_SCHEDULE  WITH (NOLOCK)
                                        WHERE PK_ID_PROCESS = @PK_ID_PROCESS AND PK_ID_MODEL=@MODELID AND IS_ACTIVE = 1 AND CAST(SCHEDULE_IMPLIMENT_DATE AS DATE) <= CAST(@SCANNED_DATETIME AS DATE)
                                        ORDER BY SCHEDULE_IMPLIMENT_DATE DESC, PK_ID DESC;

                                        UPDATE TB_R_VEH_PR_SCAN_HIST
                                        SET APPLICABLE_SCHEDULE_ID = @APPLICABLE_SCHEDULE_ID
                                        WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS
                                    END
                                    ELSE
                                    BEGIN
                                        IF @IMPLEMENT_TIME IS NULL
                                        BEGIN
                                            UPDATE TB_M_SCHEDULE
                                            SET SCHEDULE_IMPLIMENT_TIME = @VEHICLESCANNEDTIME
                                            WHERE PK_ID = @APPLICABLE_SCHEDULE_ID
											INSERT INTO TB_M_PROCESS_MASTER_SYNC (QUERY_STRING, TABLE_NAME,ID,PLANT_CD,PK_ID_DIVISION)
												VALUES (
													'UPDATE TB_M_SCHEDULE SET SCHEDULE_IMPLIMENT_TIME = ''' 
													+ CONVERT(VARCHAR(30), @VEHICLESCANNEDTIME, 120) 
													+ ''' WHERE PK_ID = ' 
													+ CAST(@APPLICABLE_SCHEDULE_ID AS VARCHAR(10)),
													'TB_M_SCHEDULE',@APPLICABLE_SCHEDULE_ID,@PLANTCODE,@PK_ID_DIVISION
												);
                                        END
                                        IF @IMPLEMENTVEHICLE IS NULL
                                        BEGIN
                                            UPDATE TB_M_SCHEDULE
                                            SET PK_ID_VEHICLE = @PK_ID_VEHICLE
                                            WHERE PK_ID = @APPLICABLE_SCHEDULE_ID
											INSERT INTO TB_M_PROCESS_MASTER_SYNC (QUERY_STRING, TABLE_NAME,ID,PLANT_CD,PK_ID_DIVISION)
												VALUES (
													'UPDATE TB_M_SCHEDULE SET PK_ID_VEHICLE = ' 
													+ CAST(@PK_ID_VEHICLE AS VARCHAR(10)) 
													+ ' WHERE PK_ID = ' 
													+ CAST(@APPLICABLE_SCHEDULE_ID AS VARCHAR(10)),
													'TB_M_SCHEDULE',@APPLICABLE_SCHEDULE_ID,@PLANTCODE,@PK_ID_DIVISION
												);
                                        END
                                    END
                                    INSERT INTO TB_R_VEH_PR_SCAN_HIST(PK_ID_VEHICLE, PK_ID_PROCESS, SCANNED_DATE, SCANNED_BY, VEHICLE_ENTRY, ACTION_INITIATED, LINE_CODE, PK_ID_LINE, PK_ID_DIVISION, SCAN_TYPE, APPLICABLE_SCHEDULE_ID)
                                    SELECT @PK_ID_VEHICLE, @PK_ID_PROCESS, @SCANNED_DATETIME, @CREATED_BY, VEC.ENTRY_COUNT,1,LM.LINE_CODE,LM.PK_ID,LM.PK_ID_DIVISION,@SCANTYPE, @APPLICABLE_SCHEDULE_ID FROM TB_M_PROCESS_MASTER PM
                                    JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
                                    LEFT JOIN TB_R_VEH_ENTRY_COUNT VEC ON VEC.PK_ID_VEHICLE = @PK_ID_VEHICLE AND VEC.PK_ID_LINE = LM.PK_ID
                                    WHERE PM.PK_ID = @PK_ID_PROCESS;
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

                                    SELECT TOP 1 @APPLICABLE_SCHEDULE_ID = PK_ID,
                                        @IMPLEMENTED_DATETIME = CASE WHEN SCHEDULE_IMPLIMENT_TIME IS NOT NULL
                                                    THEN CAST(SCHEDULE_IMPLIMENT_DATE AS DATETIME) + CAST(SCHEDULE_IMPLIMENT_TIME AS DATETIME)
                                                ELSE CAST(SCHEDULE_IMPLIMENT_DATE AS DATETIME)
                                            END
                                    FROM TB_M_SCHEDULE
                                    WHERE IS_ACTIVE = 1 AND PK_ID_PROCESS = @PK_ID_PROCESS AND PK_ID_MODEL = @MODELID
                                        AND(
                                            (SCHEDULE_IMPLIMENT_TIME IS NOT NULL
                                             AND @SCANNED_DATETIME >= CAST(SCHEDULE_IMPLIMENT_DATE AS DATETIME) + CAST(SCHEDULE_IMPLIMENT_TIME AS DATETIME))
                                            OR
                                            (SCHEDULE_IMPLIMENT_TIME IS NULL
                                             AND @PK_ID_VEHICLE >= ISNULL(PK_ID_VEHICLE, PK_ID_SUBASSY))
                                        )
                                    ORDER BY SCHEDULE_IMPLIMENT_DATE DESC, PK_ID DESC;
									SELECT @PLANTCODE=PLANT_CD FROM TB_M_PLANT_MASTER WHERE PK_ID IN (SELECT PK_ID_PLANT FROM TB_M_SCHEDULE WHERE PK_ID=@APPLICABLE_SCHEDULE_ID)
                                    IF EXISTS(SELECT 1 FROM TB_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS AND APPLICABLE_SCHEDULE_ID IS NULL OR APPLICABLE_SCHEDULE_ID =0)
	                                BEGIN
                                        UPDATE TB_R_VEH_PR_SCAN_HIST
                                        SET APPLICABLE_SCHEDULE_ID = @APPLICABLE_SCHEDULE_ID
                                        WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS
                                    END
                                    ELSE
                                    BEGIN
                                        INSERT INTO TB_R_VEH_PR_SCAN_HIST(PK_ID_VEHICLE, PK_ID_PROCESS, SCANNED_DATE, SCANNED_BY, VEHICLE_ENTRY, ACTION_INITIATED, LINE_CODE, PK_ID_LINE, PK_ID_DIVISION, SCAN_TYPE, APPLICABLE_SCHEDULE_ID)
                                        SELECT @PK_ID_VEHICLE, @PK_ID_PROCESS, @SCANNED_DATETIME, @CREATED_BY, VEC.ENTRY_COUNT,1,LM.LINE_CODE,LM.PK_ID,LM.PK_ID_DIVISION,@SCANTYPE, @APPLICABLE_SCHEDULE_ID FROM TB_M_PROCESS_MASTER PM
                                        JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
                                        LEFT JOIN TB_R_VEH_ENTRY_COUNT VEC ON VEC.PK_ID_VEHICLE = @PK_ID_VEHICLE AND VEC.PK_ID_LINE = LM.PK_ID
                                        WHERE PM.PK_ID = @PK_ID_PROCESS;
                                    END
                                    SELECT TOP 1 @IMPLEMENTED_DATETIME = CAST(SCHEDULE_IMPLIMENT_DATE AS DATETIME),@IMPLEMENT_TIME = SCHEDULE_IMPLIMENT_TIME,@IMPLEMENTVEHICLE = PK_ID_VEHICLE FROM TB_M_SCHEDULE
                                    WHERE PK_ID = @APPLICABLE_SCHEDULE_ID AND PK_ID_PROCESS = @PK_ID_PROCESS AND IS_ACTIVE = 1;
                                    IF @IMPLEMENT_TIME IS NULL
                                    BEGIN
                                        UPDATE TB_M_SCHEDULE
                                        SET SCHEDULE_IMPLIMENT_TIME = @VEHICLESCANNEDTIME
                                        WHERE PK_ID = @APPLICABLE_SCHEDULE_ID
										INSERT INTO TB_M_PROCESS_MASTER_SYNC (QUERY_STRING, TABLE_NAME,ID,PLANT_CD,PK_ID_DIVISION)
												VALUES (
													'UPDATE TB_M_SCHEDULE SET SCHEDULE_IMPLIMENT_TIME = ''' 
													+ CONVERT(VARCHAR(30), @VEHICLESCANNEDTIME, 120) 
													+ ''' WHERE PK_ID = ' 
													+ CAST(@APPLICABLE_SCHEDULE_ID AS VARCHAR(10)),
													'TB_M_SCHEDULE',@APPLICABLE_SCHEDULE_ID,@PLANTCODE,@PK_ID_DIVISION
												);
                                    END
                                    IF @IMPLEMENTVEHICLE IS NULL
                                    BEGIN
                                        UPDATE TB_M_SCHEDULE
                                        SET PK_ID_VEHICLE = @PK_ID_VEHICLE
                                        WHERE PK_ID = @APPLICABLE_SCHEDULE_ID
										INSERT INTO TB_M_PROCESS_MASTER_SYNC (QUERY_STRING, TABLE_NAME,ID,PLANT_CD,PK_ID_DIVISION)
												VALUES (
													'UPDATE TB_M_SCHEDULE SET PK_ID_VEHICLE = ' 
													+ CAST(@PK_ID_VEHICLE AS VARCHAR(10)) 
													+ ' WHERE PK_ID = ' 
													+ CAST(@APPLICABLE_SCHEDULE_ID AS VARCHAR(10)),
													'TB_M_SCHEDULE',@APPLICABLE_SCHEDULE_ID,@PLANTCODE,@PK_ID_DIVISION
												);
                                    END
                                END";
                    rc = dbc.ExecuteSql(ref errorMessage, query, ref scheduleData);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                }
                else
                {
                    List<string> scanParams = new List<string>
    {
        newScanHistoryId.ToString(),
        ip.applicable_id.ToString()
    };

                    string scanHistoryQuery = @"
    DECLARE @SCANHISTORY_ID NUMERIC(18,0)
    DECLARE @APPLICABLE_ID NUMERIC(18,0)

    SET @SCANHISTORY_ID = {0}
    SET @APPLICABLE_ID = {1}

    UPDATE [dbo].[TB_R_VEH_PR_SCAN_HIST]
    SET [APPLICABLE_SCHEDULE_ID] = @APPLICABLE_ID
    WHERE PK_ID = @SCANHISTORY_ID;";

                    scanHistoryQuery = string.Format(scanHistoryQuery, scanParams.ToArray());

                    DataTable resultTable = new DataTable();
                    rc = dbc.ExecuteSql(ref errorMessage, scanHistoryQuery, ref resultTable);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                }

                #endregion
            }

            if (insertedPkIds.Count > 0)
            {
                string InsertedIds = string.Join(",", insertedPkIds);
                string abnorIds = string.Join(",", photoGridIds);

                if (!ip.IsDeclaredDefectsFromShop)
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

                    if (photoGridIds.Count > 0)
                    {
                        string wherCon = "UPDATE TB_R_VEH_DEFECT_H SET DEFECT_PHOTO_PATH = CONCAT('" + ip.defectImagePath + "',PK_ID,'.jpg') where DECLARATION_TYPE in (1) AND PK_ID IN(" + abnorIds + ")";
                        rc = dbc.ExecuteSql(ref errorMessage, wherCon);
                        if (rc < 0)
                        {
                            log.Error("Error: Photo path updation" + errorMessage);
                            op.returnValue = rc;
                            op.returnMessage = errorMessage;
                            return rc;
                        }
                    }

                }

                string DefectNoUpdationQuery = @"WITH CTE AS(
                                            SELECT PK_ID,TEMP_DEFECT_NO,ROW_NUMBER() OVER(PARTITION BY TEMP_DEFECT_NO ORDER BY CREATED_DATE) SLNO FROM VW_R_VEH_DEFECT_H WITH (NOLOCK) WHERE TEMP_DEFECT_NO IS NOT NULL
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
                    op.returnMessage = "Defect No Updation wrong " + errorMessage;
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
                                                    (PK_ID_VEHICLE = {0} OR PK_ID_SUBASSEMBLY = {3}) 
                                                    AND PK_ID_DIVISION = {2} 
                                                    AND DEFECT_NO IS NOT NULL
                                            )
                                            UPDATE VDH 
                                            SET SL_NO = CTE.SLNO 
                                            FROM TB_R_VEH_DEFECT_H VDH
                                            JOIN CTE ON VDH.PK_ID = CTE.PK_ID 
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
                    op.returnMessage = "SL No Updation wrong "+errorMessage;
                    return rc;
                }
            }

            List<TB_R_VEH_DEFECT_H> tmpDefectH_PP = new List<TB_R_VEH_DEFECT_H>();
            if (ip.isSubAssy)
            {
                whereCondition = " WHERE PK_ID_SUBASSEMBLY = " + tmpSubAssembly.PK_ID_VEHICLE + " AND DECLARATION_TYPE = 5 AND PK_ID_PROCESS = " + tbmProcessDtls.PK_ID + " AND (PK_ID_AREA IS NULL OR PK_ID_AREA = 0) AND IS_CLOSED = 0 AND VEHICLE_ENTRY = " + tmpEntryCount.ENTRY_COUNT + 1;
            }
            else
            {
                whereCondition = " WHERE PK_ID_VEHICLE = " + tmpVehicleDetails.PK_ID + " AND DECLARATION_TYPE = 5 AND PK_ID_PROCESS = " + tmpProcessDetails.PK_ID + " AND (PK_ID_AREA IS NULL OR PK_ID_AREA = 0) AND IS_CLOSED = 0 AND VEHICLE_ENTRY = " + tmpEntryCount.ENTRY_COUNT + 1;
            }

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectH_PP);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            #region Pending Process
            if (ip.IsMobileSyncPending)
            {

                sParamValues = new List<String>();
                string SqlInsertQueryTemplate_PP = string.Empty;
                SqlInsertQueryTemplate_PP = @"DECLARE @PK_ID_VEHICLE      NUMERIC(18,0);
                                            DECLARE @PK_ID_SUBASSEMBLY  NUMERIC(18,0);
                                            DECLARE @PK_ID_PROCESS      NUMERIC(18,0);  
                                            DECLARE @USER_DEPT          VARCHAR(100);
                                            DECLARE @USER_ID            VARCHAR(50);
                                            DECLARE @PROCESS_CODE       VARCHAR(50);
                                            DECLARE @ENTRY_COUNT        NUMERIC(18,0);
                                            DECLARE @SL_NO              NUMERIC(18,0);
                                            DECLARE @PK_ID_DIVISION     NUMERIC(18,0);
                                            DECLARE @ISSUBASSY          BIT;

                                            SET @PK_ID_VEHICLE     = {0};
                                            SET @PK_ID_SUBASSEMBLY = {1};
                                            SET @PK_ID_PROCESS     = {2};
                                            SET @USER_ID           = '{3}';
                                            SET @PROCESS_CODE      = '{4}';
                                            SET @ENTRY_COUNT       = {5};
                                            SET @PK_ID_DIVISION    = {6};
                                            SET @ISSUBASSY         = {7};

                                        
                                            SELECT @USER_DEPT = UDM.USER_DEPARTMENT_NAME
                                            FROM TB_M_PROCESS_MASTER PM WITH (NOLOCK)
                                            JOIN TB_M_LINE_MASTER LM WITH (NOLOCK) ON LM.PK_ID = PM.PK_ID_LINE
                                            JOIN TB_M_USER_DEPT_MASTER UDM WITH (NOLOCK) ON UDM.PK_ID = LM.PK_ID_DEPT
                                            WHERE PM.PK_ID = @PK_ID_PROCESS;

                                            
                                            IF (@ISSUBASSY = 1) 
                                            BEGIN
                                                IF EXISTS (
                                                    SELECT 1
                                                    FROM TB_R_VEH_DEFECT_H WITH (NOLOCK)
                                                    WHERE PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY
                                                      AND PK_ID_PROCESS = @PK_ID_PROCESS
                                                      AND (PK_ID_AREA IS NULL OR PK_ID_AREA = 0)
                                                      AND DECLARATION_TYPE = 5
                                                      AND IS_REOCCURED = 0
                                                )
                                                BEGIN
                                                    UPDATE TB_R_VEH_DEFECT_H
                                                    SET IS_REOCCURED = 1,
                                                        IS_CLOSED = 1
                                                    WHERE PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY
                                                      AND PK_ID_PROCESS = @PK_ID_PROCESS
                                                      AND (PK_ID_AREA IS NULL OR PK_ID_AREA = 0)
                                                      AND DECLARATION_TYPE = 5
                                                      AND IS_REOCCURED = 0;
                                                END;
                                            END
                                            ELSE  
                                            BEGIN
                                                IF EXISTS (
                                                    SELECT 1
                                                    FROM TB_R_VEH_DEFECT_H WITH (NOLOCK)
                                                    WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE
                                                      AND PK_ID_PROCESS = @PK_ID_PROCESS
                                                      AND (PK_ID_AREA IS NULL OR PK_ID_AREA = 0)
                                                      AND DECLARATION_TYPE = 5
                                                      AND IS_REOCCURED = 0
                                                )
                                                BEGIN
                                                    UPDATE TB_R_VEH_DEFECT_H
                                                    SET IS_REOCCURED = 1,
                                                        IS_CLOSED = 1
                                                    WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE
                                                      AND PK_ID_PROCESS = @PK_ID_PROCESS
                                                      AND (PK_ID_AREA IS NULL OR PK_ID_AREA = 0)
                                                      AND DECLARATION_TYPE = 5
                                                      AND IS_REOCCURED = 0;
                                                END;
                                            END;

                                       
                                            INSERT INTO TB_R_VEH_DEFECT_H
                                            (
                                                PK_ID_VEHICLE,
                                                PK_ID_SUBASSEMBLY,
                                                PK_ID_PROCESS,
                                                DECLARATION_TYPE,
                                                DEFECT_SOURCE,
                                                PROCESS_CD,
                                                IS_CLOSED,
                                                CREATED_BY,
                                                CREATED_DATE,
                                                VEHICLE_ENTRY,
                                                IS_REOCCURED,
                                                SL_NO,
                                                INSPECTION_DEPT,
                                                PK_ID_DIVISION
                                            )
                                            VALUES
                                            (
                                                @PK_ID_VEHICLE,
                                                @PK_ID_SUBASSEMBLY,
                                                @PK_ID_PROCESS,
                                                5,
                                                1,
                                                @PROCESS_CODE,
                                                0,
                                                @USER_ID,
                                                GETDATE(),
                                                @ENTRY_COUNT,
                                                0,
                                                @SL_NO,
                                                @USER_DEPT,
                                                @PK_ID_DIVISION
                                            );
                                            ";
                if (tmpDefectH_PP == null || tmpDefectH_PP.Count() == 0)
                {
                    sParamValues = new List<string>();
                    SqlQuery = string.Empty;
                    if (ip.isSubAssy)
                    {
                        sParamValues.Add(tmpVehicleDetails.PK_ID == 0 ? "NULL" : tmpVehicleDetails.PK_ID.ToString());
                        sParamValues.Add(tmpSubAssembly.PK_ID.ToString() ?? "NULL");
                    }
                    else
                    {
                        sParamValues.Add(tmpVehicleDetails.PK_ID.ToString());
                        sParamValues.Add("NULL");
                    }

                    sParamValues.Add(tmpProcessDetails.PK_ID.ToString());
                    sParamValues.Add(ip.userId.ToString());
                    sParamValues.Add(tmpProcessDetails.PROCESS_CODE);
                    sParamValues.Add("1");
                    sParamValues.Add(ip.DivisionId.ToString());
                    sParamValues.Add(ip.isSubAssy.ToString());
                    SqlQuery = string.Format(SqlInsertQueryTemplate_PP, sParamValues.ToArray());

                    QuerLists.Add(SqlQuery);

                }
                if (QuerLists.Count > 0)
                {
                    rc = dbc.ExecuteSql(ref errorMessage, QuerLists, ref oDsResults);
                }
                if (rc < 0)
                {
                    log.Error("Error - Executing: " + errorMessage);
                    op.returnMessage = errorMessage;
                    return rc;
                }
                if (rc >= 0)
                {
                    try
                    {
                        List<string> VIN = new List<string>();
                        if (oDsResults != null && oDsResults.Tables != null)
                        {
                            for (int itr = 0; itr < oDsResults.Tables.Count; itr++)
                            {
                                if (oDsResults.Tables[itr].Rows != null && oDsResults.Tables[0].Rows.Count > 0)
                                {
                                    string VehicleNumber = string.Empty;
                                    VehicleNumber = oDsResults.Tables[itr].Rows[0]["VIN"].ToString();
                                    VIN.Add(VehicleNumber);
                                }
                            }
                        }
                        FirebaseNotificationService firebaseNotificationService = new FirebaseNotificationService();
                        string SqlFirebaseQuery = string.Empty;
                        SqlFirebaseQuery = @"   DECLARE @PK_ID_PROCESS INT = {0};
                                                DECLARE @PK_ID_LINE INT = {1};
                                                DECLARE @PK_ID_GROUP INT = (
                                                                    SELECT TOP 1 PK_ID_GROUP
                                                                    FROM [TB_M_PROCESS_GROUP_MAP]
                                                                    WHERE PK_ID_PROCESS = @PK_ID_PROCESS
                                                                    AND IS_ACTIVE = 1
                                                                );
                                                SELECT DEVICE_TOKEN
                                                FROM TB_M_FIREBASE_TOKEN
                                                WHERE PK_ID_PROCESS = @PK_ID_PROCESS
                                                  OR PK_ID_LINE = @PK_ID_LINE
                                                  OR PK_ID_GROUP = @PK_ID_GROUP
                                                  AND IS_ACTIVE = 1
                                                  AND IS_QG_PENDING= 1";
                        sParamValues = new List<String>();
                        DataTable dataTable = new DataTable();
                        List<string> deviceTokens = new List<string>();
                        sParamValues.Add(tbmProcessDtls.PK_ID.ToString());
                        sParamValues.Add(tbmProcessDtls.PK_ID_LINE.ToString());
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
                                ip.Process_Name = tmpProcessDetails.PROCESS_NAME;
                                ip.Pending_Notification = true;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Error(ex.ToString());
                    }

                }
            }
            #endregion
            if (declarationPkIds != null && declarationPkIds.Count > 0 && ip.DivisionId != ip.QIdivisionId && tmpVehicleDetails.IS_VEHICLE_IN_QI)
            {
                DataTable dtProcess = new DataTable();
                int latestProcessId = 0;

                string processQuery = $@" SELECT PK_ID_PROCESS
                                    FROM TB_R_VEH_PR_SCAN_HIST WITH (NOLOCK)
                                    WHERE PK_ID_VEHICLE   = {tmpVehicleDetails.PK_ID}
                                      AND PK_ID_DIVISION  = {ip.QIdivisionId}
                                      AND ACTION_INITIATED IN (0, 1) AND PK_ID_PROCESS<>0
                                    ORDER BY PK_ID DESC;
                                    ";

                int result = dbc.ExecuteSql(ref errorMessage, processQuery, ref dtProcess);

                if (result >= 0 && dtProcess.Rows.Count > 0)
                {
                    latestProcessId = Convert.ToInt32(dtProcess.Rows[0]["PK_ID_PROCESS"]);
                }
                whereCondition = " where PK_ID = " + latestProcessId ;
               TB_M_PROCESS_MASTER tbmProcessDt = new TB_M_PROCESS_MASTER();
                rc = dbc.Select(ref errorMessage, whereCondition, ref tbmProcessDt);
                decimal latestLineId = tbmProcessDt.PK_ID_LINE;

                whereCondition = " where PK_ID = " + latestLineId;
                TB_M_LINE_MASTER tbmLineDt = new TB_M_LINE_MASTER();
                rc = dbc.Select(ref errorMessage, whereCondition, ref tbmLineDt);

                whereCondition = " where PK_ID = " + ip.QIdivisionId;
                TB_M_DIVISION_MASTER tbmDivisionDt = new TB_M_DIVISION_MASTER();
                rc = dbc.Select(ref errorMessage, whereCondition, ref tbmDivisionDt);
                decimal refrespshopid = Convert.ToDecimal( tbmDivisionDt.PK_ID_DEFECT_RESP_SHOP);
                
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

            #region RabbitChase 
            if (ip.IsRabbitChaseFamily)
            {
                whereCondition = " WHERE PROCESS_CODE = '" + ip.Next_RC_ProcessCode + "' AND IS_ACTIVE = 1";
                tmpProcessDetails = new TB_M_PROCESS_MASTER();
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpProcessDetails);
                if (rc < 0)
                {
                    op.returnValue = -2;
                    op.returnMessage = errorMessage;
                    return rc;
                }
                if (tmpProcessDetails == null || tmpProcessDetails.PK_ID == 0)
                {
                    op.returnMessage = "Invalid process code";
                    op.returnValue = -1;
                    return rc;
                }

                DataTable tmpdtTable = new DataTable();

                #region Scan History Entry

                string scanHistoryEntry = @"DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
                                        DECLARE @PK_ID_PROCESS NUMERIC(18,0)
                                        DECLARE @ENTRY_COUNT NUMERIC(18,0)
                                        DECLARE @LINE_CODE VARCHAR(50)
                                        DECLARE @PK_ID_LINE NUMERIC(18,0)
                                        DECLARE @USER_ID VARCHAR(50)
                                        DECLARE @SCAN_HISTORY_ID NUMERIC(20,0)
                                        DECLARE @PK_ID_SUBASSEMBLY NUMERIC(18,0)
                                        DECLARE @PK_ID_DIVISION NUMERIC(18,0)

                                        SET @PK_ID_VEHICLE = {0}
                                        SET @PK_ID_PROCESS = {1}
                                        SET @USER_ID = '{2}'
                                        SET @ENTRY_COUNT = {3}
                                        SET @LINE_CODE = '{4}'
                                        SET @PK_ID_LINE = {5}
                                        SET @PK_ID_SUBASSEMBLY = {6}
                                        SET @PK_ID_DIVISION = {7}
 
                                        INSERT INTO TB_R_VEH_PR_SCAN_HIST(PK_ID_VEHICLE,PK_ID_PROCESS,SCANNED_DATE,SCANNED_BY,VEHICLE_ENTRY,LINE_CODE,PK_ID_LINE,ACTION_INITIATED,PK_ID_SUBASSEMBLY,SCAN_TYPE,PK_ID_DIVISION)
                                        VALUES(@PK_ID_VEHICLE,@PK_ID_PROCESS,GETDATE(),@USER_ID,@ENTRY_COUNT,@LINE_CODE,@PK_ID_LINE,0,@PK_ID_SUBASSEMBLY,'MOBILE',@PK_ID_DIVISION)
                                        SET @SCAN_HISTORY_ID = @@IDENTITY

                                        SELECT @SCAN_HISTORY_ID SCAN_HISTORY_ID ";


                tmpdtTable = new DataTable();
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
                sParam.Add(multiLineCode);
                sParam.Add(tmpProcessDetails.PK_ID_LINE.ToString());
                sParam.Add(tmpSubAssembly.PK_ID.ToString());
                sParam.Add(ip.DivisionId.ToString());
                scanHistoryEntry = string.Format(scanHistoryEntry, sParam.ToArray());

                log.Info("Start : Rabbit Chase Scan History Entry () Execute query  UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);

                rc = dbc.ExecuteSql(ref errorMessage, scanHistoryEntry, ref tmpdtTable);

                log.Info("End : Rabbit Chase Scan History Entry() Execute query  UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);

                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnValue = rc;
                    op.returnMessage = errorMessage;
                    return rc;
                }
                if (tmpdtTable.Rows != null && tmpdtTable.Rows.Count > 0)
                {
                    int scanHistoryId = 0;
                    int.TryParse(tmpdtTable.Rows[0]["SCAN_HISTORY_ID"].ToString(), out scanHistoryId);

                    op.scanHistoryId = scanHistoryId;
                }
                op.Next_RC_ProcessCode = tmpProcessDetails.PROCESS_CODE;
                #endregion

                PostVehicleApplicableIdDetailsIP ipd = new PostVehicleApplicableIdDetailsIP();
                ipd.process_Id = Convert.ToInt32(tmpProcessDetails.PK_ID);
                ipd.isSubAssy = ip.isSubAssy;
                ipd.vin = (!string.IsNullOrWhiteSpace(ip.vehicleVIN)? ip.vehicleVIN:"");
                ipd.sub_Assy_Part_No = (!string.IsNullOrWhiteSpace(ip.sub_Assy_Part_No)? ip.sub_Assy_Part_No:"");
                ipd.SyncDataExpiryDays = ip.SyncDataExpiryDays;


                PostVehicleApplicableIdDetailsOP opd = new PostVehicleApplicableIdDetailsOP();
                VehicleApplicableIdBL bl = new VehicleApplicableIdBL(ref dbc);
                rca = bl.PostUpdateApplicableId(ref ipd, ref opd);
                if (rca.returnValue < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = -1;
                    return rc;
                }
                
                op.Next_Process_Applicableid = rca.APPLICABLE_ID;
                op.IS_MOBILE_SYNC_PENDING = rca.IS_MOBILE_SYNC_APPLICABLE;
                op.SCAN_HISTORY_ENTRY = rca.SCAN_HISTORY_ENTRY;
                op.SCHEDULE_YEAR = rca.SCHEDULE_YEAR;
                op.SCHEDULE_SEQUENCE = rca.SCHEDULE_SEQUENCE;
          
                if (!rca.SCAN_HISTORY_ENTRY)
                {
                    //PostVehicleApplicableIdDetailsIP ipd = new PostVehicleApplicableIdDetailsIP();
                    ipd.process_Id = (int)tmpProcessDetails.PK_ID;
                    ipd.isSubAssy = ip.isSubAssy;
                    ipd.vin = ip.vehicleVIN;
                    ipd.sub_Assy_Part_No = ip.sub_Assy_Part_No;
                    ipd.SyncDataExpiryDays = ip.SyncDataExpiryDays;


                    //PostVehicleApplicableIdDetailsOP opd = new PostVehicleApplicableIdDetailsOP();
                    VehicleApplicableIdBL bl1 = new VehicleApplicableIdBL(ref dbc);
                    rca = bl1.PostVehicleApplicableIdDetails(ref ipd, ref opd);
                    if (rca.returnValue < 0)
                    {
                        log.Error("Error: " + rca.returnMessage);
                        op.returnMessage = rca.returnMessage;
                        op.returnValue = -1;
                    }
                    op.IS_MOBILE_SYNC_PENDING = rca.IS_MOBILE_SYNC_APPLICABLE;
                    if (!ip.isSubAssy)
                    {
                        string updateApplicableIdQuery = @" UPDATE TB_R_VEH_PR_SCAN_HIST
                                                        SET APPLICABLE_SCHEDULE_ID = {0}
                                                        WHERE PK_ID_VEHICLE = {1} 
                                                        AND PK_ID_PROCESS = {2} 
                                                        AND APPLICABLE_SCHEDULE_ID IS NULL";

                        List<string> updateParams = new List<string>
                        {
                            rca.APPLICABLE_ID.ToString(), // The applicable ID obtained from a previous query
                            tmpVehicleDetails.PK_ID.ToString(),
                            tmpProcessDetails.PK_ID.ToString() // PK_ID_PROCESS instead of PK_ID_LINE
                        };

                        string formattedUpdateQuery = string.Format(updateApplicableIdQuery, updateParams.ToArray());
                        rc = dbc.ExecuteSql(ref errorMessage, formattedUpdateQuery);

                        if (rc < 0)
                        {
                            log.Error("Error updating APPLICABLE_SCHEDULE_ID: " + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                        op.Next_Process_Applicableid = rca.APPLICABLE_ID;
                    }
                    else
                    {
                        string updateApplicableIdQuery = @" UPDATE TB_R_VEH_PR_SCAN_HIST
                                                        SET APPLICABLE_SCHEDULE_ID = {0}
                                                        WHERE PK_ID_SUBASSEMBLY = {1} 
                                                        AND PK_ID_PROCESS = {2} 
                                                        AND APPLICABLE_SCHEDULE_ID IS NULL";

                        List<string> updateParams = new List<string>
                        {
                            rca.APPLICABLE_ID.ToString(), // The applicable ID obtained from a previous query
                            tbrSubAssyDtls.PK_ID.ToString(),
                            tmpProcessDetails.PK_ID.ToString() // PK_ID_PROCESS instead of PK_ID_LINE
                        };

                        string formattedUpdateQuery = string.Format(updateApplicableIdQuery, updateParams.ToArray());
                        rc = dbc.ExecuteSql(ref errorMessage, formattedUpdateQuery);

                        if (rc < 0)
                        {
                            log.Error("Error updating APPLICABLE_SCHEDULE_ID: " + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                        op.Next_Process_Applicableid = rca.APPLICABLE_ID;
                        op.SCHEDULE_YEAR = rca.SCHEDULE_YEAR;
                        op.SCHEDULE_SEQUENCE = rca.SCHEDULE_SEQUENCE;

                    }
                }
            }
            #endregion

            return rc;
        }

        public int PostInspectionDefectsDetailsTest(ref PostInspectionDefectsDetailsIP ip, ref PostInspectionDefectsDetailsOP op)
        {
            String SqlInsertQueryTemplate = String.Empty;
            String SqlQueryMasterDataTemplate = String.Empty;
            String SqlQuery = String.Empty;
            String oTempFilePath = String.Empty;
            List<String> sParamValues = null;
            List<String> QuerLists = new List<String>();
            List<String> TempFilePaths = new List<String>();
            DataSet oDsResults = new DataSet();
            DataTable oDtLineDetails = new DataTable();
            DataTable oDtMasterDetails = new DataTable();
            TB_R_VEHICLE tmpVehicleDetails = new TB_R_VEHICLE();
            TB_M_PROCESS_MASTER tmpProcessDetails = new TB_M_PROCESS_MASTER();
            TB_M_SHIFT_MASTER tmpShiftDetails = new TB_M_SHIFT_MASTER();
            TB_R_VEH_ENTRY_COUNT tmpEntryCount = new TB_R_VEH_ENTRY_COUNT();
            string defectCode = string.Empty;
            int InErrorOtherThanCameraDefect = 0;
            List<int> insertedPkIds = new List<int>();
            int pk_id = 0;

            log.Info("PostInspectionDefectsDetails() : Input :  " + Serialize(ip));

            if (!string.IsNullOrEmpty(ip.lineCode) && ip.lineCode.Length > 2)
            {
                SqlQuery = @"SELECT IS_MULTILINE FROM TB_M_LINE_MASTER WHERE LINE_CODE = '{0}'";

                List<string> sParams = new List<string>();
                sParams.Add(ip.lineCode.Substring(0, 2));
                SqlQuery = string.Format(SqlQuery, sParams.ToArray());

                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref oDtLineDetails);
                if (oDtLineDetails != null && oDtLineDetails.Rows.Count > 0)
                {
                    bool isMultiLine = false;
                    bool.TryParse(oDtLineDetails.Rows[0]["IS_MULTILINE"].ToString(), out isMultiLine);
                    if (isMultiLine == false)
                    {
                        ip.lineCode = ip.lineCode.Substring(0, 2);
                    }
                }
            }

            #region DataConstruction

            whereCondition = " where VIN = '" + ip.vehicleVIN + "'";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicleDetails);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if(tmpVehicleDetails == null || tmpVehicleDetails.PK_ID == 0)
            {
                op.returnMessage = "Invalid VinNo";
                op.returnValue = -1;
                return rc;
            }

            whereCondition = " where PROCESS_CODE = '" + ip.processCode + "' AND IS_ACTIVE = 1";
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
                tmpEntryCount.PK_ID_LINE = tmpVehicleDetails.PK_ID;
                tmpEntryCount.PK_ID_VEHICLE = tmpProcessDetails.PK_ID_LINE;
                tmpEntryCount.ENTRY_COUNT = 0;

                rc = dbc.Save(ref errorMessage, ref tmpEntryCount);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
            }
            if(ip.defectSource == (int)Enumerators.VehicleInspection.DefectSource.Mobile)
            {
                tmpEntryCount.ENTRY_COUNT = tmpEntryCount.ENTRY_COUNT + 1;
            }
            if(tmpEntryCount.ENTRY_COUNT == 0)
            {
                tmpEntryCount.ENTRY_COUNT = 1;
            }

            defectCode = ip.lineCode?.ToUpper() + "-" + tmpShiftDetails.SHIFT_NAME;

            #endregion
           
            #region Area Inspection
            if (ip.areaInspectionDetails != null && ip.areaInspectionDetails.Count > 0)
            {
                sParamValues = new List<String>();
                SqlQueryMasterDataTemplate = @"
                                            DECLARE @AREA_NAME NVARCHAR(50)
											DECLARE @AREA_ID NUMERIC(18,0)
											DECLARE @CHK_ITEM_ABN_CON_ID NUMERIC(18,0)
											DECLARE @ABNORMAL_CONDITION_NAME NVARCHAR(100)
                                            DECLARE @INSPECTION_CHECK_ITEM NVARCHAR(100)
                                            DECLARE @INSPECTION_DEPT NVARCHAR(100)
                                            DECLARE @PHOTO_PATH NVARCHAR(200)
                                            DECLARE @PRIORITY NVARCHAR(100)
                                            DECLARE @CATEGORY NVARCHAR(100)
											DECLARE @SHOP NVARCHAR(100)
											DECLARE @RANK NVARCHAR(100)
											DECLARE @ZONE NVARCHAR(100)
											DECLARE @PK_ID_CHEKITEM_GR_ABR_CON NUMERIC(18,0)
											DECLARE @PK_ID_DEFECT_RANK NUMERIC(18,0)
											DECLARE @PK_ID_DEFECT_PROIRITY NUMERIC(18,0)
											DECLARE @PK_ID_DEFECT_RESP_SHOP NUMERIC(18,0)
											DECLARE @PK_ID_DEFECT_CATAGORY NUMERIC(18,0)
											DECLARE @PK_ID_INSPECTION_DEPT NUMERIC(18,0)
											DECLARE @PK_ID_VEHICLE_ZONE NUMERIC(18,0)
											DECLARE @PK_ID_CONDITION NUMERIC(18,0)
											DECLARE @PK_ID_CHECKITEM NUMERIC(18,0)

											SET @CHK_ITEM_ABN_CON_ID = {0}
                                           
	                                        SELECT @AREA_NAME = AREA_NAME FROM TB_M_AREA_MASTER WITH (NOLOCK) WHERE IS_ACTIVE = 1 AND PK_ID = @AREA_ID

                                            IF @CHK_ITEM_ABN_CON_ID <> 0
                                            BEGIN
                                                SELECT @ABNORMAL_CONDITION_NAME = AC.ABNORMAL_CONDITION_NAME,@INSPECTION_CHECK_ITEM = IC.VEHICLE_INSPECTION_CHECK_ITEM,
                                                @PHOTO_PATH = IC.PHOTO_PATH,@INSPECTION_DEPT = UDM.USER_DEPARTMENT_NAME,@SHOP = DRM.DEFECT_RESP_SHOP_NAME,@RANK = DRAM.DEFECT_RANK_NAME,
                                                @PRIORITY = DPM.DEFECT_PRIORITY_NAME,@CATEGORY = DCM.DEFECT_CATAGORY_NAME,@ZONE = ZM.ZONE_NAME,
												@PK_ID_DEFECT_RANK = DRAM.PK_ID,@PK_ID_DEFECT_PROIRITY = DPM.PK_ID,@PK_ID_DEFECT_RESP_SHOP = DRM.PK_ID,@PK_ID_CHECKITEM = IC.PK_ID,
												@PK_ID_DEFECT_CATAGORY = DCM.PK_ID,@PK_ID_INSPECTION_DEPT = UDM.PK_ID,@PK_ID_VEHICLE_ZONE = ZM.PK_ID,@PK_ID_CONDITION = AC.PK_ID
                                                FROM TB_M_CHKITEM_GR_ABNORML_CON_MAP CGACM
                                                LEFT JOIN TB_M_ABNORMAL_CONDITION AC WITH (NOLOCK) ON CGACM.PK_ID_ABNORMAL_CONDITION = AC.PK_ID
                                                LEFT JOIN TB_M_INSP_CHECKITEM IC WITH (NOLOCK) ON CGACM.PK_ID_INSP_CHEKITEM = IC.PK_ID
                                                LEFT JOIN TB_M_USER_DEPT_MASTER UDM WITH (NOLOCK) ON IC.PK_ID_DEPARTMENT = UDM.PK_ID
                                                LEFT JOIN TB_M_DEFECT_RESP_MASTER DRM WITH (NOLOCK) ON CGACM.PK_ID_DEFECT_RESPONSIBILITY = DRM.PK_ID
												LEFT JOIN TB_M_DEFECT_RANK_MASTER DRAM WITH (NOLOCK) ON CGACM.PK_ID_DEFECT_RANK = DRAM.PK_ID
                                                LEFT JOIN TB_M_DEFECT_PRIORITY_MASTER DPM WITH (NOLOCK) ON IC.PK_ID_DEFECT_PRIORITY = DPM.PK_ID
                                                LEFT JOIN TB_M_DEFECT_CATAGORY_MASTER DCM WITH (NOLOCK) ON CGACM.PK_ID_DEFECT_CATEGORY = DCM.PK_ID
												LEFT JOIN TB_M_ZONE_MASTER ZM WITH (NOLOCK) ON ZM.PK_ID = IC.PK_ID_VEHICLE_ZONE
                                                WHERE CGACM.IS_ACTIVE = 1 AND CGACM.PK_ID = @CHK_ITEM_ABN_CON_ID
                                            END

											SELECT ISNULL(@AREA_NAME,'') AREA_NAME,ISNULL(@ABNORMAL_CONDITION_NAME,'') ABNORMAL_CONDITION_NAME,ISNULL(@INSPECTION_CHECK_ITEM,'') INSPECTION_CHECK_ITEM,ISNULL(@PHOTO_PATH,'') PHOTO_PATH,
											ISNULL(@INSPECTION_DEPT,'') INSPECTION_DEPT,ISNULL(@SHOP,'') SHOP,ISNULL(@RANK,'') RANK,ISNULL(@PRIORITY,'') PRIORITY,ISNULL(@CATEGORY,'') CATEGORY,ISNULL(@ZONE,'') ZONE,
											@PK_ID_DEFECT_RANK PK_ID_DEFECT_RANK,@PK_ID_DEFECT_PROIRITY PK_ID_DEFECT_PROIRITY,@PK_ID_DEFECT_RESP_SHOP PK_ID_DEFECT_RESP_SHOP,@PK_ID_DEFECT_CATAGORY PK_ID_DEFECT_CATAGORY,
											@PK_ID_INSPECTION_DEPT PK_ID_INSPECTION_DEPT,@PK_ID_VEHICLE_ZONE PK_ID_VEHICLE_ZONE,@PK_ID_CONDITION PK_ID_CONDITION,@PK_ID_CHECKITEM PK_ID_CHECKITEM";

                SqlInsertQueryTemplate = @"
                                            DECLARE @NEXT_SEQNO NUMERIC(18,0)
                                            DECLARE @DEFECT_NO NVARCHAR(30)
                                            DECLARE @CODE NVARCHAR(30)
											DECLARE @CHK_ITEM_ABN_CON_ID NUMERIC(18,0)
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
                                            DECLARE @INSPECTION_CHECK_ITEM NVARCHAR(100)
                                            DECLARE @INSPECTION_DEPT NVARCHAR(100)
                                            DECLARE @PHOTO_PATH NVARCHAR(200)
                                            DECLARE @PRIORITY NVARCHAR(100)
                                            DECLARE @CATEGORY NVARCHAR(100)
											DECLARE @ENTRY_COUNT NUMERIC(18,0)
											DECLARE @PK_ID_CHEKITEM_GR_ABR_CON NUMERIC(18,0)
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
											DECLARE @PK_ID_CONDITION NUMERIC(18,0)
											DECLARE @PK_ID_CHECKITEM NUMERIC(18,0)

                                            SET @CODE = '{0}'
											SET @CHK_ITEM_ABN_CON_ID = {1}
											SET @AREA_ID = {2}
											SET @DECLARATION_TYPE = {3}
											SET @DEFECT_SOURCE = {4}
											SET @IS_CLOSED = {5}
											SET @ACTUAL_VALUE = '{6}'
											SET @PK_ID_VEHICLE = {7}
                                            SET @PK_ID_PROCESS = {8}
											SET @SHOP = '{9}'
											SET @RANK = '{10}'
											SET @ZONE = '{11}'
											SET @ABNORMAL_CONDITION_NAME = '{12}'
                                            SET @INSPECTION_CHECK_ITEM = '{13}'
                                            SET @INSPECTION_DEPT = '{14}'
                                            SET @PHOTO_PATH = '{15}'
                                            SET @PRIORITY = '{16}'
                                            SET @CATEGORY = '{17}'
											SET @ENTRY_COUNT = {18}
											SET @PK_ID_CHEKITEM_GR_ABR_CON = {19}
											SET @AREA_NAME = '{20}'
											SET @USER_ID = '{21}'
											SET @PROCESS_CODE = '{22}'
											SET @PK_ID_DEFECT_RANK = {23}
											SET @PK_ID_DEFECT_PROIRITY = {24}
											SET @PK_ID_DEFECT_RESP_SHOP = {25}
											SET @PK_ID_DEFECT_CATAGORY = {26}
											SET @PK_ID_INSPECTION_DEPT = {27}
											SET @PK_ID_VEHICLE_ZONE = {28}
											SET @PK_ID_CONDITION = {29}
											SET @PK_ID_CHECKITEM = {30}
                                            
                                            SELECT @DEFECT_NO = CONCAT(@CODE,'-',FORMAT(DAY(GETDATE()), '00'),FORMAT(MONTH(GETDATE()), '00'),YEAR(GETDATE()))
	                                            
                                            IF @CHK_ITEM_ABN_CON_ID = 0
                                            BEGIN
                                                IF EXISTS(SELECT 1 FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS AND 
		                                        PK_ID_CHEKITEM_GR_ABR_CON IS NULL AND PK_ID_AREA = @AREA_ID AND DECLARATION_TYPE = @DECLARATION_TYPE AND IS_REOCCURED = 0)
                                                BEGIN
                                                    UPDATE TB_R_VEH_DEFECT_H SET IS_REOCCURED = 1,IS_CLOSED = 1 WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS AND 
		                                            ISNULL(PK_ID_CHEKITEM_GR_ABR_CON,0) = 0 AND PK_ID_AREA = @AREA_ID AND DECLARATION_TYPE = @DECLARATION_TYPE AND IS_REOCCURED = 0
                                                END
                                            END
                                            ELSE
                                            BEGIN
                                                IF EXISTS(SELECT 1 FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS AND 
		                                        PK_ID_CHEKITEM_GR_ABR_CON = @CHK_ITEM_ABN_CON_ID AND DECLARATION_TYPE = @DECLARATION_TYPE AND IS_REOCCURED = 0)
                                                BEGIN
                                                    UPDATE TB_R_VEH_DEFECT_H SET IS_REOCCURED = 1,IS_CLOSED = 1 WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS AND 
		                                            PK_ID_CHEKITEM_GR_ABR_CON = @CHK_ITEM_ABN_CON_ID AND DECLARATION_TYPE = @DECLARATION_TYPE AND IS_REOCCURED = 0
                                                END
                                            END
                                            IF @PK_ID_CHEKITEM_GR_ABR_CON = 0
                                            BEGIN
                                            SET @PK_ID_CHEKITEM_GR_ABR_CON = NULL
                                            END
		                                    INSERT INTO TB_R_VEH_DEFECT_H(
		                                    PK_ID_CHEKITEM_GR_ABR_CON,PK_ID_VEHICLE,PK_ID_PROCESS,DEFECT_NO,DECLARATION_TYPE,DEFECT_SOURCE,DEFECT_PROIRITY,DEFECT_CATAGORY,PK_ID_AREA,VEHICLE_AREA,INSPECTION_CHECK_ITEM,
		                                    ABNORMILITY_CONDITION,DEFECT_PHOTO_PATH,DEFECT_RANK,DEFECT_RESP_SHOP,ACTUAL_VALUE,INSPECTION_DEPT,PROCESS_CD,IS_CLOSED,CREATED_BY,CREATED_DATE,VEHICLE_ENTRY,IS_REOCCURED,VEHICLE_ZONE,SL_NO,
											PK_ID_DEFECT_RANK,PK_ID_DEFECT_PROIRITY,PK_ID_DEFECT_RESP_SHOP,PK_ID_DEFECT_CATAGORY,PK_ID_INSPECTION_DEPT,PK_ID_VEHICLE_ZONE,PK_ID_CONDITION,PK_ID_CHECKITEM,TEMP_DEFECT_NO
		                                    )
		                                    VALUES(@PK_ID_CHEKITEM_GR_ABR_CON,@PK_ID_VEHICLE,@PK_ID_PROCESS,@DEFECT_NO,@DECLARATION_TYPE,@DEFECT_SOURCE,@PRIORITY,@CATEGORY,@AREA_ID,@AREA_NAME,
											@INSPECTION_CHECK_ITEM,@ABNORMAL_CONDITION_NAME,@PHOTO_PATH,@RANK,@SHOP,@ACTUAL_VALUE,@INSPECTION_DEPT,@PROCESS_CODE,@IS_CLOSED,@USER_ID,GETDATE(),@ENTRY_COUNT,0,@ZONE,@SL_NO,
											@PK_ID_DEFECT_RANK,@PK_ID_DEFECT_PROIRITY,@PK_ID_DEFECT_RESP_SHOP,@PK_ID_DEFECT_CATAGORY,@PK_ID_INSPECTION_DEPT,@PK_ID_VEHICLE_ZONE,@PK_ID_CONDITION,@PK_ID_CHECKITEM,@DEFECT_NO)
		                                    
											SELECT @@IDENTITY PK_ID_DEFECT";

                List<TB_R_VEH_DEFECT_H> tmpVehilceDefect = null;
                foreach (CheckItemDetails ocheckItem in ip.areaInspectionDetails)
                {
                    tmpVehilceDefect = new List<TB_R_VEH_DEFECT_H>();
                    if (ocheckItem.chkItemAbnConId == 0)
                    {
                        whereCondition = " WHERE PK_ID_VEHICLE = " + tmpVehicleDetails.PK_ID + " AND PK_ID_PROCESS = " + tmpProcessDetails.PK_ID + " AND ISNULL(PK_ID_CHEKITEM_GR_ABR_CON,0) = 0 AND PK_ID_AREA = " + ocheckItem.areaId + " AND DECLARATION_TYPE = " + ocheckItem.declarationType + " AND IS_CLOSED = 0 AND VEHICLE_ENTRY = " + tmpEntryCount.ENTRY_COUNT;
                    }
                    else
                    {
                        whereCondition = " WHERE PK_ID_VEHICLE = " + tmpVehicleDetails.PK_ID + " AND PK_ID_PROCESS = " + tmpProcessDetails.PK_ID + " AND PK_ID_CHEKITEM_GR_ABR_CON = " + ocheckItem.chkItemAbnConId + " AND DECLARATION_TYPE = " + ocheckItem.declarationType + " AND IS_CLOSED = 0 AND VEHICLE_ENTRY = " + tmpEntryCount.ENTRY_COUNT;
                    }
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehilceDefect);
                    if (rc < 0)
                    {
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    if (tmpVehilceDefect == null || tmpVehilceDefect.Count == 0)
                    {
                        sParamValues = new List<String>();
                        oDtMasterDetails = new DataTable();

                        sParamValues.Add(ocheckItem.chkItemAbnConId.ToString());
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
                        int conditionId = 0;
                        int checkItemId = 0;
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_RANK"].ToString(), out rankId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_PROIRITY"].ToString(), out priorityId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_RESP_SHOP"].ToString(), out shopId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_CATAGORY"].ToString(), out categoryId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_INSPECTION_DEPT"].ToString(), out deptId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_VEHICLE_ZONE"].ToString(), out zoneId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_CONDITION"].ToString(), out conditionId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_CHECKITEM"].ToString(), out checkItemId);

                        sParamValues.Add(defectCode);
                        sParamValues.Add(ocheckItem.chkItemAbnConId.ToString());
                        sParamValues.Add(ocheckItem.areaId.ToString());
                        sParamValues.Add(ocheckItem.declarationType.ToString()); ;
                        sParamValues.Add(ip.defectSource.ToString());
                        sParamValues.Add(ocheckItem.isClosed.ToString());
                        sParamValues.Add(ocheckItem.actualValue);
                        sParamValues.Add(tmpVehicleDetails.PK_ID.ToString());
                        sParamValues.Add(tmpProcessDetails.PK_ID.ToString());
                        sParamValues.Add(oDtMasterDetails.Rows[0]["SHOP"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["RANK"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["ZONE"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["ABNORMAL_CONDITION_NAME"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["INSPECTION_CHECK_ITEM"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["INSPECTION_DEPT"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["PHOTO_PATH"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["PRIORITY"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["CATEGORY"].ToString().Replace("'", "''"));
                        sParamValues.Add(tmpEntryCount.ENTRY_COUNT.ToString());
                        sParamValues.Add(ocheckItem.chkItemAbnConId.ToString());
                        sParamValues.Add(oDtMasterDetails.Rows[0]["AREA_NAME"].ToString().Replace("'", "''"));
                        sParamValues.Add(ip.userId);
                        sParamValues.Add(tmpProcessDetails.PROCESS_CODE);
                        sParamValues.Add(rankId.ToString());
                        sParamValues.Add(priorityId.ToString());
                        sParamValues.Add(shopId.ToString());
                        sParamValues.Add(categoryId.ToString());
                        sParamValues.Add(deptId.ToString());
                        sParamValues.Add(zoneId.ToString());
                        sParamValues.Add(conditionId.ToString());
                        sParamValues.Add(checkItemId.ToString());
                        SqlQuery = string.Format(SqlInsertQueryTemplate, sParamValues.ToArray());

                        QuerLists.Add(SqlQuery);
                        log.Info("Area defect Query: " + SqlQuery);
                    }
                }
            }
            #endregion

            log.Info("Area Inspection Defects Count: " + QuerLists.Count);

            if (QuerLists.Count > 0)
            {
                rc = dbc.ExecuteSql(ref errorMessage, QuerLists, ref oDsResults);
            }

            if (rc < 0)
            {
                InErrorOtherThanCameraDefect = -1;
                log.Error("Error - In Area Inspection: " + errorMessage);
                op.returnValue = rc;
                op.returnMessage = errorMessage;
            }
            if (rc >= 0)
            {
                if (oDsResults != null && oDsResults.Tables != null)
                {
                    for (int itr = 0; itr < oDsResults.Tables.Count; itr++)
                    {
                        if (oDsResults.Tables[itr].Rows != null && oDsResults.Tables[0].Rows.Count > 0)
                        {
                            pk_id = 0;
                            int.TryParse(oDsResults.Tables[itr].Rows[0]["PK_ID_DEFECT"].ToString(), out pk_id);
                            insertedPkIds.Add(pk_id);
                        }
                    }
                }
            }
            QuerLists = new List<string>();
            oDsResults = new DataSet();

            #region Spec inspection
            if (ip.specInspectionDetails != null && ip.specInspectionDetails.Count > 0)
            {
                sParamValues = new List<String>();
                SqlQueryMasterDataTemplate = @"
                                            DECLARE @ABNORMAL_CONDITION_NAME NVARCHAR(100)
                                            DECLARE @INSPECTION_CHECK_ITEM NVARCHAR(100)
                                            DECLARE @INSPECTION_DEPT NVARCHAR(100)
                                            DECLARE @PHOTO_PATH NVARCHAR(200)
											DECLARE @SHOP NVARCHAR(100)
											DECLARE @RANK NVARCHAR(100)
											DECLARE @ZONE NVARCHAR(100)
                                            DECLARE @CATEGORY NVARCHAR(100)
                                            DECLARE @PRIORITY NVARCHAR(100)
											DECLARE @PK_ID_DEFECT_RANK NUMERIC(18,0)
											DECLARE @PK_ID_DEFECT_PROIRITY NUMERIC(18,0)
											DECLARE @PK_ID_DEFECT_RESP_SHOP NUMERIC(18,0)
											DECLARE @PK_ID_DEFECT_CATAGORY NUMERIC(18,0)
											DECLARE @PK_ID_INSPECTION_DEPT NUMERIC(18,0)
											DECLARE @PK_ID_VEHICLE_ZONE NUMERIC(18,0)
											DECLARE @PK_ID_CONDITION NUMERIC(18,0)
											DECLARE @PK_ID_CHECKITEM NUMERIC(18,0)

											DECLARE @SPEC_CHECK_ITEM_MAP_ID NUMERIC(18,0)
											DECLARE @SELECTED_SPEC_CONDITION_ID NUMERIC(18,0)

											SET @SPEC_CHECK_ITEM_MAP_ID = {0}
											SET @SELECTED_SPEC_CONDITION_ID = {1}

                                            SELECT @ABNORMAL_CONDITION_NAME = SPEC_CONDITION,@PHOTO_PATH = PHOTO_PATH,@CATEGORY = DCM.DEFECT_CATAGORY_NAME,
											@PK_ID_CONDITION = SC.PK_ID,@PK_ID_DEFECT_CATAGORY = DCM.PK_ID FROM TB_M_SPEC_CONDITION SC WITH (NOLOCK)
                                            LEFT JOIN TB_M_DEFECT_CATAGORY_MASTER DCM WITH (NOLOCK) ON DCM.PK_ID = SC.PK_ID_DEFECT_CATEGORY
                                            WHERE SC.IS_ACTIVE = 1 AND SC.PK_ID = @SELECTED_SPEC_CONDITION_ID

                                            SELECT @INSPECTION_CHECK_ITEM = SCMTR.SPEC_CHECK_ITEM_NAME,@INSPECTION_DEPT = UDM.USER_DEPARTMENT_NAME,
											@SHOP = DRM.DEFECT_RESP_SHOP_NAME,@RANK = DRAM.DEFECT_RANK_NAME,@ZONE = ZM.ZONE_NAME,@PRIORITY = DPM.DEFECT_PRIORITY_NAME,
											@PK_ID_CHECKITEM = SCMTR.PK_ID,@PK_ID_INSPECTION_DEPT = UDM.PK_ID,@PK_ID_DEFECT_RESP_SHOP = DRM.PK_ID,@PK_ID_DEFECT_RANK = DRAM.PK_ID,
											@PK_ID_VEHICLE_ZONE = ZM.PK_ID,@PK_ID_DEFECT_PROIRITY = DPM.PK_ID
                                            FROM TB_M_SPEC_CHECKLIST_MAPPING SCM
                                            LEFT JOIN TB_M_SPEC_CHECKLIST_MASTER SCMTR WITH (NOLOCK) ON SCM.PK_ID_SPEC_CHECK_ITEM = SCMTR.PK_ID 
                                            LEFT JOIN TB_M_USER_DEPT_MASTER UDM WITH (NOLOCK) ON SCMTR.PK_ID_DEPARTMENT = UDM.PK_ID 
											LEFT JOIN TB_M_DEFECT_RESP_MASTER DRM WITH (NOLOCK) ON SCMTR.PK_ID_DEFECT_RESPONSIBILITY = DRM.PK_ID
											LEFT JOIN TB_M_DEFECT_RANK_MASTER DRAM WITH (NOLOCK) ON SCMTR.PK_ID_DEFECT_RANK = DRAM.PK_ID
                                            LEFT JOIN TB_M_DEFECT_PRIORITY_MASTER DPM WITH (NOLOCK) ON SCMTR.PK_ID_DEFECT_PRIORITY = DPM.PK_ID
											LEFT JOIN TB_M_ZONE_MASTER ZM WITH (NOLOCK) ON ZM.PK_ID = SCMTR.PK_ID_VEHICLE_ZONE
                                            WHERE SCM.IS_ACTIVE = 1 AND SCM.PK_ID = @SPEC_CHECK_ITEM_MAP_ID

											SELECT ISNULL(@ABNORMAL_CONDITION_NAME,'') ABNORMAL_CONDITION_NAME,ISNULL(@PHOTO_PATH,'') PHOTO_PATH,ISNULL(@CATEGORY,'') CATEGORY,ISNULL(@INSPECTION_CHECK_ITEM,'') INSPECTION_CHECK_ITEM,
											ISNULL(@INSPECTION_DEPT,'') INSPECTION_DEPT,ISNULL(@SHOP,'') SHOP,ISNULL(@RANK,'') RANK,ISNULL(@ZONE,'') ZONE,ISNULL(@PRIORITY,'') PRIORITY,
											@PK_ID_DEFECT_RANK PK_ID_DEFECT_RANK,@PK_ID_DEFECT_PROIRITY PK_ID_DEFECT_PROIRITY,@PK_ID_DEFECT_RESP_SHOP PK_ID_DEFECT_RESP_SHOP,@PK_ID_DEFECT_CATAGORY PK_ID_DEFECT_CATAGORY,
											@PK_ID_INSPECTION_DEPT PK_ID_INSPECTION_DEPT,@PK_ID_VEHICLE_ZONE PK_ID_VEHICLE_ZONE,@PK_ID_CONDITION PK_ID_CONDITION,@PK_ID_CHECKITEM PK_ID_CHECKITEM";

                SqlInsertQueryTemplate = @"	
                                            DECLARE @NEXT_SEQNO INT
                                            DECLARE @DEFECT_NO NVARCHAR(30)
                                            DECLARE @CODE NVARCHAR(30)
											DECLARE @PK_ID_VEHICLE INT
                                            DECLARE @PK_ID_PROCESS INT
											DECLARE @USER_ID VARCHAR(50)
											DECLARE @PROCESS_CODE VARCHAR(50)
											DECLARE @DECLARATION_TYPE NUMERIC(18,0)
											DECLARE @DEFECT_SOURCE NUMERIC(18,0)
											DECLARE @IS_CLOSED NUMERIC(18,0)
											DECLARE @SPEC_CHECK_ITEM_MAP_ID NUMERIC(18,0)
											DECLARE @SELECTED_SPEC_CONDITION_ID NUMERIC(18,0)
											DECLARE @ENTRY_COUNT NUMERIC(18,0)
											DECLARE @ABNORMAL_CONDITION_NAME NVARCHAR(100)
                                            DECLARE @INSPECTION_CHECK_ITEM NVARCHAR(100)
                                            DECLARE @INSPECTION_DEPT NVARCHAR(100)
                                            DECLARE @PHOTO_PATH NVARCHAR(200)
											DECLARE @SHOP NVARCHAR(100)
											DECLARE @RANK NVARCHAR(100)
											DECLARE @ZONE NVARCHAR(100)
                                            DECLARE @CATEGORY NVARCHAR(100)
                                            DECLARE @PRIORITY NVARCHAR(100)
											DECLARE @GALC_DEFECTDESC VARCHAR(100)
											DECLARE @SL_NO NUMERIC(18,0)
											DECLARE @PK_ID_DEFECT_RANK NUMERIC(18,0)
											DECLARE @PK_ID_DEFECT_PROIRITY NUMERIC(18,0)
											DECLARE @PK_ID_DEFECT_RESP_SHOP NUMERIC(18,0)
											DECLARE @PK_ID_DEFECT_CATAGORY NUMERIC(18,0)
											DECLARE @PK_ID_INSPECTION_DEPT NUMERIC(18,0)
											DECLARE @PK_ID_VEHICLE_ZONE NUMERIC(18,0)
											DECLARE @PK_ID_CONDITION NUMERIC(18,0)
											DECLARE @PK_ID_CHECKITEM NUMERIC(18,0)

                                            SET @CODE = '{0}'
											SET @PK_ID_VEHICLE = {1}
                                            SET @PK_ID_PROCESS = {2}
                                            SET @PROCESS_CODE = '{3}'
											SET @USER_ID = '{4}'
											SET @DECLARATION_TYPE = {5}
											SET @DEFECT_SOURCE = {6}
											SET @IS_CLOSED = {7}
											SET @SPEC_CHECK_ITEM_MAP_ID = {8}
											SET @SELECTED_SPEC_CONDITION_ID = {9}
											SET @ENTRY_COUNT = {10}
											SET @ABNORMAL_CONDITION_NAME = '{11}'
                                            SET @INSPECTION_CHECK_ITEM = '{12}'
                                            SET @INSPECTION_DEPT = '{13}'
                                            SET @PHOTO_PATH = '{14}'
											SET @SHOP = '{15}'
											SET @RANK = '{16}'
											SET @ZONE = '{17}'
                                            SET @CATEGORY = '{18}'
                                            SET @PRIORITY = '{19}'
											SET @GALC_DEFECTDESC = '{20}'
											SET @PK_ID_DEFECT_RANK = {21}
											SET @PK_ID_DEFECT_PROIRITY = {22}
											SET @PK_ID_DEFECT_RESP_SHOP = {23}
											SET @PK_ID_DEFECT_CATAGORY = {24}
											SET @PK_ID_INSPECTION_DEPT = {25}
											SET @PK_ID_VEHICLE_ZONE = {26}
											SET @PK_ID_CONDITION = {27}
											SET @PK_ID_CHECKITEM = {28}

                                            SELECT @DEFECT_NO = CONCAT(@CODE,'-',FORMAT(DAY(GETDATE()), '00'),FORMAT(MONTH(GETDATE()), '00'),YEAR(GETDATE()))

                                            IF EXISTS(SELECT 1 FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS AND 
		                                    PK_ID_SPEC_CHECK_ITEM_MAP = @SPEC_CHECK_ITEM_MAP_ID AND DECLARATION_TYPE = @DECLARATION_TYPE AND IS_REOCCURED = 0)
                                            BEGIN
                                                UPDATE TB_R_VEH_DEFECT_H SET IS_REOCCURED = 1,IS_CLOSED = 1 WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS AND 
		                                        PK_ID_SPEC_CHECK_ITEM_MAP = @SPEC_CHECK_ITEM_MAP_ID AND DECLARATION_TYPE = @DECLARATION_TYPE AND IS_REOCCURED = 0
                                            END

		                                    INSERT INTO TB_R_VEH_DEFECT_H(
											PK_ID_SPEC_CHECK_ITEM_MAP,PK_ID_SELECTED_SPEC_CON,PK_ID_VEHICLE,PK_ID_PROCESS,DEFECT_NO,DECLARATION_TYPE,DEFECT_SOURCE,DEFECT_PROIRITY,DEFECT_CATAGORY,
		                                    INSPECTION_CHECK_ITEM,ABNORMILITY_CONDITION,DEFECT_PHOTO_PATH,DEFECT_RANK,DEFECT_RESP_SHOP,INSPECTION_DEPT,PROCESS_CD,IS_CLOSED,CREATED_BY,CREATED_DATE,VEHICLE_ENTRY,IS_REOCCURED,VEHICLE_ZONE,DEFECT_DESCRIPTION,SL_NO,
											PK_ID_DEFECT_RANK,PK_ID_DEFECT_PROIRITY,PK_ID_DEFECT_RESP_SHOP,PK_ID_DEFECT_CATAGORY,PK_ID_INSPECTION_DEPT,PK_ID_VEHICLE_ZONE,PK_ID_CONDITION,PK_ID_CHECKITEM,TEMP_DEFECT_NO
											)
		                                    values(@SPEC_CHECK_ITEM_MAP_ID,@SELECTED_SPEC_CONDITION_ID,@PK_ID_VEHICLE,@PK_ID_PROCESS,@DEFECT_NO,@DECLARATION_TYPE,@DEFECT_SOURCE,@PRIORITY,@CATEGORY,@INSPECTION_CHECK_ITEM,
											@ABNORMAL_CONDITION_NAME,@PHOTO_PATH,@RANK,@SHOP,@INSPECTION_DEPT,@PROCESS_CODE,@IS_CLOSED,@USER_ID,GETDATE(),@ENTRY_COUNT,0,@ZONE,@GALC_DEFECTDESC,@SL_NO,
											@PK_ID_DEFECT_RANK,@PK_ID_DEFECT_PROIRITY,@PK_ID_DEFECT_RESP_SHOP,@PK_ID_DEFECT_CATAGORY,@PK_ID_INSPECTION_DEPT,@PK_ID_VEHICLE_ZONE,@PK_ID_CONDITION,@PK_ID_CHECKITEM,@DEFECT_NO)
		                                   
										    SELECT @@IDENTITY PK_ID_DEFECT";

                List<TB_R_VEH_DEFECT_H> tmpVehilceDefect = new List<TB_R_VEH_DEFECT_H>();
                tmpVehilceDefect = new List<TB_R_VEH_DEFECT_H>();
                string specIds = string.Join(",", ip.specInspectionDetails.Select(x=>x.specCheckItemMapId).ToArray() );

                whereCondition = " WHERE PK_ID_VEHICLE = " + tmpVehicleDetails.PK_ID + " AND PK_ID_PROCESS = " + tmpProcessDetails.PK_ID + " AND PK_ID_SPEC_CHECK_ITEM_MAP IN(" + specIds + ") AND DECLARATION_TYPE = 2 AND IS_CLOSED = 0 AND VEHICLE_ENTRY = " + tmpEntryCount.ENTRY_COUNT;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehilceDefect);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                foreach (SpecificationDetails oSpecDetails in ip.specInspectionDetails)
                {
                    var defects = tmpVehilceDefect.Where(x => x.PK_ID_SPEC_CHECK_ITEM_MAP == oSpecDetails.specCheckItemMapId);

                    if (defects == null || defects.Count() == 0)
                    {
                        sParamValues = new List<String>();
                        oDtMasterDetails = new DataTable();

                        sParamValues.Add(oSpecDetails.specCheckItemMapId.ToString());
                        sParamValues.Add(oSpecDetails.selectedSpecConditionId.ToString());
                        SqlQuery = string.Format(SqlQueryMasterDataTemplate, sParamValues.ToArray());
                        rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref oDtMasterDetails);

                        sParamValues = new List<string>();
                        SqlQuery = string.Empty;

                        int rankId = 0;
                        int priorityId = 0;
                        int shopId = 0;
                        int categoryId = 0;
                        int deptId = 0;
                        int zoneId = 0;
                        int conditionId = 0;
                        int checkItemId = 0;
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_RANK"].ToString(), out rankId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_PROIRITY"].ToString(), out priorityId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_RESP_SHOP"].ToString(), out shopId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_CATAGORY"].ToString(), out categoryId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_INSPECTION_DEPT"].ToString(), out deptId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_VEHICLE_ZONE"].ToString(), out zoneId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_CONDITION"].ToString(), out conditionId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_CHECKITEM"].ToString(), out checkItemId);

                        sParamValues.Add(defectCode);
                        sParamValues.Add(tmpVehicleDetails.PK_ID.ToString());
                        sParamValues.Add(tmpProcessDetails.PK_ID.ToString());
                        sParamValues.Add(tmpProcessDetails.PROCESS_CODE);
                        sParamValues.Add(ip.userId);
                        sParamValues.Add(oSpecDetails.declarationType.ToString());
                        sParamValues.Add(ip.defectSource.ToString());
                        sParamValues.Add(oSpecDetails.isClosed.ToString());
                        sParamValues.Add(oSpecDetails.specCheckItemMapId.ToString());
                        sParamValues.Add(oSpecDetails.selectedSpecConditionId.ToString());
                        sParamValues.Add(tmpEntryCount.ENTRY_COUNT.ToString());
                        sParamValues.Add(oDtMasterDetails.Rows[0]["ABNORMAL_CONDITION_NAME"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["INSPECTION_CHECK_ITEM"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["INSPECTION_DEPT"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["PHOTO_PATH"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["SHOP"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["RANK"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["ZONE"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["CATEGORY"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["PRIORITY"].ToString().Replace("'", "''"));
                        sParamValues.Add(oSpecDetails.GALCDefectDescription);
                        sParamValues.Add(rankId.ToString());
                        sParamValues.Add(priorityId.ToString());
                        sParamValues.Add(shopId.ToString());
                        sParamValues.Add(categoryId.ToString());
                        sParamValues.Add(deptId.ToString());
                        sParamValues.Add(zoneId.ToString());
                        sParamValues.Add(conditionId.ToString());
                        sParamValues.Add(checkItemId.ToString());
                        SqlQuery = string.Format(SqlInsertQueryTemplate, sParamValues.ToArray());

                        QuerLists.Add(SqlQuery);
                        log.Info("Spec defect Query: " + SqlQuery);
                    }
                }
            }
            #endregion

            log.Info("Spec Inspection Defects Count: " + QuerLists.Count);

            if (QuerLists.Count > 0)
            {
                rc = dbc.ExecuteSql(ref errorMessage, QuerLists, ref oDsResults);
            }

            if (rc < 0)
            {
                InErrorOtherThanCameraDefect = -1;
                log.Error("Error - In Area Inspection: " + errorMessage);
                op.returnValue = rc;
                op.returnMessage = errorMessage;
            }
            if (rc >= 0)
            {
                if (oDsResults != null && oDsResults.Tables != null)
                {
                    for (int itr = 0; itr < oDsResults.Tables.Count; itr++)
                    {
                        if (oDsResults.Tables[itr].Rows != null && oDsResults.Tables[0].Rows.Count > 0)
                        {
                            pk_id = 0;
                            int.TryParse(oDsResults.Tables[itr].Rows[0]["PK_ID_DEFECT"].ToString(), out pk_id);
                            insertedPkIds.Add(pk_id);
                        }
                    }
                }
            }
            QuerLists = new List<string>();
            oDsResults = new DataSet();

            #region Pending Areas
            if (ip.pendingAreaInspectionDetails != null && ip.pendingAreaInspectionDetails.Count > 0)
            {
                sParamValues = new List<String>();
                SqlQueryMasterDataTemplate = @"DECLARE @AREA_NAME NVARCHAR(50)
										DECLARE @DEFECT_DESCRIPTION VARCHAR(150)
                                        DECLARE @SHOP_NAME NVARCHAR(100)
										DECLARE @AREA_ID NUMERIC(18,0)
										DECLARE @PK_ID_REASON NUMERIC(18,0)
										DECLARE @PK_ID_DEFECT_RESP_SHOP NUMERIC(18,0)

										SET @AREA_ID = {0}
										SET @PK_ID_REASON = {1}

                                        SELECT @AREA_NAME = AREA_NAME FROM TB_M_AREA_MASTER WITH (NOLOCK) WHERE IS_ACTIVE = 1 AND PK_ID = @AREA_ID
										SELECT @DEFECT_DESCRIPTION = RM.REASON,@SHOP_NAME = DRM.DEFECT_RESP_SHOP_NAME,@PK_ID_DEFECT_RESP_SHOP = DRM.PK_ID FROM TB_M_REASON_MASTER RM WITH (NOLOCK)
                                        LEFT JOIN TB_M_DEFECT_RESP_MASTER DRM WITH (NOLOCK) ON DRM.PK_ID = RM.PK_ID_DEFECT_RESPONSIBILITY
                                        WHERE RM.IS_ACTIVE = 1 AND RM.PK_ID = @PK_ID_REASON

										SELECT ISNULL(@AREA_NAME,'') AREA_NAME,ISNULL(@DEFECT_DESCRIPTION,'') DEFECT_DESCRIPTION,ISNULL(@SHOP_NAME,'') SHOP_NAME,@PK_ID_DEFECT_RESP_SHOP PK_ID_DEFECT_RESP_SHOP";

                SqlInsertQueryTemplate = @"
                                         DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
                                        DECLARE @PK_ID_PROCESS NUMERIC(18,0)
                                        DECLARE @AREA_ID NUMERIC(18,0)
                                        DECLARE @DECLARATION_TYPE NUMERIC(18,0)
                                        DECLARE @IS_CLOSED NUMERIC(18,0)
                                        DECLARE @DEFECT_SOURCE NUMERIC(18,0)
                                        DECLARE @PK_ID_REASON NUMERIC(18,0)
                                        DECLARE @AREA_NAME NVARCHAR(50)
                                        DECLARE @DEFECT_DESCRIPTION VARCHAR(150)
                                        DECLARE @USER_ID VARCHAR(50)
                                        DECLARE @PROCESS_CODE VARCHAR(50)
                                        DECLARE @SHOP_NAME NVARCHAR(100)
                                        DECLARE @ENTRY_COUNT NUMERIC(18,0)
										DECLARE @SL_NO NUMERIC(18,0)
										DECLARE @PK_ID_DEFECT_RESP_SHOP NUMERIC(18,0)

                                        SET @PK_ID_VEHICLE = {0}
                                        SET @PK_ID_PROCESS = {1}
                                        SET @AREA_ID = {2}
                                        SET @DECLARATION_TYPE = {3}
                                        SET @IS_CLOSED = {4}
                                        SET @DEFECT_SOURCE = {5}
                                        SET @PK_ID_REASON = {6}
                                        SET @AREA_NAME = '{7}'
                                        SET @DEFECT_DESCRIPTION = '{8}'
                                        SET @USER_ID = '{9}'
                                        SET @PROCESS_CODE = '{10}'
                                        SET @SHOP_NAME = '{11}'
                                        SET @ENTRY_COUNT = {12}
										SET @PK_ID_DEFECT_RESP_SHOP = {13}
										
                                        IF EXISTS(SELECT 1 FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS AND 
                                        PK_ID_AREA = @AREA_ID AND DECLARATION_TYPE = @DECLARATION_TYPE AND IS_REOCCURED = 0)
                                            BEGIN
                                                UPDATE TB_R_VEH_DEFECT_H SET IS_REOCCURED = 1,IS_CLOSED = 1 WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS AND 
                                            PK_ID_AREA = @AREA_ID AND DECLARATION_TYPE = @DECLARATION_TYPE AND IS_REOCCURED = 0
                                        END

                                        INSERT INTO TB_R_VEH_DEFECT_H(PK_ID_VEHICLE,PK_ID_PROCESS,DECLARATION_TYPE,DEFECT_SOURCE,PK_ID_AREA,VEHICLE_AREA,DEFECT_DESCRIPTION,PROCESS_CD,DEFECT_RESP_SHOP,
                                        IS_CLOSED,CREATED_BY,CREATED_DATE,VEHICLE_ENTRY,IS_REOCCURED,PK_ID_REASON,SL_NO,PK_ID_DEFECT_RESP_SHOP
                                        )
                                        VALUES(@PK_ID_VEHICLE,@PK_ID_PROCESS,@DECLARATION_TYPE,@DEFECT_SOURCE,@AREA_ID,@AREA_NAME,@DEFECT_DESCRIPTION,@PROCESS_CODE,@SHOP_NAME,@IS_CLOSED,@USER_ID,GETDATE(),@ENTRY_COUNT,0,@PK_ID_REASON,@SL_NO,@PK_ID_DEFECT_RESP_SHOP)

										SELECT @@IDENTITY PK_ID_DEFECT";

                List<TB_R_VEH_DEFECT_H> tmpVehilceDefect = new List<TB_R_VEH_DEFECT_H>();
                tmpVehilceDefect = new List<TB_R_VEH_DEFECT_H>();
                string areaIds = string.Join(",", ip.pendingAreaInspectionDetails.Select(x => x.areaId).ToArray());

                whereCondition = " WHERE PK_ID_VEHICLE = " + tmpVehicleDetails.PK_ID + " AND PK_ID_PROCESS = " + tmpProcessDetails.PK_ID + " AND ISNULL(PK_ID_AREA,0) IN(" + areaIds + ") AND DECLARATION_TYPE = 5 AND IS_CLOSED = 0 AND VEHICLE_ENTRY = " + tmpEntryCount.ENTRY_COUNT;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehilceDefect);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                foreach (PendingAreaInspectionDetails oAreaDetails in ip.pendingAreaInspectionDetails)
                {
                    var defects = tmpVehilceDefect.Where(x => x.PK_ID_AREA == oAreaDetails.areaId);

                    if (defects == null || defects.Count() == 0)
                    {
                        sParamValues = new List<String>();
                        oDtMasterDetails = new DataTable();

                        sParamValues.Add(oAreaDetails.areaId.ToString());
                        sParamValues.Add(oAreaDetails.reasonId.ToString());
                        SqlQuery = string.Format(SqlQueryMasterDataTemplate, sParamValues.ToArray());
                        rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref oDtMasterDetails);

                        sParamValues = new List<string>();
                        SqlQuery = string.Empty;

                        int shopId = 0;
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_RESP_SHOP"].ToString(), out shopId);

                        sParamValues.Add(tmpVehicleDetails.PK_ID.ToString());
                        sParamValues.Add(tmpProcessDetails.PK_ID.ToString());
                        sParamValues.Add(oAreaDetails.areaId.ToString());
                        sParamValues.Add(oAreaDetails.declarationType.ToString());
                        sParamValues.Add(oAreaDetails.isClosed.ToString());
                        sParamValues.Add(ip.defectSource.ToString());
                        sParamValues.Add(oAreaDetails.reasonId.ToString());
                        sParamValues.Add(oDtMasterDetails.Rows[0]["AREA_NAME"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["DEFECT_DESCRIPTION"].ToString().Replace("'", "''"));
                        sParamValues.Add(ip.userId);
                        sParamValues.Add(tmpProcessDetails.PROCESS_CODE);
                        sParamValues.Add(oDtMasterDetails.Rows[0]["SHOP_NAME"].ToString().Replace("'", "''"));
                        sParamValues.Add(tmpEntryCount.ENTRY_COUNT.ToString());
                        sParamValues.Add(shopId.ToString());
                        SqlQuery = string.Format(SqlInsertQueryTemplate, sParamValues.ToArray());

                        QuerLists.Add(SqlQuery);
                        log.Info("Pending Area defect Query: " + SqlQuery);
                    }
                }
            }
            #endregion

            log.Info("Pending areas Defects Count: " + QuerLists.Count);

            if (QuerLists.Count > 0)
            {
                rc = dbc.ExecuteSql(ref errorMessage, QuerLists, ref oDsResults);
            }

            if (rc < 0)
            {
                InErrorOtherThanCameraDefect = -1;
                log.Error("Error - In Area Inspection: " + errorMessage);
                op.returnValue = rc;
                op.returnMessage = errorMessage;
            }
            if (rc >= 0)
            {
                if (oDsResults != null && oDsResults.Tables != null)
                {
                    for (int itr = 0; itr < oDsResults.Tables.Count; itr++)
                    {
                        if (oDsResults.Tables[itr].Rows != null && oDsResults.Tables[0].Rows.Count > 0)
                        {
                            pk_id = 0;
                            int.TryParse(oDsResults.Tables[itr].Rows[0]["PK_ID_DEFECT"].ToString(), out pk_id);
                            insertedPkIds.Add(pk_id);
                        }
                    }
                }
            }
            QuerLists = new List<string>();
            oDsResults = new DataSet();

            #region Pending Specs
            if (ip.pendingSpecInspectionDetails != null && ip.pendingSpecInspectionDetails.Count > 0)
            {
                sParamValues = new List<String>();
                SqlQueryMasterDataTemplate = @"DECLARE @PK_ID_REASON NUMERIC(18,0)
										DECLARE @INSPECTION_CHECK_ITEM NVARCHAR(100)
                                        DECLARE @INSPECTION_DEPT NVARCHAR(100)
										DECLARE @SHOP NVARCHAR(100)
										DECLARE @RANK NVARCHAR(100)
										DECLARE @ZONE NVARCHAR(100)
										DECLARE @PRIORITY NVARCHAR(100)
										DECLARE @SPEC_ID NUMERIC(18,0)
										DECLARE @PK_ID_DEFECT_RANK NUMERIC(18,0)
										DECLARE @PK_ID_DEFECT_PROIRITY NUMERIC(18,0)
										DECLARE @PK_ID_DEFECT_RESP_SHOP NUMERIC(18,0)
										DECLARE @PK_ID_INSPECTION_DEPT NUMERIC(18,0)
										DECLARE @PK_ID_VEHICLE_ZONE NUMERIC(18,0)
										DECLARE @PK_ID_CHECKITEM NUMERIC(18,0)

										SET @SPEC_ID = {0}

										SELECT @PK_ID_REASON = RM.PK_ID FROM TB_M_REASON_MASTER RM
                                        WHERE RM.IS_ACTIVE = 1 AND RM.REASON = 'INSPECTION MISS'

                                        SELECT @INSPECTION_CHECK_ITEM = SCMTR.SPEC_CHECK_ITEM_NAME,@INSPECTION_DEPT = UDM.USER_DEPARTMENT_NAME, 
										@SHOP = DRM.DEFECT_RESP_SHOP_NAME,@RANK = DRAM.DEFECT_RANK_NAME,@ZONE = ZM.ZONE_NAME,@PRIORITY = DPM.DEFECT_PRIORITY_NAME,
										@PK_ID_DEFECT_RANK = DRAM.PK_ID,@PK_ID_DEFECT_PROIRITY = DPM.PK_ID,@PK_ID_DEFECT_RESP_SHOP = DRM.PK_ID,
										@PK_ID_INSPECTION_DEPT = UDM.PK_ID,@PK_ID_VEHICLE_ZONE = ZM.PK_ID,@PK_ID_CHECKITEM = SCMTR.PK_ID
										FROM TB_M_SPEC_CHECKLIST_MAPPING SCM WITH (NOLOCK)
                                        JOIN TB_M_SPEC_CHECKLIST_MASTER SCMTR WITH (NOLOCK) ON SCM.PK_ID_SPEC_CHECK_ITEM = SCMTR.PK_ID 
										LEFT JOIN TB_M_DEFECT_RESP_MASTER DRM WITH (NOLOCK) ON SCMTR.PK_ID_DEFECT_RESPONSIBILITY = DRM.PK_ID
										LEFT JOIN TB_M_DEFECT_RANK_MASTER DRAM WITH (NOLOCK) ON SCMTR.PK_ID_DEFECT_RANK = DRAM.PK_ID
										LEFT JOIN TB_M_DEFECT_PRIORITY_MASTER DPM WITH (NOLOCK) ON SCMTR.PK_ID_DEFECT_PRIORITY = DPM.PK_ID
										LEFT JOIN TB_M_ZONE_MASTER ZM WITH (NOLOCK) ON ZM.PK_ID = SCMTR.PK_ID_VEHICLE_ZONE
                                        LEFT JOIN TB_M_USER_DEPT_MASTER UDM WITH (NOLOCK) ON SCMTR.PK_ID_DEPARTMENT = UDM.PK_ID WHERE SCM.IS_ACTIVE = 1 AND SCM.PK_ID = @SPEC_ID


										SELECT ISNULL(@PK_ID_REASON,0) PK_ID_REASON,ISNULL(@INSPECTION_CHECK_ITEM,'') INSPECTION_CHECK_ITEM,ISNULL(@INSPECTION_DEPT,'') INSPECTION_DEPT, 
										ISNULL(@SHOP,'') SHOP,ISNULL(@RANK,'') RANK,ISNULL(@ZONE,'') ZONE,ISNULL(@PRIORITY,'') PRIORITY,
										@PK_ID_DEFECT_RANK PK_ID_DEFECT_RANK,@PK_ID_DEFECT_PROIRITY PK_ID_DEFECT_PROIRITY,@PK_ID_DEFECT_RESP_SHOP PK_ID_DEFECT_RESP_SHOP,
										@PK_ID_INSPECTION_DEPT PK_ID_INSPECTION_DEPT,@PK_ID_VEHICLE_ZONE PK_ID_VEHICLE_ZONE,@PK_ID_CHECKITEM PK_ID_CHECKITEM";

                SqlInsertQueryTemplate = @"
                                        DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
                                        DECLARE @PK_ID_PROCESS NUMERIC(18,0)
                                        DECLARE @SPEC_ID NUMERIC(18,0)
                                        DECLARE @INSPECTION_CHECK_ITEM NVARCHAR(100)
                                        DECLARE @INSPECTION_DEPT NVARCHAR(100)
                                        DECLARE @SHOP NVARCHAR(100)
                                        DECLARE @RANK NVARCHAR(100)
                                        DECLARE @ZONE NVARCHAR(100)
                                        DECLARE @PRIORITY NVARCHAR(100)
                                        DECLARE @DEFECT_DESCRIPTION VARCHAR(150)
                                        DECLARE @DECLARATION_TYPE NUMERIC(18,0)
                                        DECLARE @IS_CLOSED NUMERIC(18,0)
                                        DECLARE @DEFECT_SOURCE NUMERIC(18,0)
                                        DECLARE @PROCESS_CODE VARCHAR(100)
										DECLARE @PK_ID_REASON NUMERIC(18,0)
										DECLARE @USER_ID VARCHAR(100)
										DECLARE @ENTRY_COUNT NUMERIC(18,0)
										DECLARE @SL_NO NUMERIC(18,0)
										DECLARE @PK_ID_DEFECT_RANK NUMERIC(18,0)
										DECLARE @PK_ID_DEFECT_PROIRITY NUMERIC(18,0)
										DECLARE @PK_ID_DEFECT_RESP_SHOP NUMERIC(18,0)
										DECLARE @PK_ID_INSPECTION_DEPT NUMERIC(18,0)
										DECLARE @PK_ID_VEHICLE_ZONE NUMERIC(18,0)
										DECLARE @PK_ID_CHECKITEM NUMERIC(18,0)

                                        SET @PK_ID_VEHICLE = {0}
                                        SET @PK_ID_PROCESS = {1}
                                        SET @SPEC_ID = {2}
                                        SET @INSPECTION_CHECK_ITEM = '{3}'
                                        SET @INSPECTION_DEPT = '{4}'
                                        SET @SHOP = '{5}'
                                        SET @RANK = '{6}'
                                        SET @ZONE = '{7}'
                                        SET @PRIORITY = '{8}'
                                        SET @DEFECT_DESCRIPTION = '{9}'
                                        SET @DECLARATION_TYPE = {10}
                                        SET @IS_CLOSED = {11}
                                        SET @DEFECT_SOURCE = {12}
                                        SET @PROCESS_CODE = '{13}'
										SET @PK_ID_REASON = {14}
										SET @USER_ID = '{15}'
										SET @ENTRY_COUNT = {16}
										SET @PK_ID_DEFECT_RANK = {17}
										SET @PK_ID_DEFECT_PROIRITY = {18}
										SET @PK_ID_DEFECT_RESP_SHOP = {19}
										SET @PK_ID_INSPECTION_DEPT = {20}
										SET @PK_ID_VEHICLE_ZONE = {21}
										SET @PK_ID_CHECKITEM = {22}
										
                                        IF EXISTS(SELECT 1 FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS AND 
                                        PK_ID_SPEC_CHECK_ITEM_MAP = @SPEC_ID  AND DECLARATION_TYPE = @DECLARATION_TYPE AND IS_REOCCURED = 0)
                                        BEGIN
                                        UPDATE TB_R_VEH_DEFECT_H SET IS_REOCCURED = 1,IS_CLOSED = 1 WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS AND 
                                                                                    PK_ID_SPEC_CHECK_ITEM_MAP = @SPEC_ID  AND DECLARATION_TYPE = @DECLARATION_TYPE AND IS_REOCCURED = 0
                                        END

                                        INSERT INTO TB_R_VEH_DEFECT_H(PK_ID_SPEC_CHECK_ITEM_MAP,PK_ID_VEHICLE,PK_ID_PROCESS,DECLARATION_TYPE,DEFECT_SOURCE,DEFECT_PROIRITY,
                                        INSPECTION_CHECK_ITEM,INSPECTION_DEPT,DEFECT_DESCRIPTION,PROCESS_CD,IS_CLOSED,DEFECT_RANK,DEFECT_RESP_SHOP,VEHICLE_ZONE,PK_ID_REASON,
                                        CREATED_BY,CREATED_DATE,VEHICLE_ENTRY,IS_REOCCURED,SL_NO,
										PK_ID_DEFECT_RANK,PK_ID_DEFECT_PROIRITY,PK_ID_DEFECT_RESP_SHOP,PK_ID_INSPECTION_DEPT,PK_ID_VEHICLE_ZONE,PK_ID_CHECKITEM)
                                        VALUES(@SPEC_ID,@PK_ID_VEHICLE,@PK_ID_PROCESS,@DECLARATION_TYPE,@DEFECT_SOURCE,@PRIORITY,@INSPECTION_CHECK_ITEM,@INSPECTION_DEPT,
                                        @DEFECT_DESCRIPTION,@PROCESS_CODE,@IS_CLOSED,@RANK,@SHOP,@ZONE,@PK_ID_REASON,@USER_ID,GETDATE(),@ENTRY_COUNT,0,@SL_NO,
										@PK_ID_DEFECT_RANK,@PK_ID_DEFECT_PROIRITY,@PK_ID_DEFECT_RESP_SHOP,@PK_ID_INSPECTION_DEPT,@PK_ID_VEHICLE_ZONE,@PK_ID_CHECKITEM)

										SELECT @@IDENTITY PK_ID_DEFECT";

                List<TB_R_VEH_DEFECT_H> tmpVehilceDefect = new List<TB_R_VEH_DEFECT_H>();
                tmpVehilceDefect = new List<TB_R_VEH_DEFECT_H>();
                string specIDs = string.Join(",", ip.pendingSpecInspectionDetails.Select(x => x.specId).ToArray());

                whereCondition = " WHERE PK_ID_VEHICLE = " + tmpVehicleDetails.PK_ID + " AND PK_ID_PROCESS = " + tmpProcessDetails.PK_ID + " AND PK_ID_SPEC_CHECK_ITEM_MAP IN(" + specIDs + ") AND DECLARATION_TYPE = 6 AND IS_CLOSED = 0 AND VEHICLE_ENTRY = " + tmpEntryCount.ENTRY_COUNT;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehilceDefect);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                foreach (PendingSpecInspectionDetails oSpecDetails in ip.pendingSpecInspectionDetails)
                {
                    var defects = tmpVehilceDefect.Where(x => x.PK_ID_SPEC_CHECK_ITEM_MAP == oSpecDetails.specId);

                    if (defects == null || defects.Count() == 0)
                    {
                        sParamValues = new List<String>();
                        oDtMasterDetails = new DataTable();

                        sParamValues.Add(oSpecDetails.specId.ToString());
                        SqlQuery = string.Format(SqlQueryMasterDataTemplate, sParamValues.ToArray());
                        rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref oDtMasterDetails);

                        sParamValues = new List<string>();
                        SqlQuery = string.Empty;

                        int reasonId = 0;
                        int rankId = 0;
                        int priorityId = 0;
                        int shopId = 0;
                        int deptId = 0;
                        int zoneId = 0;
                        int checkItemId = 0;
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_RANK"].ToString(), out rankId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_PROIRITY"].ToString(), out priorityId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_RESP_SHOP"].ToString(), out shopId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_INSPECTION_DEPT"].ToString(), out deptId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_VEHICLE_ZONE"].ToString(), out zoneId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_CHECKITEM"].ToString(), out checkItemId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_REASON"].ToString(), out reasonId);

                        sParamValues.Add(tmpVehicleDetails.PK_ID.ToString());
                        sParamValues.Add(tmpProcessDetails.PK_ID.ToString());
                        sParamValues.Add(oSpecDetails.specId.ToString());
                        sParamValues.Add(oDtMasterDetails.Rows[0]["INSPECTION_CHECK_ITEM"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["INSPECTION_DEPT"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["SHOP"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["RANK"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["ZONE"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["PRIORITY"].ToString().Replace("'", "''"));
                        sParamValues.Add(oSpecDetails.defectDescription.Replace("'", "''"));
                        sParamValues.Add(oSpecDetails.declarationType.ToString());
                        sParamValues.Add(oSpecDetails.isClosed.ToString());
                        sParamValues.Add(ip.defectSource.ToString());
                        sParamValues.Add(tmpProcessDetails.PROCESS_CODE);
                        sParamValues.Add(reasonId.ToString());
                        sParamValues.Add(ip.userId);
                        sParamValues.Add(tmpEntryCount.ENTRY_COUNT.ToString());
                        sParamValues.Add(rankId.ToString());
                        sParamValues.Add(priorityId.ToString());
                        sParamValues.Add(shopId.ToString());
                        sParamValues.Add(deptId.ToString());
                        sParamValues.Add(zoneId.ToString());
                        sParamValues.Add(checkItemId.ToString());
                        SqlQuery = string.Format(SqlInsertQueryTemplate, sParamValues.ToArray());

                        QuerLists.Add(SqlQuery);
                        log.Info("Pending Spec defect Query: " + SqlQuery);
                    }
                }
            }
            #endregion

            log.Info("Pending Spec Defects Count: " + QuerLists.Count);

            if (QuerLists.Count > 0)
            {
                rc = dbc.ExecuteSql(ref errorMessage, QuerLists, ref oDsResults);
            }

            if (rc < 0)
            {
                InErrorOtherThanCameraDefect = -1;
                log.Error("Error - In Pending spec: " + errorMessage);
                op.returnValue = rc;
                op.returnMessage = errorMessage;
            }
            if (rc >= 0)
            {
                if (oDsResults != null && oDsResults.Tables != null)
                {
                    for (int itr = 0; itr < oDsResults.Tables.Count; itr++)
                    {
                        if (oDsResults.Tables[itr].Rows != null && oDsResults.Tables[0].Rows.Count > 0)
                        {
                            pk_id = 0;
                            int.TryParse(oDsResults.Tables[itr].Rows[0]["PK_ID_DEFECT"].ToString(), out pk_id);
                            insertedPkIds.Add(pk_id);
                        }
                    }
                }
            }
            QuerLists = new List<string>();
            oDsResults = new DataSet();

            if (InErrorOtherThanCameraDefect == 0)
            {
                #region Defects
                if (ip.defects != null && ip.defects.Count > 0)
                {
                    sParamValues = new List<String>();
                    SqlQueryMasterDataTemplate = @"DECLARE @SHOP_NAME NVARCHAR(100)
									DECLARE @AREA_NAME NVARCHAR(100)
									DECLARE @DEFECT_RANK NVARCHAR(100)
                                    DECLARE @CATEGORY_NAME NVARCHAR(50)
                                    DECLARE @SHOP_ID NUMERIC(18,0)
                                    DECLARE @CATEGORY_ID NUMERIC(18,0)
                                    DECLARE @AREA_ID NUMERIC(18,0)
                                    DECLARE @RANK_ID NUMERIC(18,0)
									DECLARE @PK_ID_DEFECT_RANK NUMERIC(18,0)
									DECLARE @PK_ID_DEFECT_RESP_SHOP NUMERIC(18,0)
									DECLARE @PK_ID_DEFECT_CATAGORY NUMERIC(18,0)

                                    SET @AREA_ID = {0}
                                    SET @RANK_ID = {1}
                                    SET @SHOP_ID = {2}
                                    SET @CATEGORY_ID = {3}

                                    SELECT @AREA_NAME = AREA_MAIN_NAME FROM TB_M_AREA_MAIN WITH (NOLOCK) WHERE IS_ACTIVE = 1 AND PK_ID = @AREA_ID
                                    SELECT @DEFECT_RANK = DEFECT_RANK_NAME,@PK_ID_DEFECT_RANK = PK_ID FROM TB_M_DEFECT_RANK_MASTER WITH (NOLOCK) WHERE IS_ACTIVE = 1 AND PK_ID = @RANK_ID
                                    SELECT @SHOP_NAME = DEFECT_RESP_SHOP_NAME,@PK_ID_DEFECT_RESP_SHOP = PK_ID FROM TB_M_DEFECT_RESP_MASTER WITH (NOLOCK) WHERE IS_ACTIVE = 1 AND PK_ID = @SHOP_ID
                                    SELECT @CATEGORY_NAME = DEFECT_CATAGORY_NAME,@PK_ID_DEFECT_CATAGORY = PK_ID FROM TB_M_DEFECT_CATAGORY_MASTER WITH (NOLOCK) WHERE IS_ACTIVE = 1 AND PK_ID = @CATEGORY_ID

                                    SELECT @PK_ID_DEFECT_RANK PK_ID_DEFECT_RANK,@PK_ID_DEFECT_RESP_SHOP PK_ID_DEFECT_RESP_SHOP,@PK_ID_DEFECT_CATAGORY PK_ID_DEFECT_CATAGORY,ISNULL(@AREA_NAME,'') AREA_NAME,ISNULL(@DEFECT_RANK,'') DEFECT_RANK,
									ISNULL(@SHOP_NAME,'') SHOP_NAME,ISNULL(@CATEGORY_NAME,'') CATEGORY_NAME";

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
                                        DECLARE @AREA_ID NUMERIC(18,0)
										DECLARE @SL_NO NUMERIC(18,0)
										DECLARE @PK_ID_DEFECT_RANK NUMERIC(18,0)
										DECLARE @PK_ID_DEFECT_RESP_SHOP NUMERIC(18,0)
										DECLARE @PK_ID_DEFECT_CATAGORY NUMERIC(18,0)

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

                                        SELECT @DEFECT_NO = CONCAT(@CODE,'-',FORMAT(DAY(GETDATE()), '00'),FORMAT(MONTH(GETDATE()), '00'),YEAR(GETDATE()))

                                        INSERT INTO TB_R_VEH_DEFECT_H(
                                        PK_ID_VEHICLE,PK_ID_PROCESS,DEFECT_NO,DECLARATION_TYPE,DEFECT_SOURCE,PK_ID_AREA,VEHICLE_AREA,DEFECT_PHOTO_PATH,DEFECT_RANK,DEFECT_RESP_SHOP,
                                        DEFECT_CATAGORY,DEFECT_DESCRIPTION,PROCESS_CD,IS_CLOSED,CREATED_BY,CREATED_DATE,VEHICLE_ENTRY,IS_REOCCURED,SL_NO,PK_ID_DEFECT_RANK,PK_ID_DEFECT_RESP_SHOP,PK_ID_DEFECT_CATAGORY,TEMP_DEFECT_NO)
                                        VALUES(@PK_ID_VEHICLE,@PK_ID_PROCESS,@DEFECT_NO,@DECLARATION_TYPE,@DEFECT_SOURCE,@AREA_ID,@AREA_NAME,CONCAT(@DEFECT_IMAGEPATH,@DEFECT_NO,'.jpg'),@DEFECT_RANK,@SHOP_NAME,
                                        @CATEGORY_NAME,@DEFECT_DESCRIPTION,@PROCESS_CODE,@IS_CLOSED,@USER_ID,GETDATE(),@ENTRY_COUNT + 1,0,@SL_NO,@PK_ID_DEFECT_RANK,@PK_ID_DEFECT_RESP_SHOP,@PK_ID_DEFECT_CATAGORY,@DEFECT_NO)

                                        SELECT @@IDENTITY PK_ID_DEFECT,@TEMP_FILE_PATH TEMP_PATH";

                    foreach (DefectInfo oDefectsDetails in ip.defects)
                    {
                        oTempFilePath = String.Empty;
                        SqlQuery = String.Empty;
                        sParamValues = new List<String>();
                        oDtMasterDetails = new DataTable();
                        if (oDefectsDetails.defectImageInByte != null)
                        {
                            //guid is generated to avoid duplication of file name
                            Guid guid = Guid.NewGuid();
                            oTempFilePath = ip.defectImagePath + "TempDefect\\" + DateTime.Now.ToString("yyyyMMddHHss") + "_" + guid.ToString("N").Substring(0, 10) + ".jpg";
                            System.IO.File.WriteAllBytes(oTempFilePath, oDefectsDetails.defectImageInByte);
                        }   

                        sParamValues.Add(oDefectsDetails.areaId.ToString());
                        sParamValues.Add(oDefectsDetails.rankId.ToString());
                        sParamValues.Add(oDefectsDetails.shopId.ToString());
                        sParamValues.Add(oDefectsDetails.categoryId.ToString());
                        SqlQuery = string.Format(SqlQueryMasterDataTemplate, sParamValues.ToArray());
                        rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref oDtMasterDetails);

                        sParamValues = new List<string>();
                        SqlQuery = string.Empty;

                        int rankId = 0;
                        int shopId = 0;
                        int categoryId = 0;
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_RANK"].ToString(), out rankId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_RESP_SHOP"].ToString(), out shopId);
                        int.TryParse(oDtMasterDetails.Rows[0]["PK_ID_DEFECT_CATAGORY"].ToString(), out categoryId);

                        sParamValues.Add(tmpVehicleDetails.PK_ID.ToString());
                        sParamValues.Add(tmpProcessDetails.PK_ID.ToString());
                        sParamValues.Add(tmpProcessDetails.PROCESS_CODE);
                        sParamValues.Add(ip.userId);
                        sParamValues.Add(ip.defectSource.ToString());
                        sParamValues.Add(oDefectsDetails.isClosed.ToString());
                        sParamValues.Add(oDtMasterDetails.Rows[0]["AREA_NAME"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["DEFECT_RANK"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["SHOP_NAME"].ToString().Replace("'", "''"));
                        sParamValues.Add(oDtMasterDetails.Rows[0]["CATEGORY_NAME"].ToString().Replace("'", "''"));
                        sParamValues.Add(tmpEntryCount.ENTRY_COUNT.ToString());
                        sParamValues.Add(oDefectsDetails.declarationType.ToString());
                        sParamValues.Add(oDefectsDetails.defectDescription.Replace("'", "''"));
                        sParamValues.Add(ip.defectImagePath);
                        sParamValues.Add(oTempFilePath);
                        sParamValues.Add(ip.lineCode);
                        sParamValues.Add(oDefectsDetails.areaId.ToString());
                        sParamValues.Add(defectCode);
                        sParamValues.Add(rankId.ToString());
                        sParamValues.Add(shopId.ToString());
                        sParamValues.Add(categoryId.ToString());
                        SqlQuery = string.Format(SqlInsertQueryTemplate, sParamValues.ToArray());
                        TempFilePaths.Add(oTempFilePath);

                        QuerLists.Add(SqlQuery);
                        log.Info("Defect/Declaration Query: " + SqlQuery);

                    }
                }
                #endregion

                if (QuerLists.Count > 0)
                {
                    rc = dbc.ExecuteSql(ref errorMessage, QuerLists, ref oDsResults);
                }
                if (rc < 0)
                {
                    log.Error("Error - Declaration/Added defects: " + errorMessage);
                    op.returnValue = rc;
                    op.returnMessage = errorMessage;
                    return rc;
                }

                if (rc >= 0)
                {
                    if (oDsResults != null && oDsResults.Tables != null)
                    {
                        for (int itr = 0; itr < ip.defects.Count; itr++)
                        {
                            if (oDsResults.Tables[itr].Rows != null && oDsResults.Tables[0].Rows.Count > 0)
                            {
                                pk_id = 0;
                                int.TryParse(oDsResults.Tables[itr].Rows[0]["PK_ID_DEFECT"].ToString(), out pk_id);
                                insertedPkIds.Add(pk_id);

                                string defectNo = pk_id.ToString();
                                oTempFilePath = oDsResults.Tables[itr].Rows[0]["TEMP_PATH"].ToString();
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
                else
                {
                    foreach (String oSql in TempFilePaths)
                    {
                        File.Delete(oSql);
                    }
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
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

            if (insertedPkIds.Count > 0)
            {
                string InsertedIds = string.Join(",", insertedPkIds);

                string filePathQuery = "UPDATE TB_R_VEH_DEFECT_H SET DEFECT_PHOTO_PATH = CONCAT('" + ip.defectImagePath + "',PK_ID,'.jpg') where DECLARATION_TYPE in (3,4) AND PK_ID IN(" + InsertedIds + ")";

                rc = dbc.ExecuteSql(ref errorMessage, filePathQuery);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnValue = rc;
                    op.returnMessage = errorMessage;
                    return rc;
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

                //string SlNoUpdationQuery = @"WITH CTE AS(
                //                            SELECT PK_ID_VEHICLE,PK_ID,ROW_NUMBER() OVER(PARTITION BY PK_ID_VEHICLE ORDER BY CREATED_DATE) SLNO FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) WHERE PK_ID_VEHICLE = {0}
                //                            )
                //                            UPDATE VDH SET SL_NO = CTE.SLNO FROM CTE
                //                            JOIN TB_R_VEH_DEFECT_H VDH ON VDH.PK_ID = CTE.PK_ID WHERE VDH.PK_ID IN({1})";
                string SlNoUpdationQuery = @"WITH CTE AS(
                                            SELECT PK_ID_VEHICLE,PK_ID,ROW_NUMBER() OVER(PARTITION BY PK_ID_VEHICLE ORDER BY CREATED_DATE) SLNO FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) WHERE PK_ID_VEHICLE = {0}
                                            )
                                            UPDATE VDH
                                            SET SL_NO = CTE.SLNO
                                            FROM TB_R_VEH_DEFECT_H VDH
                                            INNER JOIN CTE ON VDH.PK_ID = CTE.PK_ID
                                            WHERE VDH.PK_ID IN ({1})";

                sParamValues = new List<string>();
                sParamValues.Add(tmpVehicleDetails.PK_ID.ToString());
                sParamValues.Add(InsertedIds);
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

            return rc;
        }
    }
}
