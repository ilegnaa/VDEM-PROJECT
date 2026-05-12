using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.InspCheckItemMaster;
using System.Collections.Generic;
using System;
using System.Linq;
using System.Data;
using System.Data.SqlClient;

namespace VDEM.Lib.BusinessLogic.InspCheckItemMaster
{
    public class PutInspCheckItemListBL : BusinessLogicBC
    {
        public PutInspCheckItemListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a list of inspection check item
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutInspCheckItemListOld(ref PutInspCheckItemListIP ip, ref PutInspCheckItemListOP op)
        {
            string oTempFilePath = string.Empty;
            
            List<TB_M_INSP_CHECKITEM> tmpInspCheckItemList = new List<TB_M_INSP_CHECKITEM>();
            for (int i = 0; i < ip.inspCheckItemMaster.Count; i++)
            {
                ip.inspCheckItemMaster[i].UPDATE_BY = "Chethan";
                ip.inspCheckItemMaster[i].UPDATE_DATE = DateTime.Now;
                ip.inspCheckItemMaster[i].CREATED_DATE = DateTime.Now;
                ip.inspCheckItemMaster[i].CREATED_BY = "Chethan";
                ip.inspCheckItemMaster[i].IS_ACTIVE = true;
                ip.inspCheckItemMaster[i].SOURCETYPE = "XYZ";
                ip.inspCheckItemMaster[i].MANUFACTURING_PROCESS_CATEGORY = string.Empty;
            }
            tmpInspCheckItemList = ip.inspCheckItemMaster;

            rc = dbc.Save(ref errorMessage, ref tmpInspCheckItemList);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.inspCheckItemMaster = tmpInspCheckItemList;

            //List<TB_M_INSP_CHECKITEM> tmpInspCheck = new List<TB_M_INSP_CHECKITEM>();

            //oTempFilePath = ip.applicationPath + ip.checkItemImagePath + op.inspCheckItemMaster.PK_ID + ".jpg";
            //byte[] imgarr = Convert.FromBase64String(ip.photoFile);
            //System.IO.File.WriteAllBytes(oTempFilePath, imgarr);

            //tmpInspCheck.Add(op.inspCheckItemMaster);
            //tmpInspCheck[0].PHOTO_PATH = ip.checkItemImagePath +  op.inspCheckItemMaster.PK_ID + ".jpg";
            //rc = dbc.Save(ref errorMessage, ref tmpInspCheck);
            //if (rc < 0)
            //{
            //    op.returnMessage = errorMessage;
            //    op.returnValue = rc;
            //    return rc;
            //}

            //op.inspCheckItemMaster = tmpInspCheck[0];

            return rc;
        }

