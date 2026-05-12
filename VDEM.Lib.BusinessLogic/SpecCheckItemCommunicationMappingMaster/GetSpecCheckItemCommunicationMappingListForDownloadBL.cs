using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SpecCheckItemCommunicationMappingMaster;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System;
using VDEM.Lib.BusinessLogic.SpecCheckItemCommunicationMappingMaster;
using DocumentFormat.OpenXml.Drawing;

namespace VDEM.Lib.BusinessLogic.SpecCheckItemCommunicationMappingMaster
{
    public class GetSpecCheckItemCommunicationMappingListforDownloadBL : BusinessLogicBC
    {
        public GetSpecCheckItemCommunicationMappingListforDownloadBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch CheckItem Mapping master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing CheckItem Mapping master data</returns>
        public int GetSpecCheckItemCommunicationMappingListforDownload(ref GetSpecCheckItemCommunicationMappingListIP ip, ref GetSpecCheckItemCommunicationMappingListForDownloadOP op)
        {

            {
                DataTable tmpDefectsForLine = new DataTable();
                string SqlQuery = @"SELECT
                                        PM.PLANT_NAME AS 'Insp_Plant', 
                                        IM.DIVISION_NAME  AS 'Insp_Division', 
                                        DM.USER_DEPARTMENT_NAME  AS 'Insp_Dept', 
                                        LM.LINE_NAME  AS 'Insp_Line', 
                                        MM.MODEL_NAME ,
                                        AM.AREA_MAIN_NAME, 
                                        SE.SPEC_ELEMENT_NAME,
                                        SCM.SPEC_CHECK_ITEM_NAME, 
                                        RM.DEFECT_RANK_NAME AS 'DefectRank',
                                        DF.DEFECT_RESP_SHOP_NAME,
                                        SC.SPEC_CONDITION,
                                        AC.ABNORMAL_CONDITION_NAME,
                                        SC.IS_VHMS,
                                        FPM.PLANT_NAME AS 'FeedBack_Plant',
                                        FIM.DIVISION_NAME AS 'FeedBack_Division',	
                                        FDM.USER_DEPARTMENT_NAME AS 'FeedBack_Dept',	
                                        FLM.LINE_NAME AS 'FeedBack_Line',
                                        FRM.PROCESS_NAME AS 'FeedBack_Process',	
                                        FRM.PROCESS_CATEGORY AS 'FeedBack_Process_Category',
                                        PSC.IS_PROBLEM_SOURCE AS 'FeedBack_Problem_Source',
                                        PSC.IS_SHOP_QG AS 'FeedBack_ShopQG'
                                       FROM 
                                        TB_M_PROCESS_SPEC_CONDITION_MAP PSC 
                                        JOIN TB_M_SPEC_CHECKLIST_MASTER SCM ON PSC.PK_ID_SPEC_CHECK_ITEM = SCM.PK_ID 
                                        JOIN TB_M_PLANT_MASTER PM ON SCM.PK_ID_PLANT = PM.PK_ID 
                                        JOIN TB_M_DIVISION_MASTER IM ON SCM.PK_ID_DIVISION = IM.PK_ID 
                                        JOIN TB_M_USER_DEPT_MASTER DM ON SCM.PK_ID_DEPARTMENT = DM.PK_ID 
                                        JOIN TB_M_LINE_MASTER LM ON SCM.PK_ID_INSPECTION_LINE = LM.PK_ID 
                                        JOIN TB_M_MODEL_MASTER MM ON SCM.PK_ID_MODEL_CODE = MM.PK_ID 
                                        JOIN TB_M_AREA_MAIN AM ON SCM.PK_ID_AREA_MAIN = AM.PK_ID 
                                        LEFT JOIN TB_M_SPEC_ELEMENT_MASTER SE ON SCM.PK_ID_SPEC_ELEMENT = SE.PK_ID
                                        JOIN TB_M_SPEC_CONDITION SC ON SC.PK_ID_SPEC_CHECKITEM = SCM.PK_ID
                                        JOIN TB_M_DEFECT_RESP_MASTER DF ON SCM.PK_ID_DEFECT_RESPONSIBILITY = DF.PK_ID 
                                        JOIN TB_M_ABNORMAL_CONDITION AC ON SC.PK_ID_ABNORMAL_CONDITION = AC.PK_ID 
                                        JOIN TB_M_PLANT_MASTER FPM ON PSC.PK_ID_PLANT = FPM.PK_ID 
                                        JOIN TB_M_DIVISION_MASTER FIM ON PSC.PK_ID_DIVISION = FIM.PK_ID 
                                        JOIN TB_M_LINE_MASTER FLM ON PSC.PK_ID_LINE = FLM.PK_ID 
                                        JOIN TB_M_PROCESS_MASTER FRM ON PSC.PK_ID_PROCESS = FRM.PK_ID 
                                        JOIN TB_M_USER_DEPT_MASTER FDM ON FDM.PK_ID = FRM.PK_ID_DEPT
                                        JOIN TB_M_DEFECT_RANK_MASTER RM ON RM.PK_ID = SCM.PK_ID_DEFECT_RANK
                                        WHERE SCM.IS_ACTIVE=1 AND SC.IS_ACTIVE=1 AND PSC.IS_ACTIVE=1 AND SC.SPEC_CONDITION <>'Out Of Spec'";


                if (ip.plantPkId != "ALL")
                {
                    SqlQuery += " and SCM.PK_ID_PLANT = " + ip.plantPkId;
                }
                if (ip.divisionPkId != "ALL")
                {
                    SqlQuery += " and SCM.PK_ID_DIVISION = " + ip.divisionPkId;
                }

                if (ip.departmentPkId != "ALL")
                {
                    SqlQuery += " and SCM.PK_ID_DEPARTMENT = " + ip.departmentPkId;
                }

                if (ip.linePkId != "ALL")
                {
                    SqlQuery += " and SCM.PK_ID_INSPECTION_LINE = " + ip.linePkId;
                }
                if (ip.SpecItemPkId != "ALL")
                {
                    SqlQuery += " and SCM.SPEC_CHECK_ITEM_NAME = '" + ip.SpecItemPkId + "' ";
                }

                SqlQuery += " ORDER BY MM.MODEL_NAME,LM.DISPLAY_SEQUENCE,SCM.SPEC_CHECK_ITEM_NAME,SC.SPEC_CONDITION";

                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpDefectsForLine);

                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                List<specItemCommunicationMap> specItemCommunicationMapList = new List<specItemCommunicationMap>();

                if (tmpDefectsForLine.Rows != null && tmpDefectsForLine.Rows.Count > 0)
                {
                    foreach (DataRow row in tmpDefectsForLine.Rows)
                    {
                        specItemCommunicationMap tmp = new specItemCommunicationMap();
                        tmp.PlantName = row["Insp_Plant"].ToString();
                        tmp.DivisionName = row["Insp_Division"].ToString();
                        tmp.DepartmentName = row["Insp_Dept"].ToString();
                        tmp.InspLine = row["Insp_Line"].ToString();
                        tmp.ModelName = row["MODEL_NAME"].ToString();
                        tmp.VehAreaMain = row["AREA_MAIN_NAME"].ToString();
                        tmp.VehSpecElement = row["SPEC_ELEMENT_NAME"].ToString();
                        tmp.SpecCheckItem = row["SPEC_CHECK_ITEM_NAME"].ToString();
                        tmp.DefectRank = row["DefectRank"].ToString();
                        tmp.DefectResponsibility = row["DEFECT_RESP_SHOP_NAME"].ToString();
                        tmp.SpecCondition = row["SPEC_CONDITION"].ToString();
                        tmp.SpecAbnormalCondition = row["ABNORMAL_CONDITION_NAME"].ToString();
                        tmp.VHMS = (row["IS_VHMS"].ToString().ToLower() == "true") ? "YES" : "NO";
                        tmp.Feedback_PlantName = row["FeedBack_Plant"].ToString();
                        tmp.Feedback_DivisionName = row["FeedBack_Division"].ToString();
                        tmp.Feedback_DepartmentName = row["FeedBack_Dept"].ToString();
                        tmp.Feedback_Line = row["FeedBack_Line"].ToString();
                        tmp.Feedback_ProcessName = row["FeedBack_Process"].ToString();
                        tmp.Feedback_ProcessCategory = row["FeedBack_Process_Category"].ToString();
                        tmp.Problem_Source_YES = (row["FeedBack_Problem_Source"].ToString().ToLower() == "true") ? "YES" : "NO";
                        tmp.Shop_QG_YES = (row["FeedBack_ShopQG"].ToString().ToLower() == "true") ? "YES" : "NO";
                        specItemCommunicationMapList.Add(tmp);


                    }
                }
                //string SqlQuery = @"
                //                    WITH CTE AS (
                //                        SELECT 
                //                            PM.PLANT_NAME, 
                //                            DM.USER_DEPARTMENT_NAME, 
                //                            LM.LINE_NAME, 
                //                            IM.DIVISION_NAME, 
                //                            RM.PROCESS_NAME, 
                //                            RM.PROCESS_CATEGORY, 
                //                            SCM.SPEC_CHECK_ITEM_NAME, 
                //                            AM.AREA_MAIN_NAME,
                //                            AE.SPEC_ELEMENT_NAME,
                //                            DF.DEFECT_RESP_SHOP_NAME,
                //                            SC.SPEC_CONDITION, 
                //                            PSC.IS_PROBLEM_SOURCE,
                //                            PSC.IS_SHOP_QG,
                //                            AC.ABNORMAL_CONDITION_NAME,
                //                            MM.MODEL_NAME,
                //                            ROW_NUMBER() OVER (PARTITION BY AC.ABNORMAL_CONDITION_NAME ORDER BY PSC.PK_ID) AS RowNum
                //                        FROM TB_M_PROCESS_SPEC_CONDITION_MAP PSC
                //                        LEFT JOIN TB_M_PLANT_MASTER PM ON PSC.PK_ID_PLANT = PM.PK_ID
                //                        LEFT JOIN TB_M_USER_DEPT_MASTER DM ON PSC.PK_ID_DEPT = DM.PK_ID
                //                        LEFT JOIN TB_M_LINE_MASTER LM ON PSC.PK_ID_LINE = LM.PK_ID
                //                        LEFT JOIN TB_M_DIVISION_MASTER IM ON PSC.PK_ID_DIVISION = IM.PK_ID
                //                        LEFT JOIN TB_M_PROCESS_MASTER RM ON PSC.PK_ID_PROCESS = RM.PK_ID
                //                        LEFT JOIN TB_M_SPEC_CONDITION SC ON PSC.PK_ID_SPEC_CONDITION = SC.PK_ID
                //                        LEFT JOIN TB_M_SPEC_CHECKLIST_MASTER SCM ON PSC.PK_ID_SPEC_CHECK_ITEM = SCM.PK_ID
                //                        LEFT JOIN TB_M_AREA_MAIN AM ON SCM.PK_ID_AREA_MAIN = AM.PK_ID
                //                        LEFT JOIN TB_M_SPEC_ELEMENT_MASTER AE ON SCM.PK_ID_SPEC_ELEMENT = AE.PK_ID
                //                        LEFT JOIN TB_M_DEFECT_RESP_MASTER DF ON SCM.PK_ID_DEFECT_RESPONSIBILITY = DF.PK_ID
                //                        LEFT JOIN TB_M_ABNORMAL_CONDITION AC ON SC.PK_ID_ABNORMAL_CONDITION = AC.PK_ID
                //                        LEFT JOIN TB_M_MODEL_MASTER MM ON SCM.PK_ID_MODEL_CODE = MM.PK_ID      
                //                        WHERE PSC.PK_ID > 0 
                //                    "; 

                //if (ip.isActive == "Deactivated")
                //{
                //    ip.isActive = "0";
                //}
                //if (ip.isActive == "Active")
                //{
                //    ip.isActive = "1";
                //}
                //if (ip.plantPkId!="ALL")
                //{
                //    SqlQuery += " and PSC.PK_ID_PLANT = " + ip.plantPkId;
                //}
                //if (ip.divisionPkId != "ALL")
                //{
                //    SqlQuery += " and PSC.PK_ID_DIVISION = " + ip.divisionPkId;
                //}

                //if (ip.departmentPkId != "ALL")
                //{
                //    SqlQuery += " and PSC.PK_ID_DEPARTMENT = " + ip.departmentPkId;
                //}

                //if (ip.processPkId != "ALL")
                //{
                //    SqlQuery += " and PSC.PK_ID_PROCESS = " + ip.processPkId;
                //}

                //if (ip.linePkId != "ALL")
                //{
                //    SqlQuery += " and PSC.PK_ID_LINE = " + ip.linePkId;
                //}
                //if (ip.SpecItemPkId != "ALL")
                //{
                //    SqlQuery += " and PSC.PK_ID_SPEC_CHECK_ITEM = " + ip.SpecItemPkId;
                //}

                //SqlQuery += " )  SELECT * FROM CTE  WHERE RowNum = 1 ";

                //    rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpDefectsForLine);
                //if (rc < 0)
                //{
                //    op.returnMessage = errorMessage;
                //    op.returnValue = rc;
                //    return rc;
                //}

                //List<specItemCommunicationMap> specItemCommunicationMapList = new List<specItemCommunicationMap>();

                //if (tmpDefectsForLine.Rows != null && tmpDefectsForLine.Rows.Count > 0)
                //{
                //    foreach (DataRow row in tmpDefectsForLine.Rows)
                //    {
                //        specItemCommunicationMap tmp = new specItemCommunicationMap();
                //        tmp.PlantName = row["PLANT_NAME"].ToString();
                //        tmp.DivisionName = row["DIVISION_NAME"].ToString();
                //        tmp.DepartmentName = row["USER_DEPARTMENT_NAME"].ToString();
                //        tmp.InspLine = row["LINE_NAME"].ToString();
                //        tmp.ModelName = row["MODEL_NAME"].ToString();
                //        tmp.VehAreaMain = row["AREA_MAIN_NAME"].ToString();
                //        tmp.VehAreaElement = row["SPEC_ELEMENT_NAME"].ToString();
                //        tmp.SpecCheckItem = row["SPEC_CHECK_ITEM_NAME"].ToString();
                //        tmp.SpecAbnormalCondition = row["ABNORMAL_CONDITION_NAME"].ToString();
                //        tmp.DefectResponsibility = row["DEFECT_RESP_SHOP_NAME"].ToString();
                //        tmp.Feedback_PlantName = row["PLANT_NAME"].ToString();
                //        tmp.Feedback_DivisionName = row["DIVISION_NAME"].ToString();
                //        tmp.Feedback_DepartmentName = row["USER_DEPARTMENT_NAME"].ToString();
                //        tmp.Feedback_Line = row["LINE_NAME"].ToString();
                //        tmp.Feedback_ProcessName = row["PROCESS_NAME"].ToString();
                //        tmp.Feedback_ProcessCategory = row["PROCESS_CATEGORY"].ToString();
                //        tmp.Problem_Source_YES = (row["IS_PROBLEM_SOURCE"].ToString().ToLower() == "true") ? "YES" : "NO";
                //        tmp.Shop_QG_YES = (row["IS_SHOP_QG"].ToString().ToLower() == "true") ? "YES" : "NO";
                //        specItemCommunicationMapList.Add(tmp);


                //    }
                //}



                /*string time = System.DateTime.Now.ToString("yyyyMMddHHmmssfff");
                string filePath = ip.ImagePath + "SpecItemImages_" + time;
                DirectoryInfo di = Directory.CreateDirectory(filePath);

                for (int i = 0; i < specItemCommunicationMapList.Count; i++)
                {
                    string fileToCopy = ip.ImagePathPrefix + specItemCommunicationMapList[i].PhotoPath;
                    string destinationDirectory = filePath + "\\";
                    string[] imageSplit = fileToCopy.Split('\\');
                    int imageIndex = imageSplit.Length - 1;
                    string existCheck = destinationDirectory + imageSplit[imageIndex];

                    bool isImageExist = File.Exists(fileToCopy);

                    if (!string.IsNullOrEmpty(fileToCopy) && isImageExist == true)
                    {
                        bool isExist = File.Exists(existCheck);
                        if (isExist == false)
                        {
                            File.Copy(fileToCopy, destinationDirectory + System.IO.Path.GetFileName(fileToCopy));
                        }
                    }
                }

                System.IO.Compression.ZipFile.CreateFromDirectory(filePath, filePath + ".zip");


                //op.filePath = "\\VDEM\\VDEMImages\\BulkImages\\SpecItemImages_" + time + ".zip";*/
                op.specCheckItemCommunicationMapMaster = specItemCommunicationMapList;

                return rc;
            }
        }
    }
}
