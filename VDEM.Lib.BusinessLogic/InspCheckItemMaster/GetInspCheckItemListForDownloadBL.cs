using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.InspCheckItemMaster;
using System.Collections.Generic;
using System.Data;
using System;
using System.IO;
using System.Linq;

namespace VDEM.Lib.BusinessLogic.InspCheckItemMaster
{
    public class GetInspCheckItemListForDownloadBL : BusinessLogicBC
    {
        public GetInspCheckItemListForDownloadBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch area master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing area master data</returns>
        public int GetInspCheckItemListForDownload(ref GetInspCheckItemListIP ip, ref GetInspCheckItemListForDownloadOP op)
        {
            DataTable tmpDefectsForLine = new DataTable();
            string SqlQuery = @"SELECT 
                                INC.PK_ID, PM.PLANT_NAME, DIM.DIVISION_NAME, DM.USER_DEPARTMENT_NAME, 
                                LM.LINE_NAME, INC.CVIS_NO, MM.MODEL_NAME, AM.AREA_MAIN_NAME,
                                AE.AREA_NAME, INC.VEHICLE_INSPECTION_CHECK_ITEM, INF.INSPECTION_FREQUENCY_NAME,
                                DP.DEFECT_PRIORITY_NAME, RLM.RE_INSPECTION_LOC_NAME, ZM.ZONE_NAME, 
                                SM.VEHICLE_SYSTEM_NAME, FM.VEHICLE_FUNCTION_NAME,
                                LMT.LINE_NAME AS MANUFACTURING_LINE, PMT.PROCESS_NAME AS MANUFACTURING_PROCESS,
	                            MPC.MFG_PROCESS_CATAGORY_NAME,
                                INC.TEBA, INC.PHOTO_PATH, INC.JKK, INC.WISNO, INC.IS_ACTIVE, 
                                AG.ABNORMAL_GROUP_NAME, AC.ABNORMAL_CONDITION_NAME, CGAC.IS_VHMS,
                                CGAC.MIN_TOLERANCE_VALUE, CGAC.MAX_TOLERANCE_VALUE, UOM.UOM_NAME, 
                                DR.DEFECT_RANK_NAME, DRS.DEFECT_RESP_SHOP_NAME,
                                IMM.INSPECTION_METHOD_NAME, DFC.DEFECT_CATAGORY_NAME, 
                                CGAC.DISPLAY_SEQUENCE, AE.PHOTO_PATH AS AREA_PHOTO_PATH,CGAC.PK_ID_PROBLEM_SRC,
                                MLMQ.LINE_NAME AS 'QG_LINE',
                                MPMQ.PROCESS_NAME AS 'QG_PROCESS'
                            FROM TB_M_INSP_CHECKITEM INC
                            LEFT JOIN TB_M_PLANT_MASTER PM ON INC.PK_ID_PLANT = PM.PK_ID
                            LEFT JOIN TB_M_DIVISION_MASTER DIM ON INC.PK_ID_DIVISION = DIM.PK_ID
                            LEFT JOIN TB_M_USER_DEPT_MASTER DM ON INC.PK_ID_DEPARTMENT = DM.PK_ID
                            LEFT JOIN TB_M_LINE_MASTER LM ON INC.PK_ID_INSPECTION_LINE = LM.PK_ID
                            LEFT JOIN TB_M_MODEL_MASTER MM ON INC.PK_ID_MODEL_CODE = MM.PK_ID
                            LEFT JOIN TB_M_AREA_MAIN AM ON INC.PK_ID_AREA_MAIN = AM.PK_ID
                            LEFT JOIN TB_M_AREA_MASTER AE ON INC.PK_ID_VEHICLE_AREA = AE.PK_ID
                            LEFT JOIN TB_M_DEFECT_PRIORITY_MASTER DP ON INC.PK_ID_DEFECT_PRIORITY = DP.PK_ID
                            LEFT JOIN TB_M_ZONE_MASTER ZM ON INC.PK_ID_VEHICLE_ZONE = ZM.PK_ID
                            LEFT JOIN TB_M_SYSTEM_MASTER SM ON INC.PK_ID_VEHICLE_SYSTEM = SM.PK_ID
                            LEFT JOIN TB_M_VEH_FUNCTION_MASTER FM ON INC.PK_ID_VEHICLE_FUNCTION = FM.PK_ID
                            LEFT JOIN TB_M_RE_INSPECTION_LOC_MASTER RLM ON INC.PK_ID_RE_INSPECTION_LOCATION = RLM.PK_ID
                            LEFT JOIN TB_M_MFG_PROCESS_CAT_MASTER MPC ON INC.PK_ID_MANUFACTURING_PROCESS_CATEGORY = MPC.PK_ID
                            LEFT JOIN TB_M_INSPECTION_FREQ_MASTER INF ON INC.PK_ID_INSPECTION_FREQUENCY = INF.PK_ID
                             LEFT JOIN (
								SELECT * 
								FROM TB_M_CHKITEM_GR_ABNORML_CON_MAP
								 WHERE IS_ACTIVE <> 0 
							) CGAC ON INC.PK_ID = CGAC.PK_ID_INSP_CHEKITEM
                            LEFT JOIN TB_M_ABNORMAL_GROUP AG ON CGAC.PK_ID_ABNORMAL_GROUP = AG.PK_ID
                            LEFT JOIN TB_M_ABNORMAL_CONDITION AC ON CGAC.PK_ID_ABNORMAL_CONDITION = AC.PK_ID
                            LEFT JOIN TB_M_UOM_MASTER UOM ON CGAC.PK_ID_UOM = UOM.PK_ID
                            LEFT JOIN TB_M_DEFECT_RANK_MASTER DR ON CGAC.PK_ID_DEFECT_RANK = DR.PK_ID
                            LEFT JOIN TB_M_DEFECT_RESP_MASTER DRS ON CGAC.PK_ID_DEFECT_RESPONSIBILITY = DRS.PK_ID
                            LEFT JOIN TB_M_INSPECTION_METHOD_MASTER IMM ON CGAC.PK_ID_INSPECTION_METHOD = IMM.PK_ID
                            LEFT JOIN TB_M_DEFECT_CATAGORY_MASTER DFC ON CGAC.PK_ID_DEFECT_CATEGORY = DFC.PK_ID
                            LEFT JOIN TB_M_PROCESS_MASTER PMT ON PMT.PK_ID = CGAC.PK_ID_PROBLEM_SRC AND CGAC.IS_ACTIVE=1
                            LEFT JOIN TB_M_LINE_MASTER LMT ON LMT.PK_ID=PMT.PK_ID_LINE

                            LEFT JOIN TB_M_PROCESS_AB_COND_MAP PACMQ ON PACMQ.PK_ID_CHECK_ITEM=INC.PK_ID 
							and PACMQ.PK_ID_ABNORMAL_CONDITION = AC.PK_ID and PACMQ.IS_ACTIVE=1 and PACMQ.IS_SHOP_QG=1
                            LEFT JOIN TB_M_PROCESS_MASTER MPMQ ON MPMQ.PK_ID = PACMQ.PK_ID_PROCESS
                            LEFT JOIN TB_M_LINE_MASTER MLMQ ON MLMQ.PK_ID = PACMQ.PK_ID_LINE ";

            SqlQuery += " where INC.PK_ID > 0 AND INC.IS_ACTIVE=1";

            if (ip.isActive == "Deactivated")
            {
                ip.isActive = "0";
            }
            if (ip.isActive == "Active")
            {
                ip.isActive = "1";
            }
            if (ip.plantPkId != "ALL")
            {
                SqlQuery += " and INC.PK_ID_PLANT = " + ip.plantPkId;
            }
            if (ip.divisionPkId != "ALL")
            {
                SqlQuery += " and INC.PK_ID_DIVISION = " + ip.divisionPkId;
            }
            if (ip.departmentPkId != "ALL")
            {
                SqlQuery += " and INC.PK_ID_DEPARTMENT = " + ip.departmentPkId;
            }

            if (ip.inspectionLinePkId != "ALL")
            {
                SqlQuery += " and INC.PK_ID_INSPECTION_LINE = " + ip.inspectionLinePkId;
            }

            if (ip.modelPkId != "ALL")
            {
                SqlQuery += " and INC.PK_ID_MODEL_CODE = " + ip.modelPkId;
            }
            if (ip.areaMainPkId != "ALL")
            {
                SqlQuery += " and INC.PK_ID_AREA_MAIN = " + ip.areaMainPkId;
            }
            if (ip.vehicleAreaPkId != "ALL")
            {
                SqlQuery += " and INC.PK_ID_VEHICLE_AREA = " + ip.vehicleAreaPkId;
            }
            if (ip.priorityPkId != "ALL")
            {
                SqlQuery += " and INC.PK_ID_DEFECT_PRIORITY = " + ip.priorityPkId;
            }
            if (ip.zonePkId != "ALL")
            {
                SqlQuery += " and INC.PK_ID_VEHICLE_ZONE = " + ip.zonePkId;
            }
            if (ip.systemPkId != "ALL")
            {
                SqlQuery += " and INC.PK_ID_VEHICLE_SYSTEM = " + ip.systemPkId;
            }
            if (ip.fucntionPkId != "ALL")
            {
                SqlQuery += " and INC.PK_ID_VEHICLE_FUNCTION = " + ip.fucntionPkId;
            }
            if (ip.renInspPkId != "ALL")
            {
                SqlQuery += " and INC.PK_ID_RE_INSPECTION_LOCATION = " + ip.renInspPkId;
            }
            if (ip.mfgCatPkId != "ALL")
            {
                SqlQuery += " and INC.PK_ID_MANUFACTURING_PROCESS_CATEGORY = " + ip.mfgCatPkId;
            }
            if (ip.defectdata == true)
            {
                SqlQuery += " AND (CGAC.PK_ID_PROBLEM_SRC IS NULL OR CGAC.PK_ID_PROBLEM_SRC = 0)";
            }
            if (ip.CheckItemPkId != "")
            {
                SqlQuery += " and INC.VEHICLE_INSPECTION_CHECK_ITEM = '" + ip.CheckItemPkId + "' ";
            }
            if (ip.isActive != "ALL")
            {
                if (ip.isActive == "Not Mapped")
                {
                    DataTable tmpCheckItem = new DataTable();
                    DataTable mapCheckItem = new DataTable();
                    DataTable traCheckItem = new DataTable();

                    List<decimal> mappedCheckItem = new List<decimal>();
                    List<decimal> transCheckItem = new List<decimal>();
                    List<decimal> Items = new List<decimal>();

                    string SqlQuery1 = @"select distinct PK_ID_INSP_CHECK_ITEM FROM TB_M_CHECK_ITEM_SFX_PR_MAP WHERE IS_ACTIVE = 1";
                    rc = dbc.ExecuteSql(ref errorMessage, SqlQuery1, ref mapCheckItem);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    if (mapCheckItem.Rows != null && mapCheckItem.Rows.Count > 0)
                    {
                        foreach (DataRow row in mapCheckItem.Rows)
                        {
                            mappedCheckItem.Add((decimal)row["PK_ID_INSP_CHECK_ITEM"]);
                        }
                    }

                    SqlQuery1 = @"Select PK_ID from TB_M_INSP_CHECKITEM ";
                    rc = dbc.ExecuteSql(ref errorMessage, SqlQuery1, ref tmpCheckItem);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    if (tmpCheckItem.Rows != null && tmpCheckItem.Rows.Count > 0)
                    {
                        foreach (DataRow row in tmpCheckItem.Rows)
                        {
                            Items.Add((decimal)row["PK_ID"]);
                        }
                    }

                    SqlQuery1 = @"SELECT distinct PK_ID_CHECKITEM FROM VW_R_VEH_DEFECT_H
                                WHERE PK_ID_CHECKITEM != 0 AND PK_ID_CHECKITEM IS NOT NULL
                                AND DECLARATION_TYPE IN (1,5)";
                    rc = dbc.ExecuteSql(ref errorMessage, SqlQuery1, ref traCheckItem);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    if (traCheckItem.Rows != null && traCheckItem.Rows.Count > 0)
                    {
                        foreach (DataRow row in traCheckItem.Rows)
                        {
                            transCheckItem.Add((decimal)row["PK_ID_CHECKITEM"]);
                        }
                    }

                    var unioun = transCheckItem.Union(mappedCheckItem).ToList();
                    var result = Items.Except(unioun).ToList();

                    if (result.Count > 0)
                    {
                        string PkIds = string.Join(",", result.ToArray());
                        SqlQuery += " and INC.PK_ID in ( " + PkIds + " ) ";
                    }
                }
                else
                {
                    SqlQuery += " and INC.IS_ACTIVE = " + ip.isActive;
                }
                
            }

            SqlQuery += " order by VEHICLE_INSPECTION_CHECK_ITEM ASC ";

            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpDefectsForLine);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<CheckItem> checkItemList = new List<CheckItem>();
            List<string> areaPhotoPath = new List<string>();