        /// <summary>
        /// Business logic to create a list of inspection check item
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutInspCheckItemList(ref PutInspCheckItemListIP ip, ref PutInspCheckItemListOP op)
        {
            
            string oTempFilePath = string.Empty;
            DataSet oDsCheckItems = new DataSet();
            DataTable oDtCheckItem = new DataTable();
            DataSet oDsQuerySync = new DataSet();
            DataTable oDtQuerySync = new DataTable();
            DataSet oDsAblConMap = new DataSet();
            DataTable oDtAblConMap = new DataTable();
            List<TB_M_INSP_CHECKITEM> tmpInspCheckItem = new List<TB_M_INSP_CHECKITEM>();
            DataTable oDtUnSyncCheckItem = new DataTable();
            DataTable oDtUnSyncAblConConMap = new DataTable();
            List<decimal> chkItmIdWithPhoto = new List<decimal>();
            List<decimal> chkConMapPkIds = new List<decimal>();
            List<string> uploadedFiles = new List<string>();
            try
            {
                SqlConnection sqlConn = new SqlConnection(ip.databaseCon);

                if (ip.inspCheckItemMaster.Count > 0)
                {
                    #region Columns - Inspection CheckItem

                    oDtCheckItem.Columns.Add("PK_ID_DEPARTMENT", typeof(decimal));
                    oDtCheckItem.Columns.Add("PK_ID_INSPECTION_LINE", typeof(decimal));
                    oDtCheckItem.Columns.Add("PK_ID_MODEL_CODE", typeof(decimal));
                    oDtCheckItem.Columns.Add("PK_ID_VEHICLE_AREA", typeof(decimal));
                    oDtCheckItem.Columns.Add("PK_ID_INSPECTION_METHOD", typeof(decimal));
                    oDtCheckItem.Columns.Add("PK_ID_INSPECTION_FREQUENCY", typeof(decimal));
                    oDtCheckItem.Columns.Add("PK_ID_DEFECT_RANK", typeof(decimal));
                    oDtCheckItem.Columns.Add("PK_ID_DEFECT_PRIORITY", typeof(decimal));
                    oDtCheckItem.Columns.Add("PK_ID_DEFECT_RESPONSIBILITY", typeof(decimal));
                    oDtCheckItem.Columns.Add("PK_ID_VEHICLE_ZONE", typeof(decimal));
                    oDtCheckItem.Columns.Add("PK_ID_VEHICLE_SYSTEM", typeof(decimal));
                    oDtCheckItem.Columns.Add("PK_ID_VEHICLE_FUNCTION", typeof(decimal));
                    oDtCheckItem.Columns.Add("PK_ID_RE_INSPECTION_LOCATION", typeof(decimal));
                    oDtCheckItem.Columns.Add("VEHICLE_INSPECTION_CHECK_ITEM");
                    oDtCheckItem.Columns.Add("CVIS_NO");
                    oDtCheckItem.Columns.Add("PHOTO_PATH");
                    oDtCheckItem.Columns.Add("MANUFACTURING_LINE");
                    oDtCheckItem.Columns.Add("MANUFACTURING_PROCESS");
                    oDtCheckItem.Columns.Add("MANUFACTURING_PROCESS_CATEGORY");
                    oDtCheckItem.Columns.Add("TEBA");
                    oDtCheckItem.Columns.Add("SOURCETYPE");
                    oDtCheckItem.Columns.Add("IS_ACTIVE", typeof(Boolean));
                    oDtCheckItem.Columns.Add("CREATED_BY");
                    oDtCheckItem.Columns.Add("CREATED_DATE", typeof(DateTime));
                    oDtCheckItem.Columns.Add("UPDATE_BY");
                    oDtCheckItem.Columns.Add("UPDATE_DATE", typeof(DateTime));
                    oDtCheckItem.Columns.Add("PK_ID_PLANT", typeof(decimal));
                    oDtCheckItem.Columns.Add("PK_ID_DIVISION", typeof(decimal));
                    oDtCheckItem.Columns.Add("PK_ID_MANUFACTURING_PROCESS_CATEGORY", typeof(decimal));
                    oDtCheckItem.Columns.Add("PK_ID_AREA_MAIN", typeof(decimal));
                    oDtCheckItem.Columns.Add("JKK");
                    oDtCheckItem.Columns.Add("WISNO");

                    #endregion

                    #region Assign data to dataset - Inspection CheckItem

                    for (int i = 0; i < ip.inspCheckItemMaster.Count; i++)
                    {
                        DataRow chkItem = oDtCheckItem.NewRow();
                        chkItem["PK_ID_DEPARTMENT"] = ip.inspCheckItemMaster[i].PK_ID_DEPARTMENT;
                        chkItem["PK_ID_INSPECTION_LINE"] = ip.inspCheckItemMaster[i].PK_ID_INSPECTION_LINE;
                        chkItem["PK_ID_MODEL_CODE"] = ip.inspCheckItemMaster[i].PK_ID_MODEL_CODE;
                        chkItem["PK_ID_VEHICLE_AREA"] = ip.inspCheckItemMaster[i].PK_ID_VEHICLE_AREA;
                        chkItem["PK_ID_INSPECTION_METHOD"] = ip.inspCheckItemMaster[i].PK_ID_INSPECTION_METHOD;
                        chkItem["PK_ID_INSPECTION_FREQUENCY"] = ip.inspCheckItemMaster[i].PK_ID_INSPECTION_FREQUENCY;
                        chkItem["PK_ID_DEFECT_RANK"] = ip.inspCheckItemMaster[i].PK_ID_DEFECT_RANK;
                        chkItem["PK_ID_DEFECT_PRIORITY"] = ip.inspCheckItemMaster[i].PK_ID_DEFECT_PRIORITY;
                        chkItem["PK_ID_DEFECT_RESPONSIBILITY"] = ip.inspCheckItemMaster[i].PK_ID_DEFECT_RESPONSIBILITY;
                        chkItem["PK_ID_VEHICLE_ZONE"] = ip.inspCheckItemMaster[i].PK_ID_VEHICLE_ZONE;
                        chkItem["PK_ID_VEHICLE_SYSTEM"] = ip.inspCheckItemMaster[i].PK_ID_VEHICLE_SYSTEM;
                        chkItem["PK_ID_VEHICLE_FUNCTION"] = ip.inspCheckItemMaster[i].PK_ID_VEHICLE_FUNCTION;
                        chkItem["PK_ID_RE_INSPECTION_LOCATION"] = ip.inspCheckItemMaster[i].PK_ID_RE_INSPECTION_LOCATION;
                        chkItem["VEHICLE_INSPECTION_CHECK_ITEM"] = ip.inspCheckItemMaster[i].VEHICLE_INSPECTION_CHECK_ITEM != null ? ip.inspCheckItemMaster[i].VEHICLE_INSPECTION_CHECK_ITEM : string.Empty;
                        chkItem["CVIS_NO"] = ip.inspCheckItemMaster[i].CVIS_NO != null ? ip.inspCheckItemMaster[i].CVIS_NO : string.Empty;
                        chkItem["PHOTO_PATH"] = ip.inspCheckItemMaster[i].PHOTO_PATH != null ? ip.inspCheckItemMaster[i].PHOTO_PATH : string.Empty;
                        chkItem["MANUFACTURING_LINE"] = ip.inspCheckItemMaster[i].MANUFACTURING_LINE != null ? ip.inspCheckItemMaster[i].MANUFACTURING_LINE : string.Empty;
                        chkItem["MANUFACTURING_PROCESS"] = ip.inspCheckItemMaster[i].MANUFACTURING_PROCESS != null ? ip.inspCheckItemMaster[i].MANUFACTURING_PROCESS : string.Empty;
                        chkItem["MANUFACTURING_PROCESS_CATEGORY"] = ip.inspCheckItemMaster[i].MANUFACTURING_PROCESS_CATEGORY != null ? ip.inspCheckItemMaster[i].MANUFACTURING_PROCESS_CATEGORY : string.Empty;
                        chkItem["TEBA"] = ip.inspCheckItemMaster[i].TEBA != null ? ip.inspCheckItemMaster[i].TEBA : string.Empty;
                        chkItem["SOURCETYPE"] = ip.inspCheckItemMaster[i].SOURCETYPE != null ? ip.inspCheckItemMaster[i].SOURCETYPE : string.Empty;
                        chkItem["IS_ACTIVE"] = true;
                        chkItem["CREATED_BY"] = ip.inspCheckItemMaster[i].CREATED_BY != null ? ip.inspCheckItemMaster[i].CREATED_BY : string.Empty;
                        chkItem["CREATED_DATE"] = DateTime.Now;
                        chkItem["UPDATE_BY"] = ip.inspCheckItemMaster[i].UPDATE_BY != null ? ip.inspCheckItemMaster[i].UPDATE_BY : string.Empty;
                        chkItem["UPDATE_DATE"] = DateTime.Now;
                        chkItem["PK_ID_PLANT"] = ip.inspCheckItemMaster[i].PK_ID_PLANT;
                        chkItem["PK_ID_DIVISION"] = ip.inspCheckItemMaster[i].PK_ID_DIVISION;
                        chkItem["PK_ID_MANUFACTURING_PROCESS_CATEGORY"] = ip.inspCheckItemMaster[i].PK_ID_MANUFACTURING_PROCESS_CATEGORY;
                        chkItem["PK_ID_AREA_MAIN"] = ip.inspCheckItemMaster[i].PK_ID_AREA_MAIN;
                        chkItem["JKK"] = ip.inspCheckItemMaster[i].JKK != null ? ip.inspCheckItemMaster[i].JKK : string.Empty;
                        chkItem["WISNO"] = ip.inspCheckItemMaster[i].WISNO != null ? ip.inspCheckItemMaster[i].WISNO : string.Empty;

                        oDtCheckItem.Rows.Add(chkItem);
                    }
                    oDsCheckItems.Tables.Add(oDtCheckItem);

                    #endregion

                    #region DB Insertion - Inspection CheckItem

                    sqlConn.Open();
                    using (SqlBulkCopy sqlbc = new SqlBulkCopy(sqlConn))
                    {
                        sqlbc.DestinationTableName = "TB_M_INSP_CHECKITEM";
                        sqlbc.ColumnMappings.Add("PK_ID_DEPARTMENT", "PK_ID_DEPARTMENT");
                        sqlbc.ColumnMappings.Add("PK_ID_INSPECTION_LINE", "PK_ID_INSPECTION_LINE");
                        sqlbc.ColumnMappings.Add("PK_ID_MODEL_CODE", "PK_ID_MODEL_CODE");
                        sqlbc.ColumnMappings.Add("PK_ID_VEHICLE_AREA", "PK_ID_VEHICLE_AREA");
                        sqlbc.ColumnMappings.Add("PK_ID_INSPECTION_METHOD", "PK_ID_INSPECTION_METHOD");
                        sqlbc.ColumnMappings.Add("PK_ID_INSPECTION_FREQUENCY", "PK_ID_INSPECTION_FREQUENCY");
                        sqlbc.ColumnMappings.Add("PK_ID_DEFECT_RANK", "PK_ID_DEFECT_RANK");
                        sqlbc.ColumnMappings.Add("PK_ID_DEFECT_PRIORITY", "PK_ID_DEFECT_PRIORITY");
                        sqlbc.ColumnMappings.Add("PK_ID_DEFECT_RESPONSIBILITY", "PK_ID_DEFECT_RESPONSIBILITY");
                        sqlbc.ColumnMappings.Add("PK_ID_VEHICLE_ZONE", "PK_ID_VEHICLE_ZONE");
                        sqlbc.ColumnMappings.Add("PK_ID_VEHICLE_SYSTEM", "PK_ID_VEHICLE_SYSTEM");
                        sqlbc.ColumnMappings.Add("PK_ID_VEHICLE_FUNCTION", "PK_ID_VEHICLE_FUNCTION");
                        sqlbc.ColumnMappings.Add("PK_ID_RE_INSPECTION_LOCATION", "PK_ID_RE_INSPECTION_LOCATION");
                        sqlbc.ColumnMappings.Add("VEHICLE_INSPECTION_CHECK_ITEM", "VEHICLE_INSPECTION_CHECK_ITEM");
                        sqlbc.ColumnMappings.Add("CVIS_NO", "CVIS_NO");
                        sqlbc.ColumnMappings.Add("PHOTO_PATH", "PHOTO_PATH");
                        sqlbc.ColumnMappings.Add("MANUFACTURING_LINE", "MANUFACTURING_LINE");
                        sqlbc.ColumnMappings.Add("MANUFACTURING_PROCESS", "MANUFACTURING_PROCESS");
                        sqlbc.ColumnMappings.Add("MANUFACTURING_PROCESS_CATEGORY", "MANUFACTURING_PROCESS_CATEGORY");
                        sqlbc.ColumnMappings.Add("TEBA", "TEBA");
                        sqlbc.ColumnMappings.Add("SOURCETYPE", "SOURCETYPE");
                        sqlbc.ColumnMappings.Add("IS_ACTIVE", "IS_ACTIVE");
                        sqlbc.ColumnMappings.Add("CREATED_BY", "CREATED_BY");
                        sqlbc.ColumnMappings.Add("CREATED_DATE", "CREATED_DATE");
                        sqlbc.ColumnMappings.Add("UPDATE_BY", "UPDATE_BY");
                        sqlbc.ColumnMappings.Add("UPDATE_DATE", "UPDATE_DATE");
                        sqlbc.ColumnMappings.Add("PK_ID_PLANT", "PK_ID_PLANT");
                        sqlbc.ColumnMappings.Add("PK_ID_DIVISION", "PK_ID_DIVISION");
                        sqlbc.ColumnMappings.Add("PK_ID_MANUFACTURING_PROCESS_CATEGORY", "PK_ID_MANUFACTURING_PROCESS_CATEGORY");
                        sqlbc.ColumnMappings.Add("PK_ID_AREA_MAIN", "PK_ID_AREA_MAIN");
                        sqlbc.ColumnMappings.Add("JKK", "JKK");
                        sqlbc.ColumnMappings.Add("WISNO", "WISNO");
                        sqlbc.WriteToServer(oDsCheckItems.Tables[0]);
                    }
                    #endregion

                    #region Fetch Inserted records with PK_ID

                    whereCondition = " WHERE PK_ID NOT IN(select ID from TB_M_PROCESS_MASTER_SYNC where table_name = 'TB_M_INSP_CHECKITEM') ORDER BY PK_ID";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpInspCheckItem);
                    if (rc < 0)
                    {
                        throw new Exception(errorMessage);
                    }

                    if (ip.checkItemAbnormalConMap != null && ip.checkItemAbnormalConMap.Count > 0)
                    {
                        ip.checkItemAbnormalConMap = ip.checkItemAbnormalConMap.GroupBy(m => new { m.PK_ID_INSP_CHEKITEM, m.PK_ID_ABNORMAL_CONDITION }).Select(group => group.First()).ToList();
                        for (int Counter = 0; Counter < ip.checkItemAbnormalConMap.Count; Counter++)
                        {
                            if ((int)(ip.checkItemAbnormalConMap[Counter].PK_ID_INSP_CHEKITEM - 2) <= tmpInspCheckItem.Count - 1)
                            {
                                ip.checkItemAbnormalConMap[Counter].PK_ID_INSP_CHEKITEM = tmpInspCheckItem[(int)ip.checkItemAbnormalConMap[Counter].PK_ID_INSP_CHEKITEM - 2].PK_ID;
                            }
                        }
                    }

                    string strQuery = @"SELECT IC.PK_ID,IC.PK_ID_PLANT,IC.PK_ID_DIVISION,IC.PK_ID_DEPARTMENT,IC.IS_PHOTOGRID,IC.PK_ID_VEHICLE_AREA,IC.PK_ID_DEFECT_PRIORITY,IC.VEHICLE_INSPECTION_CHECK_ITEM,IC.PHOTO_PATH,IC.IS_ACTIVE,IC.PK_ID_DIVISION,PM.PLANT_CD,DM.PK_ID  FROM TB_M_INSP_CHECKITEM IC
                                    JOIN TB_M_MODEL_MASTER MM ON IC.PK_ID_MODEL_CODE = MM.PK_ID
                                    JOIN TB_M_PLANT_MASTER PM ON MM.PK_ID_PLANT = PM.PK_ID 
                                    JOIN TB_M_DIVISION_MASTER DM ON IC.PK_ID_DIVISION = DM.PK_ID 
                                    WHERE IC.PK_ID NOT IN(SELECT ID FROM TB_M_PROCESS_MASTER_SYNC WHERE TABLE_NAME = 'TB_M_INSP_CHECKITEM') ORDER BY IC.PK_ID";
                    rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oDtUnSyncCheckItem);
                    if (rc < 0)
                    {
                        throw new Exception(errorMessage);
                    }


                    #endregion

                    #region Columns - Sync Table
                    oDtQuerySync = new DataTable();
                    oDtQuerySync.Columns.Add("QUERY_STRING");
                    oDtQuerySync.Columns.Add("TABLE_NAME");
                    oDtQuerySync.Columns.Add("ID", typeof(decimal));
                    oDtQuerySync.Columns.Add("IMAGE_CONTENT");
                    oDtQuerySync.Columns.Add("FILE_PATH");
                    oDtQuerySync.Columns.Add("PLANT_CD");
                    oDtQuerySync.Columns.Add("GROUP_ID");
                    oDtQuerySync.Columns.Add("PK_ID_DIVISION");

                    #endregion

                    #region Assign data to dataset - Sync Table

                    if (oDtUnSyncCheckItem != null && oDtUnSyncCheckItem.Rows != null && oDtUnSyncCheckItem.Rows.Count > 0)
                    {
                        foreach (DataRow dr in oDtUnSyncCheckItem.Rows)
                        {
                            decimal pkId = 0;
                            decimal pkIdPlant = 0;
                            decimal pkIdDivision = 0;
                            decimal pkIdDept = 0;
                            decimal pkIdVehicleArea = 0;
                            decimal pkIdPriority = 0;
                            decimal isActive = 0;
                            decimal isPhotoGrid = 0;
                            string InsertQry = string.Empty;
                            string imageContent = string.Empty;
                            string filePath = string.Empty;
                            string photoPath = dr["PHOTO_PATH"].ToString();
                            string plantCode = dr["PLANT_CD"].ToString();
                            string divisionPkId = dr["PK_ID_DIVISION"].ToString();
                            string chkItem = dr["VEHICLE_INSPECTION_CHECK_ITEM"].ToString();
                            decimal.TryParse(dr["PK_ID"].ToString(), out pkId);
                            decimal.TryParse(dr["PK_ID_VEHICLE_AREA"].ToString(), out pkIdVehicleArea);
                            decimal.TryParse(dr["PK_ID_DEFECT_PRIORITY"].ToString(), out pkIdPriority);
                            decimal.TryParse(dr["PK_ID_PLANT"].ToString(), out pkIdPlant);
                            decimal.TryParse(dr["PK_ID_DIVISION"].ToString(), out pkIdDivision);
                            decimal.TryParse(dr["PK_ID_DEPARTMENT"].ToString(), out pkIdDept);
                            if (dr["IS_ACTIVE"].ToString() == "True")
                            {
                                isActive = 1;
                            }
                            if (dr["IS_PHOTOGRID"].ToString() == "True")
                            {
                                isPhotoGrid = 1;
                            }
                            if (!string.IsNullOrEmpty(photoPath))
                            {
                                System.IO.FileInfo chkItemFile = new System.IO.FileInfo(ip.imageBulkUploadLocation + photoPath);
                                // Check if file is there  
                                if (chkItemFile.Exists)
                                {
                                    string OrgFilepath = ip.checkItemImagePath + pkId + ".jpg";
                                    byte[] filebyteArr = System.IO.File.ReadAllBytes(ip.imageBulkUploadLocation + photoPath);
                                    System.IO.File.WriteAllBytes(OrgFilepath, filebyteArr);
                                    imageContent = Convert.ToBase64String(filebyteArr);
                                    filePath = ip.checkItemImagePath + pkId + ".jpg";
                                    chkItmIdWithPhoto.Add(pkId);
                                    if (!uploadedFiles.Contains(ip.imageBulkUploadLocation + photoPath))
                                    {
                                        uploadedFiles.Add(ip.imageBulkUploadLocation + photoPath);
                                    }
                                }
                                else
                                {
                                    filePath = string.Empty;
                                }
                            }

                            chkItem = chkItem.Replace("'", "''");
                            if(!string.IsNullOrWhiteSpace(filePath)) 
                            {
                                filePath=filePath.Replace(ip.sharedfolderpath, "");
                            }

                            InsertQry = @"INSERT INTO TB_M_INSP_CHECKITEM(PK_ID,PK_ID_PLANT,PK_ID_DIVISION,PK_ID_DEPARTMENT,PK_ID_VEHICLE_AREA,PK_ID_DEFECT_PRIORITY,VEHICLE_INSPECTION_CHECK_ITEM,PHOTO_PATH,IS_PHOTOGRID,IS_ACTIVE) VALUES(" + pkId + "," + pkIdPlant + ","  + pkIdDivision + "," + pkIdDept + ","+ pkIdVehicleArea + "," + pkIdPriority + ",'" + chkItem + "','" + filePath + "',"+ isPhotoGrid + "," + isActive + ");";

                            DataRow drSyncDetails = oDtQuerySync.NewRow();
                            drSyncDetails["QUERY_STRING"] = InsertQry;
                            drSyncDetails["TABLE_NAME"] = "TB_M_INSP_CHECKITEM";
                            drSyncDetails["ID"] = pkId;
                            drSyncDetails["IMAGE_CONTENT"] = imageContent;
                            drSyncDetails["FILE_PATH"] = filePath;
                            drSyncDetails["PLANT_CD"] = plantCode;
                            drSyncDetails["GROUP_ID"] = "";
                            drSyncDetails["PK_ID_DIVISION"] = divisionPkId;
                            oDtQuerySync.Rows.Add(drSyncDetails);
                        }
                        if (chkItmIdWithPhoto.Count > 0)
                        {
                            string chkItmIdWithPhotoString = string.Join(',', chkItmIdWithPhoto);
                            string updateQry = @"UPDATE TB_M_INSP_CHECKITEM SET PHOTO_PATH = CONCAT('" + ip.checkItemImagePath + "', CAST(PK_ID as nvarchar(100)) + '.jpg') WHERE PK_ID IN(" + chkItmIdWithPhotoString + ")";
                            rc = dbc.ExecuteSql(ref errorMessage, updateQry);
                        }
                        //oDsQuerySync.Tables.Add(oDtQuerySync);
                    }
                    #endregion

                    //-------------------------------------------

                    if (ip.checkItemAbnormalConMap.Count > 0)
                    {
                        #region Columns - TB_M_CHKITEM_GR_ABNORML_CON_MAP
                        oDtAblConMap = new DataTable();
                        oDtAblConMap.Columns.Add("PK_ID_INSP_CHEKITEM", typeof(decimal));
                        oDtAblConMap.Columns.Add("PK_ID_ABNORMAL_GROUP", typeof(decimal));
                        oDtAblConMap.Columns.Add("PK_ID_ABNORMAL_CONDITION", typeof(decimal));
                        oDtAblConMap.Columns.Add("MIN_TOLERANCE_VALUE", typeof(decimal));
                        oDtAblConMap.Columns.Add("MAX_TOLERANCE_VALUE", typeof(decimal));
                        oDtAblConMap.Columns.Add("PK_ID_UOM", typeof(decimal));
                        oDtAblConMap.Columns.Add("IS_QUANTIFY_STANDARD", typeof(Boolean));
                        oDtAblConMap.Columns.Add("SOURCETYPE");
                        oDtAblConMap.Columns.Add("IS_ACTIVE", typeof(Boolean));
                        oDtAblConMap.Columns.Add("CREATED_BY");
                        oDtAblConMap.Columns.Add("CREATED_DATE", typeof(DateTime));
                        oDtAblConMap.Columns.Add("UPDATE_BY");
                        oDtAblConMap.Columns.Add("UPDATE_DATE", typeof(DateTime));
                        oDtAblConMap.Columns.Add("DISPLAY_SEQUENCE", typeof(decimal));
                        oDtAblConMap.Columns.Add("PK_ID_INSPECTION_METHOD", typeof(decimal));
                        oDtAblConMap.Columns.Add("PK_ID_DEFECT_RANK", typeof(decimal));
                        oDtAblConMap.Columns.Add("PK_ID_DEFECT_RESPONSIBILITY", typeof(decimal));
                        oDtAblConMap.Columns.Add("PK_ID_DEFECT_CATEGORY", typeof(decimal));
                        oDtAblConMap.Columns.Add("PK_ID_PLANT", typeof(decimal));
                        oDtAblConMap.Columns.Add("PK_ID_DIVISION", typeof(decimal));
                        oDtAblConMap.Columns.Add("IS_VHMS", typeof(Boolean));

                        #endregion

                        #region Assign data to dataset - TB_M_CHKITEM_GR_ABNORML_CON_MAP

                        for (int i = 0; i < ip.checkItemAbnormalConMap.Count; i++)
                        {
                            DataRow AblConMap = oDtAblConMap.NewRow();
                            AblConMap["PK_ID_INSP_CHEKITEM"] = ip.checkItemAbnormalConMap[i].PK_ID_INSP_CHEKITEM;
                            AblConMap["PK_ID_ABNORMAL_GROUP"] = ip.checkItemAbnormalConMap[i].PK_ID_ABNORMAL_GROUP;
                            AblConMap["PK_ID_ABNORMAL_CONDITION"] = ip.checkItemAbnormalConMap[i].PK_ID_ABNORMAL_CONDITION;
                            AblConMap["MIN_TOLERANCE_VALUE"] = ip.checkItemAbnormalConMap[i].MIN_TOLERANCE_VALUE;
                            AblConMap["MAX_TOLERANCE_VALUE"] = ip.checkItemAbnormalConMap[i].MAX_TOLERANCE_VALUE;
                            AblConMap["PK_ID_UOM"] = ip.checkItemAbnormalConMap[i].PK_ID_UOM;
                            AblConMap["IS_QUANTIFY_STANDARD"] = ip.checkItemAbnormalConMap[i].MAX_TOLERANCE_VALUE > 0 ? 1 : 0;
                            AblConMap["SOURCETYPE"] = ip.checkItemAbnormalConMap[i].SOURCETYPE;
                            AblConMap["IS_ACTIVE"] = ip.checkItemAbnormalConMap[i].IS_ACTIVE;
                            AblConMap["CREATED_BY"] = ip.checkItemAbnormalConMap[i].CREATED_BY;
                            AblConMap["CREATED_DATE"] = DateTime.Now;
                            AblConMap["UPDATE_BY"] = ip.checkItemAbnormalConMap[i].UPDATE_BY;
                            AblConMap["UPDATE_DATE"] = DateTime.Now;
                            AblConMap["DISPLAY_SEQUENCE"] = ip.checkItemAbnormalConMap[i].DISPLAY_SEQUENCE;
                            AblConMap["PK_ID_INSPECTION_METHOD"] = ip.checkItemAbnormalConMap[i].PK_ID_INSPECTION_METHOD;
                            AblConMap["PK_ID_DEFECT_RANK"] = ip.checkItemAbnormalConMap[i].PK_ID_DEFECT_RANK;
                            AblConMap["PK_ID_DEFECT_RESPONSIBILITY"] = ip.checkItemAbnormalConMap[i].PK_ID_DEFECT_RESPONSIBILITY;
                            AblConMap["PK_ID_DEFECT_CATEGORY"] = ip.checkItemAbnormalConMap[i].PK_ID_DEFECT_CATEGORY;
                            AblConMap["PK_ID_PLANT"] = ip.checkItemAbnormalConMap[i].PK_ID_PLANT;
                            AblConMap["PK_ID_DIVISION"] = ip.checkItemAbnormalConMap[i].PK_ID_DIVISION;
                            AblConMap["IS_VHMS"] = (ip.checkItemAbnormalConMap[i].PK_ID_DEFECT_RANK == 1 || ip.checkItemAbnormalConMap[i].PK_ID_DEFECT_RANK == 2) ? 1 : 0;
                            oDtAblConMap.Rows.Add(AblConMap);
                        }
                        oDsAblConMap.Tables.Add(oDtAblConMap);

                        #endregion

                        #region DB Insertion - TB_M_CHKITEM_GR_ABNORML_CON_MAP

                        using (SqlBulkCopy sqlbc = new SqlBulkCopy(sqlConn))
                        {
                            sqlbc.DestinationTableName = "TB_M_CHKITEM_GR_ABNORML_CON_MAP";
                            sqlbc.ColumnMappings.Add("PK_ID_INSP_CHEKITEM", "PK_ID_INSP_CHEKITEM");
                            sqlbc.ColumnMappings.Add("PK_ID_ABNORMAL_GROUP", "PK_ID_ABNORMAL_GROUP");
                            sqlbc.ColumnMappings.Add("PK_ID_ABNORMAL_CONDITION", "PK_ID_ABNORMAL_CONDITION");
                            sqlbc.ColumnMappings.Add("MIN_TOLERANCE_VALUE", "MIN_TOLERANCE_VALUE");
                            sqlbc.ColumnMappings.Add("MAX_TOLERANCE_VALUE", "MAX_TOLERANCE_VALUE");
                            sqlbc.ColumnMappings.Add("PK_ID_UOM", "PK_ID_UOM");
                            sqlbc.ColumnMappings.Add("IS_QUANTIFY_STANDARD", "IS_QUANTIFY_STANDARD");
                            sqlbc.ColumnMappings.Add("SOURCETYPE", "SOURCETYPE");
                            sqlbc.ColumnMappings.Add("IS_ACTIVE", "IS_ACTIVE");
                            sqlbc.ColumnMappings.Add("CREATED_BY", "CREATED_BY");
                            sqlbc.ColumnMappings.Add("CREATED_DATE", "CREATED_DATE");
                            sqlbc.ColumnMappings.Add("UPDATE_BY", "UPDATE_BY");
                            sqlbc.ColumnMappings.Add("UPDATE_DATE", "UPDATE_DATE");
                            sqlbc.ColumnMappings.Add("DISPLAY_SEQUENCE", "DISPLAY_SEQUENCE");
                            sqlbc.ColumnMappings.Add("PK_ID_INSPECTION_METHOD", "PK_ID_INSPECTION_METHOD");
                            sqlbc.ColumnMappings.Add("PK_ID_DEFECT_RANK", "PK_ID_DEFECT_RANK");
                            sqlbc.ColumnMappings.Add("PK_ID_DEFECT_RESPONSIBILITY", "PK_ID_DEFECT_RESPONSIBILITY");
                            sqlbc.ColumnMappings.Add("PK_ID_DEFECT_CATEGORY", "PK_ID_DEFECT_CATEGORY");
                            sqlbc.ColumnMappings.Add("PK_ID_PLANT", "PK_ID_PLANT");
                            sqlbc.ColumnMappings.Add("PK_ID_DIVISION", "PK_ID_DIVISION");
                            sqlbc.ColumnMappings.Add("IS_VHMS", "IS_VHMS");
                            sqlbc.WriteToServer(oDsAblConMap.Tables[0]);
                        }
                        #endregion

                        #region Fetch Inserted records with PK_ID

                        string strAblConMapQuery = @"SELECT CACM.PK_ID,CACM.PK_ID_PLANT,CACM.PK_ID_DIVISION,CACM.PK_ID_INSP_CHEKITEM,CACM.PK_ID_ABNORMAL_GROUP,CACM.PK_ID_ABNORMAL_CONDITION,CACM.MIN_TOLERANCE_VALUE,CACM.MAX_TOLERANCE_VALUE,CACM.PK_ID_UOM,
									CACM.IS_QUANTIFY_STANDARD,CACM.IS_ACTIVE,CACM.DISPLAY_SEQUENCE,PM.PLANT_CD,DM.PK_ID AS PK_ID_DIVISION FROM TB_M_CHKITEM_GR_ABNORML_CON_MAP CACM 
                                    JOIN TB_M_INSP_CHECKITEM IC ON CACM.PK_ID_INSP_CHEKITEM = IC.PK_ID
                                    JOIN TB_M_MODEL_MASTER MM ON IC.PK_ID_MODEL_CODE = MM.PK_ID
                                    JOIN TB_M_PLANT_MASTER PM ON MM.PK_ID_PLANT = PM.PK_ID 
                                    JOIN TB_M_DIVISION_MASTER DM ON IC.PK_ID_DIVISION = DM.PK_ID 
									WHERE CACM.PK_ID NOT IN(SELECT ID FROM TB_M_PROCESS_MASTER_SYNC WHERE TABLE_NAME = 'TB_M_CHKITEM_GR_ABNORML_CON_MAP')";
                        rc = dbc.ExecuteSql(ref errorMessage, strAblConMapQuery, ref oDtUnSyncAblConConMap);
                        if (rc < 0)
                        {
                            throw new Exception(errorMessage);
                        }


                        #endregion

                        #region Assign data to dataset - Sync Table

                        if (oDtUnSyncAblConConMap != null && oDtUnSyncAblConConMap.Rows != null && oDtUnSyncAblConConMap.Rows.Count > 0)
                        {
                            foreach (DataRow dr in oDtUnSyncAblConConMap.Rows)
                            {
                                decimal pkId = 0;
                                decimal pkIdChkItem = 0;
                                decimal pkIdPlant = 0;
                                decimal pkIdDivision = 0;
                                decimal pkIdAblCon = 0;
                                decimal pkIdAblGrp = 0;
                                decimal minTolerance = 0;
                                decimal maxTolerance = 0;
                                decimal pkIdUOM = 0;
                                decimal isQuantifyStandard = 0;
                                decimal isActive = 0;
                                decimal displaySequence = 0;
                                string InsertQry = string.Empty;
                                string plantCode = dr["PLANT_CD"].ToString();
                                string divisionPkId = dr["PK_ID_DIVISION"].ToString();
                                decimal.TryParse(dr["PK_ID"].ToString(), out pkId);
                                decimal.TryParse(dr["PK_ID_INSP_CHEKITEM"].ToString(), out pkIdChkItem);
                                decimal.TryParse(dr["PK_ID_PLANT"].ToString(), out pkIdPlant);
                                decimal.TryParse(dr["PK_ID_DIVISION"].ToString(), out pkIdDivision);
                                decimal.TryParse(dr["PK_ID_ABNORMAL_GROUP"].ToString(), out pkIdAblGrp);
                                decimal.TryParse(dr["PK_ID_ABNORMAL_CONDITION"].ToString(), out pkIdAblCon);
                                decimal.TryParse(dr["MIN_TOLERANCE_VALUE"].ToString(), out minTolerance);
                                decimal.TryParse(dr["MAX_TOLERANCE_VALUE"].ToString(), out maxTolerance);
                                decimal.TryParse(dr["PK_ID_UOM"].ToString(), out pkIdUOM);
                                decimal.TryParse(dr["DISPLAY_SEQUENCE"].ToString(), out displaySequence);

                                chkConMapPkIds.Add(pkId);

                                if (dr["IS_ACTIVE"].ToString() == "True")
                                {
                                    isActive = 1;
                                }
                                if (dr["IS_QUANTIFY_STANDARD"].ToString() == "True")
                                {
                                    isQuantifyStandard = 1;
                                }

                                InsertQry = @"INSERT INTO TB_M_CHKITEM_GR_ABNORML_CON_MAP(PK_ID,PK_ID_PLANT,PK_ID_DIVISION,PK_ID_INSP_CHEKITEM,PK_ID_ABNORMAL_GROUP,PK_ID_ABNORMAL_CONDITION,MIN_TOLERANCE_VALUE,MAX_TOLERANCE_VALUE,PK_ID_UOM,IS_QUANTIFY_STANDARD,IS_ACTIVE,DISPLAY_SEQUENCE) VALUES(" + pkId + "," + pkIdPlant + "," + pkIdDivision + "," + pkIdChkItem + "," + pkIdAblGrp + "," + pkIdAblCon + "," + minTolerance + "," + maxTolerance + "," + pkIdUOM + "," + isQuantifyStandard + "," + isActive + "," + displaySequence + ");";

                                DataRow drSyncDetails = oDtQuerySync.NewRow();
                                drSyncDetails["QUERY_STRING"] = InsertQry;
                                drSyncDetails["TABLE_NAME"] = "TB_M_CHKITEM_GR_ABNORML_CON_MAP";
                                drSyncDetails["ID"] = pkId;
                                drSyncDetails["IMAGE_CONTENT"] = "";
                                drSyncDetails["FILE_PATH"] = "";
                                drSyncDetails["PLANT_CD"] = plantCode;
                                drSyncDetails["GROUP_ID"] = "";
                                drSyncDetails["PK_ID_DIVISION"] = divisionPkId;

                                oDtQuerySync.Rows.Add(drSyncDetails);
                            }
                            oDsQuerySync.Tables.Add(oDtQuerySync);
                        }
                        #endregion
                    }
                    else
                    {
                        oDsQuerySync.Tables.Add(oDtQuerySync);
                    }

                    #region DB Insertion - Sync Table

                    using (SqlBulkCopy sqlbc = new SqlBulkCopy(sqlConn))
                    {
                        sqlbc.DestinationTableName = "TB_M_PROCESS_MASTER_SYNC";
                        sqlbc.ColumnMappings.Add("QUERY_STRING", "QUERY_STRING");
                        sqlbc.ColumnMappings.Add("TABLE_NAME", "TABLE_NAME");
                        sqlbc.ColumnMappings.Add("ID", "ID");
                        sqlbc.ColumnMappings.Add("IMAGE_CONTENT", "IMAGE_CONTENT");
                        sqlbc.ColumnMappings.Add("FILE_PATH", "FILE_PATH");
                        sqlbc.ColumnMappings.Add("PLANT_CD", "PLANT_CD");
                        sqlbc.ColumnMappings.Add("GROUP_ID", "GROUP_ID");
                        sqlbc.ColumnMappings.Add("PK_ID_DIVISION", "PK_ID_DIVISION");
                        sqlbc.WriteToServer(oDsQuerySync.Tables[0]);
                    }
                    #endregion

                    if (uploadedFiles != null && uploadedFiles.Count > 0)
                    {
                        foreach (string tmpImg in uploadedFiles)
                        {
                            System.IO.FileInfo chkItemFile = new System.IO.FileInfo(tmpImg);
                            // Check if file is there  
                            if (chkItemFile.Exists)
                            {
                                chkItemFile.Delete();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                op.returnValue = -2;
                op.returnMessage = ex.Message;
                string delQuery = string.Empty;
                List<string> deleteQueries = new List<string>();

                if (chkConMapPkIds != null && chkConMapPkIds.Count > 0)
                {
                    string deleteIdsOfConMapIds = string.Join(",", chkConMapPkIds);
                    delQuery = @"DELETE FROM TB_M_CHKITEM_GR_ABNORML_CON_MAP WHERE PK_ID IN(" + deleteIdsOfConMapIds + ")";
                    deleteQueries.Add(delQuery);
                    delQuery = @"DELETE FROM TB_M_PROCESS_MASTER_SYNC WHERE ID IN(" + deleteIdsOfConMapIds + ") AND TABLE_NAME ='TB_M_CHKITEM_GR_ABNORML_CON_MAP'";
                    deleteQueries.Add(delQuery);
                }
                if (tmpInspCheckItem != null && tmpInspCheckItem.Count > 0)
                {
                    string deleteIdsOfChkItms = string.Join(",", tmpInspCheckItem.Select(x => x.PK_ID));
                    delQuery = @"DELETE FROM TB_M_INSP_CHECKITEM WHERE PK_ID IN(" + deleteIdsOfChkItms + ")";
                    deleteQueries.Add(delQuery);
                    delQuery = @"DELETE FROM TB_M_PROCESS_MASTER_SYNC WHERE ID IN(" + deleteIdsOfChkItms + ") AND TABLE_NAME ='TB_M_INSP_CHECKITEM'";
                    deleteQueries.Add(delQuery);
                }
                
                rc = dbc.ExecuteSql(ref errorMessage, deleteQueries);
            }

            return rc;
        }
    }
}
