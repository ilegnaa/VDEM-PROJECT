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
using VDEM.Lib.Interface.HenkatenDetails;

namespace VDEM.Lib.BusinessLogic.HenkatenDetails
{
    public class GetHenkatenDetailsBL : BusinessLogicBC
    {
        public GetHenkatenDetailsBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Retrieves Henkaten details based on the input parameter.
        /// </summary>
        /// <param name="ip">Input parameters for fetching Henkaten details.</param>
        /// <param name="op">Output object containing fetched data.</param>
        /// <returns>Execution status: 1 for success, negative values for errors.</returns>
        public int GetHenkatenDetails(ref GetHenkatenDetailsIP ip, ref GetHenkatenDetailsOP op)
        {
            string errorMessage = string.Empty;
            DataTable resultTable = new DataTable();

            // Log input parameters
            log.Info($"Start: GetHenkatenDetails Input PK_ID_HENKATEN: {ip.PK_ID_HENKATEN}");

            // SQL query to fetch Henkaten details
            string sqlQuery = @"
                                SELECT 
                                    hd.HENKATHEN_NAME,
                                    hd.HENKATEN_REG_NO,
                                    lm.LINE_NAME,
                                    pm.PROCESS_NAME,
                                    hd.Created_By AS REGISTERED_BY,
                                    hd.Created_Date AS DATE_TIME,
                                    hd.PK_ID_PROCESS,
                                    CASE 
                                        WHEN lm.IS_SUBLINE = 1 THEN sa.BODY_NO
                                        WHEN hd.START_PK_ID_VEHICLE IS NOT NULL THEN vh.BODY_NO
                                        WHEN hd.START_PK_ID_SUB_ASSY IS NOT NULL THEN sa.BODY_NO
                                        ELSE NULL
                                    END AS BODY_NO,
                                    CASE 
                                        WHEN lm.IS_SUBLINE = 1 THEN sa.ASSEMBLY_SEQ_NO
                                        WHEN hd.START_PK_ID_VEHICLE IS NOT NULL THEN vh.ASSEMBLY_SEQ_NO
                                        WHEN hd.START_PK_ID_SUB_ASSY IS NOT NULL THEN sa.ASSEMBLY_SEQ_NO
                                        ELSE NULL
                                    END AS ASSY_NO,
                                    CASE 
                                        WHEN lm.IS_SUBLINE = 1 THEN sa.SUB_ASSEMBLY_PART_NUMBER
                                        WHEN hd.START_PK_ID_VEHICLE IS NOT NULL THEN vh.VIN
                                        WHEN hd.START_PK_ID_SUB_ASSY IS NOT NULL THEN sa.SUB_ASSEMBLY_PART_NUMBER
                                        ELSE NULL
                                    END AS START_VIN_NO,
                                    vh.SUFFIX_CD,
                                    vh.COLOR_CD,
                                    hd.HENKATEN_DESCRIPTION,
                                    hc.HENKATHEN_CATEGORY_NAME,
                                    hcc.HENKATHEN_CONDITION_NAME AS HENKATEN_CONDITION,
                                    hd.HENKATEN_ACTION AS HENKATEN_STATUS,
                                    hd.PHOTO_PATH,
                                    hd.SELECTION_CRITERIA,
                                    lm.IS_SUBLINE,
                                    sa.SUB_ASSEMBLY_PART_NUMBER,
 
                                    -- MODEL NAME LOGIC (Prefer MODEL_CD route, else fallback)
                                    CASE 
                                        WHEN ISNULL(vh.MODEL_CD, '') <> '' THEN mm_kata.MODEL_NAME
                                        ELSE mm.MODEL_NAME
                                    END AS MODEL_NAME,
 
                                    -- BRAND NAME LOGIC (Use PK_ID_MODEL + SUFFIX_CD → Suffix Master → Brand)
                                    CASE 
                                        WHEN ISNULL(vh.MODEL_CD, '') <> '' THEN bm_kata.BRAND_NAME
                                        ELSE bm.BRAND_NAME
                                    END AS BRAND_NAME
 
                                FROM 
                                    TB_R_HENKATEN_DETAILS hd
                                LEFT JOIN TB_M_LINE_MASTER lm ON hd.PK_ID_LINE = lm.PK_ID
                                LEFT JOIN TB_M_PROCESS_MASTER pm ON hd.PK_ID_PROCESS = pm.PK_ID
                                LEFT JOIN TB_R_VEHICLE vh ON hd.START_PK_ID_VEHICLE = vh.PK_ID
                                LEFT JOIN TB_R_SUBASSEMBLY sa ON hd.START_PK_ID_SUB_ASSY = sa.PK_ID
                                LEFT JOIN TB_M_HENKATHEN_CONDITION hcc ON hd.PK_ID_HENKATEN_CONDITION = hcc.PK_ID
                                LEFT JOIN TB_M_HENKATHEN_CATEGORY hc ON hd.PK_ID_HENKATEN_CATEGORY = hc.PK_ID
 
                                -- Existing suffix-based model/brand
                                LEFT JOIN TB_M_SUFFIX_MASTER sm ON vh.SUFFIX_CD = sm.VEHICLE_SUFFIX_CODE
                                LEFT JOIN TB_M_MODEL_MASTER mm ON mm.PK_ID = sm.PK_ID_MODEL
                                LEFT JOIN TB_M_BRAND_NAME bm ON bm.PK_ID = sm.PK_ID_BRAND_NAME
 
                                -- New MODEL_CD-based route
                                LEFT JOIN TB_M_KATASHIKI_MASTER kata ON vh.MODEL_CD = kata.KATASHIKI_CD
                                LEFT JOIN TB_M_MODEL_MASTER mm_kata ON mm_kata.PK_ID = kata.PK_ID_MODEL
 
                                -- Use PK_ID_MODEL from Katashiki + SUFFIX_CD to fetch Brand from Suffix Master
                                LEFT JOIN TB_M_SUFFIX_MASTER sm_kata 
                                       ON sm_kata.PK_ID_MODEL = kata.PK_ID_MODEL 
                                      AND sm_kata.VEHICLE_SUFFIX_CODE = vh.SUFFIX_CD
                                LEFT JOIN TB_M_BRAND_NAME bm_kata ON bm_kata.PK_ID = sm_kata.PK_ID_BRAND_NAME
 
                                WHERE 
                                    hd.PK_ID = @PK_ID
                                    AND hd.IS_CLOSED = 0;
                                ";

            sqlQuery = sqlQuery.Replace("@PK_ID", ip.PK_ID_HENKATEN.ToString());

            int rc = dbc.ExecuteSql(ref errorMessage, sqlQuery, ref resultTable);

            if (rc < 0)
            {
                op.returnValue = -2;
                op.returnMessage = errorMessage;
                return rc;
            }

            if (resultTable.Rows.Count > 0)
            {
                DataRow row = resultTable.Rows[0];

                op.tB_M_HENKATEN_DETAILS = new TB_M_HENKATEN_DETAILS
                {
                    HENKATEN_NAME = row["HENKATHEN_NAME"].ToString(),
                    HENKATEN_REG_NO = row["HENKATEN_REG_NO"].ToString(),
                    LINE_NAME = row["LINE_NAME"].ToString(),
                    PROCESS_NAME = row["PROCESS_NAME"].ToString(),
                    REGISTERED_BY = row["REGISTERED_BY"].ToString(),
                    DATE_TIME = row["DATE_TIME"].ToString(),
                    BODY_NO = row["BODY_NO"].ToString(),
                    ASSY_NO = row["ASSY_NO"].ToString(),
                    START_VIN_NO = row["START_VIN_NO"].ToString(),
                    SUFFIX = row["SUFFIX_CD"].ToString(),
                    COLOR = row["COLOR_CD"].ToString(),
                    HENKATEN_DESCRIPTION = row["HENKATEN_DESCRIPTION"].ToString(),
                    HENKATEN_CATEGORY = row["HENKATHEN_CATEGORY_NAME"].ToString(),
                    HENKATEN_CONDITION = row["HENKATEN_CONDITION"].ToString(),
                    HENKATEN_STATUS = row["HENKATEN_STATUS"].ToString(),
                    PHOTO_PATH = row["PHOTO_PATH"].ToString(),
                    SELECTION_CRITERIA = decimal.TryParse(row["SELECTION_CRITERIA"].ToString(), out var result) ? result : 0,
                    PK_ID_PROCESS = decimal.TryParse(row["PK_ID_PROCESS"].ToString(), out var results) ? results : 0,
                    IS_SUBLINE = Convert.ToDecimal(Convert.ToBoolean(row["IS_SUBLINE"])),
                    SUB_ASSEMBLY_PART_NUMBER = row["SUB_ASSEMBLY_PART_NUMBER"].ToString(),
                    Model = row["MODEL_NAME"].ToString(),
                    Brand = row["BRAND_NAME"].ToString(),
                };

                if (!string.IsNullOrWhiteSpace(op.tB_M_HENKATEN_DETAILS.PHOTO_PATH))
                {
                    try
                    {
                        FileInfo fileInfo = new FileInfo(op.tB_M_HENKATEN_DETAILS.PHOTO_PATH);
                        if (fileInfo.Exists)
                        {
                            byte[] fileBytes = File.ReadAllBytes(fileInfo.FullName);
                            op.tB_M_HENKATEN_DETAILS.PHOTO_PATH = Convert.ToBase64String(fileBytes);
                        }
                        else
                        {
                            op.tB_M_HENKATEN_DETAILS.PHOTO_PATH = "";
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Error($"Error reading photo file: {ex.Message}");
                        op.tB_M_HENKATEN_DETAILS.PHOTO_PATH = "";
                    }
                }

                if (DateTime.TryParseExact(
                        op.tB_M_HENKATEN_DETAILS.DATE_TIME,
                        "dd-MM-yyyy HH:mm:ss",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateTime dateTime))
                {
                    op.tB_M_HENKATEN_DETAILS.DATE_TIME = dateTime.ToString("dd/MM/yyyy hh:mm:ss tt", CultureInfo.InvariantCulture);
                }

                op.isAPIResponseValid = true;
            }
            else
            {
                op.isAPIResponseValid = false;
                op.returnValue = -1;
                op.returnMessage = "No data found for the given PK_ID_HENKATEN.";
            }

            return rc;
        }
    }
}
