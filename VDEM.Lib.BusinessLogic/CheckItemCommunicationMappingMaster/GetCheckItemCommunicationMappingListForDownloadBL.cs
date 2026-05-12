using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.CheckItemCommunicationMappingMaster;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System;
using VDEM.Lib.BusinessLogic.CheckItemCommunicationMappingMaster;
using DocumentFormat.OpenXml.Drawing;

namespace VDEM.Lib.BusinessLogic.CheckItemCommunicationMappingMaster
{
    public class GetCheckItemCommunicationMappingListForDownloadBL : BusinessLogicBC
    {
        public GetCheckItemCommunicationMappingListForDownloadBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch CheckItem Mapping master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing CheckItem Mapping master data</returns>
        public int GetCheckItemCommunicationMappingListforDownload(ref GetCheckItemCommunicationMappingListIP ip, ref GetCheckItemCommunicationMappingListForDownloadOP op)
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
	                                    AE.AREA_NAME, 
	                                    SCM.VEHICLE_INSPECTION_CHECK_ITEM, 
                                        DF.DEFECT_RESP_SHOP_NAME,
	                                    AC.ABNORMAL_CONDITION_NAME,
	                                    RM.DEFECT_RANK_NAME,
	                                    CGA.IS_VHMS,
	                                    FPM.PLANT_NAME AS 'FeedBack_Plant',
	                                    FIM.DIVISION_NAME AS 'FeedBack_Division',	
	                                    FDM.USER_DEPARTMENT_NAME AS 'FeedBack_Dept',	
	                                    FLM.LINE_NAME AS 'FeedBack_Line',
	                                    FRM.PROCESS_NAME AS 'FeedBack_Process',	
	                                    FRM.PROCESS_CATEGORY AS 'FeedBack_Process_Category',
	                                    PSC.IS_PROBLEM_SOURCE AS 'FeedBack_Problem_Source',
	                                    PSC.IS_SHOP_QG AS 'FeedBack_ShopQG'

                                    FROM 
	                                    TB_M_PROCESS_AB_COND_MAP PSC 
	                                    JOIN TB_M_INSP_CHECKITEM SCM ON PSC.PK_ID_CHECK_ITEM = SCM.PK_ID 
	                                    JOIN TB_M_PLANT_MASTER PM ON SCM.PK_ID_PLANT = PM.PK_ID 
	                                    JOIN TB_M_DIVISION_MASTER IM ON SCM.PK_ID_DIVISION = IM.PK_ID 
	                                    JOIN TB_M_USER_DEPT_MASTER DM ON SCM.PK_ID_DEPARTMENT = DM.PK_ID 
	                                    JOIN TB_M_LINE_MASTER LM ON SCM.PK_ID_INSPECTION_LINE = LM.PK_ID 
	                                    JOIN TB_M_MODEL_MASTER MM ON SCM.PK_ID_MODEL_CODE = MM.PK_ID 
	                                    JOIN TB_M_AREA_MAIN AM ON SCM.PK_ID_AREA_MAIN = AM.PK_ID 
	                                    JOIN TB_M_AREA_MASTER AE ON SCM.PK_ID_VEHICLE_AREA = AE.PK_ID 
	                                    JOIN TB_M_CHKITEM_GR_ABNORML_CON_MAP CGA ON CGA.PK_ID_INSP_CHEKITEM=SCM.PK_ID and psc.PK_ID_ABNORMAL_CONDITION=cga.PK_ID_ABNORMAL_CONDITION
	                                    JOIN TB_M_DEFECT_RESP_MASTER DF ON CGA.PK_ID_DEFECT_RESPONSIBILITY = DF.PK_ID 
	                                    JOIN TB_M_ABNORMAL_CONDITION AC ON CGA.PK_ID_ABNORMAL_CONDITION = AC.PK_ID 

	                                    JOIN TB_M_PLANT_MASTER FPM ON PSC.PK_ID_PLANT = FPM.PK_ID 
	                                    JOIN TB_M_DIVISION_MASTER FIM ON PSC.PK_ID_DIVISION = FIM.PK_ID 
	                                    JOIN TB_M_LINE_MASTER FLM ON PSC.PK_ID_LINE = FLM.PK_ID 
	                                    JOIN TB_M_PROCESS_MASTER FRM ON PSC.PK_ID_PROCESS = FRM.PK_ID 
	                                    JOIN TB_M_USER_DEPT_MASTER FDM ON FDM.PK_ID = FRM.PK_ID_DEPT
                                        JOIN TB_M_DEFECT_RANK_MASTER RM ON RM.PK_ID=CGA.PK_ID_DEFECT_RANK";

