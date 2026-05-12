using Azure;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Globalization;
using System.Linq;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.HenkatenCheckitem;
using System.Reflection.Metadata.Ecma335;

namespace VDEM.Lib.BusinessLogic.HenkatenDetails
{
    public class GetHenkatenCheckitemBL : BusinessLogicBC
    {
        public GetHenkatenCheckitemBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Retrieves Henkaten details based on the input parameter.
        /// </summary>
        /// <param name="ip">Input parameters for fetching Henkaten details.</param>
        /// <param name="op">Output object containing fetched data.</param>
        /// <returns>Execution status: 1 for success, negative values for errors.</returns>
        public int GetHenkatenCheckitem(ref GetHenkatenCheckitemIP ip, ref GetHenkatenCheckitemOP op)
        {
            
            string errorMessage = string.Empty;
            string whereCondition;

            // Initialize local data objects
            TB_R_SUBASSEMBLY tmpSubAssembly = new TB_R_SUBASSEMBLY();
            TB_R_VEHICLE tmpVehicleDetails = new TB_R_VEHICLE();
            TB_M_CRITICAL_CHECKITEMS cRITICAL_CHECKITEMS = new TB_M_CRITICAL_CHECKITEMS();
            List<TB_M_CRITICAL_CHECKITEMS> tB_M_CRITICAL_CHECKITEMS = new List<TB_M_CRITICAL_CHECKITEMS>();
            TB_M_PROCESS_MASTER tmpProcessDetails = new TB_M_PROCESS_MASTER();
            List<string> sParamValues = new List<string>();
            string SqlQuery = string.Empty;
            DataTable tmpdtTable = new DataTable();

            // Fetch the appropriate details based on isSubAssy flag
            if (ip.isSubAssy)
            {
                whereCondition = "WHERE SUB_ASSEMBLY_PART_NUMBER  = '" + ip.vehicleVIN + "'";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSubAssembly );
            }
            else
            {
                whereCondition = "WHERE VIN = '" + ip.vehicleVIN + "'";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicleDetails);
            }
            whereCondition = " where PK_ID = " + ip.processID + " AND IS_ACTIVE = 1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpProcessDetails);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if(tmpProcessDetails != null && tmpProcessDetails.PROCESS_CATEGORY == "Inspection Process")
            {
                string Upadate_Is_QI = @" DECLARE @MatchCount INT;
                                          DECLARE @PK_ID_PROCESS NUMERIC(18,0);
                                           

                                            SET @PK_ID_PROCESS = {0}; 


                                            SELECT @MatchCount = COUNT(*)
                                            FROM TB_R_HENKATEN_DETAILS  WITH (NOLOCK)
                                            WHERE PK_ID_PROCESS= @PK_ID_PROCESS
                                            AND HENKATEN_ACTION = 'NOT MANAGED'
                                            AND IS_CLOSED = 0;

                                            
                                            SELECT @MatchCount MATCH_COUNT
                                            ";
                sParamValues = new List<string>();
                DataTable dt = new DataTable();
                sParamValues.Add(ip.processID.ToString());

                SqlQuery= string.Format(Upadate_Is_QI, sParamValues.ToArray());

                log.Info("Start : GetHenkatenCheckitem() Execute query  UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);

                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref dt);
                if (rc < 0)
                {
                    op.returnValue = -2;
                    op.returnMessage = errorMessage;
                    return rc;
                }
                int matchingCount = 0;

                int.TryParse(dt.Rows[0]["MATCH_COUNT"].ToString(), out matchingCount);
                if (matchingCount > 0)
                {
                    op.IsInspectionProcessNotManaged = true;
                    op.returnValue = 1;
                    op.returnMessage = "Success";
                    return rc;
                }

            }

