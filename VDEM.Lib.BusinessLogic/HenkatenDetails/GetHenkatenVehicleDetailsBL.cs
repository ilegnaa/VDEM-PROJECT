using Azure;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Data;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Database.Enumerators;
using VDEM.Lib.Interface.HenkatenDetails;

namespace VDEM.Lib.BusinessLogic.HenkatenDetails
{
    public class GetHenkatenVehicleDetailsBL : BusinessLogicBC
    {
        public GetHenkatenVehicleDetailsBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Retrieves Henkaten vehicle details based on the input parameter.
        /// </summary>'
        /// <param name="ip">Input parameters for fetching Henkaten vehicle details.</param>
        /// <param name="op">Output object containing fetched data.</param>
        /// <returns>Execution status: 1 for success, negative values for errors.</returns>
        public int GetHenkatenVehicleDetails(ref GetHenkatenVehicleDetailsIP ip, ref GetHenkatenVehicleDetailsOP op)
        {
            string errorMessage = string.Empty;
            DataTable resultTable = new DataTable();
            string sqlQuery;
            // Log input parameters
            log.Info($"Start: GetHenkatenDetails Input PK_ID_HENKATEN: {ip.PK_ID_HENKATEN}");


            sqlQuery = @"
    SELECT 
        CASE 
            WHEN lm.IS_SUBLINE = 1 THEN sa.SUB_ASSEMBLY_PART_NUMBER
            WHEN m.PK_ID_VEHICLE IS NOT NULL THEN v.VIN
            WHEN m.PK_ID_VEHICLE IS NULL AND m.PK_ID_SUBASSY IS NOT NULL THEN sa.SUB_ASSEMBLY_PART_NUMBER
        END AS VIN,
        CASE 
            WHEN lm.IS_SUBLINE = 1 THEN sa.BODY_NO
            WHEN m.PK_ID_VEHICLE IS NOT NULL THEN v.BODY_NO
            WHEN m.PK_ID_VEHICLE IS NULL AND m.PK_ID_SUBASSY IS NOT NULL THEN sa.BODY_NO
        END AS BODY_NO,
        CASE 
            WHEN lm.IS_SUBLINE = 1 THEN sa.ASSEMBLY_SEQ_NO
            WHEN m.PK_ID_VEHICLE IS NOT NULL THEN v.ASSEMBLY_SEQ_NO
            WHEN m.PK_ID_VEHICLE IS NULL AND m.PK_ID_SUBASSY IS NOT NULL THEN sa.ASSEMBLY_SEQ_NO
        END AS ASSEMBLY_SEQ_NO,
        mm.MODEL_NAME,
	    bm.BRAND_NAME,
        CASE 
            WHEN ISNULL(v.MANUAL_CD,'') <> '' AND v.MANUAL_CD <> '#' 
            THEN CONCAT(sm.VEHICLE_SUFFIX_CODE, v.MANUAL_CD) 
            ELSE sm.VEHICLE_SUFFIX_CODE 
        END AS SUFFIX_CD,  -- Fetch Suffix Code from Suffix Master
        cm.VEHICLE_COLOR_CODE AS COLOR_CD,    -- Fetch Color Code from Color Master
        m.Created_Date AS CREATED_DATE,
        m.Created_By AS CREATED_BY,
        sfm.SHIFT_NAME AS SHIFT_NAME,
        ISNULL(v2.VIN,'') AS marriedVIN,
        ISNULL(v2.BODY_NO,'') AS marriedBODY_NO,
        v2.ASSEMBLY_SEQ_NO AS marriedASSEMBLY_SEQ_NO
       
    FROM 
        [dbo].[TB_R_HENKATEN_VEHICLE_MAP] m
    LEFT JOIN 
        [dbo].[VW_R_VEHICLE] v ON m.PK_ID_VEHICLE = v.PK_ID
    LEFT JOIN 
        [dbo].[VW_R_SUBASSEMBLY] sa ON m.PK_ID_SUBASSY = sa.PK_ID
    LEFT JOIN 
        [dbo].[VW_R_VEHICLE] v2 ON sa.PK_ID_VEHICLE = v2.PK_ID
    LEFT JOIN 
        [dbo].[TB_M_SUFFIX_MASTER] sm ON m.PK_ID_SUFFIX = sm.PK_ID
    LEFT JOIN 
        [dbo].[TB_M_MODEL_COLOR] cm ON m.PK_ID_COLOR = cm.PK_ID
    LEFT JOIN 
        [dbo].[TB_M_MODEL_MASTER] mm ON mm.PK_ID = sm.PK_ID_MODEL
    LEFT JOIN 
        [dbo].[TB_M_BRAND_NAME] bm ON bm.PK_ID = sm.PK_ID_BRAND_NAME
    LEFT JOIN
        [dbo].[TB_M_SHIFT_MASTER] sfm ON m.PK_ID_SHIFT = sfm.PK_ID
    LEFT JOIN 
        [dbo].[TB_R_HENKATEN_DETAILS] hd ON hd.PK_ID = @PK_ID_HENKATEN
    LEFT JOIN 
        [dbo].[TB_M_LINE_MASTER] lm ON hd.PK_ID_LINE = lm.PK_ID
    WHERE 
        m.PK_ID_HENKATEN = @PK_ID_HENKATEN 
        AND m.IS_ACTIVE = 1
    ORDER BY 
        m.PK_ID DESC;
";



            // Replace parameter in SQL query
            sqlQuery = sqlQuery.Replace("@PK_ID_HENKATEN", ip.PK_ID_HENKATEN.ToString());

            // Execute the SQL query
            int rc = dbc.ExecuteSql(ref errorMessage, sqlQuery, ref resultTable);

            // Check for errors
            if (rc < 0)
            {
                op.returnValue = -2;
                op.returnMessage = errorMessage;
                return rc;
            }

            // Populate the output object with data from resultTable
            if (resultTable.Rows.Count > 0)
            {
                foreach (DataRow row in resultTable.Rows)
                {
                    op.VehicleDetails.Add(new HenkatenVehicleDetail
                    {
                        VIN = row["VIN"].ToString(),
                        BodyNo = row["BODY_NO"].ToString(),
                        AssemblySeqNo = row["ASSEMBLY_SEQ_NO"].ToString(),
                        Model = row["MODEL_NAME"].ToString(),
                        Brand = row["BRAND_NAME"].ToString(),
                        SuffixCd = row["SUFFIX_CD"].ToString(),
                        ColorCd = row["COLOR_CD"].ToString(),
                        CreatedDate = Convert.ToString(row["CREATED_DATE"]),
                        CreatedBy = row["CREATED_BY"].ToString(),
                        shiftName = row["SHIFT_NAME"].ToString(),
                        marriedVIN = row["marriedVIN"].ToString(),
                        marriedBODY_NO = row["marriedBODY_NO"].ToString(),
                        marriedASSEMBLY_SEQ_NO = row["marriedASSEMBLY_SEQ_NO"].ToString(),
                    }); 
                }

                foreach (var detail in op.VehicleDetails)
                {
                    string dateString = detail.CreatedDate; // Assuming CreatedDate is already a string from the database
                    string format = "dd-MM-yyyy HH:mm:ss"; // Format from the database
                    DateTime createdDate;

                    if (DateTime.TryParseExact(dateString, format, null, System.Globalization.DateTimeStyles.None, out createdDate))
                    {
                        // Format it as needed
                        detail.CreatedDate = createdDate.ToString("dd/MM/yyyy hh:mm:ss tt");
                    }
                    else
                    {
                        // Handle parsing error
                        Console.WriteLine($"Invalid date format for CreatedDate: {dateString}");
                    }
                }
            }

            return rc;
        }
    }
}