            if (tmpDefectsForLine.Rows != null && tmpDefectsForLine.Rows.Count > 0)
            {
                foreach (DataRow row in tmpDefectsForLine.Rows)
                {

                    //string[] checkItemPhotSplit = [];
                    //string[] areaPhotoSlit = [];
                    string photoPath = string.Empty;
                    CheckItem tmp = new CheckItem();
                    tmp.plantName = row["PLANT_NAME"].ToString();
                    tmp.divisionName = row["DIVISION_NAME"].ToString();
                    tmp.departmentName = row["USER_DEPARTMENT_NAME"].ToString();
                    tmp.inspLine = row["LINE_NAME"].ToString();
                    tmp.cvisNo = row["CVIS_NO"].ToString();
                    tmp.modelName = row["MODEL_NAME"].ToString();
                    tmp.vehAreaMain = row["AREA_MAIN_NAME"].ToString();
                    tmp.vehAreaElement = row["AREA_NAME"].ToString();
                    tmp.inspCheckItem = row["VEHICLE_INSPECTION_CHECK_ITEM"].ToString();
                    tmp.inspFrequency = row["INSPECTION_FREQUENCY_NAME"].ToString();
                    tmp.checkItemPriority = row["DEFECT_PRIORITY_NAME"].ToString();
                    tmp.vehZone = row["ZONE_NAME"].ToString();
                    tmp.vehSystem = row["VEHICLE_SYSTEM_NAME"].ToString();
                    tmp.vehFunction = row["VEHICLE_FUNCTION_NAME"].ToString();
                    tmp.reInspLocation = row["RE_INSPECTION_LOC_NAME"].ToString();
                    tmp.mfgLine = row["MANUFACTURING_LINE"].ToString();
                    tmp.mfgProcess = row["MANUFACTURING_PROCESS"].ToString();
                    tmp.mfgCategory = row["MFG_PROCESS_CATAGORY_NAME"].ToString();
                    tmp.qgLine = row["QG_LINE"].ToString() ?? "";
                    tmp.qgProcess = row["QG_PROCESS"].ToString() ?? "";
                    tmp.TEBA = row["TEBA"].ToString();
                    tmp.photoPath = row["PHOTO_PATH"].ToString();
                    tmp.jkk = row["JKK"].ToString();
                    tmp.wisNo = row["WISNO"].ToString();
                    tmp.isActive = (bool)row["IS_ACTIVE"];
                    tmp.AbnormalityGroup = row["ABNORMAL_GROUP_NAME"].ToString();
                    tmp.AbnormalCondition = row["ABNORMAL_CONDITION_NAME"].ToString();
                    tmp.VHMS = row["IS_VHMS"].ToString() == "True" ? "YES" : row["IS_VHMS"].ToString() == "False" ? "" :"";

                    tmp.MinToleranceValue = row["MIN_TOLERANCE_VALUE"].ToString();
                    tmp.MaxToleranceValue = row["MAX_TOLERANCE_VALUE"].ToString();
                    tmp.MeasurementUnits = row["UOM_NAME"].ToString();
                    tmp.DefectRank = row["DEFECT_RANK_NAME"].ToString();
                    tmp.DefectResponsibility = row["DEFECT_RESP_SHOP_NAME"].ToString();
                    tmp.InspectionMethod = row["INSPECTION_METHOD_NAME"].ToString();
                    tmp.DefectCategory = row["DEFECT_CATAGORY_NAME"].ToString();
                    tmp.DisplaySequence = row["DISPLAY_SEQUENCE"].ToString();
                    tmp.CheckItemPhotoName = row["PHOTO_PATH"].ToString();
                    tmp.AreaPhotoName = row["AREA_PHOTO_PATH"].ToString();

                    photoPath = row["AREA_PHOTO_PATH"].ToString();

                    string[] checkItemPhotSplit = tmp.CheckItemPhotoName.Split('\\');
                    string[] areaphotoSplit = tmp.AreaPhotoName.Split('\\');
                    tmp.CheckItemPhotoName = checkItemPhotSplit[checkItemPhotSplit.Length - 1];
                    tmp.AreaPhotoName = areaphotoSplit[areaphotoSplit.Length - 1];



                    checkItemList.Add(tmp);
                    areaPhotoPath.Add(photoPath);

                }
            }

