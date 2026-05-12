using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ExportSpecCheckItemMaster;
using System.Collections.Generic;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace VDEM.Lib.BusinessLogic.ExportSpecCheckItemMaster
{
    public class PutCopyDataSpecitemBL : BusinessLogicBC
    {
        public PutCopyDataSpecitemBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific area.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing area data</returns>
        public int PutCopyDataSpecitem(ref PutSpecCopyDataIP ip, ref PutSpecCopyDataOP op)
        {

            string defPkId = string.Join(",", ip.Pkids.ToArray());
            var escapedCheckItems = ip.CheckItems.Select(item => item.Replace("'", "''"));
            string checkitems = "'" + string.Join("','", escapedCheckItems) + "'";
            //string checkitems = "'" + string.Join("','", ip.CheckItems) + "'";
            string PlantCode = ip.Plantcode;
            string DivisionCode = ip.DivisionPkid;
            string ImageContent = "";

            List<TB_M_SPEC_CHECKLIST_MASTER> tmpInspSpecItem = new List<TB_M_SPEC_CHECKLIST_MASTER>();
            whereCondition = " Where SPEC_CHECK_ITEM_NAME IN ( " + checkitems + " ) AND PK_ID_MODEL_CODE = " + ip.Searchmodel+ " AND PK_ID_DIVISION= " + ip.DivisionPkid + " AND IS_ACTIVE = 1 ";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpInspSpecItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            ip.inspSpecItemMaster = tmpInspSpecItem;
            op.totalCount = tmpInspSpecItem.Count;

            List<TB_M_SPEC_CHECKLIST_MASTER> tmpDuplicateInspSpecItem = new List<TB_M_SPEC_CHECKLIST_MASTER>();
            whereCondition = " Where SPEC_CHECK_ITEM_NAME IN ( " + checkitems + " ) AND PK_ID_MODEL_CODE = " + ip.modelPkId + "AND PK_ID_DIVISION = " + ip.DivisionPkid + " AND IS_ACTIVE = 1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDuplicateInspSpecItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = 1;
                return rc;
            }
            op.duplicateCount = tmpDuplicateInspSpecItem.Count;


            List<string> duplicateIds = tmpDuplicateInspSpecItem.Select(x => x.SPEC_CHECK_ITEM_NAME).ToList();
            List<TB_M_SPEC_CHECKLIST_MASTER> UniquetmpInspSpecItem = tmpInspSpecItem.Where(x => !duplicateIds.Contains(x.SPEC_CHECK_ITEM_NAME)).ToList();
            op.uniqueCount = UniquetmpInspSpecItem.Count;
            if (op.uniqueCount == 0)
            {
                return rc;
            }
            string UniquePkid = string.Join(",", UniquetmpInspSpecItem.Select(x => x.PK_ID));

            List<TB_M_SPEC_CHECKLIST_MASTER> tmpInspSpecItem1 = new List<TB_M_SPEC_CHECKLIST_MASTER>();
            whereCondition = " Where PK_ID IN ( " + UniquePkid + " ) AND PK_ID_MODEL_CODE = " + ip.Searchmodel + "  AND PK_ID_INSPECTION_LINE=" + ip.Searchline + " AND IS_ACTIVE = 1 ";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpInspSpecItem1);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            ip.inspSpecItemMaster = tmpInspSpecItem1;

            List<TB_M_SPEC_CONDITION> tmpInspSpecCondition = new List<TB_M_SPEC_CONDITION>();
            whereCondition = " Where PK_ID_SPEC_CHECKITEM IN ( " + UniquePkid + " ) AND IS_ACTIVE = 1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpInspSpecCondition);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            ip.specConditionMaster = tmpInspSpecCondition;

            
            List<TB_M_PROCESS_SPEC_CONDITION_MAP> tmpInspSpecDefectFeedback = new List<TB_M_PROCESS_SPEC_CONDITION_MAP>();
            whereCondition = " Where PK_ID_SPEC_CHECK_ITEM IN ( " + UniquePkid + " ) AND IS_ACTIVE = 1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpInspSpecDefectFeedback);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }



            string connectionString = ip.databaseCon;
            DBConnection dbConnection = new DBConnection(connectionString);
            Dictionary<decimal, decimal> pkIdMapping = new Dictionary<decimal, decimal>();
            DataTable insertedCheckItems = new DataTable();
            SqlConnection sqlConn = new SqlConnection(connectionString);
            insertedCheckItems.Columns.Add("Old_PK_ID", typeof(int));
            insertedCheckItems.Columns.Add("New_PK_ID", typeof(int));
            Dictionary<decimal, decimal> insertedSpecConditions = new Dictionary<decimal, decimal>();
            List<string> insertQueries = new List<string>();

            using (SqlCommand cmd = new SqlCommand(@"
               INSERT INTO TB_M_SPEC_CHECKLIST_MASTER (
                   PK_ID_DEPARTMENT, PK_ID_INSPECTION_LINE, PK_ID_MODEL_CODE, 
                   PK_ID_VEHICLE_AREA, PK_ID_INSPECTION_METHOD, PK_ID_INSPECTION_FREQUENCY, 
                   PK_ID_DEFECT_RANK, PK_ID_DEFECT_PRIORITY, PK_ID_DEFECT_RESPONSIBILITY, 
                   PK_ID_VEHICLE_ZONE, PK_ID_VEHICLE_SYSTEM, PK_ID_VEHICLE_FUNCTION,PK_ID_RE_INSPECTION_LOCATION, 
                   SPEC_CHECK_ITEM_NAME, CVIS_NO, MANUFACTURING_LINE, 
                   MANUFACTURING_PROCESS, MANUFACTURING_PROCESS_CATEGORY, 
                   TEBA, SOURCETYPE, IS_ACTIVE, CREATED_BY, CREATED_DATE, 
                   UPDATE_BY, UPDATE_DATE, PK_ID_PLANT, 
                   PK_ID_AREA_MAIN, JKK, WISNO, REMARKS, GALC_FLAG, GALC_STD_FIELD, 
                   GALC_IS_MULTIPLE, PART_SCAN_FLAG, PK_ID_SPEC_ELEMENT,PK_ID_DIVISION,PK_ID_MANUFACTURING_PROCESS_CATEGORY,IS_VHMS
               ) 
               OUTPUT INSERTED.PK_ID, INSERTED.SPEC_CHECK_ITEM_NAME
               VALUES (
                   @PK_ID_DEPARTMENT, @PK_ID_INSPECTION_LINE, @PK_ID_MODEL_CODE, 
                   @PK_ID_VEHICLE_AREA, @PK_ID_INSPECTION_METHOD, @PK_ID_INSPECTION_FREQUENCY, 
                   @PK_ID_DEFECT_RANK, @PK_ID_DEFECT_PRIORITY, @PK_ID_DEFECT_RESPONSIBILITY, 
                   @PK_ID_VEHICLE_ZONE, @PK_ID_VEHICLE_SYSTEM, @PK_ID_VEHICLE_FUNCTION,@PK_ID_RE_INSPECTION_LOCATION,
                   @SPEC_CHECK_ITEM_NAME, @CVIS_NO, @MANUFACTURING_LINE, 
                   @MANUFACTURING_PROCESS, @MANUFACTURING_PROCESS_CATEGORY, 
                   @TEBA, @SOURCETYPE, @IS_ACTIVE, @CREATED_BY, @CREATED_DATE, 
                   @UPDATE_BY, @UPDATE_DATE, @PK_ID_PLANT,
                   @PK_ID_AREA_MAIN, @JKK, @WISNO, @REMARKS, @GALC_FLAG, @GALC_STD_FIELD, 
                   @GALC_IS_MULTIPLE, @PART_SCAN_FLAG, @PK_ID_SPEC_ELEMENT,@PK_ID_DIVISION,@PK_ID_MANUFACTURING_PROCESS_CATEGORY,@IS_VHMS
               )", sqlConn))
                try
                {
                    {
                        sqlConn.Open();

                        foreach (var item in ip.inspSpecItemMaster)
                        {
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@PK_ID_DEPARTMENT", item.PK_ID_DEPARTMENT);
                            cmd.Parameters.AddWithValue("@PK_ID_INSPECTION_LINE", ip.inspectionLinePkId);
                            cmd.Parameters.AddWithValue("@PK_ID_MODEL_CODE", ip.modelPkId);
                            cmd.Parameters.AddWithValue("@PK_ID_VEHICLE_AREA", item.PK_ID_VEHICLE_AREA ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@PK_ID_INSPECTION_METHOD", item.PK_ID_INSPECTION_METHOD);
                            cmd.Parameters.AddWithValue("@PK_ID_INSPECTION_FREQUENCY", item.PK_ID_INSPECTION_FREQUENCY);
                            cmd.Parameters.AddWithValue("@PK_ID_DEFECT_RANK", item.PK_ID_DEFECT_RANK);
                            cmd.Parameters.AddWithValue("@PK_ID_DEFECT_PRIORITY", item.PK_ID_DEFECT_PRIORITY ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@PK_ID_DEFECT_RESPONSIBILITY", item.PK_ID_DEFECT_RESPONSIBILITY);
                            cmd.Parameters.AddWithValue("@PK_ID_VEHICLE_ZONE", item.PK_ID_VEHICLE_ZONE);
                            cmd.Parameters.AddWithValue("@PK_ID_VEHICLE_SYSTEM", item.PK_ID_VEHICLE_SYSTEM);
                            cmd.Parameters.AddWithValue("@PK_ID_VEHICLE_FUNCTION", item.PK_ID_VEHICLE_FUNCTION);
                            cmd.Parameters.AddWithValue("@PK_ID_RE_INSPECTION_LOCATION", item.PK_ID_RE_INSPECTION_LOCATION);
                            cmd.Parameters.AddWithValue("@SPEC_CHECK_ITEM_NAME", item.SPEC_CHECK_ITEM_NAME);
                            cmd.Parameters.AddWithValue("@CVIS_NO", item.CVIS_NO);
                            cmd.Parameters.AddWithValue("@MANUFACTURING_LINE", item.MANUFACTURING_LINE);
                            cmd.Parameters.AddWithValue("@MANUFACTURING_PROCESS", item.MANUFACTURING_PROCESS);
                            cmd.Parameters.AddWithValue("@MANUFACTURING_PROCESS_CATEGORY", item.MANUFACTURING_PROCESS_CATEGORY);
                            cmd.Parameters.AddWithValue("@TEBA", item.TEBA);
                            cmd.Parameters.AddWithValue("@SOURCETYPE", item.SOURCETYPE);
                            cmd.Parameters.AddWithValue("@IS_ACTIVE", true);
                            cmd.Parameters.AddWithValue("@CREATED_BY", ip.updateBy);
                            cmd.Parameters.AddWithValue("@CREATED_DATE", DateTime.Now);
                            cmd.Parameters.AddWithValue("@UPDATE_BY", ip.updateBy);
                            cmd.Parameters.AddWithValue("@UPDATE_DATE", DateTime.Now);
                            cmd.Parameters.AddWithValue("@PK_ID_PLANT", item.PK_ID_PLANT);
                            //cmd.Parameters.AddWithValue("@PK_ID_MANUFACTURING_PROCESS_CATEGORY", item.PK_ID_MANUFACTURING_PROCESS_CATEGORY ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@PK_ID_AREA_MAIN", item.PK_ID_AREA_MAIN ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@JKK", item.JKK ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@WISNO", item.WISNO ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@REMARKS", item.REMARKS ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@GALC_FLAG", item.GALC_FLAG);
                            cmd.Parameters.AddWithValue("@GALC_STD_FIELD", item.GALC_STD_FIELD ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@GALC_IS_MULTIPLE", item.GALC_IS_MULTIPLE);
                            cmd.Parameters.AddWithValue("@PART_SCAN_FLAG", item.PART_SCAN_FLAG);
                            cmd.Parameters.AddWithValue("@PK_ID_SPEC_ELEMENT", item.PK_ID_SPEC_ELEMENT ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@PK_ID_DIVISION", item.PK_ID_DIVISION);
                            cmd.Parameters.AddWithValue("@PK_ID_MANUFACTURING_PROCESS_CATEGORY", item.PK_ID_MANUFACTURING_PROCESS_CATEGORY);
                            cmd.Parameters.AddWithValue("@IS_VHMS", item.IS_VHMS);
                            decimal newPkId = Convert.ToDecimal(cmd.ExecuteScalar());
                            pkIdMapping.Add(Convert.ToDecimal(item.PK_ID), newPkId);

                            string insertQuery = $@"INSERT INTO TB_M_SPEC_CHECKLIST_MASTER (PK_ID, SPEC_CHECK_ITEM_NAME, IS_ACTIVE, GALC_FLAG, GALC_STD_FIELD, GALC_IS_MULTIPLE, PART_SCAN_FLAG,PK_ID_DIVISION) VALUES ({newPkId}, '{item.SPEC_CHECK_ITEM_NAME.Replace("'", "''")}', 1, {(item.GALC_FLAG ? 1 : 0)}, '{item.GALC_STD_FIELD ?? ""}',{(item.GALC_IS_MULTIPLE ? 1 : 0)}, {(item.PART_SCAN_FLAG ? 1 : 0)},{item.PK_ID_DIVISION}); ";

                            insertQueries.Add(insertQuery);

                            using (SqlCommand syncCmd = new SqlCommand(@"
                              INSERT INTO TB_M_PROCESS_MASTER_SYNC ( QUERY_STRING, TABLE_NAME, ID, IMAGE_CONTENT, FILE_PATH, PLANT_CD, GROUP_ID ,PK_ID_DIVISION) 
                              VALUES ( @QUERY_STRING, @TABLE_NAME, @ID, @IMAGE_CONTENT, @FILE_PATH, @PLANT_CD, @GROUP_ID,@PK_ID_DIVISION)", sqlConn))
                            {
                                syncCmd.Parameters.AddWithValue("@QUERY_STRING", insertQuery);
                                syncCmd.Parameters.AddWithValue("@TABLE_NAME", "TB_M_SPEC_CHECKLIST_MASTER");
                                syncCmd.Parameters.AddWithValue("@ID", newPkId);
                                syncCmd.Parameters.AddWithValue("@IMAGE_CONTENT", string.Empty);
                                syncCmd.Parameters.AddWithValue("@FILE_PATH", string.Empty);
                                syncCmd.Parameters.AddWithValue("@PLANT_CD", PlantCode);
                                syncCmd.Parameters.AddWithValue("@GROUP_ID", string.Empty);
                                syncCmd.Parameters.AddWithValue("@PK_ID_DIVISION", DivisionCode);
                                syncCmd.ExecuteNonQuery();
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    op.returnValue = -2;
                    op.returnMessage = ex.Message;
                    return rc;
                }
            using (SqlCommand command = new SqlCommand(@"
                 INSERT INTO TB_M_SPEC_CONDITION (
                     PK_ID_SPEC_CHECKITEM, SPEC_CONDITION, PHOTO_PATH, ADDED_SOURCE_TYPE, IS_ACTIVE, 
                     CREATED_BY, CREATED_DATE, UPDATE_BY, UPDATE_DATE, PK_ID_DEFECT_CATEGORY, 
                     DISPLAY_SEQUENCE, STANDARD_CONDITION, STD_CONDITION_RANGE, AB_CONDITION, 
                     STD_COND_RANGE_1, STD_COND_RANGE_2, CONDITION, COND_1,PK_ID_ABNORMAL_CONDITION,PK_ID_PLANT,IS_VHMS,PK_ID_PROBLEM_SRC
                 ) 
                 OUTPUT INSERTED.PK_ID
                 VALUES (
                     @New_PK_ID, @SPEC_CONDITION, @PHOTO_PATH, @ADDED_SOURCE_TYPE, @IS_ACTIVE, 
                     @CREATED_BY, @CREATED_DATE, @UPDATE_BY, @UPDATE_DATE, @PK_ID_DEFECT_CATEGORY, 
                     @DISPLAY_SEQUENCE, @STANDARD_CONDITION, @STD_CONDITION_RANGE, @AB_CONDITION, 
                     @STD_COND_RANGE_1, @STD_COND_RANGE_2, @CONDITION, @COND_1,@PK_ID_ABNORMAL_CONDITION,@PK_ID_PLANT,@IS_VHMS,@PK_ID_PROBLEM_SRC
                 )", sqlConn))
                try
                {
                    {
                        foreach (var kvp in pkIdMapping)
                        {
                            decimal oldPkId = kvp.Key;
                            decimal newPkId = kvp.Value;

                            List<TB_M_SPEC_CONDITION> conditions = tmpInspSpecCondition.Where(condition => condition.PK_ID_SPEC_CHECKITEM == oldPkId).ToList();

                            foreach (var condition in conditions)
                            {
                                command.Parameters.Clear();
                                command.Parameters.AddWithValue("@New_PK_ID", newPkId);
                                command.Parameters.AddWithValue("@SPEC_CONDITION", condition.SPEC_CONDITION ?? string.Empty);
                                if (ip.CopyPhoto)
                                {
                                    command.Parameters.AddWithValue("@PHOTO_PATH", condition.PHOTO_PATH ?? string.Empty);
                                }
                                else
                                {
                                    command.Parameters.AddWithValue("@PHOTO_PATH", string.Empty);
                                }
                                command.Parameters.AddWithValue("@ADDED_SOURCE_TYPE", condition.ADDED_SOURCE_TYPE ?? string.Empty);
                                command.Parameters.AddWithValue("@IS_ACTIVE", true);
                                command.Parameters.AddWithValue("@CREATED_BY", ip.updateBy);
                                command.Parameters.AddWithValue("@CREATED_DATE", DateTime.Now);
                                command.Parameters.AddWithValue("@UPDATE_BY", condition.UPDATE_BY ?? string.Empty);
                                command.Parameters.AddWithValue("@UPDATE_DATE", condition.UPDATE_DATE ?? (object)DBNull.Value);
                                command.Parameters.AddWithValue("@PK_ID_DEFECT_CATEGORY", condition.PK_ID_DEFECT_CATEGORY ?? (object)DBNull.Value);
                                command.Parameters.AddWithValue("@DISPLAY_SEQUENCE", condition.DISPLAY_SEQUENCE != null ? condition.DISPLAY_SEQUENCE : 0);
                                command.Parameters.AddWithValue("@STANDARD_CONDITION", condition.STANDARD_CONDITION ?? string.Empty);
                                command.Parameters.AddWithValue("@STD_CONDITION_RANGE", condition.STD_CONDITION_RANGE ?? string.Empty);
                                command.Parameters.AddWithValue("@AB_CONDITION", condition.AB_CONDITION ?? string.Empty);
                                command.Parameters.AddWithValue("@STD_COND_RANGE_1", condition.STD_COND_RANGE_1 ?? string.Empty);
                                command.Parameters.AddWithValue("@STD_COND_RANGE_2", condition.STD_COND_RANGE_2 ?? string.Empty);
                                command.Parameters.AddWithValue("@CONDITION", condition.CONDITION ?? string.Empty);
                                command.Parameters.AddWithValue("@COND_1", condition.COND_1 ?? string.Empty);
                                command.Parameters.AddWithValue("@PK_ID_PLANT", condition.PK_ID_PLANT);
                                command.Parameters.AddWithValue("@PK_ID_ABNORMAL_CONDITION", condition.PK_ID_ABNORMAL_CONDITION ?? (object)DBNull.Value);
                                command.Parameters.AddWithValue("@IS_VHMS", condition.IS_VHMS ?? false);
                                command.Parameters.AddWithValue("@PK_ID_PROBLEM_SRC", condition.PK_ID_PROBLEM_SRC) ;
                                decimal insertedPkId = Convert.ToDecimal(command.ExecuteScalar());
                                insertedSpecConditions.Add(insertedPkId,0);


                                    string fullPath = condition.PHOTO_PATH;
                                    string extractedPath = condition.PHOTO_PATH;
                                if (ip.CopyPhoto)
                                {
                                    if (!string.IsNullOrEmpty(fullPath))
                                    {
                                        int firstIndex = fullPath.IndexOf("VDEM", StringComparison.OrdinalIgnoreCase);

                                        if (firstIndex != -1)
                                        {
                                            int nextSlashIndex = fullPath.IndexOf('\\', firstIndex);
                                            int secondIndex = fullPath.IndexOf("VDEM", nextSlashIndex, StringComparison.OrdinalIgnoreCase);

                                            if (secondIndex != -1)
                                            {
                                                extractedPath = fullPath.Substring(secondIndex);
                                            }
                                            else
                                            {
                                                extractedPath = fullPath.Substring(firstIndex);
                                            }
                                        }
                                    }
                                }
                                decimal displaySequenceValue = condition.DISPLAY_SEQUENCE != null ? (decimal)condition.DISPLAY_SEQUENCE : 0;
                                string photoPathValue = ip.CopyPhoto && !string.IsNullOrWhiteSpace(extractedPath)? "\\" + extractedPath.Replace("'", "''"): "";
                                string specCondition = (condition.SPEC_CONDITION ?? "").Replace("'", "''");
                                string insertQuerys =
                                    $@"INSERT INTO TB_M_SPEC_CONDITION (PK_ID, PK_ID_SPEC_CHECKITEM, SPEC_CONDITION, PHOTO_PATH, IS_ACTIVE, DISPLAY_SEQUENCE, STANDARD_CONDITION, STD_CONDITION_RANGE,STD_COND_RANGE_1,STD_COND_RANGE_2,CONDITION,COND_1) VALUES ({insertedPkId}, {newPkId}, '{specCondition}','{photoPathValue}', 1,{displaySequenceValue},'{condition.STANDARD_CONDITION}','{condition.STD_CONDITION_RANGE}','{condition.STD_COND_RANGE_1}','{condition.STD_COND_RANGE_2}','{condition.CONDITION}','{condition.COND_1}')";
                                insertQueries.Add(insertQuerys);

                                //if (!string.IsNullOrWhiteSpace(photoPathValue) && ip.CopyPhoto)
                                //{
                                //    System.IO.FileInfo syncFile = new System.IO.FileInfo(condition.PHOTO_PATH);

                                //    if (syncFile.Exists)
                                //    {
                                //        byte[] filebyteArr = System.IO.File.ReadAllBytes(condition.PHOTO_PATH);
                                //        ImageContent = Convert.ToBase64String(filebyteArr);
                                //    }
                                //}
                                //else
                                //{
                                //    ImageContent = string.Empty;
                                //}

                                using (SqlCommand syncCmd = new SqlCommand(
                              @"INSERT INTO TB_M_PROCESS_MASTER_SYNC ( QUERY_STRING, TABLE_NAME, ID, IMAGE_CONTENT, FILE_PATH, PLANT_CD, GROUP_ID, PK_ID_DIVISION ) 
                              VALUES ( @QUERY_STRING, @TABLE_NAME, @ID, @IMAGE_CONTENT, @FILE_PATH, @PLANT_CD, @GROUP_ID, @PK_ID_DIVISION )", sqlConn))
                                {
                                    syncCmd.Parameters.AddWithValue("@QUERY_STRING", insertQuerys);
                                    syncCmd.Parameters.AddWithValue("@TABLE_NAME", "TB_M_SPEC_CONDITION");
                                    syncCmd.Parameters.AddWithValue("@ID", insertedPkId);
                                    //if (ip.CopyPhoto && !string.IsNullOrWhiteSpace(photoPathValue))
                                    //{
                                    //    syncCmd.Parameters.AddWithValue("@IMAGE_CONTENT", ImageContent ?? string.Empty);
                                    //    syncCmd.Parameters.AddWithValue("@FILE_PATH", extractedPath ?? string.Empty);
                                    //}
                                    //else
                                    //{
                                        syncCmd.Parameters.AddWithValue("@IMAGE_CONTENT", string.Empty);
                                        syncCmd.Parameters.AddWithValue("@FILE_PATH", string.Empty);
                                    //}
                                    syncCmd.Parameters.AddWithValue("@PLANT_CD", PlantCode);
                                    syncCmd.Parameters.AddWithValue("@GROUP_ID", string.Empty);
                                    syncCmd.Parameters.AddWithValue("@PK_ID_DIVISION", DivisionCode);
                                    syncCmd.ExecuteNonQuery();
                                }

                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    op.returnValue = -2;
                    op.returnMessage = ex.Message;
                    return rc;
                }


            if (insertedSpecConditions.Count > 0)
            {
                string exportedConditions = string.Join(",", insertedSpecConditions.Keys);

                List<TB_M_SPEC_CONDITION> tmpExportedSpecCondition = new List<TB_M_SPEC_CONDITION>();
                whereCondition = " Where PK_ID IN ( " + exportedConditions + " ) AND IS_ACTIVE = 1";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpExportedSpecCondition);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                using (SqlCommand feedbkcmd = new SqlCommand(@"
                          INSERT INTO TB_M_PROCESS_SPEC_CONDITION_MAP (
                              PK_ID_PLANT,PK_ID_DIVISION,PK_ID_DEPT,PK_ID_LINE,PK_ID_PROCESS,PK_ID_SPEC_CHECK_ITEM,PK_ID_SPEC_CONDITION,
                                SPEC_CHECK_ITEM_SEQUENCE,IS_MAPPED,IS_ACTIVE,IS_PROBLEM_SOURCE
                               ,IS_SHOP_QG,CREATED_BY,CREATED_DATE,UPDATE_BY,UPDATE_DATE
                          ) 
                            OUTPUT INSERTED.PK_ID
                          VALUES (
                                @PK_ID_PLANT,@PK_ID_DIVISION,@PK_ID_DEPT,@PK_ID_LINE,@PK_ID_PROCESS,@PK_ID_SPEC_CHECK_ITEM,@PK_ID_SPEC_CONDITION,
                                @SPEC_CHECK_ITEM_SEQUENCE,@IS_MAPPED,@IS_ACTIVE,@IS_PROBLEM_SOURCE,
                                @IS_SHOP_QG,@CREATED_BY,@CREATED_DATE,@UPDATE_BY,@UPDATE_DATE                              
                          )", sqlConn))
                    try
                    {
                        foreach (var kvp in pkIdMapping)
                        {
                            decimal oldPkId = kvp.Key;
                            decimal newPkId = kvp.Value;
                            List<TB_M_PROCESS_SPEC_CONDITION_MAP> defectFeedbacks = tmpInspSpecDefectFeedback.Where(condition => condition.PK_ID_SPEC_CHECK_ITEM == oldPkId).ToList();

                            List<TB_M_SPEC_CONDITION> SpecOldCon = tmpInspSpecCondition.Where(condition => condition.PK_ID_SPEC_CHECKITEM == oldPkId).ToList();
                            List<TB_M_SPEC_CONDITION> SpecNewCon = tmpExportedSpecCondition.Where(condition => condition.PK_ID_SPEC_CHECKITEM == newPkId).ToList();

                            foreach (var feedback in defectFeedbacks)
                            {
                                //Find new spec condition
                                String oldCondition = SpecOldCon.Find((x) => x.PK_ID == feedback.PK_ID_SPEC_CONDITION).SPEC_CONDITION;
                                decimal newConditionPKid = SpecNewCon.Find((x) => x.SPEC_CONDITION == oldCondition).PK_ID;

                                feedbkcmd.Parameters.Clear();
                                feedbkcmd.Parameters.AddWithValue("@PK_ID_PLANT", feedback.PK_ID_PLANT);
                                feedbkcmd.Parameters.AddWithValue("@PK_ID_DIVISION", feedback.PK_ID_DIVISION);
                                feedbkcmd.Parameters.AddWithValue("@PK_ID_DEPT", feedback.PK_ID_DEPT);
                                feedbkcmd.Parameters.AddWithValue("@PK_ID_LINE", feedback.PK_ID_LINE);
                                feedbkcmd.Parameters.AddWithValue("@PK_ID_PROCESS", feedback.PK_ID_PROCESS);
                                feedbkcmd.Parameters.AddWithValue("@PK_ID_SPEC_CHECK_ITEM", newPkId);
                                feedbkcmd.Parameters.AddWithValue("@PK_ID_SPEC_CONDITION", newConditionPKid);
                                feedbkcmd.Parameters.AddWithValue("@SPEC_CHECK_ITEM_SEQUENCE", feedback.SPEC_CHECK_ITEM_SEQUENCE);
                                feedbkcmd.Parameters.AddWithValue("@IS_MAPPED", feedback.IS_MAPPED);
                                feedbkcmd.Parameters.AddWithValue("@IS_ACTIVE", 1);
                                feedbkcmd.Parameters.AddWithValue("@IS_PROBLEM_SOURCE", feedback.IS_PROBLEM_SOURCE);
                                feedbkcmd.Parameters.AddWithValue("@IS_SHOP_QG", feedback.IS_SHOP_QG);
                                feedbkcmd.Parameters.AddWithValue("@CREATED_BY", ip.updateBy);
                                feedbkcmd.Parameters.AddWithValue("@CREATED_DATE", DateTime.Now);
                                feedbkcmd.Parameters.AddWithValue("@UPDATE_BY", ip.updateBy);
                                feedbkcmd.Parameters.AddWithValue("@UPDATE_DATE", DateTime.Now);
                                feedbkcmd.ExecuteNonQuery();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        op.returnValue = -2;
                        op.returnMessage = ex.Message;
                        return rc;
                    }
            }
            op.returnValue = rc;
            return rc;
        }

        public int PutDuplicateCopyData(ref PutSpecCopyDataIP ip, ref PutSpecCopyDataOP op)
        {
            string defPkId = string.Join(",", ip.Pkids.ToArray());
            var escapedCheckItems = ip.CheckItems.Select(item => item.Replace("'", "''"));
            string checkitems = "'" + string.Join("','", escapedCheckItems) + "'";
            //string checkitems = "'" + string.Join("','", ip.CheckItems) + "'";
            List<TB_M_SPEC_CHECKLIST_MASTER> tmpInspCheckItem1 = new List<TB_M_SPEC_CHECKLIST_MASTER>();
            whereCondition = " Where SPEC_CHECK_ITEM_NAME IN ( " + checkitems + " ) AND PK_ID_MODEL_CODE = " + ip.modelPkId  + " AND PK_ID_DIVISION= " + ip.DivisionPkid + " AND IS_ACTIVE = 1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpInspCheckItem1);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.returnValue = rc;
            return rc;
        }
    }
}
