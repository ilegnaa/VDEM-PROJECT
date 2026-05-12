using DocumentFormat.OpenXml.Presentation;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Data;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.InlineDefect;

namespace VDEM.Lib.BusinessLogic.InlineDefect
{
    public class GetInlineDefectBL : BusinessLogicBC
    {
        public GetInlineDefectBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Retrieves Inline Defect Spec Checklist Mapping based on the input parameters.
        /// </summary>
        /// <param name="ip">Input parameters for fetching spec checklist mapping.</param>
        /// <param name="op">Output object containing fetched data.</param>
        /// <returns>Execution status: 1 for success, negative values for errors.</returns>
        public int GetInlineDefect(ref GetInlineDefectIP ip, ref GetInlineDefectOP op)
        {
            DataTable tmpdtTable = new DataTable();
            List<TB_M_SPEC_CHECKLIST_MAPPING> result = new List<TB_M_SPEC_CHECKLIST_MAPPING>();

            // Prepare parameters for SQL query
            List<string> sParamValues = new List<string>
            {
                ip.PK_ID_VEH_DEFECT_H.ToString(),
                ip.PK_ID_SPEC_CHECK_ITEM.ToString(),
                ip.suffixId.ToString(),
                ip.ColorId.ToString(),
                ip.ManualId.ToString(),
            };

            // SQL Query to fetch SPEC_CHECKLIST_MAPPING
            string SqlQueryMapping = @"
                        DECLARE @PK_ID_VEH_DEFECT_H NUMERIC(18,0);
                        DECLARE @PK_ID_SPEC_CHECK_ITEM NUMERIC(18,0);
                        DECLARE @suffixId NUMERIC(18,0);
                        DECLARE @ColorId NUMERIC(18,0);
                        DECLARE @ManualId NUMERIC(18,0);
                        DECLARE @ProcessId NUMERIC(18,0); 

                        -- Set incoming parameters
                        SET @PK_ID_VEH_DEFECT_H = {0};
                        SET @PK_ID_SPEC_CHECK_ITEM = {1};
                        SET @suffixId = {2};
                        SET @ColorId = {3};
                        SET @ManualId = {4};

                        -- Fetch corresponding ProcessId from TB_R_VEH_DEFECT_H using PK_ID_VEH_DEFECT_H
                        SELECT @ProcessId = PK_ID_PROCESS
                        FROM TB_R_VEH_DEFECT_H
                        WHERE PK_ID = @PK_ID_VEH_DEFECT_H;

                        -- Use fetched ProcessId in the mapping query
                        SELECT 
                            PK_ID,
                            PK_ID_PROCESS,
                            PK_ID_MODEL,
                            PK_ID_KATASHIKI,
                            PK_ID_SUFFIX,
                            PK_ID_COLOR,
                            PK_ID_SPEC_CHECK_ITEM,
                            SPEC_CHECK_ITEM_SEQUENCE,
                            PK_ID_STANDARD_SPEC,
                            IS_ACTIVE,
                            CREATED_BY,
                            CREATED_DATE,
                            UPDATE_BY,
                            UPDATE_DATE,
                            PK_ID_MANUAL,
                            PK_ID_PLANT,
                            PK_ID_DIVISION,
                            MODIFIED_DESCRIPTION
                        FROM 
                            [dbo].[TB_M_SPEC_CHECKLIST_MAPPING]
                        WHERE 
                            PK_ID_SPEC_CHECK_ITEM = @PK_ID_SPEC_CHECK_ITEM
                            AND PK_ID_SUFFIX = @suffixId
                            AND PK_ID_COLOR = @ColorId
                            AND PK_ID_MANUAL = @ManualId
                            AND PK_ID_PROCESS = @ProcessId 
                           ;

            ";

            SqlQueryMapping = string.Format(SqlQueryMapping, sParamValues.ToArray());

            // Execute first SQL Query
            string errorMessage = string.Empty;
            int rc = dbc.ExecuteSql(ref errorMessage, SqlQueryMapping, ref tmpdtTable);

            if (rc < 0)
            {
                op.returnValue = -2;
                op.returnMessage = errorMessage;
                return rc;
            }

            // Map to result list
            if (tmpdtTable.Rows != null && tmpdtTable.Rows.Count > 0)
            {
                foreach (DataRow row in tmpdtTable.Rows)
                {
                    TB_M_SPEC_CHECKLIST_MAPPING mapping = new TB_M_SPEC_CHECKLIST_MAPPING
                    {
                        PK_ID = row["PK_ID"] != DBNull.Value ? Convert.ToInt64(row["PK_ID"]) : 0,
                        PK_ID_PROCESS = row["PK_ID_PROCESS"] != DBNull.Value ? Convert.ToInt64(row["PK_ID_PROCESS"]) : 0,
                        PK_ID_MODEL = row["PK_ID_MODEL"] != DBNull.Value ? Convert.ToInt64(row["PK_ID_MODEL"]) : 0,
                        PK_ID_KATASHIKI = row["PK_ID_KATASHIKI"] != DBNull.Value ? Convert.ToInt64(row["PK_ID_KATASHIKI"]) : 0,
                        PK_ID_SUFFIX = row["PK_ID_SUFFIX"] != DBNull.Value ? Convert.ToInt64(row["PK_ID_SUFFIX"]) : 0,
                        PK_ID_COLOR = row["PK_ID_COLOR"] != DBNull.Value ? Convert.ToInt64(row["PK_ID_COLOR"]) : 0,
                        PK_ID_SPEC_CHECK_ITEM = row["PK_ID_SPEC_CHECK_ITEM"] != DBNull.Value ? Convert.ToInt64(row["PK_ID_SPEC_CHECK_ITEM"]) : 0,
                        SPEC_CHECK_ITEM_SEQUENCE = row["SPEC_CHECK_ITEM_SEQUENCE"] != DBNull.Value ? Convert.ToInt32(row["SPEC_CHECK_ITEM_SEQUENCE"]) : 0,
                        PK_ID_STANDARD_SPEC = row["PK_ID_STANDARD_SPEC"] != DBNull.Value ? Convert.ToInt64(row["PK_ID_STANDARD_SPEC"]) : 0,
                        IS_ACTIVE = row["IS_ACTIVE"] != DBNull.Value ? Convert.ToBoolean(row["IS_ACTIVE"]) : false,
                        CREATED_BY = row["CREATED_BY"]?.ToString(),
                        CREATED_DATE = row["CREATED_DATE"] != DBNull.Value ? Convert.ToDateTime(row["CREATED_DATE"]) : DateTime.MinValue,
                        UPDATE_BY = row["UPDATE_BY"]?.ToString(),
                        UPDATE_DATE = row["UPDATE_DATE"] != DBNull.Value ? Convert.ToDateTime(row["UPDATE_DATE"]) : DateTime.MinValue,
                        PK_ID_MANUAL = row["PK_ID_MANUAL"] != DBNull.Value ? Convert.ToInt64(row["PK_ID_MANUAL"]) : 0,
                        PK_ID_PLANT = row["PK_ID_PLANT"] != DBNull.Value ? Convert.ToInt64(row["PK_ID_PLANT"]) : 0,
                        PK_ID_DIVISION = row["PK_ID_DIVISION"] != DBNull.Value ? Convert.ToInt64(row["PK_ID_DIVISION"]) : 0,
                       // ACTIVE_STATUS = row["ACTIVE_STATUS"] != DBNull.Value && Convert.ToBoolean(row["ACTIVE_STATUS"]),
                        MODIFIED_DESCRIPTION = row["MODIFIED_DESCRIPTION"]?.ToString()
                    };

                    result.Add(mapping);
                }
            }

            // Assign mapping list to output
            op.SpecChecklistMappings = result;

            // SQL Query to fetch SPEC_CHECKLIST_MASTER
            string SqlQueryMaster = @"
                DECLARE @PK_ID_SPEC_CHECK_ITEM NUMERIC(18,0);
                SET @PK_ID_SPEC_CHECK_ITEM = {1};

                SELECT *
                FROM TB_M_SPEC_CHECKLIST_MASTER
                WHERE PK_ID = @PK_ID_SPEC_CHECK_ITEM
                AND IS_ACTIVE = 1;
            ";

            SqlQueryMaster = string.Format(SqlQueryMaster, sParamValues.ToArray());

            // Clear and reuse tmpdtTable for next query
            tmpdtTable = new DataTable();

            // Execute second SQL Query
            rc = dbc.ExecuteSql(ref errorMessage, SqlQueryMaster, ref tmpdtTable);

            if (rc < 0)
            {
                op.returnValue = -2;
                op.returnMessage = errorMessage;
                return rc;
            }

            if (tmpdtTable.Rows.Count > 0)
            {
                DataRow row = tmpdtTable.Rows[0];
                TB_M_SPEC_CHECKLIST_MASTER specChecklistMaster = new TB_M_SPEC_CHECKLIST_MASTER
                {
                    PK_ID = Convert.ToDecimal(row["PK_ID"]),
                    PK_ID_DEPARTMENT = Convert.ToDecimal(row["PK_ID_DEPARTMENT"]),
                    PK_ID_INSPECTION_LINE = Convert.ToDecimal(row["PK_ID_INSPECTION_LINE"]),
                    PK_ID_MODEL_CODE = Convert.ToDecimal(row["PK_ID_MODEL_CODE"]),
                    PK_ID_VEHICLE_AREA = row["PK_ID_VEHICLE_AREA"] != DBNull.Value ? Convert.ToDecimal(row["PK_ID_VEHICLE_AREA"]) : (decimal?)null,
                    PK_ID_INSPECTION_METHOD = Convert.ToDecimal(row["PK_ID_INSPECTION_METHOD"]),
                    PK_ID_INSPECTION_FREQUENCY = Convert.ToDecimal(row["PK_ID_INSPECTION_FREQUENCY"]),
                    PK_ID_DEFECT_RANK = Convert.ToDecimal(row["PK_ID_DEFECT_RANK"]),
                    PK_ID_DEFECT_PRIORITY = row["PK_ID_DEFECT_PRIORITY"] != DBNull.Value ? Convert.ToDecimal(row["PK_ID_DEFECT_PRIORITY"]) : (decimal?)null,
                    PK_ID_DEFECT_RESPONSIBILITY = Convert.ToDecimal(row["PK_ID_DEFECT_RESPONSIBILITY"]),
                    PK_ID_VEHICLE_ZONE = Convert.ToDecimal(row["PK_ID_VEHICLE_ZONE"]),
                    PK_ID_VEHICLE_SYSTEM = Convert.ToDecimal(row["PK_ID_VEHICLE_SYSTEM"]),
                    PK_ID_VEHICLE_FUNCTION = Convert.ToDecimal(row["PK_ID_VEHICLE_FUNCTION"]),
                    PK_ID_RE_INSPECTION_LOCATION = Convert.ToDecimal(row["PK_ID_RE_INSPECTION_LOCATION"]),
                    SPEC_CHECK_ITEM_NAME = row["SPEC_CHECK_ITEM_NAME"]?.ToString(),
                    CVIS_NO = row["CVIS_NO"]?.ToString(),
                    MANUFACTURING_LINE = row["MANUFACTURING_LINE"]?.ToString(),
                    MANUFACTURING_PROCESS = row["MANUFACTURING_PROCESS"]?.ToString(),
                    MANUFACTURING_PROCESS_CATEGORY = row["MANUFACTURING_PROCESS_CATEGORY"]?.ToString(),
                    TEBA = row["TEBA"]?.ToString(),
                    SOURCETYPE = row["SOURCETYPE"]?.ToString(),
                    IS_ACTIVE = Convert.ToBoolean(row["IS_ACTIVE"]),
                    CREATED_BY = row["CREATED_BY"]?.ToString(),
                    CREATED_DATE = Convert.ToDateTime(row["CREATED_DATE"]),
                    UPDATE_BY = row["UPDATE_BY"]?.ToString(),
                    UPDATE_DATE = row["UPDATE_DATE"] != DBNull.Value ? Convert.ToDateTime(row["UPDATE_DATE"]) : (DateTime?)null,
                    PK_ID_PLANT = row["PK_ID_PLANT"] != DBNull.Value ? Convert.ToInt64(row["PK_ID_PLANT"]) : 0,
                    PK_ID_AREA_MAIN = row["PK_ID_AREA_MAIN"] != DBNull.Value ? Convert.ToInt64(row["PK_ID_AREA_MAIN"]) : 0,
                    JKK = row["JKK"]?.ToString(),
                    WISNO = row["WISNO"]?.ToString(),
                    REMARKS = row["REMARKS"]?.ToString(),
                    GALC_FLAG = row["GALC_FLAG"] != DBNull.Value && Convert.ToBoolean(row["GALC_FLAG"]),
                    GALC_STD_FIELD = row["GALC_STD_FIELD"]?.ToString(),
                    GALC_IS_MULTIPLE = row["GALC_IS_MULTIPLE"] != DBNull.Value && Convert.ToBoolean(row["GALC_IS_MULTIPLE"]),
                    PART_SCAN_FLAG = row["PART_SCAN_FLAG"] != DBNull.Value && Convert.ToBoolean(row["PART_SCAN_FLAG"]),
                    PK_ID_SPEC_ELEMENT = row["PK_ID_SPEC_ELEMENT"] != DBNull.Value ? Convert.ToDecimal(row["PK_ID_SPEC_ELEMENT"]) : (decimal?)null,
                    PK_ID_DIVISION = row["PK_ID_DIVISION"] != DBNull.Value ? Convert.ToInt64(row["PK_ID_DIVISION"]) : 0,
                    PK_ID_MANUFACTURING_PROCESS_CATEGORY = row["PK_ID_MANUFACTURING_PROCESS_CATEGORY"] != DBNull.Value ? Convert.ToDecimal(row["PK_ID_MANUFACTURING_PROCESS_CATEGORY"]) : (decimal?)null,
                    IS_VHMS = row["IS_VHMS"] != DBNull.Value ? Convert.ToBoolean(row["IS_VHMS"]) : (bool?)null,
                };


                op.SpecChecklistMaster = specChecklistMaster;
            }

            string SqlQueryCondition = @"
                DECLARE @PK_ID_SPEC_CHECK_ITEM NUMERIC(18,0);

                SET @PK_ID_SPEC_CHECK_ITEM = {1};

                SELECT *
                FROM [dbo].[TB_M_SPEC_CONDITION]
                WHERE PK_ID_SPEC_CHECKITEM = @PK_ID_SPEC_CHECK_ITEM
                AND IS_ACTIVE = 1;

 ";

            SqlQueryCondition = string.Format(SqlQueryCondition, sParamValues.ToArray());

            // Clear and reuse tmpdtTable for next query
            tmpdtTable = new DataTable();

            // Execute second SQL Query
            rc = dbc.ExecuteSql(ref errorMessage, SqlQueryCondition, ref tmpdtTable);

            if (rc < 0)
            {
                op.returnValue = -2;
                op.returnMessage = errorMessage;
                return rc;
            }

            List<TB_M_SPEC_CONDITION> specConditions = new List<TB_M_SPEC_CONDITION>();

            foreach (DataRow row in tmpdtTable.Rows)
            {
                TB_M_SPEC_CONDITION condition = new TB_M_SPEC_CONDITION
                {
                    PK_ID = row["PK_ID"] != DBNull.Value ? Convert.ToInt64(row["PK_ID"]) : 0,
                    PK_ID_SPEC_CHECKITEM = row["PK_ID_SPEC_CHECKITEM"] != DBNull.Value ? Convert.ToInt64(row["PK_ID_SPEC_CHECKITEM"]) : 0,
                    SPEC_CONDITION = row["SPEC_CONDITION"]?.ToString(),
                    PHOTO_PATH = row["PHOTO_PATH"]?.ToString(),
                    ADDED_SOURCE_TYPE = row["ADDED_SOURCE_TYPE"]?.ToString(),
                    IS_ACTIVE = row["IS_ACTIVE"] != DBNull.Value ? Convert.ToBoolean(row["IS_ACTIVE"]) : false,
                    CREATED_BY = row["CREATED_BY"]?.ToString(),
                    CREATED_DATE = row["CREATED_DATE"] != DBNull.Value ? Convert.ToDateTime(row["CREATED_DATE"]) : DateTime.MinValue,
                    UPDATE_BY = row["UPDATE_BY"]?.ToString(),
                    UPDATE_DATE = row["UPDATE_DATE"] != DBNull.Value ? Convert.ToDateTime(row["UPDATE_DATE"]) : (DateTime?)null,
                    PK_ID_DEFECT_CATEGORY = row["PK_ID_DEFECT_CATEGORY"] != DBNull.Value ? Convert.ToInt64(row["PK_ID_DEFECT_CATEGORY"]) : 0,
                    DISPLAY_SEQUENCE = row["DISPLAY_SEQUENCE"] != DBNull.Value ? Convert.ToInt32(row["DISPLAY_SEQUENCE"]) : (int?)null,
                    STANDARD_CONDITION = row["STANDARD_CONDITION"]?.ToString(),
                    STD_CONDITION_RANGE = row["STD_CONDITION_RANGE"]?.ToString(),
                    AB_CONDITION = row["AB_CONDITION"]?.ToString(),
                    STD_COND_RANGE_1 = row["STD_COND_RANGE_1"]?.ToString(),
                    STD_COND_RANGE_2 = row["STD_COND_RANGE_2"]?.ToString(),
                    CONDITION = row["CONDITION"]?.ToString(),
                    COND_1 = row["COND_1"]?.ToString(),
                    PK_ID_ABNORMAL_CONDITION = row["PK_ID_ABNORMAL_CONDITION"] != DBNull.Value ? Convert.ToInt64(row["PK_ID_ABNORMAL_CONDITION"]) : (long?)null,
                    PK_ID_PLANT = row["PK_ID_PLANT"] != DBNull.Value ? Convert.ToInt64(row["PK_ID_PLANT"]) : 0,
                    IS_VHMS = row["IS_VHMS"] != DBNull.Value ? Convert.ToBoolean(row["IS_VHMS"]) : (bool?)null,
                    PK_ID_PROBLEM_SRC = row["PK_ID_PROBLEM_SRC"] != DBNull.Value ? Convert.ToInt64(row["PK_ID_PROBLEM_SRC"]) : 0
                };
                if (!string.IsNullOrWhiteSpace(condition.PHOTO_PATH))
                {
                    System.IO.FileInfo syncFile = new System.IO.FileInfo(condition.PHOTO_PATH);
                    if (syncFile != null && syncFile.Exists)
                    {
                        byte[] filebyteArr = System.IO.File.ReadAllBytes(syncFile.FullName);
                       
                        condition.PHOTO_PATH = Convert.ToBase64String(filebyteArr);
                    }
                    else
                    {
                        condition.PHOTO_PATH = "";
                    }
                }

                specConditions.Add(condition);
            }

            
            op.SpecConditions = specConditions;

            op.returnValue = 1;
            op.returnMessage = "Success";
            return 1;
        }
    }
}
