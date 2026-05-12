using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ExportInspCheckItemMaster;
using System.Collections.Generic;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using DocumentFormat.OpenXml.Presentation;
using System.Text;

namespace VDEM.Lib.BusinessLogic.ExportInspCheckItemMaster
{
    public class PutCopyDataCheckitemBL : BusinessLogicBC
    {
        public PutCopyDataCheckitemBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific area.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing area data</returns>
        public int PutCopyDataCheckitem(ref PutCopyDataIP ip, ref PutCopyDataOP op)
        {

            string defPkId = string.Join(",", ip.Pkids.ToArray());
            var escapedCheckItems = ip.CheckItems.Select(item => item.Replace("'", "''"));
            string checkitems = "'" + string.Join("','", escapedCheckItems) + "'";
           // string checkitems = "'" + string.Join("','", ip.CheckItems) + "'";
            string PlantCode = ip.Plantcode;
            string DivisionCode = ip.DivisionPkid;
            List<TB_M_INSP_CHECKITEM> tmpInspCheckItem = new List<TB_M_INSP_CHECKITEM>();
            whereCondition = " Where VEHICLE_INSPECTION_CHECK_ITEM IN ( " + checkitems + " ) AND PK_ID_MODEL_CODE = " + ip.Searchmodel  + " AND PK_ID_DIVISION= " + ip.DivisionPkid + " AND IS_ACTIVE = 1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpInspCheckItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            ip.inspCheckItemMaster = tmpInspCheckItem;
            op.totalCount = tmpInspCheckItem.Count;

            var escapedCheckItems1 = ip.CheckItems.Select(item => item.Replace("'", "''")).ToList();
            var conditions = new StringBuilder();
            for (int i = 0; i < ip.CheckItems.Count; i++)
            {
                if (i >= ip.Veharea.Count || i >= ip.Areamain.Count)
                    continue;

                var checkItem = escapedCheckItems1[i];
                var vehArea = ip.Veharea[i];
                var areaMain = ip.Areamain[i];

                conditions.Append("(");
                conditions.Append($"VEHICLE_INSPECTION_CHECK_ITEM = '{checkItem}' ");
                conditions.Append($"AND PK_ID_VEHICLE_AREA = {vehArea} ");
                conditions.Append($"AND PK_ID_AREA_MAIN = {areaMain}");
                conditions.Append(") OR ");
            }

            if (conditions.Length >= 4)
                conditions.Length -= 4;
            List<TB_M_INSP_CHECKITEM> tmpInspDupCheckItem = new List<TB_M_INSP_CHECKITEM>();
            whereCondition = " WHERE (" + conditions.ToString() + ") " + $"AND PK_ID_MODEL_CODE = {ip.modelPkId} " + $"AND PK_ID_DIVISION = {ip.DivisionPkid} " + "AND IS_ACTIVE = 1";
            //whereCondition = " Where VEHICLE_INSPECTION_CHECK_ITEM IN ( " + checkitems + " ) AND PK_ID_MODEL_CODE = " + ip.modelPkId + " AND PK_ID_DIVISION= " + ip.DivisionPkid + " AND IS_ACTIVE = 1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpInspDupCheckItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = 1;
                return rc;
            }
            op.duplicateCount = tmpInspDupCheckItem.Count;

            List<string> duplicateIds = tmpInspDupCheckItem.Select(x => x.VEHICLE_INSPECTION_CHECK_ITEM).ToList();
            List<TB_M_INSP_CHECKITEM> UniquetmpInspCheckItem = tmpInspCheckItem.Where(x => !duplicateIds.Contains(x.VEHICLE_INSPECTION_CHECK_ITEM)).ToList();
            op.uniqueCount = UniquetmpInspCheckItem.Count;
            if (op.uniqueCount == 0)
            {
                return rc;
            }
            string UniquePkid = string.Join(",", UniquetmpInspCheckItem.Select(x => x.PK_ID));

            List<TB_M_INSP_CHECKITEM> tmpInspCheckItem1 = new List<TB_M_INSP_CHECKITEM>();
            whereCondition = " Where PK_ID IN ( " + UniquePkid + " ) AND PK_ID_MODEL_CODE = " + ip.Searchmodel + " AND PK_ID_INSPECTION_LINE=" + ip.Searchline + " AND IS_ACTIVE = 1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpInspCheckItem1);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            ip.inspCheckItemMaster = tmpInspCheckItem1;