            string time = System.DateTime.Now.ToString("yyyyMMddHHmmssfff");
            string filePath = ip.ImagePath + "CheckItemImages_" + time;
            DirectoryInfo di = Directory.CreateDirectory(filePath);

            for (int i = 0; i < checkItemList.Count; i++)
            {
                string fileToCopy = ip.ImagePathPrefix + checkItemList[i].photoPath;
                string destinationDirectory = filePath + "\\";
                string[] imageSplit = fileToCopy.Split('\\');
                int imageIndex = imageSplit.Length - 1;
                string existCheck = destinationDirectory + imageSplit[imageIndex];

                if (!string.IsNullOrEmpty(checkItemList[i].photoPath))
                {
                    bool isExist = File.Exists(existCheck);
                    if (isExist == false)
                    {
                        string imagePresentCheck = fileToCopy;
                        bool isPresent = File.Exists(imagePresentCheck);
                        if(isPresent == true)
                        {
                            File.Copy(fileToCopy, destinationDirectory + Path.GetFileName(fileToCopy));
                        }
                        
                    }
                }
                
            }
            

            string areaFilePath = ip.ImagePath + "AreaImages_" + time;
            DirectoryInfo area = Directory.CreateDirectory(areaFilePath);

            for (int i = 0; i < areaPhotoPath.Count; i++)
            {
                string fileToCopy = ip.ImagePathPrefix + areaPhotoPath[i];
                string destinationDirectory = areaFilePath + "\\";
                string[] imageSplit = fileToCopy.Split('\\');
                int imageIndex = imageSplit.Length - 1;
                string existCheck = destinationDirectory + imageSplit[imageIndex];

                if (!string.IsNullOrEmpty(areaPhotoPath[i]))
                {
                    bool isExist = File.Exists(existCheck);
                    if(isExist == false)
                    {
                        string imagePresentCheck = fileToCopy;
                        bool isPresent = File.Exists(imagePresentCheck);
                        if (isPresent == true)
                        {
                            File.Copy(fileToCopy, destinationDirectory + Path.GetFileName(fileToCopy));
                        }
                    }
                    
                }
            }

