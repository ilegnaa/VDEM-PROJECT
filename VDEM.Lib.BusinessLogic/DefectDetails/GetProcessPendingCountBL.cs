using System;
using System.Collections.Generic;
using System.Data;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.ProcessDefectCount;

namespace VDEM.Lib.BusinessLogic.DefectDetails
{
    public class GetProcessPendingCountBL : BusinessLogicBC
    {
        public GetProcessPendingCountBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to get process pending count
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns></returns>
        public int GetProcessPendingCount(ref GetPendingProcessCountIP ip, ref GetPendingProcessCountOP op)
        {
            List<string> sParamValues = new List<string>();
            DataTable tmpdtTable = new DataTable();
            log.Info($"Start : GetDefectSummaryDetails Input UserId: {ip.userId}, source: {ip.source}, DeviceId: {ip.deviceId}, ProcessCode: {ip.processCode}");

            // Prepare the list of parameters for the SQL query
            sParamValues.Add(ip.lineID.ToString());
            sParamValues.Add(ip.processID.ToString());
            sParamValues.Add(ip.groupID.ToString());
            sParamValues.Add(ip.isSubAssy ? "1" : "0");

            // SQL query template
            String SqlQueryTemplate = @"
    DECLARE @LineID NUMERIC(18,0);
    DECLARE @ProcessID NUMERIC(18,0);
    DECLARE @GroupID NUMERIC(18,0);
    DECLARE @ISSUBASSY BIT;

    SET @LineID = {0};
    SET @ProcessID = {1};
    SET @GroupID = {2};
    SET @ISSUBASSY = {3}; 

    WITH FilteredDefects AS (
        SELECT 
            vehDefectH.PK_ID_PROCESS,
            CASE 
                WHEN @ISSUBASSY = 1 THEN vehDefectH.PK_ID_SUBASSEMBLY
                ELSE vehDefectH.PK_ID_VEHICLE
            END AS ID_Selection
        FROM 
            TB_R_VEH_DEFECT_H AS vehDefectH
            JOIN TB_R_VEHICLE V ON vehDefectH.PK_ID_VEHICLE = V.PK_ID
        WHERE 
            vehDefectH.IS_CLOSED = 0
            AND DECLARATION_TYPE IN (5,6,8,11)
            AND NOT EXISTS (
                    SELECT 1 
                    FROM TB_R_TRIAL_VEH_MASTER TVM WITH (NOLOCK)
                    WHERE TVM.VIN = V.VIN
                )
            AND (
                (@ProcessID != 0 AND vehDefectH.PK_ID_PROCESS = @ProcessID)
                OR (@LineID != 0 AND vehDefectH.PK_ID_PROCESS IN (
                    SELECT PK_ID 
                    FROM TB_M_PROCESS_MASTER 
                    WHERE PK_ID_LINE = @LineID
                ))
                OR (@GroupID != 0 AND vehDefectH.PK_ID_PROCESS IN (
                    SELECT PK_ID_PROCESS 
                    FROM TB_M_PROCESS_GROUP_MAP 
                    WHERE PK_ID_GROUP = @GroupID
                ))
            )
    )
    SELECT 
        ISNULL(COUNT(fd.ID_Selection), 0) AS Total_Defect_Count
    FROM 
        FilteredDefects AS fd;
";


            // Format the SQL query with parameters
            SqlQueryTemplate = string.Format(SqlQueryTemplate, sParamValues.ToArray());

            // Execute the SQL query
            int rc = dbc.ExecuteSql(ref errorMessage, SqlQueryTemplate, ref tmpdtTable);

            if (rc < 0)
            {
                op.returnValue = -2;
                op.returnMessage = errorMessage;
                return rc;
            }

            // Assign the defect count directly to the output variable
            if (tmpdtTable.Rows.Count > 0)
            {
                int Total_Defect_Count;
                int.TryParse(tmpdtTable.Rows[0]["Total_Defect_Count"].ToString(), out Total_Defect_Count);
                op.DefectCount = Total_Defect_Count;
            }

            // Set the output validity
            op.isAPIResponseValid = true;

            log.Info("Defects count: " + op.DefectCount);
            log.Info($"End : GetDefectSummaryDetails Execute query UserId: {ip.userId}, source: {ip.source}, DeviceId: {ip.deviceId}, ProcessCode: {ip.processCode}");

            return 1;
        }
    }
}
