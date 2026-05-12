
using System;
using System.Collections.Generic;
using System.Data;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.VehicleTransaction;

namespace VDEM.Lib.BusinessLogic.VehicleTransaction
{
    public class VehicleApplicableIdBL : BusinessLogicBC
    {
        public VehicleApplicableIdBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
        public PostVehicleApplicableIdDetailsOP PostUpdateApplicableId(ref PostVehicleApplicableIdDetailsIP ip, ref PostVehicleApplicableIdDetailsOP op)
        {
            List<string> sParamValues = new List<string>();
            DateTime ServerDateTime1 = DateTime.Now;
            DataTable tmpdtTables = new DataTable();
            TB_R_VEHICLE tbrVehDtls = new TB_R_VEHICLE();
            TB_R_SUBASSEMBLY tbrSubAssyDtls = new TB_R_SUBASSEMBLY();

            #region Update applicable id

            if (ip.isSubAssy)
            {
                whereCondition = " where SUB_ASSEMBLY_PART_NUMBER = '" + ip.sub_Assy_Part_No + "'";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tbrSubAssyDtls);
            }
            else
            {
                whereCondition = " where VIN = '" + ip.vin + "'";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tbrVehDtls);
            }

            string checkScheduleQuery = @"
DECLARE @APPLICABLE_SCHEDULE_ID INT;
DECLARE @IMPLEMENTED_DATETIME DATETIME;
DECLARE @SCANNED_DATETIME DATETIME;
DECLARE @ISSUBASSY BIT;
DECLARE @PK_ID_VEHICLE NUMERIC(18,0);
DECLARE @PK_ID_PROCESS NUMERIC(18,0);
DECLARE @PK_ID_SUBASSEMBLY NUMERIC(18,0);
DECLARE @IS_MOBILE_SYNC_APPLICABLE BIT = 0;
DECLARE @ModelID NUMERIC(18,0); 
DECLARE @SCANNED_PK_ID INT;
DECLARE @VIN NVARCHAR(50);
DECLARE @SUB_ASSY_PART_NUMBER NVARCHAR(50);
DECLARE @SyncDataExpiryDays INT;
DECLARE @FilteredSchedules TABLE (PK_ID INT);
DECLARE @IS_SCAN_HISTORY_EXISTS BIT;

SET @SCANNED_DATETIME      = '{0}';
SET @ISSUBASSY             = {1};
SET @PK_ID_VEHICLE         = {2};
SET @PK_ID_PROCESS         = {3};
SET @PK_ID_SUBASSEMBLY     = {4};
SET @VIN                   = '{5}';
SET @SUB_ASSY_PART_NUMBER  = '{6}';
SET @SyncDataExpiryDays    = {7};

IF @ISSUBASSY = 0
BEGIN
    SELECT TOP 1 
        @SCANNED_PK_ID = PK_ID,
        @ModelID = CASE 
                       WHEN ISNULL(MODEL_CD, '') <> '' 
                            THEN (SELECT TOP 1 PK_ID_MODEL 
                                  FROM TB_M_KATASHIKI_MASTER 
                                  WHERE REPLACE(REPLACE(KATASHIKI_CD, ' ', ''), '-', '') = 
                                        REPLACE(REPLACE(V.MODEL_CD, ' ', ''), '-', ''))
                       ELSE (SELECT TOP 1 PK_ID_MODEL 
                             FROM TB_M_SUFFIX_MASTER 
                             WHERE VEHICLE_SUFFIX_CODE = V.SUFFIX_CD)
                   END
    FROM TB_R_VEHICLE V
    WHERE VIN = @VIN
    ORDER BY PK_ID ASC;
END
ELSE
BEGIN
    SELECT TOP 1 
        @SCANNED_PK_ID = PK_ID,
        @ModelID = CASE 
                       WHEN ISNULL(KATASHIKI_CD, '') <> '' 
                            THEN (SELECT TOP 1 PK_ID_MODEL 
                                  FROM TB_M_KATASHIKI_MASTER 
                                  WHERE REPLACE(REPLACE(KATASHIKI_CD, ' ', ''), '-', '') = 
                                        REPLACE(REPLACE(SA.KATASHIKI_CD, ' ', ''), '-', ''))
                       ELSE (SELECT TOP 1 PK_ID_MODEL 
                             FROM TB_M_SUFFIX_MASTER 
                             WHERE VEHICLE_SUFFIX_CODE = SA.SUFFIX_CD)
                   END
    FROM TB_R_SUBASSEMBLY SA
    WHERE SUB_ASSEMBLY_PART_NUMBER = @SUB_ASSY_PART_NUMBER
    ORDER BY PK_ID ASC;
END;

SELECT TOP 1 
    @APPLICABLE_SCHEDULE_ID = APPLICABLE_SCHEDULE_ID
FROM TB_R_VEH_PR_SCAN_HIST
WHERE PK_ID_PROCESS = @PK_ID_PROCESS
  AND APPLICABLE_SCHEDULE_ID IS NOT NULL
  AND APPLICABLE_SCHEDULE_ID > 0
  AND (
        (@ISSUBASSY = 1 AND PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY)
     OR (@ISSUBASSY = 0 AND PK_ID_VEHICLE = @PK_ID_VEHICLE)
      );
 SET @IS_SCAN_HISTORY_EXISTS = 
    CASE 
        WHEN EXISTS (
            SELECT 1
            FROM TB_R_VEH_PR_SCAN_HIST
            WHERE PK_ID_PROCESS = @PK_ID_PROCESS
              AND APPLICABLE_SCHEDULE_ID IS NOT NULL
              AND (
                    (@ISSUBASSY = 1 AND PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY)
                 OR (@ISSUBASSY = 0 AND PK_ID_VEHICLE = @PK_ID_VEHICLE)
                  )
        )
        THEN 1 ELSE 0
    END;

IF @APPLICABLE_SCHEDULE_ID IS NOT NULL AND @APPLICABLE_SCHEDULE_ID > 0
BEGIN
    SELECT TOP 1 
        @IMPLEMENTED_DATETIME = CAST(SCHEDULE_IMPLIMENT_DATE AS DATETIME)
    FROM TB_M_SCHEDULE
    WHERE PK_ID = @APPLICABLE_SCHEDULE_ID
      AND PK_ID_PROCESS = @PK_ID_PROCESS
      AND PK_ID_MODEL = @ModelID
      AND IS_ACTIVE = 1;

