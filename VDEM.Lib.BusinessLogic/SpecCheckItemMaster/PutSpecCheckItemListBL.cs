using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SpecCheckItemMaster;
using System.Collections.Generic;
using System;
using System.Data.SqlClient;
using System.Data;
using System.Linq;

namespace VDEM.Lib.BusinessLogic.SpecCheckItemMaster
{
    public class PutSpecCheckItemListBL : BusinessLogicBC
    {
        public PutSpecCheckItemListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a list of users
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutSpecCheckItemListOld(ref PutSpecCheckItemListIP ip, ref PutSpecCheckItemListOP op)
        {
            List<TB_M_SPEC_CHECKLIST_MASTER> tmpSpecCheckItem = new List<TB_M_SPEC_CHECKLIST_MASTER>();
            for (int i = 0; i < ip.specCheckItemMaster.Count; i++)
            {
                ip.specCheckItemMaster[i].UPDATE_BY = "Chethan";
                ip.specCheckItemMaster[i].UPDATE_DATE = DateTime.Now;
                ip.specCheckItemMaster[i].CREATED_DATE = DateTime.Now;
                ip.specCheckItemMaster[i].CREATED_BY = "Chethan";
                ip.specCheckItemMaster[i].IS_ACTIVE = true;
                ip.specCheckItemMaster[i].SOURCETYPE = "M";
                ip.specCheckItemMaster[i].MANUFACTURING_PROCESS_CATEGORY = string.Empty;

            }
            tmpSpecCheckItem = ip.specCheckItemMaster;

            rc = dbc.Save(ref errorMessage, ref tmpSpecCheckItem);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.specCheckItemMaster = tmpSpecCheckItem;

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
        /// Business logic to create a list of users
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutSpecCheckItemList(ref PutSpecCheckItemListIP ip, ref PutSpecCheckItemListOP op)
        {
            string imageContent = string.Empty;
            string filePath = string.Empty;
            DataSet oDsSpecItems = new DataSet();
            DataTable oDtSpecItem = new DataTable();
            DataTable oDtUnSyncSpecCheckItem = new DataTable();
            DataSet oDsQuerySync = new DataSet();
            DataTable oDtQuerySync = new DataTable();
            DataSet oDsSpecCondition = new DataSet();
            DataTable oDtSpecCondition = new DataTable();
            DataTable oDtUnSyncSpecCondition = new DataTable();
            List<decimal> specConditionPkIds = new List<decimal>();
            List<decimal> specChkItmIdWithPhoto = new List<decimal>();
            List<TB_M_SPEC_CHECKLIST_MASTER> tmpSpecCheckItem = new List<TB_M_SPEC_CHECKLIST_MASTER>();
            List<string> uploadedFiles = new List<string>();
            List<TB_M_SPEC_CONDITION> distinctspecItemWithCondition = new List<TB_M_SPEC_CONDITION>();
            string plantpkid;
            try
            {
                SqlConnection sqlConn = new SqlConnection(ip.databaseCon);

                if (ip.specCheckItemMaster.Count > 0)
                {

                    #region Columns - TB_M_SPEC_CHECKLIST_MASTER

                    oDtSpecItem.Columns.Add("PK_ID_DEPARTMENT", typeof(decimal));
                    oDtSpecItem.Columns.Add("PK_ID_INSPECTION_LINE", typeof(decimal));
                    oDtSpecItem.Columns.Add("PK_ID_MODEL_CODE", typeof(decimal));
                    oDtSpecItem.Columns.Add("PK_ID_VEHICLE_AREA", typeof(decimal));
                    oDtSpecItem.Columns.Add("PK_ID_INSPECTION_METHOD", typeof(decimal));
                    oDtSpecItem.Columns.Add("PK_ID_INSPECTION_FREQUENCY", typeof(decimal));
                    oDtSpecItem.Columns.Add("PK_ID_DEFECT_RANK", typeof(decimal));
                    oDtSpecItem.Columns.Add("PK_ID_DEFECT_PRIORITY", typeof(decimal));
                    oDtSpecItem.Columns.Add("PK_ID_DEFECT_RESPONSIBILITY", typeof(decimal));
                    oDtSpecItem.Columns.Add("PK_ID_VEHICLE_ZONE", typeof(decimal));
                    oDtSpecItem.Columns.Add("PK_ID_VEHICLE_SYSTEM", typeof(decimal));
                    oDtSpecItem.Columns.Add("PK_ID_VEHICLE_FUNCTION", typeof(decimal));
                    oDtSpecItem.Columns.Add("PK_ID_RE_INSPECTION_LOCATION", typeof(decimal));
                    oDtSpecItem.Columns.Add("SPEC_CHECK_ITEM_NAME");
                    oDtSpecItem.Columns.Add("CVIS_NO");
                    oDtSpecItem.Columns.Add("MANUFACTURING_LINE");
                    oDtSpecItem.Columns.Add("MANUFACTURING_PROCESS");
                    oDtSpecItem.Columns.Add("MANUFACTURING_PROCESS_CATEGORY");
                    oDtSpecItem.Columns.Add("TEBA");
                    oDtSpecItem.Columns.Add("SOURCETYPE");
                    oDtSpecItem.Columns.Add("IS_ACTIVE", typeof(Boolean));
                    oDtSpecItem.Columns.Add("CREATED_BY");
                    oDtSpecItem.Columns.Add("CREATED_DATE", typeof(DateTime));
                    oDtSpecItem.Columns.Add("UPDATE_BY");
                    oDtSpecItem.Columns.Add("UPDATE_DATE", typeof(DateTime));
                    oDtSpecItem.Columns.Add("PK_ID_PLANT", typeof(decimal));
                    oDtSpecItem.Columns.Add("PK_ID_DIVISION", typeof(decimal));
                    oDtSpecItem.Columns.Add("PK_ID_MANUFACTURING_PROCESS_CATEGORY", typeof(decimal));
                    oDtSpecItem.Columns.Add("PK_ID_AREA_MAIN", typeof(decimal));
                    oDtSpecItem.Columns.Add("JKK");
                    oDtSpecItem.Columns.Add("WISNO");
                    oDtSpecItem.Columns.Add("GALC_FLAG", typeof(Boolean));
                    oDtSpecItem.Columns.Add("GALC_STD_FIELD");
                    oDtSpecItem.Columns.Add("PART_SCAN_FLAG", typeof(Boolean));
                    oDtSpecItem.Columns.Add("PK_ID_SPEC_ELEMENT", typeof(decimal));
                    oDtSpecItem.Columns.Add("IS_VHMS", typeof(Boolean));

                    #endregion

                    #region Assign data to dataset - TB_M_SPEC_CHECKLIST_MASTER

                    for (int i = 0; i < ip.specCheckItemMaster.Count; i++)
                    {
                        DataRow specChkItem = oDtSpecItem.NewRow();
                        specChkItem["PK_ID_DEPARTMENT"] = ip.specCheckItemMaster[i].PK_ID_DEPARTMENT;
                        specChkItem["PK_ID_INSPECTION_LINE"] = ip.specCheckItemMaster[i].PK_ID_INSPECTION_LINE;
                        specChkItem["PK_ID_MODEL_CODE"] = ip.specCheckItemMaster[i].PK_ID_MODEL_CODE;
                        //specChkItem["PK_ID_VEHICLE_AREA"] = ip.specCheckItemMaster[i].PK_ID_VEHICLE_AREA != null ? ip.specCheckItemMaster[i].PK_ID_VEHICLE_AREA : 0;
                        specChkItem["PK_ID_INSPECTION_METHOD"] = ip.specCheckItemMaster[i].PK_ID_INSPECTION_METHOD;
                        specChkItem["PK_ID_INSPECTION_FREQUENCY"] = ip.specCheckItemMaster[i].PK_ID_INSPECTION_FREQUENCY;
                        specChkItem["PK_ID_DEFECT_RANK"] = ip.specCheckItemMaster[i].PK_ID_DEFECT_RANK;
                        specChkItem["PK_ID_DEFECT_PRIORITY"] = ip.specCheckItemMaster[i].PK_ID_DEFECT_PRIORITY != null ? ip.specCheckItemMaster[i].PK_ID_DEFECT_PRIORITY : 0;
                        specChkItem["PK_ID_DEFECT_RESPONSIBILITY"] = ip.specCheckItemMaster[i].PK_ID_DEFECT_RESPONSIBILITY;
                        specChkItem["PK_ID_VEHICLE_ZONE"] = ip.specCheckItemMaster[i].PK_ID_VEHICLE_ZONE;
                        specChkItem["PK_ID_VEHICLE_SYSTEM"] = ip.specCheckItemMaster[i].PK_ID_VEHICLE_SYSTEM;
                        specChkItem["PK_ID_VEHICLE_FUNCTION"] = ip.specCheckItemMaster[i].PK_ID_VEHICLE_FUNCTION;
                        specChkItem["PK_ID_RE_INSPECTION_LOCATION"] = ip.specCheckItemMaster[i].PK_ID_RE_INSPECTION_LOCATION;
                        specChkItem["SPEC_CHECK_ITEM_NAME"] = ip.specCheckItemMaster[i].SPEC_CHECK_ITEM_NAME;
                        specChkItem["CVIS_NO"] = ip.specCheckItemMaster[i].CVIS_NO != null ? ip.specCheckItemMaster[i].CVIS_NO : string.Empty;
                        specChkItem["MANUFACTURING_LINE"] = ip.specCheckItemMaster[i].MANUFACTURING_LINE != null ? ip.specCheckItemMaster[i].MANUFACTURING_LINE : string.Empty;
                        specChkItem["MANUFACTURING_PROCESS"] = ip.specCheckItemMaster[i].MANUFACTURING_PROCESS != null ? ip.specCheckItemMaster[i].MANUFACTURING_PROCESS : string.Empty;
                        specChkItem["MANUFACTURING_PROCESS_CATEGORY"] = ip.specCheckItemMaster[i].MANUFACTURING_PROCESS_CATEGORY != null ? ip.specCheckItemMaster[i].MANUFACTURING_PROCESS_CATEGORY : string.Empty;
                        specChkItem["TEBA"] = ip.specCheckItemMaster[i].TEBA != null ? ip.specCheckItemMaster[i].TEBA : string.Empty;
                        specChkItem["SOURCETYPE"] = ip.specCheckItemMaster[i].SOURCETYPE;
                        specChkItem["IS_ACTIVE"] = ip.specCheckItemMaster[i].IS_ACTIVE;
                        specChkItem["CREATED_BY"] = ip.specCheckItemMaster[i].CREATED_BY;
                        specChkItem["CREATED_DATE"] = DateTime.Now;
                        specChkItem["UPDATE_BY"] = ip.specCheckItemMaster[i].UPDATE_BY;
                        specChkItem["UPDATE_DATE"] = DateTime.Now;
                        specChkItem["PK_ID_PLANT"] = ip.specCheckItemMaster[i].PK_ID_PLANT;
                        specChkItem["PK_ID_DIVISION"] = ip.specCheckItemMaster[i].PK_ID_DIVISION;
                        specChkItem["PK_ID_MANUFACTURING_PROCESS_CATEGORY"] = ip.specCheckItemMaster[i].PK_ID_MANUFACTURING_PROCESS_CATEGORY;
                        specChkItem["PK_ID_AREA_MAIN"] = ip.specCheckItemMaster[i].PK_ID_AREA_MAIN;
                        specChkItem["JKK"] = ip.specCheckItemMaster[i].JKK;
                        specChkItem["WISNO"] = ip.specCheckItemMaster[i].WISNO;
                        specChkItem["GALC_FLAG"] = ip.specCheckItemMaster[i].GALC_FLAG;
                        specChkItem["GALC_STD_FIELD"] = ip.specCheckItemMaster[i].GALC_STD_FIELD;
                        specChkItem["PART_SCAN_FLAG"] = ip.specCheckItemMaster[i].PART_SCAN_FLAG;
                        specChkItem["PK_ID_SPEC_ELEMENT"] = ip.specCheckItemMaster[i].PK_ID_SPEC_ELEMENT != null ? ip.specCheckItemMaster[i].PK_ID_SPEC_ELEMENT : 0;
                        specChkItem["IS_VHMS"] = (ip.specCheckItemMaster[i].PK_ID_DEFECT_RANK == 1 || ip.specCheckItemMaster[i].PK_ID_DEFECT_RANK == 2) ? 1 : 0;
                        oDtSpecItem.Rows.Add(specChkItem);
                    }
                    oDsSpecItems.Tables.Add(oDtSpecItem);

                    #endregion

                    #region DB Insertion - TB_M_SPEC_CHECKLIST_MASTER

                    sqlConn.Open();
                    using (SqlBulkCopy sqlbc = new SqlBulkCopy(sqlConn))
                    {
                        sqlbc.DestinationTableName = "TB_M_SPEC_CHECKLIST_MASTER";
                        sqlbc.ColumnMappings.Add("PK_ID_DEPARTMENT", "PK_ID_DEPARTMENT");
                        sqlbc.ColumnMappings.Add("PK_ID_INSPECTION_LINE", "PK_ID_INSPECTION_LINE");
                        sqlbc.ColumnMappings.Add("PK_ID_MODEL_CODE", "PK_ID_MODEL_CODE");
                        //sqlbc.ColumnMappings.Add("PK_ID_VEHICLE_AREA", "PK_ID_VEHICLE_AREA");
                        sqlbc.ColumnMappings.Add("PK_ID_INSPECTION_METHOD", "PK_ID_INSPECTION_METHOD");
                        sqlbc.ColumnMappings.Add("PK_ID_INSPECTION_FREQUENCY", "PK_ID_INSPECTION_FREQUENCY");
                        sqlbc.ColumnMappings.Add("PK_ID_DEFECT_RANK", "PK_ID_DEFECT_RANK");
                        sqlbc.ColumnMappings.Add("PK_ID_DEFECT_PRIORITY", "PK_ID_DEFECT_PRIORITY");
                        sqlbc.ColumnMappings.Add("PK_ID_DEFECT_RESPONSIBILITY", "PK_ID_DEFECT_RESPONSIBILITY");
                        sqlbc.ColumnMappings.Add("PK_ID_VEHICLE_ZONE", "PK_ID_VEHICLE_ZONE");
                        sqlbc.ColumnMappings.Add("PK_ID_VEHICLE_SYSTEM", "PK_ID_VEHICLE_SYSTEM");
                        sqlbc.ColumnMappings.Add("PK_ID_VEHICLE_FUNCTION", "PK_ID_VEHICLE_FUNCTION");
                        sqlbc.ColumnMappings.Add("PK_ID_RE_INSPECTION_LOCATION", "PK_ID_RE_INSPECTION_LOCATION");
                        sqlbc.ColumnMappings.Add("SPEC_CHECK_ITEM_NAME", "SPEC_CHECK_ITEM_NAME");
                        sqlbc.ColumnMappings.Add("CVIS_NO", "CVIS_NO");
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
                        sqlbc.ColumnMappings.Add("GALC_FLAG", "GALC_FLAG");
                        sqlbc.ColumnMappings.Add("GALC_STD_FIELD", "GALC_STD_FIELD");
                        sqlbc.ColumnMappings.Add("PART_SCAN_FLAG", "PART_SCAN_FLAG");
                        sqlbc.ColumnMappings.Add("PK_ID_SPEC_ELEMENT", "PK_ID_SPEC_ELEMENT");
                        sqlbc.ColumnMappings.Add("IS_VHMS", "IS_VHMS");
                        sqlbc.WriteToServer(oDsSpecItems.Tables[0]);
                    }
                    #endregion

                    #region Fetch Inserted records with PK_ID

                    whereCondition = " WHERE PK_ID NOT IN(select distinct ID from TB_M_PROCESS_MASTER_SYNC where table_name = 'TB_M_SPEC_CHECKLIST_MASTER') ORDER BY PK_ID";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecCheckItem);
                    if (rc < 0)
                    {
                        throw new Exception(errorMessage);
                    }

                    if (ip.specConditionMaster != null && ip.specConditionMaster.Count > 0)
                    {
                        ip.specConditionMaster = ip.specConditionMaster.GroupBy(m => new { m.PK_ID_SPEC_CHECKITEM, m.SPEC_CONDITION }).Select(group => group.First()).ToList();
                        for (int Counter = 0; Counter < ip.specConditionMaster.Count; Counter++)
                        {
                            if ((int)(ip.specConditionMaster[Counter].PK_ID_SPEC_CHECKITEM - 2) <= tmpSpecCheckItem.Count - 1)
                            {
                                ip.specConditionMaster[Counter].IS_VHMS = tmpSpecCheckItem[(int)ip.specConditionMaster[Counter].PK_ID_SPEC_CHECKITEM - 2].IS_VHMS;
                                ip.specConditionMaster[Counter].PK_ID_SPEC_CHECKITEM = tmpSpecCheckItem[(int)ip.specConditionMaster[Counter].PK_ID_SPEC_CHECKITEM - 2].PK_ID;
                                
                            }
                        }

                        distinctspecItemWithCondition = ip.specConditionMaster.GroupBy(m => new { m.PK_ID_SPEC_CHECKITEM }).Select(group => group.First()).ToList();

                        List<TB_M_SPEC_CHECKLIST_MASTER> tmpSpecCheckItemWithGALC = new List<TB_M_SPEC_CHECKLIST_MASTER>();
                        tmpSpecCheckItemWithGALC = tmpSpecCheckItem.Where(x => x.GALC_FLAG == true).ToList();

                        List<TB_M_SPEC_CHECKLIST_MASTER> tmpSpecCheckItemWithPartFlag = new List<TB_M_SPEC_CHECKLIST_MASTER>();
                        tmpSpecCheckItemWithPartFlag = tmpSpecCheckItem.Where(x => x.PART_SCAN_FLAG == true).ToList();

                        for (int DistinctCounter = 0; DistinctCounter < distinctspecItemWithCondition.Count; DistinctCounter++)
                        {
                            //Checking whether check item is GALC
                            List<TB_M_SPEC_CHECKLIST_MASTER> tmpGalc = new List<TB_M_SPEC_CHECKLIST_MASTER>();
                            tmpGalc = tmpSpecCheckItemWithGALC.Where(x => x.PK_ID == distinctspecItemWithCondition[DistinctCounter].PK_ID_SPEC_CHECKITEM).ToList();

                            List<TB_M_SPEC_CHECKLIST_MASTER> tmpPartFlag = new List<TB_M_SPEC_CHECKLIST_MASTER>();
                            tmpPartFlag = tmpSpecCheckItemWithPartFlag.Where(x => x.PK_ID == distinctspecItemWithCondition[DistinctCounter].PK_ID_SPEC_CHECKITEM).ToList();

                            if (tmpGalc.Count == 0 && tmpPartFlag.Count == 0)
                            {
                                TB_M_SPEC_CONDITION ospecConditionDefault = new TB_M_SPEC_CONDITION();
                                ospecConditionDefault.PK_ID_SPEC_CHECKITEM = distinctspecItemWithCondition[DistinctCounter].PK_ID_SPEC_CHECKITEM;
                                ospecConditionDefault.IS_ACTIVE = distinctspecItemWithCondition[DistinctCounter].IS_ACTIVE;
                                ospecConditionDefault.CREATED_BY = distinctspecItemWithCondition[DistinctCounter].CREATED_BY;
                                ospecConditionDefault.UPDATE_BY = distinctspecItemWithCondition[DistinctCounter].UPDATE_BY;
                                ospecConditionDefault.ADDED_SOURCE_TYPE = distinctspecItemWithCondition[DistinctCounter].ADDED_SOURCE_TYPE;
                                ospecConditionDefault.SPEC_CONDITION = "Out Of Spec";
                                ospecConditionDefault.PHOTO_PATH = "NoneOfTheAboveSpecImage.jpg";
                                ospecConditionDefault.PK_ID_PLANT = distinctspecItemWithCondition[DistinctCounter].PK_ID_PLANT;
                                ospecConditionDefault.PK_ID_ABNORMAL_CONDITION = null;
                                ospecConditionDefault.PK_ID_DEFECT_CATEGORY = null;
                                ospecConditionDefault.DISPLAY_SEQUENCE = 0;
                                ospecConditionDefault.IS_VHMS = false;
                                ip.specConditionMaster.Add(ospecConditionDefault);
                            }
                        }
                    }

                    string strQuery = @"SELECT SCM.PK_ID,SCM.PK_ID_DEPARTMENT,SCM.SPEC_CHECK_ITEM_NAME,SCM.IS_ACTIVE,PM.PLANT_CD,DM.PK_ID AS PK_ID_DIVISION,ISNULL(SCM.GALC_FLAG,0) GALC_FLAG,
                                        ISNULL(SCM.GALC_STD_FIELD,'') GALC_STD_FIELD,ISNULL(SCM.PART_SCAN_FLAG,0) PART_SCAN_FLAG FROM TB_M_SPEC_CHECKLIST_MASTER SCM 
                                        JOIN TB_M_MODEL_MASTER MM ON SCM.PK_ID_MODEL_CODE = MM.PK_ID
                                        JOIN TB_M_PLANT_MASTER PM ON MM.PK_ID_PLANT = PM.PK_ID
                                        JOIN TB_M_DIVISION_MASTER DM ON SCM.PK_ID_DIVISION = DM.PK_ID
                                        WHERE SCM.PK_ID NOT IN(SELECT ID FROM TB_M_PROCESS_MASTER_SYNC WHERE TABLE_NAME = 'TB_M_SPEC_CHECKLIST_MASTER') ORDER BY SCM.PK_ID";
                    rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oDtUnSyncSpecCheckItem);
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

                    if (oDtUnSyncSpecCheckItem != null && oDtUnSyncSpecCheckItem.Rows != null && oDtUnSyncSpecCheckItem.Rows.Count > 0)
                    {
                        TB_M_PLANT_MASTER tmpplant = new TB_M_PLANT_MASTER();
                        whereCondition = "WHERE PLANT_CD='" + oDtUnSyncSpecCheckItem.Rows[0]["PLANT_CD"].ToString() + "'";
                        rc = dbc.Select(ref errorMessage,whereCondition, ref tmpplant);
                        if (rc < 0)
                        {
                            log.Error(errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                        plantpkid = tmpplant.PK_ID.ToString();
                        foreach (DataRow dr in oDtUnSyncSpecCheckItem.Rows)
                        {
                            decimal pkId = 0;
                            decimal isActive = 0;
                            decimal GALCFlag = 0;
                            decimal PartScanFlag = 0;
                            string InsertQry = string.Empty;
                            string plantCode = dr["PLANT_CD"].ToString();
                            string divisionPkId = dr["PK_ID_DIVISION"].ToString();
                            string deptPkId = dr["PK_ID_DEPARTMENT"].ToString();
                            string SpecChkItem = dr["SPEC_CHECK_ITEM_NAME"].ToString();
                            string GALCCondition = dr["GALC_STD_FIELD"].ToString();
                            decimal.TryParse(dr["PK_ID"].ToString(), out pkId);
                            if (dr["IS_ACTIVE"].ToString() == "True")
                            {
                                isActive = 1;
                            }
                            if (dr["GALC_FLAG"].ToString() == "True")
                            {
                                GALCFlag = 1;
                            }
                            if (dr["PART_SCAN_FLAG"].ToString() == "True")
                            {
                                PartScanFlag = 1;
                            }

                            SpecChkItem = SpecChkItem.Replace("'", "''");

                            InsertQry = @"INSERT INTO TB_M_SPEC_CHECKLIST_MASTER(PK_ID,SPEC_CHECK_ITEM_NAME,IS_ACTIVE,GALC_FLAG,GALC_STD_FIELD,PART_SCAN_FLAG,PK_ID_PLANT,PK_ID_DIVISION,PK_ID_DEPARTMENT) VALUES({0},'{1}',{2},{3},'{4}',{5},{6},{7},{8})";
                            List<string> sparams = new List<string>();
                            sparams.Add(pkId.ToString());
                            sparams.Add(SpecChkItem);
                            sparams.Add(isActive.ToString());
                            sparams.Add(GALCFlag.ToString());
                            sparams.Add(GALCCondition);
                            sparams.Add(PartScanFlag.ToString());
                            sparams.Add(plantpkid);
                            sparams.Add(divisionPkId);
                            sparams.Add(deptPkId);
                            InsertQry = string.Format(InsertQry, sparams.ToArray());

                            //InsertQry = @"INSERT INTO TB_M_SPEC_CHECKLIST_MASTER(PK_ID,SPEC_CHECK_ITEM_NAME,IS_ACTIVE) VALUES(" + pkId + ",'" + SpecChkItem + "'," + isActive + ");";

                            DataRow drSyncDetails = oDtQuerySync.NewRow();
                            drSyncDetails["QUERY_STRING"] = InsertQry;
                            drSyncDetails["TABLE_NAME"] = "TB_M_SPEC_CHECKLIST_MASTER";
                            drSyncDetails["ID"] = pkId;
                            drSyncDetails["IMAGE_CONTENT"] = "";
                            drSyncDetails["FILE_PATH"] = "";
                            drSyncDetails["PLANT_CD"] = plantCode;
                            drSyncDetails["GROUP_ID"] = "";
                            drSyncDetails["PK_ID_DIVISION"] = divisionPkId;

                            oDtQuerySync.Rows.Add(drSyncDetails);
                        }
                    }
                    #endregion


                    if (ip.specConditionMaster.Count > 0)
                    {
                        #region Columns - TB_M_SPEC_CONDITION

                        oDtSpecCondition = new DataTable();
                        oDtSpecCondition.Columns.Add("PK_ID_SPEC_CHECKITEM", typeof(decimal));
                        oDtSpecCondition.Columns.Add("SPEC_CONDITION");
                        oDtSpecCondition.Columns.Add("PK_ID_DEFECT_CATEGORY", typeof(decimal));
                        oDtSpecCondition.Columns.Add("PHOTO_PATH");
                        oDtSpecCondition.Columns.Add("ADDED_SOURCE_TYPE");
                        oDtSpecCondition.Columns.Add("STANDARD_CONDITION");
                        oDtSpecCondition.Columns.Add("STD_CONDITION_RANGE");
                        oDtSpecCondition.Columns.Add("STD_COND_RANGE_1");
                        oDtSpecCondition.Columns.Add("STD_COND_RANGE_2");
                        oDtSpecCondition.Columns.Add("CONDITION");
                        oDtSpecCondition.Columns.Add("COND_1");
                        oDtSpecCondition.Columns.Add("IS_ACTIVE", typeof(Boolean));
                        oDtSpecCondition.Columns.Add("CREATED_BY");
                        oDtSpecCondition.Columns.Add("CREATED_DATE", typeof(DateTime));
                        oDtSpecCondition.Columns.Add("UPDATE_BY");
                        oDtSpecCondition.Columns.Add("UPDATE_DATE", typeof(DateTime));
                        oDtSpecCondition.Columns.Add("AB_CONDITION");
                        oDtSpecCondition.Columns.Add("DISPLAY_SEQUENCE");
                        oDtSpecCondition.Columns.Add("PK_ID_ABNORMAL_CONDITION", typeof(decimal));
                        oDtSpecCondition.Columns.Add("PK_ID_PLANT");
                        oDtSpecCondition.Columns.Add("IS_VHMS");
                        //oDtSpecCondition.Columns.Add("PK_ID_DIVISION");

                        #endregion

                        #region Assign data to dataset - TB_M_SPEC_CONDITION

                        for (int i = 0; i < ip.specConditionMaster.Count; i++)
                        {
                            DataRow specCondition = oDtSpecCondition.NewRow();
                            specCondition["PK_ID_SPEC_CHECKITEM"] = ip.specConditionMaster[i].PK_ID_SPEC_CHECKITEM;
                            specCondition["SPEC_CONDITION"] = ip.specConditionMaster[i].SPEC_CONDITION;
                            specCondition["PK_ID_DEFECT_CATEGORY"] = ip.specConditionMaster[i].PK_ID_DEFECT_CATEGORY ?? (object)DBNull.Value;
                            specCondition["PHOTO_PATH"] = ip.specConditionMaster[i].PHOTO_PATH != null ? ip.specConditionMaster[i].PHOTO_PATH : string.Empty;
                            specCondition["ADDED_SOURCE_TYPE"] = ip.specConditionMaster[i].ADDED_SOURCE_TYPE;
                            specCondition["STANDARD_CONDITION"] = ip.specConditionMaster[i].STANDARD_CONDITION == null ? string.Empty : ip.specConditionMaster[i].STANDARD_CONDITION;
                            specCondition["STD_CONDITION_RANGE"] = ip.specConditionMaster[i].STD_CONDITION_RANGE == null ? string.Empty : ip.specConditionMaster[i].STD_CONDITION_RANGE;
                            specCondition["STD_COND_RANGE_1"] = ip.specConditionMaster[i].STD_COND_RANGE_1 = string.IsNullOrWhiteSpace(ip.specConditionMaster[i].STD_COND_RANGE_1) ? string.Empty : ip.specConditionMaster[i].STD_COND_RANGE_1 == "-" ? string.Empty : ip.specConditionMaster[i].STD_COND_RANGE_1;
                            specCondition["STD_COND_RANGE_2"] = ip.specConditionMaster[i].STD_COND_RANGE_2 = string.IsNullOrWhiteSpace(ip.specConditionMaster[i].STD_COND_RANGE_2) ? string.Empty : ip.specConditionMaster[i].STD_COND_RANGE_2 == "-" ? string.Empty : ip.specConditionMaster[i].STD_COND_RANGE_2;
                            specCondition["IS_ACTIVE"] = ip.specConditionMaster[i].IS_ACTIVE;
                            specCondition["CREATED_BY"] = ip.specConditionMaster[i].CREATED_BY;
                            specCondition["CREATED_DATE"] = DateTime.Now;
                            specCondition["UPDATE_BY"] = ip.specConditionMaster[i].UPDATE_BY;
                            specCondition["UPDATE_DATE"] = DateTime.Now;
                            specCondition["CONDITION"] = ip.specConditionMaster[i].CONDITION == null ? string.Empty : ip.specConditionMaster[i].CONDITION;
                            specCondition["COND_1"] = ip.specConditionMaster[i].COND_1 == null ? string.Empty : ip.specConditionMaster[i].COND_1;
                            specCondition["AB_CONDITION"] = ip.specConditionMaster[i].AB_CONDITION;
                            specCondition["DISPLAY_SEQUENCE"] = ip.specConditionMaster[i].DISPLAY_SEQUENCE;
                            specCondition["PK_ID_ABNORMAL_CONDITION"] = ip.specConditionMaster[i].PK_ID_ABNORMAL_CONDITION ?? (object)DBNull.Value;
                            specCondition["PK_ID_PLANT"] = ip.specConditionMaster[i].PK_ID_PLANT;
                            specCondition["IS_VHMS"] = ip.specConditionMaster[i].IS_VHMS;
                            // specCondition["PK_ID_DIVISION"] = ip.specConditionMaster[i].PK_ID_DIVISION;

                            oDtSpecCondition.Rows.Add(specCondition);
                        }
                        oDsSpecCondition.Tables.Add(oDtSpecCondition);

                        #endregion

                        #region DB Insertion - TB_M_SPEC_CONDITION

                        using (SqlBulkCopy sqlbc = new SqlBulkCopy(sqlConn))
                        {
                            sqlbc.DestinationTableName = "TB_M_SPEC_CONDITION";
                            sqlbc.ColumnMappings.Add("PK_ID_SPEC_CHECKITEM", "PK_ID_SPEC_CHECKITEM");
                            sqlbc.ColumnMappings.Add("SPEC_CONDITION", "SPEC_CONDITION");
                            sqlbc.ColumnMappings.Add("PK_ID_DEFECT_CATEGORY", "PK_ID_DEFECT_CATEGORY");
                            sqlbc.ColumnMappings.Add("PHOTO_PATH", "PHOTO_PATH");
                            sqlbc.ColumnMappings.Add("ADDED_SOURCE_TYPE", "ADDED_SOURCE_TYPE");
                            sqlbc.ColumnMappings.Add("STANDARD_CONDITION", "STANDARD_CONDITION");
                            sqlbc.ColumnMappings.Add("STD_CONDITION_RANGE", "STD_CONDITION_RANGE");
                            sqlbc.ColumnMappings.Add("STD_COND_RANGE_1", "STD_COND_RANGE_1");
                            sqlbc.ColumnMappings.Add("STD_COND_RANGE_2", "STD_COND_RANGE_2");
                            sqlbc.ColumnMappings.Add("CONDITION", "CONDITION");
                            sqlbc.ColumnMappings.Add("COND_1", "COND_1");
                            sqlbc.ColumnMappings.Add("IS_ACTIVE", "IS_ACTIVE");
                            sqlbc.ColumnMappings.Add("CREATED_BY", "CREATED_BY");
                            sqlbc.ColumnMappings.Add("CREATED_DATE", "CREATED_DATE");
                            sqlbc.ColumnMappings.Add("UPDATE_BY", "UPDATE_BY");
                            sqlbc.ColumnMappings.Add("UPDATE_DATE", "UPDATE_DATE");
                            sqlbc.ColumnMappings.Add("AB_CONDITION", "AB_CONDITION");
                            sqlbc.ColumnMappings.Add("DISPLAY_SEQUENCE", "DISPLAY_SEQUENCE");
                            sqlbc.ColumnMappings.Add("PK_ID_ABNORMAL_CONDITION", "PK_ID_ABNORMAL_CONDITION");
                            sqlbc.ColumnMappings.Add("PK_ID_PLANT", "PK_ID_PLANT");
                            sqlbc.ColumnMappings.Add("IS_VHMS", "IS_VHMS");
                            //sqlbc.ColumnMappings.Add("PK_ID_DIVISION", "PK_ID_DIVISION");
                            sqlbc.WriteToServer(oDsSpecCondition.Tables[0]);
                        }
                        #endregion

                        #region Fetch Inserted records with PK_ID

                        string strSpecConditionQuery = @"SELECT SC.PK_ID,SC.DISPLAY_SEQUENCE,SC.PK_ID_SPEC_CHECKITEM,SC.SPEC_CONDITION,SC.PHOTO_PATH,SC.STANDARD_CONDITION,SC.STD_CONDITION_RANGE,SC.STD_COND_RANGE_1,SC.STD_COND_RANGE_2,SC.CONDITION,SC.COND_1,SC.IS_ACTIVE,PM.PLANT_CD,DM.PK_ID AS PK_ID_DIVISION FROM TB_M_SPEC_CONDITION SC 
                                    JOIN TB_M_SPEC_CHECKLIST_MASTER SCM ON SC.PK_ID_SPEC_CHECKITEM = SCM.PK_ID
                                    JOIN TB_M_MODEL_MASTER MM ON SCM.PK_ID_MODEL_CODE = MM.PK_ID
                                    JOIN TB_M_PLANT_MASTER PM ON MM.PK_ID_PLANT = PM.PK_ID
                                    JOIN TB_M_DIVISION_MASTER DM ON SCM.PK_ID_DIVISION = DM.PK_ID
									WHERE SC.PK_ID NOT IN(SELECT ID FROM TB_M_PROCESS_MASTER_SYNC WHERE TABLE_NAME = 'TB_M_SPEC_CONDITION')";
                        rc = dbc.ExecuteSql(ref errorMessage, strSpecConditionQuery, ref oDtUnSyncSpecCondition);
                        if (rc < 0)
                        {
                            throw new Exception(errorMessage);
                        }


                        #endregion

                        #region Assign data to dataset - Sync Table

                        if (oDtUnSyncSpecCondition != null && oDtUnSyncSpecCondition.Rows != null && oDtUnSyncSpecCondition.Rows.Count > 0)
                        {
                            TB_M_PLANT_MASTER tmpplant = new TB_M_PLANT_MASTER();
                            whereCondition = "WHERE PLANT_CD='" + oDtUnSyncSpecCheckItem.Rows[0]["PLANT_CD"].ToString() + "'";
                            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpplant);
                            if (rc < 0)
                            {
                                log.Error(errorMessage);
                                op.returnMessage = errorMessage;
                                op.returnValue = rc;
                                return rc;
                            }
                            plantpkid = tmpplant.PK_ID.ToString();
                            foreach (DataRow dr in oDtUnSyncSpecCondition.Rows)
                            {
                                decimal pkId = 0;
                                decimal pkIdSpecChkItem = 0;
                                decimal isActive = 0;
                                string InsertQry = string.Empty;
                                decimal displaySeq= 0;
                                string specCondition = dr["SPEC_CONDITION"].ToString();
                                string photoPath = dr["PHOTO_PATH"].ToString();
                                string stdCondition = dr["STANDARD_CONDITION"].ToString();
                                string stdRange = dr["STD_CONDITION_RANGE"].ToString();
                                string stdRange1 = dr["STD_COND_RANGE_1"].ToString();
                                string stdRange2 = dr["STD_COND_RANGE_2"].ToString();
                                string slcondition = dr["CONDITION"].ToString();
                                string slcondition1 = dr["COND_1"].ToString();
                                string plantCode = dr["PLANT_CD"].ToString();
                                string divisionPkId = dr["PK_ID_DIVISION"].ToString();
                                decimal.TryParse(dr["PK_ID"].ToString(), out pkId);
                                decimal.TryParse(dr["PK_ID_SPEC_CHECKITEM"].ToString(), out pkIdSpecChkItem);
                                decimal.TryParse(dr["DISPLAY_SEQUENCE"].ToString(), out displaySeq);
                                if (dr["IS_ACTIVE"].ToString() == "True")
                                {
                                    isActive = 1;
                                }

                                specConditionPkIds.Add(pkId);

                                if (!string.IsNullOrEmpty(photoPath))
                                {
                                    System.IO.FileInfo chkItemFile = new System.IO.FileInfo(ip.imageBulkUploadLocation + photoPath);
                                    // Check if file is there  
                                    if (chkItemFile.Exists)
                                    {
                                        string OrgFilepath = ip.specItemImagePath + pkId + "_SpecCon.jpg";
                                        byte[] filebyteArr = System.IO.File.ReadAllBytes(ip.imageBulkUploadLocation + photoPath);
                                        System.IO.File.WriteAllBytes(OrgFilepath, filebyteArr);
                                        imageContent = Convert.ToBase64String(filebyteArr);
                                        filePath = ip.specItemImagePath + pkId + "_SpecCon.jpg";
                                        specChkItmIdWithPhoto.Add(pkId);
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

                                specCondition = specCondition.Replace("'", "''");
                                if (!string.IsNullOrWhiteSpace(filePath))
                                {
                                    filePath = filePath.Replace(ip.sharedfolderpath, "");
                                }

                                //InsertQry = @"INSERT INTO TB_M_SPEC_CONDITION(PK_ID,PK_ID_SPEC_CHECKITEM,SPEC_CONDITION,PHOTO_PATH,IS_ACTIVE) VALUES({0},)";

                                InsertQry = @"INSERT INTO TB_M_SPEC_CONDITION(PK_ID,PK_ID_SPEC_CHECKITEM,SPEC_CONDITION,PHOTO_PATH,IS_ACTIVE,STANDARD_CONDITION,STD_CONDITION_RANGE,STD_COND_RANGE_1,STD_COND_RANGE_2,CONDITION,COND_1,DISPLAY_SEQUENCE,PK_ID_PLANT) VALUES(" + pkId + "," + pkIdSpecChkItem + ",'" + specCondition + "','" + filePath + "'," + isActive + ", '" + stdCondition + "' , '" + stdRange + "','" + stdRange1 + "' ,'" + stdRange2 + "' ,'" + slcondition + "' ,'" + slcondition1 + "' ," + displaySeq + "," + plantpkid + " )";

                                DataRow drSyncDetails = oDtQuerySync.NewRow();
                                drSyncDetails["QUERY_STRING"] = InsertQry;
                                drSyncDetails["TABLE_NAME"] = "TB_M_SPEC_CONDITION";
                                drSyncDetails["ID"] = pkId;
                                drSyncDetails["IMAGE_CONTENT"] = imageContent;
                                drSyncDetails["FILE_PATH"] = filePath;
                                drSyncDetails["PLANT_CD"] = plantCode;
                                drSyncDetails["GROUP_ID"] = "";
                                drSyncDetails["PK_ID_DIVISION"] = divisionPkId;



                                oDtQuerySync.Rows.Add(drSyncDetails);
                            }
                            if (specChkItmIdWithPhoto.Count > 0)
                            {
                                string specItmIdWithPhotoString = string.Join(',', specChkItmIdWithPhoto);
                                string updateQry = @"UPDATE TB_M_SPEC_CONDITION SET PHOTO_PATH = CONCAT('" + ip.specItemImagePath + "', CAST(PK_ID as nvarchar(100)) + '_SpecCon.jpg') WHERE PK_ID IN(" + specItmIdWithPhotoString + ")";
                                rc = dbc.ExecuteSql(ref errorMessage, updateQry);
                                if (rc < 0)
                                {
                                    throw new Exception(errorMessage);
                                }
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
                            if (tmpImg != ip.defaultSpecConImgLocation)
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
            }
            catch (Exception ex)
            {
                op.returnValue = -2;
                op.returnMessage = ex.Message;
                string delQuery = string.Empty;
                List<string> deleteQueries = new List<string>();

                if (specConditionPkIds != null && specConditionPkIds.Count > 0)
                {
                    string deleteIdsOfspecConditonsIds = string.Join(",", specConditionPkIds);
                    delQuery = @"DELETE FROM TB_M_SPEC_CONDITION WHERE PK_ID IN(" + deleteIdsOfspecConditonsIds + ")";
                    deleteQueries.Add(delQuery);
                    delQuery = @"DELETE FROM TB_M_PROCESS_MASTER_SYNC WHERE ID IN(" + deleteIdsOfspecConditonsIds + ") AND TABLE_NAME ='TB_M_SPEC_CONDITION'";
                    deleteQueries.Add(delQuery);
                }
                if (tmpSpecCheckItem != null && tmpSpecCheckItem.Count > 0)
                {
                    string deleteIdsOfSpecChkItms = string.Join(",", tmpSpecCheckItem.Select(x => x.PK_ID));
                    delQuery = @"DELETE FROM TB_M_SPEC_CHECKLIST_MASTER WHERE PK_ID IN(" + deleteIdsOfSpecChkItms + ")";
                    deleteQueries.Add(delQuery);
                    delQuery = @"DELETE FROM TB_M_PROCESS_MASTER_SYNC WHERE ID IN(" + deleteIdsOfSpecChkItms + ") AND TABLE_NAME ='TB_M_SPEC_CHECKLIST_MASTER'";
                    deleteQueries.Add(delQuery);
                }

                rc = dbc.ExecuteSql(ref errorMessage, deleteQueries);

                log.Error(ex.Message);
                log.Error("Error PutSpecCheckItemListBL()");
            }
            return rc;
        }
    }
}