            string inspectionNAreaImageBefore = ip.ImagePath + "InspectionAndAreaImages_"+ time;
            DirectoryInfo InspNArea = Directory.CreateDirectory(inspectionNAreaImageBefore);
            string inspectionNAreaImage = inspectionNAreaImageBefore + "\\";
            

            System.IO.Compression.ZipFile.CreateFromDirectory(filePath, filePath + ".zip");
            System.IO.Compression.ZipFile.CreateFromDirectory(areaFilePath, areaFilePath + ".zip");


            File.Copy(filePath + ".zip", inspectionNAreaImage + Path.GetFileName(filePath + ".zip"));
            File.Copy(areaFilePath + ".zip", inspectionNAreaImage + Path.GetFileName(areaFilePath + ".zip"));
            System.IO.Compression.ZipFile.CreateFromDirectory(inspectionNAreaImage, inspectionNAreaImageBefore + ".zip");

            //op.checkItemFilePath = "\\VDEM\\VDEMImages\\BulImageDownloads\\" + inspectionNAreaImageBefore + ".zip";
            //op.areaFilePath = "\\VDEM\\VDEMImages\\BulImageDownloads\\AreaImages_" + time + ".zip";
            op.areaFilePath = "\\VDEM\\VDEMImages\\BulkImages\\InspectionAndAreaImages_" + time + ".zip";
            op.inspCheckItemMaster = checkItemList;
                    return rc;
        }
    }
}