    IF DATEDIFF(DAY, @IMPLEMENTED_DATETIME, @SCANNED_DATETIME) >= @SyncDataExpiryDays
    BEGIN
        SELECT TOP 1 
            @APPLICABLE_SCHEDULE_ID = PK_ID
        FROM TB_M_SCHEDULE
        WHERE PK_ID_PROCESS = @PK_ID_PROCESS
          AND PK_ID_MODEL = @ModelID
          AND IS_ACTIVE = 1
         AND (
              (SCHEDULE_IMPLIMENT_TIME IS NOT NULL 
               AND @SCANNED_DATETIME >= CAST(SCHEDULE_IMPLIMENT_DATE AS DATETIME) + CAST(SCHEDULE_IMPLIMENT_TIME AS DATETIME))
           OR (SCHEDULE_IMPLIMENT_TIME IS NULL 
               AND @SCANNED_PK_ID >= ISNULL(PK_ID_VEHICLE, PK_ID_SUBASSY))
            )
        ORDER BY SCHEDULE_IMPLIMENT_DATE DESC, PK_ID DESC;
    END
END;

IF @APPLICABLE_SCHEDULE_ID IS NULL OR @APPLICABLE_SCHEDULE_ID <= 0
BEGIN
    SELECT TOP 1 
        @APPLICABLE_SCHEDULE_ID = PK_ID
    FROM TB_M_SCHEDULE
    WHERE PK_ID IN (SELECT PK_ID FROM @FilteredSchedules)
      AND IS_ACTIVE = 1
      AND MOBILE_SYNCH_DATETIME IS NOT NULL
      AND (
            (SCHEDULE_IMPLIMENT_TIME IS NOT NULL 
             AND @SCANNED_DATETIME >= CAST(SCHEDULE_IMPLIMENT_DATE AS DATETIME) 
                                       + CAST(SCHEDULE_IMPLIMENT_TIME AS DATETIME))
         OR (SCHEDULE_IMPLIMENT_TIME IS NULL)
          )
      AND (
            (@ISSUBASSY = 0 AND ISNULL(PK_ID_VEHICLE, 0) <= @SCANNED_PK_ID)
         OR (@ISSUBASSY = 1 AND ISNULL(PK_ID_SUBASSY, 0) <= @SCANNED_PK_ID)
          )
    ORDER BY SCHEDULE_IMPLIMENT_DATE DESC, PK_ID DESC;
END;


SELECT 
    @APPLICABLE_SCHEDULE_ID AS APPLICABLE_SCHEDULE_ID,
    @IS_MOBILE_SYNC_APPLICABLE AS IS_MOBILE_SYNC_APPLICABLE,
	@IS_SCAN_HISTORY_EXISTS AS SCAN_HISTORY_ENTRY;;
";