                SqlQuery += " where CGA.IS_ACTIVE= 1 AND  PSC.PK_ID > 0 AND SCM.IS_ACTIVE=1 AND PSC.IS_ACTIVE=1  ";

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

                if (ip.CheckItemPkId != "ALL")
                {
                    SqlQuery += " and SCM.VEHICLE_INSPECTION_CHECK_ITEM = '" + ip.CheckItemPkId + "' ";
                }

                SqlQuery += " ORDER BY MM.MODEL_NAME,LM.DISPLAY_SEQUENCE,SCM.VEHICLE_INSPECTION_CHECK_ITEM,AC.ABNORMAL_CONDITION_NAME ";

                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpDefectsForLine);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                List<CheckItemCommunicationMap> ItemCommunicationMapList = new List<CheckItemCommunicationMap>();

                if (tmpDefectsForLine.Rows != null && tmpDefectsForLine.Rows.Count > 0)
                {
                    foreach (DataRow row in tmpDefectsForLine.Rows)
                    {
                        CheckItemCommunicationMap tmp = new CheckItemCommunicationMap();
                        tmp.PlantName = row["Insp_Plant"].ToString();
                        tmp.Divisioname = row["Insp_Division"].ToString();
                        tmp.DepartmentName = row["Insp_Dept"].ToString();
                        tmp.InspLine = row["Insp_Line"].ToString();
                        tmp.ModelName = row["MODEL_NAME"].ToString();
                        tmp.VehAreaMain = row["AREA_MAIN_NAME"].ToString();
                        tmp.VehAreaElement = row["AREA_NAME"].ToString();
                        tmp.CheckItem = row["VEHICLE_INSPECTION_CHECK_ITEM"].ToString();
                        tmp.DefectResponsibility = row["DEFECT_RESP_SHOP_NAME"].ToString();
                        tmp.AbnormalCondition = row["ABNORMAL_CONDITION_NAME"].ToString();
                        tmp.DefectRank = row["DEFECT_RANK_NAME"].ToString();
                        tmp.VHMS = (row["IS_VHMS"].ToString().ToLower() == "true") ? "YES" : "NO";
                        tmp.Feedback_PlantName = row["FeedBack_Plant"].ToString();
                        tmp.Feedback_Divisioname = row["FeedBack_Division"].ToString();
                        tmp.Feedback_DepartmentName = row["FeedBack_Dept"].ToString();
                        tmp.Feedback_InspLine = row["FeedBack_Line"].ToString();
                        tmp.Feedback_ProcessName = row["FeedBack_Process"].ToString();
                        tmp.Feedback_ProcessCategory = row["FeedBack_Process_Category"].ToString();
                        tmp.Problem_Source_YES = (row["FeedBack_Problem_Source"].ToString().ToLower() == "true") ? "YES" : "NO";
                        tmp.Shop_QG_YES = (row["FeedBack_ShopQG"].ToString().ToLower() == "true") ? "YES" : "NO";

                        ItemCommunicationMapList.Add(tmp);


                    }
                }
                //string SqlQuery = @"
                //SELECT PM.PLANT_NAME, 
                //       DM.USER_DEPARTMENT_NAME, 
                //       LM.LINE_NAME, 
                //       IM.DIVISION_NAME, 
                //       RM.PROCESS_NAME, 
                //       RM.PROCESS_CATEGORY, 
                //       SCM.VEHICLE_INSPECTION_CHECK_ITEM, 
                //       AM.AREA_MAIN_NAME,
                //       AE.AREA_NAME,
                //       DF.DEFECT_RESP_SHOP_NAME,
                //       SC.ABNORMAL_GROUP_NAME, 
                //       PSC.IS_PROBLEM_SOURCE,
                //       PSC.IS_SHOP_QG,
                //       AC.ABNORMAL_CONDITION_NAME,
                //       MM.MODEL_NAME     
                //FROM TB_M_PROCESS_AB_COND_MAP PSC
                //LEFT JOIN TB_M_PLANT_MASTER PM ON PSC.PK_ID_PLANT = PM.PK_ID
                //LEFT JOIN TB_M_USER_DEPT_MASTER DM ON PSC.PK_ID_DEPT = DM.PK_ID
                //LEFT JOIN TB_M_LINE_MASTER LM ON PSC.PK_ID_LINE = LM.PK_ID
                //LEFT JOIN TB_M_DIVISION_MASTER IM ON PSC.PK_ID_DIVISION = IM.PK_ID
                //LEFT JOIN TB_M_PROCESS_MASTER RM ON PSC.PK_ID_PROCESS = RM.PK_ID
                //LEFT JOIN TB_M_INSP_CHECKITEM SCM ON PSC.PK_ID_CHECK_ITEM = SCM.PK_ID
                //LEFT JOIN TB_M_AREA_MAIN AM ON SCM.PK_ID_AREA_MAIN = AM.PK_ID
                //LEFT JOIN TB_M_AREA_MASTER AE ON SCM.PK_ID_VEHICLE_AREA = AE.PK_ID
                //LEFT JOIN TB_M_DEFECT_RESP_MASTER DF ON SCM.PK_ID_DEFECT_RESPONSIBILITY = DF.PK_ID
                //LEFT JOIN TB_M_ABNORMAL_GROUP SC ON PSC.PK_ID_ABNORMAL_GROUP = SC.PK_ID
                //LEFT JOIN TB_M_ABNORMAL_CONDITION AC ON PSC.PK_ID_ABNORMAL_CONDITION = AC.PK_ID
                //LEFT JOIN TB_M_MODEL_MASTER MM ON SCM.PK_ID_MODEL_CODE = MM.PK_ID"; 