            string SqlQueryTemplate = @"
DECLARE @PK_ID_SUB_ASSY NUMERIC(18, 0);
DECLARE @PK_ID_VEHICLE NUMERIC(18, 0);
DECLARE @processID NUMERIC(18, 0);
DECLARE @IS_SUB_ASSY BIT;
DECLARE @LINE_ID NUMERIC(18, 0);

SET @PK_ID_SUB_ASSY = {0};
SET @PK_ID_VEHICLE = {1};
SET @processID = {2};

-- Get LINE_ID from PROCESS MASTER
SELECT @LINE_ID = PK_ID_LINE 
FROM TB_M_PROCESS_MASTER 
WHERE PK_ID = @processID;

-- Check if it's a SUBLINE
SELECT @IS_SUB_ASSY = IS_SUBLINE 
FROM TB_M_LINE_MASTER 
WHERE PK_ID = @LINE_ID;

SELECT 
    cc.PK_ID_HENKATEN,
    hd.HENKATHEN_NAME,
    cc.PK_ID_CHECKITEM,
    cm.VEHICLE_INSPECTION_CHECK_ITEM,
    cc.PK_ID_ABNORMAL_CONDITION,
    ac.ABNORMAL_CONDITION_NAME,
    cc.PK_ID_PROBLEM_SOURCE,
    cc.PK_ID_PROCESS,
    pm.PROCESS_NAME,
    cc.PK_ID_CHEKITEM_GR_ABR_CON,
    cm.PK_ID_VEHICLE_AREA,
    cm.PK_ID_DEFECT_PRIORITY
FROM 
    TB_R_CRITICAL_CHECKITEMS cc WITH (NOLOCK)
LEFT JOIN 
    TB_R_HENKATEN_DETAILS hd WITH (NOLOCK) ON cc.PK_ID_HENKATEN = hd.PK_ID
LEFT JOIN 
    TB_M_PROCESS_MASTER pm WITH (NOLOCK) ON cc.PK_ID_PROBLEM_SOURCE = pm.PK_ID
LEFT JOIN 
    TB_M_INSP_CHECKITEM cm WITH (NOLOCK) ON cc.PK_ID_CHECKITEM = cm.PK_ID
LEFT JOIN 
    TB_M_ABNORMAL_CONDITION ac WITH (NOLOCK) ON cc.PK_ID_ABNORMAL_CONDITION = ac.PK_ID
WHERE 
    (
        (@IS_SUB_ASSY = 1 AND cc.PK_ID_SUB_ASSY = @PK_ID_SUB_ASSY)
        OR
        (@IS_SUB_ASSY = 0 AND cc.PK_ID_VEHICLE = @PK_ID_VEHICLE)
    )
    AND cc.PK_ID_PROCESS = @processID
    AND cc.IS_SPEC_ITEM = 0
    AND cc.IS_ACTIVE = 1;
";

            // Define parameters based on input
            sParamValues = new List<string>
{
    tmpSubAssembly.PK_ID.ToString(),
    tmpVehicleDetails.PK_ID.ToString(),
    ip.processID.ToString()
};

            // Format the SQL query with parameters
            SqlQueryTemplate = string.Format(SqlQueryTemplate, sParamValues.ToArray());
            rc = dbc.ExecuteSql(ref errorMessage, SqlQueryTemplate, ref tmpdtTable);

            // Execute the query and handle results
            if (rc < 0)
            {
                op.returnValue = -2;
                op.returnMessage = errorMessage;
                return rc;
            }
            log.Info("End : GetHenkatenCheckitem() Execute query  UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);
            // Process the query results
            if (tmpdtTable.Rows != null && tmpdtTable.Rows.Count > 0)
            {
                foreach (DataRow row in tmpdtTable.Rows)
                {
                    cRITICAL_CHECKITEMS = new TB_M_CRITICAL_CHECKITEMS
                    {
                        PK_ID_HENKATEN = row["PK_ID_HENKATEN"] != DBNull.Value ? Convert.ToDecimal(row["PK_ID_HENKATEN"]) : 0,
                        HENKATEN_NAME = row["HENKATHEN_NAME"]?.ToString(),
                        PK_ID_CHECKITEM = row["PK_ID_CHECKITEM"] != DBNull.Value ? Convert.ToDecimal(row["PK_ID_CHECKITEM"]) : 0,
                        CHECKITEM_NAME = row["VEHICLE_INSPECTION_CHECK_ITEM"]?.ToString(),
                        PK_ID_ABNORMAL_CONDITION = row["PK_ID_ABNORMAL_CONDITION"] != DBNull.Value ? Convert.ToDecimal(row["PK_ID_ABNORMAL_CONDITION"]) : 0,
                        ABNORMAL_CONDITION = row["ABNORMAL_CONDITION_NAME"]?.ToString(),
                        PK_ID_PROBLEM_SOURCE = row["PK_ID_PROBLEM_SOURCE"] != DBNull.Value ? Convert.ToDecimal(row["PK_ID_PROBLEM_SOURCE"]) : 0,
                        PK_ID_PROCESS = row["PK_ID_PROCESS"] != DBNull.Value ? Convert.ToDecimal(row["PK_ID_PROCESS"]) : 0,
                        PROCESS_NAME = row["PROCESS_NAME"]?.ToString(),
                        PK_ID_CHEKITEM_GR_ABR_CON = row["PK_ID_CHEKITEM_GR_ABR_CON"] != DBNull.Value ? Convert.ToDecimal(row["PK_ID_CHEKITEM_GR_ABR_CON"]) : 0,
                        PK_ID_AREA = row["PK_ID_VEHICLE_AREA"] != DBNull.Value ? Convert.ToDecimal(row["PK_ID_VEHICLE_AREA"]) : 0 ,
                        PK_ID_DEFECT_PRIORITY = row["PK_ID_DEFECT_PRIORITY"] != DBNull.Value ? Convert.ToDecimal(row["PK_ID_DEFECT_PRIORITY"]) : 0 
                    };
                    tB_M_CRITICAL_CHECKITEMS.Add(cRITICAL_CHECKITEMS);
                }
            }

            op.tB_M_CRITICAL_CHECKITEMS = tB_M_CRITICAL_CHECKITEMS;

            // Return success response
            op.returnValue = 1;
            op.returnMessage = "Success";
            return rc;

        }


    }
}