            checkScheduleQuery = string.Format(
                checkScheduleQuery,
                ServerDateTime1.ToString("yyyy-MM-dd HH:mm:ss"),
                ip.isSubAssy ? 1 : 0,
                tbrVehDtls.PK_ID.ToString(),
                ip.process_Id.ToString(),
                tbrSubAssyDtls.PK_ID.ToString(),
                ip.vin.ToString(),
                ip.sub_Assy_Part_No.ToString(),
                ip.SyncDataExpiryDays.ToString()
            );

            rc = dbc.ExecuteSql(ref errorMessage, checkScheduleQuery, ref tmpdtTables);

            if (rc > 0 &&
                tmpdtTables.Rows.Count > 0 &&
                tmpdtTables.Rows[0]["APPLICABLE_SCHEDULE_ID"] != DBNull.Value 
                )
            {
                int latestApplicableScheduleId = Convert.ToInt32(tmpdtTables.Rows[0]["APPLICABLE_SCHEDULE_ID"]);

                string updateApplicableScheduleQuery = @"
        UPDATE TB_R_VEH_PR_SCAN_HIST
        SET APPLICABLE_SCHEDULE_ID = {0}
        WHERE PK_ID_VEHICLE = {1}
          AND PK_ID_PROCESS = {2}";

                List<string> updatedParams = new List<string>
    {
        latestApplicableScheduleId.ToString(),
        tbrVehDtls.PK_ID.ToString(),
        ip.process_Id.ToString()
    };

                string formattedUpdateQuerys = string.Format(updateApplicableScheduleQuery, updatedParams.ToArray());
                rc = dbc.ExecuteSql(ref errorMessage, formattedUpdateQuerys);

                if (rc < 0)
                {
                    log.Error("Error updating applicable schedule ID: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return op;
                }

                op.APPLICABLE_ID = latestApplicableScheduleId;

                string getScheduleDetailsQuery = $@"
        SELECT SCHEDULE_YEAR, SCHEDULE_SEQUENCE 
        FROM TB_M_SCHEDULE 
        WHERE PK_ID = {latestApplicableScheduleId};";

                DataTable scheduleDetails = new DataTable();
                rc = dbc.ExecuteSql(ref errorMessage, getScheduleDetailsQuery, ref scheduleDetails);
                if (rc > 0 && scheduleDetails.Rows.Count > 0)
                {
                    if (scheduleDetails.Rows[0]["SCHEDULE_YEAR"] != DBNull.Value)
                        op.SCHEDULE_YEAR = Convert.ToDecimal(scheduleDetails.Rows[0]["SCHEDULE_YEAR"]);

                    if (scheduleDetails.Rows[0]["SCHEDULE_SEQUENCE"] != DBNull.Value)
                        op.SCHEDULE_SEQUENCE = scheduleDetails.Rows[0]["SCHEDULE_SEQUENCE"].ToString();
                }

                else
                {
                    log.Error("Failed to fetch SCHEDULE_YEAR and SCHEDULE_SEQUENCE: " + errorMessage);
                }

                if (tmpdtTables.Rows[0]["IS_MOBILE_SYNC_APPLICABLE"] != DBNull.Value &&
                    Convert.ToInt32(tmpdtTables.Rows[0]["IS_MOBILE_SYNC_APPLICABLE"]) == 1)
                {
                    op.IS_MOBILE_SYNC_APPLICABLE = true;
                }
                if (tmpdtTables.Rows[0]["SCAN_HISTORY_ENTRY"] != DBNull.Value &&
                    Convert.ToInt32(tmpdtTables.Rows[0]["SCAN_HISTORY_ENTRY"]) == 1)
                {
                    op.SCAN_HISTORY_ENTRY = true;
                }
            }

            #endregion

            return op;
        }


