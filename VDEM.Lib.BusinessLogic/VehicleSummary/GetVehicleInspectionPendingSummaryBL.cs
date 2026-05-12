using System;
using System.Collections.Generic;
using System.Data;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.VehicleSummary;

namespace VDEM.Lib.BusinessLogic.VehicleSummary
{
    public class GetVehicleInspectionPendingSummaryBL : BusinessLogicBC
    {
        public GetVehicleInspectionPendingSummaryBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Process Inspection Summary on a daily basis
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing all process summary details</returns>
        public int GetVehicleInspectionPendingSummary(ref GetVehiclePendingSummaryIP ip, ref GetVehiclePendingSummaryOP op)
        {
            string sqlQueryTemplate = string.Empty;
            string sqlQuery = string.Empty;
            List<string> paramValues = new List<string>();
            List<TB_M_PROCESS_SUMMARY> processSummaryList = new List<TB_M_PROCESS_SUMMARY>();
            DataTable tmpDtTable = new DataTable();
            DataTable dtProcess = new DataTable();
            TB_M_PROCESS_SUMMARY processSummary;

            sqlQueryTemplate = @"
                DECLARE @LineID NUMERIC(18,0), @ProcessID NUMERIC(18,0), @GroupID NUMERIC(18,0), @ISSUBASSY BIT;

SET @LineID = {0};  -- Replace with actual Line ID if applicable, or set to 0
SET @ProcessID = {1};  -- Replace with actual Process ID if applicable, or set to 0
SET @GroupID = {2};  -- Replace with actual Group ID if applicable, or set to 0
SET @ISSUBASSY = {3};  -- Replace with actual ISSUBASSY value (1 for true, 0 for false)

WITH FilteredDefects AS (
    SELECT 
        VH.PK_ID_VEHICLE, 
        VH.PK_ID_PROCESS,
        VH.PK_ID_SUBASSEMBLY
    FROM TB_R_VEH_DEFECT_H VH
    JOIN  TB_R_VEHICLE V on VH.PK_ID_VEHICLE = V.PK_ID
    WHERE VH.IS_CLOSED = 0
    AND
	 NOT EXISTS (
     SELECT 1 
     FROM TB_R_TRIAL_VEH_MASTER TVM
     WHERE TVM.VIN = V.VIN
 )

    AND VH.DECLARATION_TYPE IN (5, 6, 8, 11)
    AND (
        (@ProcessID != 0 AND VH.PK_ID_PROCESS = @ProcessID)
        OR (@LineID != 0 AND VH.PK_ID_PROCESS IN (
            SELECT PK_ID FROM TB_M_PROCESS_MASTER WHERE PK_ID_LINE = @LineID
        ))
        OR (@GroupID != 0 AND VH.PK_ID_PROCESS IN (
            SELECT PK_ID_PROCESS FROM TB_M_PROCESS_GROUP_MAP WHERE PK_ID_GROUP = @GroupID
        ))
    )
)

SELECT 
    CASE 
        WHEN @ISSUBASSY = 0 THEN COUNT(DISTINCT PK_ID_VEHICLE)
        ELSE 0
    END AS VehiclesCount,
    CASE 
       WHEN @ISSUBASSY = 1 THEN COUNT(DISTINCT PK_ID_SUBASSEMBLY)
       ELSE 0
    END AS SubpartCount,
    COUNT(DISTINCT PK_ID_PROCESS) AS ProcessCount
FROM FilteredDefects;
";

            sqlQuery = @"
     DECLARE @LineID NUMERIC(18,0), @ProcessID NUMERIC(18,0), @GroupID NUMERIC(18,0), @ISSUBASSY BIT;

     SET @LineID = {0};  -- Replace with actual Line ID if applicable, or set to 0
     SET @ProcessID = {1};  -- Replace with actual Process ID if applicable, or set to 0
     SET @GroupID = {2};  -- Replace with actual Group ID if applicable, or set to 0
     SET @ISSUBASSY = {3};  -- Replace with actual ISSUBASSY value (1 for true, 0 for false)

     WITH FilteredDefects AS (
         SELECT 
             VH.PK_ID_VEHICLE, 
             VH.PK_ID_PROCESS, 
             VH.PK_ID_SUBASSEMBLY,
             PM.PROCESS_NAME
         FROM TB_R_VEH_DEFECT_H VH
         JOIN TB_R_VEHICLE V ON VH.PK_ID_VEHICLE = V.PK_ID
         INNER JOIN TB_M_PROCESS_MASTER PM ON VH.PK_ID_PROCESS = PM.PK_ID
         WHERE VH.IS_CLOSED = 0
         AND
	 NOT EXISTS (
     SELECT 1 
     FROM TB_R_TRIAL_VEH_MASTER TVM
     WHERE TVM.VIN = V.VIN
 )
         AND VH.DECLARATION_TYPE IN (5, 6, 8, 11)
         AND (
             (@ProcessID != 0 AND VH.PK_ID_PROCESS = @ProcessID)
             OR (@LineID != 0 AND VH.PK_ID_PROCESS IN (
                 SELECT PK_ID FROM TB_M_PROCESS_MASTER WHERE PK_ID_LINE = @LineID
             ))
             OR (@GroupID != 0 AND VH.PK_ID_PROCESS IN (
                 SELECT PK_ID_PROCESS FROM TB_M_PROCESS_GROUP_MAP WHERE PK_ID_GROUP = @GroupID
             ))
         )
     )
     SELECT 
         PROCESS_NAME,
         CASE 
             WHEN @ISSUBASSY = 0 THEN COUNT(DISTINCT PK_ID_VEHICLE)
             ELSE 0
         END AS VehiclesCount,
         CASE 
            WHEN @ISSUBASSY = 1 THEN COUNT(DISTINCT PK_ID_SUBASSEMBLY)
            ELSE 0
         END AS SubpartCount
     FROM FilteredDefects
     GROUP BY PROCESS_NAME;";


            log.Info("Start: GetVehicleInspectionPendingSummary Input UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);

            // Setting parameters for the query
            paramValues = new List<string>
            {
                ip.lineID.ToString(),
                ip.processID.ToString(),
                ip.groupID.ToString(),
                ip.isSubAssy ? "1" : "0"
            };

            // Format and execute first query to fetch pending summary counts
            sqlQueryTemplate = string.Format(sqlQueryTemplate, paramValues.ToArray());
            int rc = dbc.ExecuteSql(ref errorMessage, sqlQueryTemplate, ref tmpDtTable);
            if (rc < 0)
            {
                op.returnValue = -2;
                op.returnMessage = errorMessage;
                return rc;
            }

            // Process result of the first query
            if (tmpDtTable.Rows != null && tmpDtTable.Rows.Count > 0)
            {
                DataRow row = tmpDtTable.Rows[0];
                op.VehiclesCount = Convert.ToInt32(row["VehiclesCount"]);
                op.SubpartCount = Convert.ToInt32(row["SubpartCount"]);
                op.ProcessCount = Convert.ToInt32(row["ProcessCount"]);
            }
            else
            {
                op.returnValue = 0;
                op.returnMessage = "No pending inspections found.";
                return 0;
            }

            // Execute second query to fetch detailed process data
            sqlQuery = string.Format(sqlQuery, paramValues.ToArray());
            rc = dbc.ExecuteSql(ref errorMessage, sqlQuery, ref dtProcess);
            if (rc < 0)
            {
                op.returnValue = -2;
                op.returnMessage = errorMessage;
                return rc;
            }

            // Process the result of the second query
            if (dtProcess.Rows != null && dtProcess.Rows.Count > 0)
            {
                foreach (DataRow processRow in dtProcess.Rows)
                {
                    processSummary = new TB_M_PROCESS_SUMMARY
                    {
                        PROCESS_NAME = processRow["PROCESS_NAME"].ToString(),
                        PENDING_COUNT = ip.isSubAssy
                                        ? Convert.ToInt32(processRow["SubpartCount"])
                                        : Convert.ToInt32(processRow["VehiclesCount"])

                    };
                    processSummaryList.Add(processSummary);
                }
            }

            // Assign the processed data to the output
            op.tB_M_PROCESS_SUMMARY = processSummaryList;

            log.Info("End: GetVehicleInspectionPendingSummary Execute query UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);
            return 1;
        }
    }
}