                //                SqlQuery += " where PSC.PK_ID > 0";

                //if (ip.isActive == "Deactivated")
                //{
                //    ip.isActive = "0";
                //}
                //if (ip.isActive == "Active")
                //{
                //    ip.isActive = "1";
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
                //if (ip.CheckItemPkId != "ALL")
                //{
                //    SqlQuery += " and PSC.PK_ID_CHECK_ITEM = " + ip.CheckItemPkId;
                //}


                //if (ip.AbnormalConditionPkId != "ALL")
                //{
                //    SqlQuery += " and PSC.PK_ID_ABNORMAL_CONDITION = " + ip.AbnormalConditionPkId;
                //}



                //rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpDefectsForLine);
                //if (rc < 0)
                //{
                //    op.returnMessage = errorMessage;
                //    op.returnValue = rc;
                //    return rc;
                //}

                //List<CheckItemCommunicationMap> ItemCommunicationMapList = new List<CheckItemCommunicationMap>();

                //if (tmpDefectsForLine.Rows != null && tmpDefectsForLine.Rows.Count > 0)
                //{
                //    foreach (DataRow row in tmpDefectsForLine.Rows)
                //    {
                //        CheckItemCommunicationMap tmp = new CheckItemCommunicationMap();
                //        tmp.PlantName = row["PLANT_NAME"].ToString();
                //        tmp.Divisioname = row["DIVISION_NAME"].ToString();
                //        tmp.DepartmentName = row["USER_DEPARTMENT_NAME"].ToString();
                //        tmp.InspLine = row["LINE_NAME"].ToString();
                //        tmp.ModelName = row["MODEL_NAME"].ToString();
                //        tmp.VehAreaMain = row["AREA_MAIN_NAME"].ToString();
                //        tmp.VehAreaElement = row["AREA_NAME"].ToString();
                //        tmp.CheckItem = row["VEHICLE_INSPECTION_CHECK_ITEM"].ToString();
                //        tmp.AbnormalCondition = row["ABNORMAL_CONDITION_NAME"].ToString();
                //        tmp.DefectResponsibility = row["DEFECT_RESP_SHOP_NAME"].ToString();
                //        tmp.Feedback_PlantName = row["PLANT_NAME"].ToString();
                //        tmp.Feedback_Divisioname = row["DIVISION_NAME"].ToString();
                //        tmp.Feedback_DepartmentName = row["USER_DEPARTMENT_NAME"].ToString();
                //        tmp.Feedback_InspLine = row["LINE_NAME"].ToString();
                //        tmp.Feedback_ProcessName = row["PROCESS_NAME"].ToString();
                //        tmp.Feedback_ProcessCategory = row["PROCESS_CATEGORY"].ToString();
                //        tmp.Problem_Source_YES = (row["IS_PROBLEM_SOURCE"].ToString().ToLower() == "true") ? "YES" : "NO";
                //        tmp.Shop_QG_YES = (row["IS_SHOP_QG"].ToString().ToLower() == "true") ? "YES" : "NO";

                //        ItemCommunicationMapList.Add(tmp);


                //    }
                //}



                /*   string time = System.DateTime.Now.ToString("yyyyMMddHHmmssfff");
                   string filePath = ip.ImagePath + "ItemImages_" + time;
                   DirectoryInfo di = Directory.CreateDirectory(filePath);

                   for (int i = 0; i < ItemCommunicationMapList.Count; i++)
                   {
                       string fileToCopy = ip.ImagePathPrefix + ItemCommunicationMapList[i].PhotoPath;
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


                   //op.filePath = "\\VDEM\\VDEMImages\\BulkImages\\ItemImages_" + time + ".zip";*/
                op.CheckItemCommunicationMapMaster = ItemCommunicationMapList;

                return rc;
            }
        }
    }
}