        public PostVehicleApplicableIdDetailsOP PostVehicleApplicableIdDetails(ref PostVehicleApplicableIdDetailsIP ip, ref PostVehicleApplicableIdDetailsOP op)
        {
            List<string> sParamValues = new List<string>();
            DateTime ServerDateTime = DateTime.Now;
            DataTable tmpdtTable = new DataTable();

            #region Fetching Applicable ID


            sParamValues.Add(ip.process_Id.ToString());
            sParamValues.Add(ip.isSubAssy ? "1" : "0");
            sParamValues.Add(ip.vin);
            sParamValues.Add(ip.sub_Assy_Part_No);
            sParamValues.Add(ServerDateTime.ToString("yyyy-MM-dd HH:mm:ss"));
            sParamValues.Add(ip.SyncDataExpiryDays.ToString());

            string SqlQueryTemplate = @"
DECLARE @ProcessID NUMERIC(18,0);
DECLARE @ISSUBASSY BIT;
DECLARE @VIN NVARCHAR(50);
DECLARE @SUB_ASSY_PART_NUMBER NVARCHAR(50);
DECLARE @SCANNED_DATETIME DATETIME;
DECLARE @SCANNED_PK_ID INT;
DECLARE @APPLICABLE_SCHEDULE_ID INT;
DECLARE @IMPLEMENTED_DATETIME DATETIME;
DECLARE @ModelID NUMERIC(18,0); 
DECLARE @IS_MOBILE_SYNC_APPLICABLE BIT = 0;
DECLARE @SyncDataExpiryDays INT;

SET @ProcessID = {0};
SET @ISSUBASSY = {1};
SET @VIN = '{2}';
SET @SUB_ASSY_PART_NUMBER = '{3}';
SET @SCANNED_DATETIME = '{4}';
SET @SyncDataExpiryDays = {5};

IF @ISSUBASSY = 0
BEGIN
    SELECT TOP 1 
        @SCANNED_PK_ID = PK_ID,
        @ModelID = CASE 
                       WHEN ISNULL(MODEL_CD, '') <> '' 
                            THEN (SELECT TOP 1 PK_ID_MODEL 
                                  FROM TB_M_KATASHIKI_MASTER 
                                  WHERE REPLACE(REPLACE(KATASHIKI_CD, ' ', ''), '-', '') = 
                                        REPLACE(REPLACE(V.MODEL_CD, ' ', ''), '-', ''))
                       ELSE (SELECT TOP 1 PK_ID_MODEL 
                             FROM TB_M_SUFFIX_MASTER 
                             WHERE VEHICLE_SUFFIX_CODE = V.SUFFIX_CD)
                   END
    FROM TB_R_VEHICLE V
    WHERE VIN = @VIN
    ORDER BY PK_ID ASC;
END
ELSE
BEGIN
    SELECT TOP 1 
        @SCANNED_PK_ID = PK_ID,
        @ModelID = CASE 
                       WHEN ISNULL(KATASHIKI_CD, '') <> '' 
                            THEN (SELECT TOP 1 PK_ID_MODEL 
                                  FROM TB_M_KATASHIKI_MASTER 
                                  WHERE REPLACE(REPLACE(KATASHIKI_CD, ' ', ''), '-', '') = 
                                        REPLACE(REPLACE(SA.KATASHIKI_CD, ' ', ''), '-', ''))
                       ELSE (SELECT TOP 1 PK_ID_MODEL 
                             FROM TB_M_SUFFIX_MASTER 
                             WHERE VEHICLE_SUFFIX_CODE = SA.SUFFIX_CD)
                   END
    FROM TB_R_SUBASSEMBLY SA
    WHERE SUB_ASSEMBLY_PART_NUMBER = @SUB_ASSY_PART_NUMBER
    ORDER BY PK_ID ASC;
END;

DECLARE @FilteredSchedules TABLE (PK_ID INT);
INSERT INTO @FilteredSchedules (PK_ID)
SELECT PK_ID
FROM TB_M_SCHEDULE
WHERE IS_ACTIVE = 1
  AND PK_ID_PROCESS = @ProcessID
  AND PK_ID_MODEL = @ModelID;

SELECT TOP 1 @APPLICABLE_SCHEDULE_ID = APPLICABLE_SCHEDULE_ID
FROM TB_R_VEH_PR_SCAN_HIST
WHERE (
        (@ISSUBASSY = 0 AND @SCANNED_PK_ID = PK_ID_VEHICLE)
     OR (@ISSUBASSY = 1 AND @SCANNED_PK_ID = PK_ID_SUBASSEMBLY)
      )
  AND PK_ID_PROCESS = @ProcessID
  AND APPLICABLE_SCHEDULE_ID IS NOT NULL 
  AND APPLICABLE_SCHEDULE_ID > 0
  AND APPLICABLE_SCHEDULE_ID IN (SELECT PK_ID FROM @FilteredSchedules);

IF @APPLICABLE_SCHEDULE_ID IS NULL OR @APPLICABLE_SCHEDULE_ID <= 0
BEGIN
    SELECT TOP 1 @APPLICABLE_SCHEDULE_ID = PK_ID
    FROM TB_M_SCHEDULE
    WHERE PK_ID IN (SELECT PK_ID FROM @FilteredSchedules)
      AND IS_ACTIVE = 1
      AND MOBILE_SYNCH_DATETIME IS NOT NULL
      AND (
            (SCHEDULE_IMPLIMENT_TIME IS NOT NULL 
             AND @SCANNED_DATETIME >= CAST(SCHEDULE_IMPLIMENT_DATE AS DATETIME) 
                                       + CAST(SCHEDULE_IMPLIMENT_TIME AS DATETIME))
         OR (SCHEDULE_IMPLIMENT_TIME IS NULL) 
          )
      AND (
            (@ISSUBASSY = 0 AND ISNULL(PK_ID_VEHICLE, 0) <= @SCANNED_PK_ID)
         OR (@ISSUBASSY = 1 AND ISNULL(PK_ID_SUBASSY, 0) <= @SCANNED_PK_ID)
          )
    ORDER BY SCHEDULE_IMPLIMENT_DATE DESC, PK_ID DESC;
END;

IF @APPLICABLE_SCHEDULE_ID IS NULL OR @APPLICABLE_SCHEDULE_ID <= 0 AND @IS_MOBILE_SYNC_APPLICABLE != 1
BEGIN
    SELECT TOP 1 
        @APPLICABLE_SCHEDULE_ID = PK_ID,
        @IMPLEMENTED_DATETIME = CASE 
                                    WHEN SCHEDULE_IMPLIMENT_TIME IS NOT NULL 
                                        THEN CAST(SCHEDULE_IMPLIMENT_DATE AS DATETIME) + CAST(SCHEDULE_IMPLIMENT_TIME AS DATETIME)
                                    ELSE CAST(SCHEDULE_IMPLIMENT_DATE AS DATETIME)
                                END
    FROM TB_M_SCHEDULE
    WHERE IS_ACTIVE = 1 
      AND PK_ID IN (SELECT PK_ID FROM @FilteredSchedules)
      AND (
            (SCHEDULE_IMPLIMENT_TIME IS NOT NULL 
             AND @SCANNED_DATETIME >= CAST(SCHEDULE_IMPLIMENT_DATE AS DATETIME) + CAST(SCHEDULE_IMPLIMENT_TIME AS DATETIME))
         OR (SCHEDULE_IMPLIMENT_TIME IS NULL 
             AND @SCANNED_PK_ID >= ISNULL(PK_ID_VEHICLE, PK_ID_SUBASSY))
          )
    ORDER BY SCHEDULE_IMPLIMENT_DATE DESC, PK_ID DESC;
END;

IF @APPLICABLE_SCHEDULE_ID IS NOT NULL AND @IS_MOBILE_SYNC_APPLICABLE != 1
BEGIN
    DECLARE @SCHEDULE_IMPLIMENT_DATE DATE;
    DECLARE @SCHEDULE_IMPLIMENT_TIME TIME(7);

    SELECT @SCHEDULE_IMPLIMENT_DATE = SCHEDULE_IMPLIMENT_DATE, 
           @SCHEDULE_IMPLIMENT_TIME = SCHEDULE_IMPLIMENT_TIME
    FROM TB_M_SCHEDULE 
    WHERE PK_ID = @APPLICABLE_SCHEDULE_ID;

    IF DATEDIFF(DAY, @SCHEDULE_IMPLIMENT_DATE, @SCANNED_DATETIME) >= @SyncDataExpiryDays
    BEGIN
        SELECT TOP 1 @APPLICABLE_SCHEDULE_ID = PK_ID
        FROM TB_M_SCHEDULE
        WHERE IS_ACTIVE = 1 
          AND PK_ID IN (SELECT PK_ID FROM @FilteredSchedules)
          AND (
                (SCHEDULE_IMPLIMENT_TIME IS NOT NULL 
                 AND @SCANNED_DATETIME >= CAST(SCHEDULE_IMPLIMENT_DATE AS DATETIME) + CAST(SCHEDULE_IMPLIMENT_TIME AS DATETIME))
             OR (SCHEDULE_IMPLIMENT_TIME IS NULL 
                 AND @SCANNED_PK_ID >= ISNULL(PK_ID_VEHICLE, PK_ID_SUBASSY))
              )
        ORDER BY SCHEDULE_IMPLIMENT_DATE DESC, PK_ID DESC;
    END
    ELSE
    BEGIN
        IF NOT EXISTS (
            SELECT 1
            FROM TB_M_SCHEDULE
            WHERE IS_ACTIVE = 1
              AND PK_ID IN (SELECT PK_ID FROM @FilteredSchedules)
              AND (
                    (@SCANNED_DATETIME >= 
                        CASE 
                            WHEN SCHEDULE_IMPLIMENT_TIME IS NOT NULL 
                                THEN CAST(SCHEDULE_IMPLIMENT_DATE AS DATETIME) + CAST(SCHEDULE_IMPLIMENT_TIME AS DATETIME)
                            ELSE CAST(SCHEDULE_IMPLIMENT_DATE AS DATETIME)
                        END
                    )
                 OR (SCHEDULE_IMPLIMENT_TIME IS NULL 
                     AND @SCANNED_PK_ID >= ISNULL(PK_ID_VEHICLE, PK_ID_SUBASSY))
                  )
              AND PK_ID = @APPLICABLE_SCHEDULE_ID
        )
        BEGIN
            SELECT TOP 1 @APPLICABLE_SCHEDULE_ID = PK_ID
            FROM TB_M_SCHEDULE
            WHERE IS_ACTIVE = 1 
              AND PK_ID IN (SELECT PK_ID FROM @FilteredSchedules)
              AND (
                    (SCHEDULE_IMPLIMENT_TIME IS NOT NULL 
                     AND @SCANNED_DATETIME >= CAST(SCHEDULE_IMPLIMENT_DATE AS DATETIME) + CAST(SCHEDULE_IMPLIMENT_TIME AS DATETIME))
                 OR (SCHEDULE_IMPLIMENT_TIME IS NULL 
                     AND @SCANNED_PK_ID >= ISNULL(PK_ID_VEHICLE, PK_ID_SUBASSY))
                  )
            ORDER BY SCHEDULE_IMPLIMENT_DATE DESC, PK_ID DESC;
        END
    END
END;

IF @APPLICABLE_SCHEDULE_ID IS NOT NULL AND @IS_MOBILE_SYNC_APPLICABLE != 1
BEGIN
    IF @ISSUBASSY = 0
    BEGIN
        UPDATE TB_M_SCHEDULE
        SET PK_ID_VEHICLE = @SCANNED_PK_ID
        WHERE PK_ID = @APPLICABLE_SCHEDULE_ID
          AND PK_ID_VEHICLE IS NULL;
    END
    ELSE
    BEGIN
        UPDATE TB_M_SCHEDULE
        SET PK_ID_SUBASSY = @SCANNED_PK_ID
        WHERE PK_ID = @APPLICABLE_SCHEDULE_ID
          AND PK_ID_SUBASSY IS NULL;
    END;

    UPDATE TB_M_SCHEDULE
    SET SCHEDULE_IMPLIMENT_TIME = @SCANNED_DATETIME
    WHERE PK_ID = @APPLICABLE_SCHEDULE_ID
      AND SCHEDULE_IMPLIMENT_TIME IS NULL;
END;

SELECT 
    @APPLICABLE_SCHEDULE_ID AS APPLICABLE_ID,
    @IS_MOBILE_SYNC_APPLICABLE AS IS_MOBILE_SYNC_APPLICABLE,
    S.SCHEDULE_YEAR,
    S.SCHEDULE_SEQUENCE
FROM TB_M_SCHEDULE S
WHERE S.PK_ID = @APPLICABLE_SCHEDULE_ID;
";

            SqlQueryTemplate = string.Format(SqlQueryTemplate, sParamValues.ToArray());
            int rc = dbc.ExecuteSql(ref errorMessage, SqlQueryTemplate, ref tmpdtTable);

            if (rc < 0 || tmpdtTable.Rows.Count == 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return op;
            }

            if (tmpdtTable != null && tmpdtTable.Rows.Count > 0)
            {
                if (tmpdtTable.Rows[0]["APPLICABLE_ID"] != DBNull.Value)
                    op.APPLICABLE_ID = Convert.ToInt32(tmpdtTable.Rows[0]["APPLICABLE_ID"]);

                if (tmpdtTable.Rows[0]["SCHEDULE_YEAR"] != DBNull.Value)
                    op.SCHEDULE_YEAR = Convert.ToDecimal(tmpdtTable.Rows[0]["SCHEDULE_YEAR"]);

                if (tmpdtTable.Rows[0]["SCHEDULE_SEQUENCE"] != DBNull.Value)
                    op.SCHEDULE_SEQUENCE = tmpdtTable.Rows[0]["SCHEDULE_SEQUENCE"].ToString();
            }


            
            #endregion
            return op;
        }


    }
}

