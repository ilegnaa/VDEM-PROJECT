using System;
using System.Collections.Generic;
using System.Text;
using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.HenkathenList;
using System.Data;
using VDEM.Lib.Interface.HenkatenUpdateDetails;
using Windows.Media.Capture;
using System.Linq;

namespace VDEM.Lib.BusinessLogic.HenkatenUpdateDetails
{
    public class PutHenkatenUpdateDetailsBL : BusinessLogicBC
    {
        public PutHenkatenUpdateDetailsBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        public int PutHenkatenUpdateDetails(ref PutHenkatenUpdateDetailsIP ip, ref PutHenkatenUpdateDetailsOP op)
        {
            try
            {
                string SqlQuery = string.Empty;
                string SqlVehQuery = string.Empty;
                TB_R_VEHICLE tmpVehicleDetails = new TB_R_VEHICLE();
                TB_R0_VEHICLE tmpR0Vehicle = new TB_R0_VEHICLE();
                TB_R_SUBASSEMBLY tmpSubAssembly = new TB_R_SUBASSEMBLY();
                TB_R0_SUBASSEMBLY tmpR0SubAssy = new TB_R0_SUBASSEMBLY();
                #region END VEHICLE LOGIC
                if((!string.IsNullOrWhiteSpace(ip.vin) || !string.IsNullOrWhiteSpace(ip.subAssy_Part )) && ip.is_closed == 1)
                {
                    DataTable EndVehicleResult = new DataTable();
                    string sqlquery = @"
                                    DECLARE @PK_ID_HENKATEN NUMERIC(18,0) = " + ip.pk_Id_Henkathen + @";
                                    DECLARE @CRITERIA INT;
                                    DECLARE @PK_ID_DIVISION INT ; 
                                    DECLARE @STARTVEHICLE NUMERIC(18,0);
                                    DECLARE @STARTSUBASSY NUMERIC(18,0);
                                    DECLARE @VIN VARCHAR(30) = '" + ip.vin + @"';
                                    DECLARE @SUBASSY NVARCHAR(MAX) = '" + ip.subAssy_Part + @"';
                                    DECLARE @ENDID NUMERIC(18,0);
                                    DECLARE @PK_ID_LINE NUMERIC(18,0);
                                    DECLARE @ENDTIME DATETIME;
                                    DECLARE @STARTTIME DATETIME;
                                    DECLARE @IS_VEHICLE BIT;
                                    DECLARE @LINE_CODE VARCHAR(10);

                                    SELECT @PK_ID_DIVISION=PK_ID_DIVISION,@PK_ID_LINE = PK_ID_LINE,@STARTVEHICLE = START_PK_ID_VEHICLE,@STARTSUBASSY = START_PK_ID_SUB_ASSY,@CRITERIA = SELECTION_CRITERIA FROM TB_R_HENKATEN_DETAILS 
                                    WHERE PK_ID = @PK_ID_HENKATEN;
                                    
                                    IF @VIN <> ''
                                    BEGIN
                                        SET @IS_VEHICLE = 1;
                                        SELECT @ENDID = PK_ID FROM TB_R_VEHICLE WHERE VIN = @VIN;
                                    END
                                    ELSE
                                    BEGIN
                                        SET @IS_VEHICLE = 0;
                                        SELECT @ENDID = PK_ID FROM TB_R_SUBASSEMBLY WHERE SUB_ASSEMBLY_PART_NUMBER = @SUBASSY OR SUB_ASSY_QR_CODE = @SUBASSY;
                                    END

                                    IF @CRITERIA <> 2
                                    BEGIN
                                        SELECT 'OK' AS RESULT,@IS_VEHICLE AS IS_VEHICLE;
                                        RETURN;
                                    END

                                    IF @PK_ID_DIVISION = " + ip.QIdivisionId + @"
                                    BEGIN
                                        SELECT Top 1 @LINE_CODE = LINE_CODE FROM TB_R_VEH_PR_SCAN_HIST WHERE PK_ID_LINE=@PK_ID_LINE AND PK_ID_VEHICLE=@STARTVEHICLE ORDER BY SCANNED_DATE ASC
                                        IF @IS_VEHICLE = 1 AND @STARTVEHICLE <= ISNULL(@ENDID, 0) AND EXISTS (SELECT 1 FROM TB_R_VEH_PR_SCAN_HIST WHERE  PK_ID_LINE=@PK_ID_LINE AND PK_ID_VEHICLE=ISNULL(@ENDID, 0) AND LINE_CODE=@LINE_CODE)
                                            SELECT 'OK' AS RESULT,@IS_VEHICLE AS IS_VEHICLE;
                                        ELSE
                                            SELECT 'NG' AS RESULT,@IS_VEHICLE AS IS_VEHICLE;
                                        RETURN;
                                    END

                                    IF (@IS_VEHICLE = 1 AND @STARTVEHICLE = @ENDID) OR (@IS_VEHICLE = 0 AND @STARTSUBASSY = @ENDID)
                                    BEGIN
                                        SELECT 'OK' AS RESULT,@IS_VEHICLE AS IS_VEHICLE;
                                        RETURN;
                                    END

                                    IF @IS_VEHICLE = 1
                                    BEGIN
                                        SELECT @ENDTIME = SCANNED_DATE FROM TB_R_VEHICLE_QUEUE 
                                        WHERE PK_ID_VEHICLE = @ENDID AND PK_ID_LINE = @PK_ID_LINE;

                                        SELECT @STARTTIME = SCANNED_DATE FROM TB_R_VEHICLE_QUEUE 
                                        WHERE PK_ID_VEHICLE = @STARTVEHICLE AND PK_ID_LINE = @PK_ID_LINE;
                                        --IF @STARTTIME IS NULL OR @ENDTIME IS NULL
                                        --BEGIN
                                        --  SELECT TOP 1 @ENDTIME = SCANNED_DATE FROM TB_R_VEH_PR_SCAN_HIST
                                        --  WHERE PK_ID_VEHICLE = @ENDID AND PK_ID_LINE = @PK_ID_LINE AND ACTION_INITIATED IN (0,1) AND PK_ID_PROCESS<>0 ORDER BY SCANNED_DATE ASC;
                                        --    SELECT Top 1 @STARTTIME = SCANNED_DATE FROM TB_R_VEH_PR_SCAN_HIST 
                                        --    WHERE PK_ID_VEHICLE = @STARTVEHICLE AND PK_ID_LINE = @PK_ID_LINE AND ACTION_INITIATED IN (0,1) AND PK_ID_PROCESS<>0 ORDER BY SCANNED_DATE ASC;
                                        --END 
                                    END
                                    ELSE
                                    BEGIN
                                        SELECT @ENDTIME = SCANNED_DATE FROM TB_R_VEHICLE_QUEUE 
                                        WHERE PK_ID_SUBASSY = @ENDID AND PK_ID_LINE = @PK_ID_LINE;

                                        SELECT @STARTTIME = SCANNED_DATE FROM TB_R_VEHICLE_QUEUE 
                                        WHERE PK_ID_SUBASSY = @STARTSUBASSY AND PK_ID_LINE = @PK_ID_LINE;
                                        --IF @STARTTIME IS NULL OR @ENDTIME IS NULL
                                        --BEGIN
                                        --    SELECT TOP 1 @ENDTIME = SCANNED_DATE FROM TB_R_VEH_PR_SCAN_HIST
                                        --    WHERE PK_ID_SUBASSEMBLY = @ENDID AND PK_ID_LINE = @PK_ID_LINE AND ACTION_INITIATED IN (0,1) AND PK_ID_PROCESS<>0 ORDER BY SCANNED_DATE ASC;
                                        --    SELECT TOP 1 @STARTTIME = SCANNED_DATE FROM TB_R_VEH_PR_SCAN_HIST 
                                        --    WHERE PK_ID_SUBASSEMBLY = @STARTSUBASSY AND PK_ID_LINE = @PK_ID_LINE AND ACTION_INITIATED IN (0,1) AND PK_ID_PROCESS<>0 ORDER BY SCANNED_DATE ASC;
                                        --END 
                                    END
                                    IF @STARTTIME IS NULL OR @ENDTIME IS NULL
                                    BEGIN
                                        SELECT 'NG' AS RESULT,@IS_VEHICLE AS IS_VEHICLE;
                                        RETURN;
                                    END
                                    IF @STARTTIME <= @ENDTIME
                                        SELECT 'OK' AS RESULT,@IS_VEHICLE AS IS_VEHICLE;
                                    ELSE
                                        SELECT 'NG' AS RESULT,@IS_VEHICLE AS IS_VEHICLE;                
                ";
                    rc = dbc.ExecuteSql(ref errorMessage, sqlquery, ref EndVehicleResult);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    bool Isproceed = EndVehicleResult.Rows.Count != 0 && EndVehicleResult.Rows[0]["RESULT"].ToString() == "OK" ? true : false;
                    if (!Isproceed)
                    {
                        op.returnMessage = (bool)EndVehicleResult.Rows[0]["IS_VEHICLE"] == true ? "Scanned Vehicle not valid to end Henkaten" : "Scanned Sub Assembly not valid to end Henkaten";
                        op.returnValue = -1;
                        return -1;
                    }

                }
                #endregion

                #region ValidateVehicle 
                if (!string.IsNullOrWhiteSpace(ip.subAssy_Part))
                {   
                    whereCondition = " where SUB_ASSEMBLY_PART_NUMBER = '" + ip.subAssy_Part + "' OR SUB_ASSY_QR_CODE='" + ip.subAssy_Part + "' ";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSubAssembly);
                    if (rc < 0)
                    {
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    if (tmpSubAssembly.PK_ID_VEHICLE != 0)
                    {
                        VW_R_VEHICLE tmpvehicle = new VW_R_VEHICLE();
                        whereCondition = " where PK_ID = " + tmpSubAssembly.PK_ID_VEHICLE;
                        rc = dbc.Select(ref errorMessage, whereCondition, ref tmpvehicle);
                        if (rc < 0)
                        {
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                        if (tmpvehicle.KAKU_STATUS == true)
                        {
                            op.returnMessage = "KAKU completed Docking VIN Nos identified";
                            op.returnValue = -2;
                        }
                    }
                    if (tmpSubAssembly == null || tmpSubAssembly.PK_ID == 0)
                    {
                        whereCondition = " where SUB_ASSEMBLY_PART_NUMBER = '" + ip.subAssy_Part + "' OR SUB_ASSY_QR_CODE='" + ip.subAssy_Part + "' ";
                        rc = dbc.Select(ref errorMessage, whereCondition, ref tmpR0SubAssy);
                        if (rc < 0)
                        {
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                        if (tmpR0SubAssy != null && tmpR0SubAssy.PK_ID > 0)
                        {
                            op.returnMessage = "Vehicle KAKU completed.Henkaten Closure not possible.";
                            op.returnValue = -2;
                            return rc;
                        }
                        else
                        {
                            op.returnMessage = "Sub Assembly Part doesn't exist in VDEM";
                            op.returnValue = -2;
                            return rc;
                        }
                    }

                }
                else if (!string.IsNullOrWhiteSpace(ip.vin))
                {
                    whereCondition = " where  VIN = '" + ip.vin + "'";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicleDetails);
                    if (rc < 0)
                    {
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    if (tmpVehicleDetails == null || tmpVehicleDetails.PK_ID == 0)
                    {
                        whereCondition = " where  VIN = '" + ip.vin + "'";
                        rc = dbc.Select(ref errorMessage, whereCondition, ref tmpR0Vehicle);
                        if (rc < 0)
                        {
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                        if (tmpR0Vehicle == null || tmpR0Vehicle.PK_ID == 0)
                        {
                            op.returnMessage = "This Vehicle does not exist in VDEM";
                            op.returnValue = -1;
                            return rc;
                        }
                        else
                        {
                            op.returnMessage = "Vehicle KAKU completed.Henkaten Closure not possible.";
                            op.returnValue = -1;
                            return rc;

                        }

                    }
                    else if (tmpVehicleDetails.KAKU_STATUS == true)
                    {
                        op.returnMessage = "Vehicle KAKU completed. No  Henkaten Addition possible.";
                        op.returnValue = -1;
                        return rc;
                    }

                }
                #endregion
                TB_R_HENKATEN_DETAILS henkatenDetails = new TB_R_HENKATEN_DETAILS();
                whereCondition = " WHERE PK_ID = " + ip.pk_Id_Henkathen;
                rc = dbc.Select(ref errorMessage, whereCondition, ref henkatenDetails);

                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                if (henkatenDetails != null && henkatenDetails.IS_CLOSED == true)
                {
                    op.returnMessage = "This Henkaten item is already closed.";
                    op.returnValue = -1;
                    return -1;
                }
                else
                {
                    SqlQuery = @"DECLARE @PK_ID_HENKATEN INT;
                            DECLARE @PK_ID_PROCESS INT;
                            DECLARE @ACTION_DESCRIPTION NVARCHAR(MAX);
                            DECLARE @IS_CLOSED BIT;
                            DECLARE @CREATED_BY VARCHAR(MAX);
                            DECLARE @VIN VARCHAR(MAX);
                            DECLARE @SUB_ASSEMBLY_PART_NUMBER VARCHAR(MAX);
                            DECLARE @PK_ID_VEHICLE INT;
                            DECLARE @PK_ID_SUB_ASSY INT;
                            DECLARE @PK_ID_SHIFT_TIMING INT;
                            DECLARE @PK_ID_SHIFT INT;

                                SET @PK_ID_HENKATEN = {0}; 
                                SET @PK_ID_PROCESS = {1};  
                                SET @ACTION_DESCRIPTION = '{2}'; 
                                SET @IS_CLOSED = {3};          
                                SET @CREATED_BY = '{4}';
                                SET @VIN = '{5}';
                                SET @SUB_ASSEMBLY_PART_NUMBER = '{6}';

                                SELECT @PK_ID_VEHICLE = PK_ID
                                FROM dbo.TB_R_VEHICLE
                                WHERE VIN = @VIN;
                                
                                IF @VIN =''
                                BEGIN
                                SELECT @PK_ID_SUB_ASSY = PK_ID,@PK_ID_VEHICLE=PK_ID_VEHICLE
                                FROM dbo.TB_R_SUBASSEMBLY
                                WHERE SUB_ASSEMBLY_PART_NUMBER = @SUB_ASSEMBLY_PART_NUMBER OR SUB_ASSY_QR_CODE =@SUB_ASSEMBLY_PART_NUMBER
                                END

                                SELECT @PK_ID_SHIFT_TIMING = PK_ID FROM TB_M_SHIFT_TIMING_MASTER WHERE Convert(Time, GetDate()) >= FROM_TIME AND 
                                        Convert(Time, GetDate()) <= TO_TIME AND SHIFT_YEAR = YEAR(GETDATE())
 
                                    --SELECT UM.USER_ID,SHIFT_DETAILS.PK_ID PK_ID_SHIFT,SHIFT_DETAILS.SHIFT_NAME FROM TB_M_USER_MASTER UM
                                    SELECT @PK_ID_SHIFT = SHIFT_DETAILS.PK_ID FROM TB_M_USER_MASTER UM
                                    JOIN TB_M_SHIFT_MASTER SM ON UM.PK_ID_SHIFT = SM.PK_ID
                                    JOIN TB_M_PLANT_MASTER PM ON UM.PK_ID_PLANT = PM.PK_ID
                                    OUTER APPLY
                                    (
                                        SELECT SM.PK_ID,SM.SHIFT_NAME FROM TB_M_CALENDER_MASTER CM
                                        JOIN TB_M_SHIFT_MASTER SM ON SM.PK_ID = CM.PK_ID_SHIFT
                                        WHERE CM.PK_ID_PLANT = UM.PK_ID_PLANT AND GETDATE() >= FROM_DATE AND GETDATE() <= TO_DATE AND PK_ID_SHIFT_TIMING = @PK_ID_SHIFT_TIMING
                                    ) SHIFT_DETAILS
                                    WHERE UM.USER_ID = @CREATED_BY

                            IF @IS_CLOSED = 0
                            BEGIN
                                INSERT INTO dbo.TB_R_HENKATEN_ACTION 
                                    (PK_ID_HENKATEN, PK_ID_PROCESS, ACTION_DESCRIPTION, Created_By, Created_Date, IS_CLOSED, PK_ID_SHIFT)
                                VALUES 
                                    (@PK_ID_HENKATEN, @PK_ID_PROCESS, @ACTION_DESCRIPTION, @CREATED_BY, GETDATE(), @IS_CLOSED, @PK_ID_SHIFT);
                            END
                            ELSE IF @IS_CLOSED = 1
                            BEGIN
                                IF (LTRIM(RTRIM(@ACTION_DESCRIPTION)) IS NOT NULL AND LTRIM(RTRIM(@ACTION_DESCRIPTION)) <> '')
                                BEGIN
                                    INSERT INTO dbo.TB_R_HENKATEN_ACTION 
                                        (PK_ID_HENKATEN, PK_ID_PROCESS, ACTION_DESCRIPTION, Created_By, Created_Date, IS_CLOSED, PK_ID_SHIFT)
                                    VALUES 
                                        (@PK_ID_HENKATEN, @PK_ID_PROCESS, @ACTION_DESCRIPTION, @CREATED_BY, GETDATE(), @IS_CLOSED,@PK_ID_SHIFT);
                                END;

                                    UPDATE dbo.TB_R_HENKATEN_DETAILS
                                    SET IS_CLOSED = @IS_CLOSED,
                                        Update_By = @CREATED_BY,
                                        UpdateDate = GETDATE(),
                                        END_PK_ID_VEHICLE = CASE 
                                                                WHEN @PK_ID_VEHICLE > 0 THEN @PK_ID_VEHICLE 
                                                                ELSE END_PK_ID_VEHICLE 
                                                            END,
                                        END_PK_ID_SUB_ASSY = CASE 
                                                                WHEN @PK_ID_SUB_ASSY > 0 THEN @PK_ID_SUB_ASSY 
                                                                ELSE END_PK_ID_SUB_ASSY 
                                                            END
                                    WHERE PK_ID = @PK_ID_HENKATEN; 
                                END;
                                ";
                    SqlVehQuery = @"    DECLARE @PK_ID_HENKATEN INT;
                                        DECLARE @PK_ID_PROCESS INT;
                                        DECLARE @Created_By NVARCHAR(50);
                                        DECLARE @IS_CLOSED BIT;
                                        DECLARE @VIN NVARCHAR(MAX);
                                        DECLARE @SUB_ASSEMBLY_PART_NUMBER NVARCHAR(MAX);
					                    DECLARE @PK_ID_VEHICLE INT;
					                    DECLARE @PK_ID_SUB_ASSY INT;
                                        DECLARE @PK_ID_SHIFT INT;
                                        DECLARE @SELECTION_CRITERIA INT;
                                        DECLARE @IS_CRITICAL_REQUIRED INT;
 
                                        SET @PK_ID_HENKATEN = {0};                     
                                        SET @PK_ID_PROCESS = {1};                      
                                        SET @Created_By = '{4}';                   
                                        SET @IS_CLOSED = {3};                          
                                        SET @VIN = '{5}';                       
                                        SET @SUB_ASSEMBLY_PART_NUMBER = '{6}';   
                                        SET @PK_ID_SHIFT = {7};
 
					                                SELECT @PK_ID_VEHICLE = PK_ID
					                                FROM dbo.TB_R_VEHICLE
					                                WHERE VIN = @VIN;
                                                    IF @VIN=''
					                                SELECT @PK_ID_SUB_ASSY = PK_ID
					                                FROM dbo.TB_R_SUBASSEMBLY
					                                WHERE SUB_ASSEMBLY_PART_NUMBER = @SUB_ASSEMBLY_PART_NUMBER OR SUB_ASSY_QR_CODE =@SUB_ASSEMBLY_PART_NUMBER;

                                                     SELECT @SELECTION_CRITERIA=SELECTION_CRITERIA,@IS_CRITICAL_REQUIRED =  CASE WHEN HENKATEN_ACTION='NOT MANAGED' THEN 1 ELSE 0 END
                                                      FROM dbo.TB_R_HENKATEN_DETAILS 
                                                    WHERE PK_ID = @PK_ID_HENKATEN;
 
                                        IF ((@VIN IS NULL OR @VIN = '') AND @SELECTION_CRITERIA=1)
                                        BEGIN
                                            IF NOT EXISTS (
                                                SELECT 1
                                                FROM TB_R_HENKATEN_VEHICLE_MAP
                                                WHERE PK_ID_HENKATEN = @PK_ID_HENKATEN
                                                  AND PK_ID_PROCESS = @PK_ID_PROCESS
                                                  AND PK_ID_SUBASSY = @PK_ID_SUB_ASSY
                                            )
                                            BEGIN
                                                INSERT INTO TB_R_HENKATEN_VEHICLE_MAP (
                                                    PK_ID_HENKATEN,
                                                    PK_ID_PROCESS,
                                                    PK_ID_VEHICLE,
                                                    PK_ID_SUFFIX,
                                                    PK_ID_COLOR,
                                                    PK_ID_MANUAL,
                                                    PK_ID_SUBASSY,
                                                    Created_By,
                                                    Created_Date,
                                                    IS_CLOSED,
                                                    PK_ID_SHIFT,
                                                    IS_CRITICAL_REQUIRED,
                                                    IS_CRITICAL_GENERATED,
                                                    IS_ACTIVE
                                                )
                                                SELECT 
                                                    @PK_ID_HENKATEN,                        
                                                    @PK_ID_PROCESS,    
                                                    NULL AS PK_ID_VEHICLE,
                                                    S.PK_ID AS PK_ID_SUFFIX,                
                                                    C.PK_ID AS PK_ID_COLOR,
                                                    M.PK_ID AS PK_ID_MANUAL,
                                                    @PK_ID_SUB_ASSY,
                                                    @Created_By,                            
                                                    GETDATE() AS Created_Date,              
                                                    @IS_CLOSED,
                                                    @PK_ID_SHIFT,
                                                    @IS_CRITICAL_REQUIRED,
                                                    0,1
                                                FROM 
                                                    (SELECT SUFFIX_CD, COLOR_CD, MANUAL_CD,KATASHIKI_CD
                                                     FROM TB_R_SUBASSEMBLY
                                                     WHERE SUB_ASSEMBLY_PART_NUMBER = @SUB_ASSEMBLY_PART_NUMBER
                                                    ) AS V
                                                JOIN TB_M_KATASHIKI_MASTER KM ON KM.KATASHIKI_CD  = REPLACE(V.KATASHIKI_CD,'-','')
                                                JOIN TB_M_SUFFIX_MASTER S 
                                                    ON V.SUFFIX_CD = S.VEHICLE_SUFFIX_CODE AND KM.PK_ID = S.PK_ID_KATASHIKI
                                                JOIN TB_M_MODEL_COLOR C 
                                                    ON V.COLOR_CD = C.VEHICLE_COLOR_CODE
                                                   AND S.PK_ID = C.PK_ID_SUFFIX
                                                JOIN TB_M_MANUAL_SFX_MAP M 
                                                ON V.MANUAL_CD = M.VEHICLE_MANUAL_CODE AND M.PK_ID_SUFFIX = S.PK_ID ;
                                            END;
                                            ELSE
                                                BEGIN
                                                    UPDATE TB_R_HENKATEN_VEHICLE_MAP
                                                    SET Update_By = @Created_By,
                                                        Update_Date = GETDATE()
                                                    WHERE PK_ID_HENKATEN = @PK_ID_HENKATEN
                                                      AND PK_ID_PROCESS = @PK_ID_PROCESS
                                                      AND PK_ID_SUBASSY = @PK_ID_SUB_ASSY;
                                                END;
                                        END
                                        ELSE 
                                        BEGIN
                                            IF @SELECTION_CRITERIA <> 2 AND NOT EXISTS (
                                                SELECT 1
                                                FROM TB_R_HENKATEN_VEHICLE_MAP
                                                WHERE PK_ID_HENKATEN = @PK_ID_HENKATEN
                                                  AND PK_ID_PROCESS = @PK_ID_PROCESS
                                                  AND PK_ID_VEHICLE = @PK_ID_VEHICLE 
                                            )
                                            BEGIN
                                                INSERT INTO TB_R_HENKATEN_VEHICLE_MAP (
                                                    PK_ID_HENKATEN,
                                                    PK_ID_PROCESS,
                                                    PK_ID_VEHICLE,
                                                    PK_ID_SUFFIX,
                                                    PK_ID_COLOR,
                                                    PK_ID_MANUAL,
                                                    PK_ID_SUBASSY,
                                                    Created_By,
                                                    Created_Date,
                                                    IS_CLOSED,
                                                    PK_ID_SHIFT,
                                                    IS_CRITICAL_REQUIRED,
                                                    IS_CRITICAL_GENERATED,
                                                    IS_ACTIVE
                                                )
                                                SELECT 
                                                    @PK_ID_HENKATEN,                        
                                                    @PK_ID_PROCESS,    
                                                    @PK_ID_VEHICLE,
                                                    ISNULL(S1.PK_ID, S2.PK_ID) AS PK_ID_SUFFIX,                
                                                    C.PK_ID AS PK_ID_COLOR,
                                                    M.PK_ID AS PK_ID_MANUAL,
                                                    NULL AS PK_ID_SUB_ASSY,
                                                    @Created_By,                            
                                                    GETDATE() AS Created_Date,              
                                                    @IS_CLOSED,
                                                    @PK_ID_SHIFT,
                                                    @IS_CRITICAL_REQUIRED,
                                                    0,1
                                                FROM 
                                                    (SELECT SUFFIX_CD, COLOR_CD, MANUAL_CD,MODEL_CD
                                                     FROM TB_R_VEHICLE
                                                     WHERE VIN = @VIN
                                                    ) AS V
                                                LEFT JOIN TB_M_KATASHIKI_MASTER KM ON KM.KATASHIKI_CD  = REPLACE(V.MODEL_CD,'-','')
                                                LEFT JOIN TB_M_SUFFIX_MASTER S1 
                                                    ON V.SUFFIX_CD = S1.VEHICLE_SUFFIX_CODE AND KM.PK_ID = S1.PK_ID_KATASHIKI
                                                LEFT JOIN TB_M_SUFFIX_MASTER S2
                                                    ON (V.MODEL_CD IS NULL OR LTRIM(RTRIM(V.MODEL_CD)) = '') AND V.SUFFIX_CD = S2.VEHICLE_SUFFIX_CODE
                                                JOIN TB_M_MODEL_COLOR C 
                                                    ON V.COLOR_CD = C.VEHICLE_COLOR_CODE
                                                    AND C.PK_ID_SUFFIX = ISNULL(S1.PK_ID, S2.PK_ID)
                                                 JOIN TB_M_MANUAL_SFX_MAP M 
                                                 ON V.MANUAL_CD = M.VEHICLE_MANUAL_CODE AND M.PK_ID_SUFFIX = ISNULL(S1.PK_ID, S2.PK_ID);
                                            END;
                                            ELSE
                                            BEGIN
                                                UPDATE TB_R_HENKATEN_VEHICLE_MAP
                                                SET Update_By = @Created_By,
                                                    Update_Date = GETDATE()
                                                WHERE PK_ID_HENKATEN = @PK_ID_HENKATEN
                                                  AND PK_ID_PROCESS = @PK_ID_PROCESS
                                                  AND PK_ID_VEHICLE = @PK_ID_VEHICLE AND @SELECTION_CRITERIA=1;
                                            END;
                                        END;
                                        ";
                    List<string> sParams = new List<string>();
                    sParams.Add(ip.pk_Id_Henkathen.ToString());
                    sParams.Add(ip.pk_Id_Process.ToString());
                    sParams.Add(ip.action_Description);
                    sParams.Add(ip.is_closed.ToString());
                    sParams.Add(ip.userId);
                    sParams.Add(ip.vin);
                    sParams.Add(ip.subAssy_Part);
                    sParams.Add(ip.shift_Id.ToString());
                    SqlQuery = string.Format(SqlQuery, sParams.ToArray());
                    SqlVehQuery = string.Format(SqlVehQuery, sParams.ToArray());
                    rc = dbc.ExecuteSql(ref errorMessage, SqlVehQuery);
                    rc = dbc.ExecuteSql(ref errorMessage, SqlQuery);

                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                }
            }
            catch (Exception ex)
            {
            }
            return rc;
        }
    }
}