            List<TB_M_CHKITEM_GR_ABNORML_CON_MAP> tmpInspCheckMap = new List<TB_M_CHKITEM_GR_ABNORML_CON_MAP>();
            whereCondition = " Where PK_ID_INSP_CHEKITEM IN ( " + UniquePkid + " ) AND IS_ACTIVE = 1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpInspCheckMap);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            ip.checkItemConMap = tmpInspCheckMap;


            List<TB_M_PROCESS_AB_COND_MAP> tmpInspCheckDefectFeedback = new List<TB_M_PROCESS_AB_COND_MAP>();
            whereCondition = " Where PK_ID_CHECK_ITEM IN ( " + UniquePkid + " ) AND IS_ACTIVE = 1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpInspCheckDefectFeedback);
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
            List<decimal> newPkIds = new List<decimal>();
            List<string> insertQueries = new List<string>();
            string ImageContent = "";

            using (SqlCommand cmd = new SqlCommand(@"
                INSERT INTO TB_M_INSP_CHECKITEM (
                    PK_ID_DEPARTMENT, PK_ID_INSPECTION_LINE, PK_ID_MODEL_CODE, 
                    PK_ID_VEHICLE_AREA, PK_ID_INSPECTION_METHOD, PK_ID_INSPECTION_FREQUENCY, 
                    PK_ID_DEFECT_RANK, PK_ID_DEFECT_PRIORITY, PK_ID_DEFECT_RESPONSIBILITY, 
                    PK_ID_VEHICLE_ZONE, PK_ID_VEHICLE_SYSTEM, PK_ID_VEHICLE_FUNCTION, PK_ID_RE_INSPECTION_LOCATION, 
                    VEHICLE_INSPECTION_CHECK_ITEM, CVIS_NO, PHOTO_PATH, 
                    MANUFACTURING_LINE, MANUFACTURING_PROCESS, MANUFACTURING_PROCESS_CATEGORY, 
                    TEBA, SOURCETYPE, IS_ACTIVE, CREATED_BY, CREATED_DATE, 
                    UPDATE_BY, UPDATE_DATE, PK_ID_PLANT,
                    PK_ID_AREA_MAIN, JKK, WISNO, REMARKS, IS_PHOTOGRID,PK_ID_DIVISION, PK_ID_MANUFACTURING_PROCESS_CATEGORY
                ) 
                OUTPUT INSERTED.PK_ID, INSERTED.VEHICLE_INSPECTION_CHECK_ITEM
                VALUES (
                    @PK_ID_DEPARTMENT, @PK_ID_INSPECTION_LINE, @PK_ID_MODEL_CODE, 
                    @PK_ID_VEHICLE_AREA, @PK_ID_INSPECTION_METHOD, @PK_ID_INSPECTION_FREQUENCY, 
                    @PK_ID_DEFECT_RANK, @PK_ID_DEFECT_PRIORITY, @PK_ID_DEFECT_RESPONSIBILITY, 
                    @PK_ID_VEHICLE_ZONE, @PK_ID_VEHICLE_SYSTEM, @PK_ID_VEHICLE_FUNCTION, @PK_ID_RE_INSPECTION_LOCATION, 
                    @VEHICLE_INSPECTION_CHECK_ITEM, @CVIS_NO, @PHOTO_PATH, 
                    @MANUFACTURING_LINE, @MANUFACTURING_PROCESS, @MANUFACTURING_PROCESS_CATEGORY, 
                    @TEBA, @SOURCETYPE, @IS_ACTIVE, @CREATED_BY, @CREATED_DATE, 
                    @UPDATE_BY, @UPDATE_DATE, @PK_ID_PLANT,
                    @PK_ID_AREA_MAIN, @JKK, @WISNO, @REMARKS, @IS_PHOTOGRID,@PK_ID_DIVISION, @PK_ID_MANUFACTURING_PROCESS_CATEGORY
                )", sqlConn))
            {
                try
                {
                    sqlConn.Open();

                    foreach (var item in ip.inspCheckItemMaster)
                    {
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@PK_ID_DEPARTMENT", item.PK_ID_DEPARTMENT);
                        cmd.Parameters.AddWithValue("@PK_ID_INSPECTION_LINE", ip.inspectionLinePkId);
                        cmd.Parameters.AddWithValue("@PK_ID_MODEL_CODE", ip.modelPkId);
                        cmd.Parameters.AddWithValue("@PK_ID_VEHICLE_AREA", item.PK_ID_VEHICLE_AREA);
                        cmd.Parameters.AddWithValue("@PK_ID_INSPECTION_METHOD", item.PK_ID_INSPECTION_METHOD);
                        cmd.Parameters.AddWithValue("@PK_ID_INSPECTION_FREQUENCY", item.PK_ID_INSPECTION_FREQUENCY);
                        cmd.Parameters.AddWithValue("@PK_ID_DEFECT_RANK", item.PK_ID_DEFECT_RANK);
                        cmd.Parameters.AddWithValue("@PK_ID_DEFECT_PRIORITY", item.PK_ID_DEFECT_PRIORITY);
                        cmd.Parameters.AddWithValue("@PK_ID_DEFECT_RESPONSIBILITY", item.PK_ID_DEFECT_RESPONSIBILITY);
                        cmd.Parameters.AddWithValue("@PK_ID_VEHICLE_ZONE", item.PK_ID_VEHICLE_ZONE);
                        cmd.Parameters.AddWithValue("@PK_ID_VEHICLE_SYSTEM", item.PK_ID_VEHICLE_SYSTEM);
                        cmd.Parameters.AddWithValue("@PK_ID_VEHICLE_FUNCTION", item.PK_ID_VEHICLE_FUNCTION);
                        cmd.Parameters.AddWithValue("@PK_ID_RE_INSPECTION_LOCATION", item.PK_ID_RE_INSPECTION_LOCATION);
                        cmd.Parameters.AddWithValue("@VEHICLE_INSPECTION_CHECK_ITEM", item.VEHICLE_INSPECTION_CHECK_ITEM);
                        cmd.Parameters.AddWithValue("@CVIS_NO", item.CVIS_NO);
                        if (ip.CopyPhoto)
                        {
                            cmd.Parameters.AddWithValue("@PHOTO_PATH", item.PHOTO_PATH ?? string.Empty);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@PHOTO_PATH",string.Empty);
                        }                        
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
                        cmd.Parameters.AddWithValue("@PK_ID_PLANT", item.PK_ID_PLANT ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@PK_ID_AREA_MAIN", item.PK_ID_AREA_MAIN ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@JKK", item.JKK ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@WISNO", item.WISNO ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@REMARKS", item.REMARKS ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@IS_PHOTOGRID", item.IS_PHOTOGRID);
                        cmd.Parameters.AddWithValue("@PK_ID_DIVISION", item.PK_ID_DIVISION);
                        cmd.Parameters.AddWithValue("@PK_ID_MANUFACTURING_PROCESS_CATEGORY", item.PK_ID_MANUFACTURING_PROCESS_CATEGORY ?? (object)DBNull.Value);
                        decimal newPkId = Convert.ToDecimal(cmd.ExecuteScalar());
                        pkIdMapping.Add(Convert.ToDecimal(item.PK_ID), newPkId);
                        newPkIds.Add(newPkId);

                        string fullPath = item.PHOTO_PATH;
                        string extractedPath = item.PHOTO_PATH;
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
                        int isPhotogrid = Convert.ToInt16(item.IS_PHOTOGRID);
                        string photoPathValue = ip.CopyPhoto && !string.IsNullOrWhiteSpace(extractedPath) ? "\\" + extractedPath.Replace("'", "''") : "";
                        string insertQuery = $@"INSERT INTO TB_M_INSP_CHECKITEM (PK_ID, PK_ID_VEHICLE_AREA, PK_ID_DEFECT_PRIORITY, VEHICLE_INSPECTION_CHECK_ITEM, PHOTO_PATH, IS_ACTIVE,IS_PHOTOGRID,PK_ID_DIVISION) VALUES ({newPkId}, {item.PK_ID_VEHICLE_AREA}, {item.PK_ID_DEFECT_PRIORITY},'{item.VEHICLE_INSPECTION_CHECK_ITEM.Replace("'", "''")}','{photoPathValue}', 1,{isPhotogrid},{item.PK_ID_DIVISION});";

                        //if (!string.IsNullOrWhiteSpace(photoPathValue) && ip.CopyPhoto)
                        //{
                        //    System.IO.FileInfo syncFile = new System.IO.FileInfo(item.PHOTO_PATH);

                        //    if (syncFile.Exists)
                        //    {
                        //        byte[] filebyteArr = System.IO.File.ReadAllBytes(item.PHOTO_PATH);
                        //        ImageContent = Convert.ToBase64String(filebyteArr);
                        //    }
                        //}
                        insertQueries.Add(insertQuery);

                        using (SqlCommand syncCmd = new SqlCommand(@"
                          INSERT INTO TB_M_PROCESS_MASTER_SYNC (
                              QUERY_STRING, TABLE_NAME, ID, IMAGE_CONTENT, FILE_PATH, PLANT_CD, GROUP_ID,PK_ID_DIVISION
                          ) 
                          VALUES (
                              @QUERY_STRING, @TABLE_NAME, @ID, @IMAGE_CONTENT, @FILE_PATH, @PLANT_CD, @GROUP_ID,@PK_ID_DIVISION
                          )", sqlConn))
                        {
                            syncCmd.Parameters.AddWithValue("@QUERY_STRING", insertQuery);
                            syncCmd.Parameters.AddWithValue("@TABLE_NAME", "TB_M_INSP_CHECKITEM");
                            syncCmd.Parameters.AddWithValue("@ID", newPkId);
                            //if (ip.CopyPhoto && !string.IsNullOrWhiteSpace(photoPathValue)) {
                            //    syncCmd.Parameters.AddWithValue("@IMAGE_CONTENT",ImageContent ?? string.Empty);
                            //    syncCmd.Parameters.AddWithValue("@FILE_PATH", extractedPath ?? string.Empty);
                            //}
                            //else
                            //{
                            syncCmd.Parameters.AddWithValue("@IMAGE_CONTENT",  string.Empty);
                            syncCmd.Parameters.AddWithValue("@FILE_PATH", string.Empty);
                            //}
                            syncCmd.Parameters.AddWithValue("@PLANT_CD", PlantCode);
                            syncCmd.Parameters.AddWithValue("@GROUP_ID", string.Empty);
                            syncCmd.Parameters.AddWithValue("@PK_ID_DIVISION", DivisionCode);
                            syncCmd.ExecuteNonQuery();

                        }
                    }
                }
                catch (Exception ex)
                {
                    op.returnValue = -2;
                    op.returnMessage = ex.Message;
                }



                using (SqlCommand command = new SqlCommand(@"
                  INSERT INTO TB_M_CHKITEM_GR_ABNORML_CON_MAP (
                      PK_ID_INSP_CHEKITEM, PK_ID_ABNORMAL_GROUP, PK_ID_ABNORMAL_CONDITION,  
                      MIN_TOLERANCE_VALUE, MAX_TOLERANCE_VALUE, PK_ID_UOM, 
                      IS_QUANTIFY_STANDARD, SOURCETYPE, IS_ACTIVE, CREATED_BY, CREATED_DATE, 
                      UPDATE_BY, UPDATE_DATE, DISPLAY_SEQUENCE, PK_ID_INSPECTION_METHOD, 
                      PK_ID_DEFECT_RANK, PK_ID_DEFECT_RESPONSIBILITY, PK_ID_DEFECT_CATEGORY,PK_ID_PLANT,PK_ID_DIVISION,IS_VHMS,PK_ID_PROBLEM_SRC
                  ) 
                    OUTPUT INSERTED.PK_ID
                  VALUES (
                      @New_PK_ID, @PK_ID_ABNORMAL_GROUP, @PK_ID_ABNORMAL_CONDITION, 
                      @MIN_TOLERANCE_VALUE, @MAX_TOLERANCE_VALUE, @PK_ID_UOM, 
                      @IS_QUANTIFY_STANDARD, @SOURCETYPE, @IS_ACTIVE, @CREATED_BY, @CREATED_DATE, 
                      @UPDATE_BY, @UPDATE_DATE, @DISPLAY_SEQUENCE, @PK_ID_INSPECTION_METHOD, 
                      @PK_ID_DEFECT_RANK, @PK_ID_DEFECT_RESPONSIBILITY, @PK_ID_DEFECT_CATEGORY,@PK_ID_PLANT,@PK_ID_DIVISION,@IS_VHMS,@PK_ID_PROBLEM_SRC
                  )", sqlConn))
                {
                    try
                    {
                        foreach (var kvp in pkIdMapping)
                        {
                            decimal oldPkId = kvp.Key;
                            decimal newPkId = kvp.Value;

                            List<TB_M_CHKITEM_GR_ABNORML_CON_MAP> filteredConditions = tmpInspCheckMap.Where(condition => condition.PK_ID_INSP_CHEKITEM == oldPkId).ToList();

                            foreach (var condition in filteredConditions)
                            {
                                command.Parameters.Clear();
                                command.Parameters.AddWithValue("@New_PK_ID", newPkId);
                                command.Parameters.AddWithValue("@PK_ID_ABNORMAL_GROUP", condition.PK_ID_ABNORMAL_GROUP);
                                command.Parameters.AddWithValue("@PK_ID_ABNORMAL_CONDITION", condition.PK_ID_ABNORMAL_CONDITION);
                                command.Parameters.AddWithValue("@MIN_TOLERANCE_VALUE", condition.MIN_TOLERANCE_VALUE);
                                command.Parameters.AddWithValue("@MAX_TOLERANCE_VALUE", condition.MAX_TOLERANCE_VALUE);
                                command.Parameters.AddWithValue("@PK_ID_UOM", condition.PK_ID_UOM);
                                command.Parameters.AddWithValue("@IS_QUANTIFY_STANDARD", condition.IS_QUANTIFY_STANDARD.HasValue ? (condition.IS_QUANTIFY_STANDARD.Value ? 1 : 0) : 0);
                                command.Parameters.AddWithValue("@SOURCETYPE", condition.SOURCETYPE);
                                command.Parameters.AddWithValue("@IS_ACTIVE", true);
                                command.Parameters.AddWithValue("@CREATED_BY", ip.updateBy);
                                command.Parameters.AddWithValue("@CREATED_DATE", DateTime.Now);
                                command.Parameters.AddWithValue("@UPDATE_BY", condition.UPDATE_BY ?? (object)DBNull.Value);
                                command.Parameters.AddWithValue("@UPDATE_DATE", condition.UPDATE_DATE ?? (object)DBNull.Value);
                                command.Parameters.AddWithValue("@DISPLAY_SEQUENCE", condition.DISPLAY_SEQUENCE != null ? condition.DISPLAY_SEQUENCE : 0);
                                command.Parameters.AddWithValue("@PK_ID_INSPECTION_METHOD", condition.PK_ID_INSPECTION_METHOD ?? (object)DBNull.Value);
                                command.Parameters.AddWithValue("@PK_ID_DEFECT_RANK", condition.PK_ID_DEFECT_RANK ?? (object)DBNull.Value);
                                command.Parameters.AddWithValue("@PK_ID_DEFECT_RESPONSIBILITY", condition.PK_ID_DEFECT_RESPONSIBILITY ?? (object)DBNull.Value);
                                command.Parameters.AddWithValue("@PK_ID_DEFECT_CATEGORY", condition.PK_ID_DEFECT_CATEGORY ?? (object)DBNull.Value);
                                command.Parameters.AddWithValue("@PK_ID_PLANT", condition.PK_ID_PLANT );
                                command.Parameters.AddWithValue("@PK_ID_DIVISION", condition.PK_ID_DIVISION );
                                command.Parameters.AddWithValue("@IS_VHMS", condition.IS_VHMS);
                                command.Parameters.AddWithValue("@PK_ID_PROBLEM_SRC", condition.PK_ID_PROBLEM_SRC);
                                decimal insertedPkIds = Convert.ToDecimal(command.ExecuteScalar());
                                int isQuantifyStandardValue = condition.IS_QUANTIFY_STANDARD.HasValue ? (condition.IS_QUANTIFY_STANDARD.Value ? 1 : 0) : 0;
                                string insertQuery = $@"INSERT INTO TB_M_CHKITEM_GR_ABNORML_CON_MAP (PK_ID, PK_ID_INSP_CHEKITEM, PK_ID_ABNORMAL_GROUP, PK_ID_ABNORMAL_CONDITION,MIN_TOLERANCE_VALUE, MAX_TOLERANCE_VALUE, PK_ID_UOM, IS_QUANTIFY_STANDARD,IS_ACTIVE, DISPLAY_SEQUENCE,PK_ID_PLANT,PK_ID_DIVISION) VALUES ({insertedPkIds}, {newPkId}, {condition.PK_ID_ABNORMAL_GROUP}, {condition.PK_ID_ABNORMAL_CONDITION},{condition.MIN_TOLERANCE_VALUE}, {condition.MAX_TOLERANCE_VALUE},{condition.PK_ID_UOM}, {isQuantifyStandardValue},1, {condition.DISPLAY_SEQUENCE},{condition.PK_ID_PLANT},{condition.PK_ID_DIVISION});";
                                insertQueries.Add(insertQuery);

                                using (SqlCommand syncCmd = new SqlCommand(@"
                              INSERT INTO TB_M_PROCESS_MASTER_SYNC ( QUERY_STRING, TABLE_NAME, ID, IMAGE_CONTENT, FILE_PATH, PLANT_CD, GROUP_ID,PK_ID_DIVISION ) 
                              VALUES ( @QUERY_STRING, @TABLE_NAME, @ID, @IMAGE_CONTENT, @FILE_PATH, @PLANT_CD, @GROUP_ID,@PK_ID_DIVISION)", sqlConn))
                                {
                                    syncCmd.Parameters.AddWithValue("@QUERY_STRING", insertQuery);
                                    syncCmd.Parameters.AddWithValue("@TABLE_NAME", "TB_M_CHKITEM_GR_ABNORML_CON_MAP");
                                    syncCmd.Parameters.AddWithValue("@ID", insertedPkIds);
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
                    }

                    if (newPkIds.Count > 0 && ip.CopyPhoto)
                    {
                        string NewIds = string.Join(",", newPkIds);
                        List<TB_M_INSP_CHECKITEM> tmpCheckPhotoGrid = new List<TB_M_INSP_CHECKITEM>();
                        whereCondition = " Where PK_ID IN ( " + NewIds + " ) AND IS_PHOTOGRID = 1";
                        rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCheckPhotoGrid);
                        if (rc < 0)
                        {
                            log.Error("Error: " + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }

                        string isPhotoGridIds = string.Join(",", tmpCheckPhotoGrid.Select(x => x.PK_ID));

                        List<TB_M_INSP_CHECKITEM_PHOTOGRID> tmpInspCheckItemPhotoGrid = new List<TB_M_INSP_CHECKITEM_PHOTOGRID>();
                        whereCondition = " Where PK_ID_CHECKITEM IN ( " + UniquePkid + " ) AND IS_ACTIVE = 1";
                        rc = dbc.Select(ref errorMessage, whereCondition, ref tmpInspCheckItemPhotoGrid);
                        if (rc < 0)
                        {
                            log.Error("Error: " + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }


                        using (SqlCommand commands = new SqlCommand(@"
                          INSERT INTO TB_M_INSP_CHECKITEM_PHOTOGRID (
                              PK_ID_CHECKITEM, PK_ID_ZONE, ROW_SEQUENCE, ROW_RATIO, IS_ACTIVE, 
                              CREATED_BY, CREATED_DATE, UPDATE_BY, UPDATE_DATE,PK_ID_PLANT,PK_ID_DIVISION
                          ) 
                            OUTPUT INSERTED.PK_ID
                          VALUES (
                              @PK_ID_CHECKITEM, @PK_ID_ZONE, @ROW_SEQUENCE, @ROW_RATIO, @IS_ACTIVE, 
                              @CREATED_BY, @CREATED_DATE, @UPDATE_BY, @UPDATE_DATE, @PK_ID_PLANT,@PK_ID_DIVISION
                          )", sqlConn))
                            try
                            {
                                foreach (var kvp in pkIdMapping)
                                {
                                    decimal oldPkId = kvp.Key;
                                    decimal newPkId = kvp.Value;

                                    List<TB_M_INSP_CHECKITEM_PHOTOGRID> photoGrids = tmpInspCheckItemPhotoGrid.Where(condition => condition.PK_ID_CHECKITEM == oldPkId).ToList();

                                    foreach (var photoGrid in photoGrids)
                                    {
                                        commands.Parameters.Clear();
                                        commands.Parameters.AddWithValue("@PK_ID_CHECKITEM", newPkId);
                                        commands.Parameters.AddWithValue("@PK_ID_ZONE", photoGrid.PK_ID_ZONE);
                                        commands.Parameters.AddWithValue("@ROW_SEQUENCE", photoGrid.ROW_SEQUENCE);
                                        commands.Parameters.AddWithValue("@ROW_RATIO", photoGrid.ROW_RATIO);
                                        commands.Parameters.AddWithValue("@IS_ACTIVE", photoGrid.IS_ACTIVE);
                                        commands.Parameters.AddWithValue("@CREATED_BY", ip.updateBy);
                                        commands.Parameters.AddWithValue("@CREATED_DATE", DateTime.Now);
                                        commands.Parameters.AddWithValue("@UPDATE_BY", photoGrid.UPDATE_BY ?? (object)DBNull.Value);
                                        commands.Parameters.AddWithValue("@UPDATE_DATE", photoGrid.UPDATE_DATE ?? (object)DBNull.Value);
                                        commands.Parameters.AddWithValue("@PK_ID_PLANT", photoGrid.PK_ID_PLANT);
                                        commands.Parameters.AddWithValue("@PK_ID_DIVISION", photoGrid.PK_ID_DIVISION);
                                        decimal PhotogridId = Convert.ToDecimal(commands.ExecuteScalar());
                                        string insertQuery = $@"INSERT INTO TB_M_INSP_CHECKITEM_PHOTOGRID(PK_ID,PK_ID_CHECKITEM,PK_ID_ZONE,ROW_SEQUENCE,ROW_RATIO,IS_ACTIVE,PK_ID_PLANT,PK_ID_DIVISION) VALUES ({PhotogridId},{newPkId},{photoGrid.PK_ID_ZONE},{photoGrid.ROW_SEQUENCE},{photoGrid.ROW_RATIO},1,{photoGrid.PK_ID_PLANT},{photoGrid.PK_ID_DIVISION});";
                                        insertQueries.Add(insertQuery);

                                        using (SqlCommand syncCmd = new SqlCommand(@"
                                         INSERT INTO TB_M_PROCESS_MASTER_SYNC ( QUERY_STRING, TABLE_NAME, ID, IMAGE_CONTENT, FILE_PATH, PLANT_CD, GROUP_ID ,PK_ID_DIVISION) 
                                         VALUES ( @QUERY_STRING, @TABLE_NAME, @ID, @IMAGE_CONTENT, @FILE_PATH, @PLANT_CD, @GROUP_ID,@PK_ID_DIVISION)", sqlConn))
                                        {
                                            syncCmd.Parameters.AddWithValue("@QUERY_STRING", insertQuery);
                                            syncCmd.Parameters.AddWithValue("@TABLE_NAME", "TB_M_INSP_CHECKITEM_PHOTOGRID");
                                            syncCmd.Parameters.AddWithValue("@ID", PhotogridId);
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
                            }

                    }

                    using (SqlCommand feedbkcmd = new SqlCommand(@"
                          INSERT INTO TB_M_PROCESS_AB_COND_MAP (
                              PK_ID_PLANT,PK_ID_DIVISION,PK_ID_DEPT,PK_ID_LINE,PK_ID_PROCESS,PK_ID_CHECK_ITEM,PK_ID_ABNORMAL_GROUP,
                                PK_ID_ABNORMAL_CONDITION,CHECK_ITEM_SEQUENCE,IS_MAPPED,IS_ACTIVE,IS_PROBLEM_SOURCE
                               ,IS_SHOP_QG,CREATED_BY,CREATED_DATE,UPDATE_BY,UPDATE_DATE
                          ) 
                            OUTPUT INSERTED.PK_ID
                          VALUES (
                                @PK_ID_PLANT,@PK_ID_DIVISION,@PK_ID_DEPT,@PK_ID_LINE,@PK_ID_PROCESS,@PK_ID_CHECK_ITEM,@PK_ID_ABNORMAL_GROUP,
                                @PK_ID_ABNORMAL_CONDITION,@CHECK_ITEM_SEQUENCE,@IS_MAPPED,@IS_ACTIVE,@IS_PROBLEM_SOURCE,
                                @IS_SHOP_QG,@CREATED_BY,@CREATED_DATE,@UPDATE_BY,@UPDATE_DATE                              
                          )", sqlConn))
                        try
                        {
                            foreach (var kvp in pkIdMapping)
                            {
                                decimal oldPkId = kvp.Key;
                                decimal newPkId = kvp.Value;
                                List<TB_M_PROCESS_AB_COND_MAP> defectFeedbacks = tmpInspCheckDefectFeedback.Where(condition => condition.PK_ID_CHECK_ITEM == oldPkId).ToList();

                                foreach (var feedback in defectFeedbacks)
                                {
                                    feedbkcmd.Parameters.Clear();
                                    feedbkcmd.Parameters.AddWithValue("@PK_ID_PLANT", feedback.PK_ID_PLANT);
                                    feedbkcmd.Parameters.AddWithValue("@PK_ID_DIVISION", feedback.PK_ID_DIVISION);
                                    feedbkcmd.Parameters.AddWithValue("@PK_ID_DEPT", feedback.PK_ID_DEPT);
                                    feedbkcmd.Parameters.AddWithValue("@PK_ID_LINE", feedback.PK_ID_LINE);
                                    feedbkcmd.Parameters.AddWithValue("@PK_ID_PROCESS", feedback.PK_ID_PROCESS);
                                    feedbkcmd.Parameters.AddWithValue("@PK_ID_CHECK_ITEM", newPkId);
                                    feedbkcmd.Parameters.AddWithValue("@PK_ID_ABNORMAL_GROUP", feedback.PK_ID_ABNORMAL_GROUP);
                                    feedbkcmd.Parameters.AddWithValue("@PK_ID_ABNORMAL_CONDITION", feedback.PK_ID_ABNORMAL_CONDITION);
                                    feedbkcmd.Parameters.AddWithValue("@CHECK_ITEM_SEQUENCE", feedback.CHECK_ITEM_SEQUENCE);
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
                        }
                    op.returnValue = rc;
                    return rc;
                }
            }
        }

        public int PutDuplicateCopyData(ref PutCopyDataIP ip, ref PutCopyDataOP op)
        {
            string defPkId = string.Join(",", ip.Pkids.ToArray());
            var escapedCheckItems = ip.CheckItems.Select(item => item.Replace("'", "''")).ToList(); 
            string checkitems = "'" + string.Join("','", escapedCheckItems) + "'";

            var conditions = new StringBuilder();
            for (int i = 0; i < ip.CheckItems.Count; i++)
            {
                if (i >= ip.Veharea.Count || i >= ip.Areamain.Count)
                    continue;

                var checkItem = escapedCheckItems[i];
                var vehArea = ip.Veharea[i];
                var areaMain = ip.Areamain[i];

                conditions.Append("(");
                conditions.Append($"VEHICLE_INSPECTION_CHECK_ITEM = '{checkItem}' ");
                conditions.Append($"AND PK_ID_VEHICLE_AREA = {vehArea} ");
                conditions.Append($"AND PK_ID_AREA_MAIN = {areaMain}");
                conditions.Append(") OR ");
            }

            if (conditions.Length >= 4)
                conditions.Length -= 4;
            List<TB_M_INSP_CHECKITEM> tmpInspCheckItem1 = new List<TB_M_INSP_CHECKITEM>();
            string whereCondition = " WHERE (" + conditions.ToString() + ") " + $"AND PK_ID_MODEL_CODE = {ip.modelPkId} " + $"AND PK_ID_DIVISION = {ip.DivisionPkid} " + "AND IS_ACTIVE = 1";
            //whereCondition = " Where VEHICLE_INSPECTION_CHECK_ITEM IN ( " + checkitems + " ) AND PK_ID_VEHICLE_AREA IN ( " + Veharea + " ) AND PK_ID_AREA_MAIN IN ( " + Areamain + " )  AND PK_ID_MODEL_CODE = " + ip.modelPkId + " AND PK_ID_DIVISION= " + ip.DivisionPkid + " AND IS_ACTIVE = 1";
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
