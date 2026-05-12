using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SpecCheckItemMaster;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Web;
using System.Linq;
using System;

namespace VDEM.Lib.BusinessLogic.SpecCheckItemMaster
{
    public class GetSpecCheckItemListforDownloadBL : BusinessLogicBC
    {
        public GetSpecCheckItemListforDownloadBL(ref DBConnection dbco)
        {
            dbc = dbco;

        }

        /// <summary>
        /// Business logic to fetch SpecCheckItemList data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing SpecCheckItemList master data</returns>
        public int GetSpecCheckItemListforDownload(ref GetSpecCheckItemListIP ip, ref GetSpecCheckItemListForDownloadOP op)
        {
            DataTable tmpDefectsForLine = new DataTable();
            string SqlQuery = @"select PM.PLANT_NAME,DIM.DIVISION_NAME ,DM.USER_DEPARTMENT_NAME, LM.LINE_NAME, SCM.CVIS_NO, MM.MODEL_NAME, AM.AREA_MAIN_NAME,
                                SE.SPEC_ELEMENT_NAME,SCM.SPEC_CHECK_ITEM_NAME,INM.INSPECTION_METHOD_NAME, INF.INSPECTION_FREQUENCY_NAME,
                                DR.DEFECT_RANK_NAME,DP.DEFECT_PRIORITY_NAME,DRS.DEFECT_RESP_SHOP_NAME,ZM.ZONE_NAME, SM.VEHICLE_SYSTEM_NAME,
                                FM.VEHICLE_FUNCTION_NAME, RLM.RE_INSPECTION_LOC_NAME,   
                                LMT. LINE_NAME as MANUFACTURING_LINE,PMT.PROCESS_NAME as MANUFACTURING_PROCESS, 
								MPC.MFG_PROCESS_CATAGORY_NAME,SCM.TEBA, SCM.JKK, SCM.WISNO, SCM.IS_VHMS,SCM.GALC_FLAG,SCM.GALC_STD_FIELD,
								SC.SPEC_CONDITION,DC.DEFECT_CATAGORY_NAME,SC.PHOTO_PATH,SCM.PART_SCAN_FLAG,SC.DISPLAY_SEQUENCE,
								SC.STANDARD_CONDITION,SC.STANDARD_CONDITION,SC.STD_CONDITION_RANGE,SC.AB_CONDITION,SC.PK_ID_PROBLEM_SRC,
								LMQ.LINE_NAME as 'QG_LINE',
								PMQ.PROCESS_NAME as 'QG_PROCESS'
                                from TB_M_SPEC_CHECKLIST_MASTER SCM
                                left join TB_M_PLANT_MASTER PM on SCM.PK_ID_PLANT = PM.PK_ID
                                left join TB_M_DIVISION_MASTER DIM on SCM.PK_ID_DIVISION = DIM.PK_ID
                                left join TB_M_USER_DEPT_MASTER DM on SCM.PK_ID_DEPARTMENT = DM.PK_ID
                                left join TB_M_LINE_MASTER LM on SCM.PK_ID_INSPECTION_LINE = LM.PK_ID
                                left join TB_M_MODEL_MASTER MM on SCM.PK_ID_MODEL_CODE = MM.PK_ID
                                left join TB_M_AREA_MAIN AM on SCM.PK_ID_AREA_MAIN = AM.PK_ID
                                left join TB_M_SPEC_ELEMENT_MASTER SE on SCM.PK_ID_SPEC_ELEMENT = SE.PK_ID
                                left join TB_M_DEFECT_PRIORITY_MASTER DP on SCM.PK_ID_DEFECT_PRIORITY = DP.PK_ID
                                left join TB_M_ZONE_MASTER ZM on SCM.PK_ID_VEHICLE_ZONE = ZM.PK_ID
                                left join TB_M_SYSTEM_MASTER SM on SCM.PK_ID_VEHICLE_SYSTEM = SM.PK_ID
                                left join TB_M_VEH_FUNCTION_MASTER FM on SCM.PK_ID_VEHICLE_FUNCTION = FM.PK_ID
                                left join TB_M_RE_INSPECTION_LOC_MASTER RLM on SCM.PK_ID_RE_INSPECTION_LOCATION = RLM.PK_ID
                                left join TB_M_MFG_PROCESS_CAT_MASTER MPC on SCM.PK_ID_MANUFACTURING_PROCESS_CATEGORY = MPC.PK_ID
                                left join TB_M_INSPECTION_FREQ_MASTER INF on SCM.PK_ID_INSPECTION_FREQUENCY = INF.PK_ID 
                                left join TB_M_INSPECTION_METHOD_MASTER INM on SCM.PK_ID_INSPECTION_METHOD = INM.PK_ID 
                                left join TB_M_DEFECT_RANK_MASTER DR on SCM.PK_ID_DEFECT_RANK = DR.PK_ID 
                                left join TB_M_DEFECT_RESP_MASTER DRS on SCM.PK_ID_DEFECT_RESPONSIBILITY = DRS.PK_ID   
                                LEFT JOIN (
								SELECT * 
								FROM TB_M_SPEC_CONDITION
								 WHERE IS_ACTIVE <> 0
							) SC ON SCM.PK_ID = SC.PK_ID_SPEC_CHECKITEM
                                left join TB_M_DEFECT_CATAGORY_MASTER DC on SC.PK_ID_DEFECT_CATEGORY = DC.PK_ID
                                left join TB_M_PROCESS_MASTER PMT on PMT.PK_ID= SC.PK_ID_PROBLEM_SRC
								left join TB_M_LINE_MASTER LMT ON LMT.PK_ID=PMT.PK_ID_LINE
                                
								left join TB_M_PROCESS_SPEC_CONDITION_MAP PSCM ON PSCM.PK_ID_SPEC_CONDITION = SC.PK_ID and PSCM.IS_ACTIVE=1 and PSCM.IS_SHOP_QG=1
								left join TB_M_PROCESS_MASTER PMQ ON PMQ.PK_ID = PSCM.PK_ID_PROCESS
								left join TB_M_LINE_MASTER LMQ ON LMQ.PK_ID = PSCM.PK_ID_LINE ";

            SqlQuery += " where SCM.PK_ID > 0  and SC.IS_ACTIVE=1 and SCM.IS_ACTIVE=1";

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
            if (ip.inspectionLinePkId != "ALL")
            {
                SqlQuery += " and SCM.PK_ID_INSPECTION_LINE = " + ip.inspectionLinePkId;
            }
            if (ip.modelPkId != "ALL")
            {
                SqlQuery += " and SCM.PK_ID_MODEL_CODE = " + ip.modelPkId;
            }
            if (ip.areaMainPkId != "ALL")
            {
                SqlQuery += " and SCM.PK_ID_AREA_MAIN = " + ip.areaMainPkId;
            }
            if (ip.specElementPkId != "ALL")
            {
                SqlQuery += " and SCM.PK_ID_SPEC_ELEMENT = " + ip.specElementPkId;
            }
            if (ip.rankPkId != "ALL")
            {
                SqlQuery += " and SCM.PK_ID_DEFECT_RANK = " + ip.rankPkId;
            }
            if (ip.priorityPkId != "ALL")
            {
                SqlQuery += " and SCM.PK_ID_DEFECT_PRIORITY = " + ip.priorityPkId;
            }
            if (ip.respoPkId != "ALL")
            {
                SqlQuery += " and SCM.PK_ID_DEFECT_RESPONSIBILITY = " + ip.respoPkId;
            }
            if (ip.zonePkId != "ALL")
            {
                SqlQuery += " and SCM.PK_ID_VEHICLE_ZONE = " + ip.zonePkId;
            }
            if (ip.systemPkId != "ALL")
            {
                SqlQuery += " and SCM.PK_ID_VEHICLE_SYSTEM = " + ip.systemPkId;
            }
            if (ip.fucntionPkId != "ALL")
            {
                SqlQuery += " and SCM.PK_ID_VEHICLE_FUNCTION = " + ip.fucntionPkId;
            }
            if (ip.inspMethPkId != "ALL")
            {
                SqlQuery += " and SCM.PK_ID_INSPECTION_METHOD = " + ip.inspMethPkId;
            }
            if (ip.renInspPkId != "ALL")
            {
                SqlQuery += " and SCM.PK_ID_RE_INSPECTION_LOCATION = " + ip.renInspPkId;
            }
            if (ip.mfgCatPkId != "ALL")
            {
                SqlQuery += " and SCM.PK_ID_MANUFACTURING_PROCESS_CATEGORY = " + ip.mfgCatPkId;
            }
            if (ip.defectdata == true)
            {
                SqlQuery += " AND (SC.PK_ID_PROBLEM_SRC IS NULL OR SC.PK_ID_PROBLEM_SRC = 0)";
            }
            if (ip.SpecItemPkId != "")
            {
                SqlQuery += " and SCM.SPEC_CHECK_ITEM_NAME = '" + ip.SpecItemPkId + "' ";
            }
            if (ip.isActive != "ALL")
            {
                if (ip.isActive == "Not Mapped")
                {
                    DataTable tmpSpecItem = new DataTable();
                    DataTable mapSpecItem = new DataTable();
                    DataTable traSpecItem = new DataTable();

                    List<decimal> mappedSpecItem = new List<decimal>();
                    List<decimal> transSpecItem = new List<decimal>();
                    List<decimal> Items = new List<decimal>();

                    string SqlQuery1 = @"select distinct PK_ID_SPEC_CHECK_ITEM FROM TB_M_SPEC_CHECKLIST_MAPPING WHERE IS_ACTIVE = 1";
                    rc = dbc.ExecuteSql(ref errorMessage, SqlQuery1, ref mapSpecItem);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    if (mapSpecItem.Rows != null && mapSpecItem.Rows.Count > 0)
                    {
                        foreach (DataRow row in mapSpecItem.Rows)
                        {
                            mappedSpecItem.Add((decimal)row["PK_ID_SPEC_CHECK_ITEM"]);
                        }
                    }

                    SqlQuery1 = @"Select PK_ID from TB_M_SPEC_CHECKLIST_MASTER";
                    rc = dbc.ExecuteSql(ref errorMessage, SqlQuery1, ref tmpSpecItem);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    if (tmpSpecItem.Rows != null && tmpSpecItem.Rows.Count > 0)
                    {
                        foreach (DataRow row in tmpSpecItem.Rows)
                        {
                            Items.Add((decimal)row["PK_ID"]);
                        }
                    }

                    SqlQuery1 = @"SELECT distinct PK_ID_CHECKITEM FROM VW_R_VEH_DEFECT_H
                                WHERE PK_ID_CHECKITEM != 0 AND PK_ID_CHECKITEM IS NOT NULL
                                AND DECLARATION_TYPE IN (2,6)";
                    rc = dbc.ExecuteSql(ref errorMessage, SqlQuery1, ref traSpecItem);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    if (traSpecItem.Rows != null && traSpecItem.Rows.Count > 0)
                    {
                        foreach (DataRow row in traSpecItem.Rows)
                        {
                            transSpecItem.Add((decimal)row["PK_ID_CHECKITEM"]);
                        }
                    }

                    var unioun = transSpecItem.Union(mappedSpecItem).ToList();
                    var result = Items.Except(unioun).ToList();

                    if (result.Count > 0)
                    {
                        string PkIds = string.Join(",", result.ToArray());
                        SqlQuery += " and SCM.PK_ID in ( " + PkIds + " ) ";
                    }
                }
                else
                {
                    SqlQuery += " and SCM.IS_ACTIVE = " + ip.isActive;
                }

            }

            SqlQuery += " order by SPEC_CHECK_ITEM_NAME ASC";

            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpDefectsForLine);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<specItem> specItemList = new List<specItem>();
            List<string> areaPhotoPath = new List<string>();
            if (tmpDefectsForLine.Rows != null && tmpDefectsForLine.Rows.Count > 0)
            {
                foreach (DataRow row in tmpDefectsForLine.Rows)
                {
                    string photoPath = string.Empty;
                    specItem tmp = new specItem();
                    tmp.PlantName = row["PLANT_NAME"].ToString();
                    tmp.DivisionName = row["DIVISION_NAME"].ToString();
                    tmp.DepartmentName = row["USER_DEPARTMENT_NAME"].ToString();
                    tmp.InspLine = row["LINE_NAME"].ToString();
                    tmp.CvisNo = row["CVIS_NO"].ToString();
                    tmp.ModelName = row["MODEL_NAME"].ToString();
                    tmp.VehAreaMain = row["AREA_MAIN_NAME"].ToString();
                    tmp.SpecElement = row["SPEC_ELEMENT_NAME"].ToString();
                    tmp.SpecCheckItem = row["SPEC_CHECK_ITEM_NAME"].ToString();
                    tmp.InspMethod = row["INSPECTION_METHOD_NAME"].ToString();
                    tmp.InspFrequency = row["INSPECTION_FREQUENCY_NAME"].ToString();
                    tmp.DefectRank = row["DEFECT_RANK_NAME"].ToString();
                    tmp.DefectPriority = row["DEFECT_PRIORITY_NAME"].ToString();
                    tmp.DefectResponsibility = row["DEFECT_RESP_SHOP_NAME"].ToString();
                    tmp.VehZone = row["ZONE_NAME"].ToString();
                    tmp.VehSystem = row["VEHICLE_SYSTEM_NAME"].ToString();
                    tmp.VehFunction = row["VEHICLE_FUNCTION_NAME"].ToString();
                    tmp.ReInspLocation = row["RE_INSPECTION_LOC_NAME"].ToString();
                    tmp.MfgLine = row["MANUFACTURING_LINE"].ToString();
                    tmp.MfgProcess = row["MANUFACTURING_PROCESS"].ToString();
                    tmp.MfgCategory = row["MFG_PROCESS_CATAGORY_NAME"].ToString();
                    tmp.QGLine = row["QG_LINE"].ToString() ?? "";
                    tmp.QGProcess = row["QG_PROCESS"].ToString() ?? "";
                    tmp.TEBA = row["TEBA"].ToString();
                    tmp.Jkk = row["JKK"].ToString();
                    tmp.WisNo = row["WISNO"].ToString();
                    tmp.IsGalcAvailable = row["GALC_FLAG"].ToString() == "True" ? "Yes" : row["GALC_FLAG"].ToString() == "False" ? "No" : "";
                    tmp.VHMS = row["IS_VHMS"].ToString() == "True" ? "YES" : row["IS_VHMS"].ToString() == "False" ? "" : "";
                    tmp.GalcScanCondition = row["GALC_STD_FIELD"].ToString();
                    tmp.Standard_Condition_Part_Scan = row["STANDARD_CONDITION"].ToString();
                    tmp.Selected_Value_Part_Scan = row["STD_CONDITION_RANGE"].ToString();
                    tmp.SpecCondition = row["SPEC_CONDITION"].ToString();
                    tmp.AbnormalCondition = row["AB_CONDITION"].ToString();
                    tmp.DefectCategory = row["DEFECT_CATAGORY_NAME"].ToString();
                    tmp.PhotoPath = row["PHOTO_PATH"].ToString();
                    tmp.IsPartScanAvailable = row["PART_SCAN_FLAG"].ToString() == "True" ? "Yes" : row["PART_SCAN_FLAG"].ToString() == "False" ? "No" : "";
                    tmp.DisplayOrder = row["DISPLAY_SEQUENCE"].ToString();
                    photoPath = row["PHOTO_PATH"].ToString();

                    if (!string.IsNullOrEmpty(tmp.Selected_Value_Part_Scan) && tmp.Selected_Value_Part_Scan != "-"
                        && tmp.Selected_Value_Part_Scan != "0-0")
                    {
                        string[] tmpString = tmp.Selected_Value_Part_Scan.Split("-");
                        int startingIndex = 0;
                        int LastIndex = 0;
                        int LastIndex1 = 0;
                        if (tmpString.Length > 0 && !string.IsNullOrEmpty(tmp.Standard_Condition_Part_Scan))
                        {
                            startingIndex = Convert.ToInt16(tmpString[0]);
                            startingIndex -= 1;
                            LastIndex = Convert.ToInt16(tmpString[tmpString.Length - 1]);
                            LastIndex -= 1;
                            LastIndex1 = LastIndex - startingIndex;
                            tmp.Selected_Value_Part_Scan = tmp.Standard_Condition_Part_Scan.Substring(startingIndex, LastIndex1);
                        }


                    }

                    specItemList.Add(tmp);
                    areaPhotoPath.Add(photoPath);


                }
            }

            //if(Directory.Exists(ip.ToFolder)){
            //    System.IO.DirectoryInfo di = new DirectoryInfo(ip.ToFolder);

            //    foreach (FileInfo file in di.GetFiles())
            //    {
            //        file.Delete();
            //    }

            //}


            string time = System.DateTime.Now.ToString("yyyyMMddHHmmssfff");
            string filePath = ip.ImagePath + "SpecItemImages_" + time;
            DirectoryInfo di = Directory.CreateDirectory(filePath);

            for (int i = 0; i < specItemList.Count; i++)
            {
                string fileToCopy = specItemList[i].PhotoPath;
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
                        File.Copy(fileToCopy, destinationDirectory + Path.GetFileName(fileToCopy));
                    }
                }
            }

            System.IO.Compression.ZipFile.CreateFromDirectory(filePath, filePath + ".zip");

            //string filename = ip.ZipTo +"_" +time + ".zip";
            //ZipFile.CreateFromDirectory(ip.ToFolder, filename);

            op.filePath = "\\VDEM\\VDEMImages\\BulkImages\\SpecItemImages_" + time + ".zip";
            op.specCheckItemMaster = specItemList;

            return rc;
        }
    }
}
