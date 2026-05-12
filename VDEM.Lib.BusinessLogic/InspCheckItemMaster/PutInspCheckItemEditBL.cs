using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.InspCheckItemMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.InspCheckItemMaster
{
    public class PutInspCheckItemEditBL : BusinessLogicBC
    {
        public PutInspCheckItemEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a InspCheckItem master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutInspCheckItemEdit(ref PutInspCheckItemEditIP ip, ref PutInspCheckItemEditOP op)
        {
            
            if (ip.inspCheckItemMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.inspCheckItemMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }
            log.Info("PK_ID not equal to 0");

            List<TB_M_INSP_CHECKITEM> tmpInspCheckItem = new List<TB_M_INSP_CHECKITEM>();
            whereCondition = "WHERE PK_ID = " + ip.inspCheckItemMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpInspCheckItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
         
            if (tmpInspCheckItem.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.inspCheckItemMaster.PK_ID.ToString();
                op.returnValue = -2;
                return -2;
            }

            if (tmpInspCheckItem[0].IS_ACTIVE != ip.inspCheckItemMaster.IS_ACTIVE)
            {
                if (ip.inspCheckItemMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpCheckMap from TB_M_CHECK_ITEM_SFX_PR_MAP where PK_ID_INSP_CHECK_ITEM = " + ip.inspCheckItemMaster.PK_ID + " and IS_ACTIVE = 1 AND END_SCHEDULE_PK_ID IS NULL");
                    QuerLists.Add("select Count(*) as tmpVehDefectH from TB_R_VEH_DEFECT_H where PK_ID_CHECKITEM = " + ip.inspCheckItemMaster.PK_ID);
                    //QuerLists.Add("select Count(*) as tmpAbnormalCon from TB_M_CHKITEM_GR_ABNORML_CON_MAP where PK_ID_INSP_CHEKITEM = " + ip.inspCheckItemMaster.PK_ID + " and IS_ACTIVE = 1");

                    rc = dbc.ExecuteSql(ref errorMessage, QuerLists, ref tmpData);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnValue = rc;
                        op.returnMessage = errorMessage;
                        return rc;
                    }
                    log.Info("Active Status");
                    if (tmpData.Tables.Count > 0)
                    {
                        bool isReturn = false;
                        if (Convert.ToInt32(tmpData.Tables["Table1"].Rows[0]["tmpCheckMap"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Check Item Mapping";
                            }
                            else
                            {
                                op.returnMessage = "This Check item is referenced to Check Item Mapping";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table2"].Rows[0]["tmpVehDefectH"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Transactions";
                            }
                            else
                            {
                                op.returnMessage = "This Check item is referenced to transactions";
                            }
                        }
                        //if (Convert.ToInt32(tmpData.Tables["Table3"].Rows[0]["tmpAbnormalCon"]) > 0)
                        //{
                        //    isReturn = true;
                        //    if (op.returnMessage != null)
                        //    {
                        //        op.returnMessage = op.returnMessage + ", abnormal condition Mapping";
                        //    }
                        //    else
                        //    {
                        //        op.returnMessage = "This Check item is referenced to abnormal condition mapping";
                        //    }
                        //}
                        if (isReturn == true)
                        {
                            op.returnValue = -9;
                            return -1;
                        }
                        log.Info("Deactive Status of records");

                    }
                }

            }

            if (ip.inspCheckItemMaster.VEHICLE_INSPECTION_CHECK_ITEM.ToUpper()!= tmpInspCheckItem[0].VEHICLE_INSPECTION_CHECK_ITEM.ToUpper() 
                 || ip.inspCheckItemMaster.PK_ID_VEHICLE_AREA != tmpInspCheckItem[0].PK_ID_VEHICLE_AREA)
            {
                string itemName = ip.inspCheckItemMaster.VEHICLE_INSPECTION_CHECK_ITEM.Replace("'", "''");
                List<TB_M_INSP_CHECKITEM> tmp = new List<TB_M_INSP_CHECKITEM>();
                whereCondition = " Where PK_ID_VEHICLE_AREA = " + ip.inspCheckItemMaster.PK_ID_VEHICLE_AREA + " and  PK_ID_AREA_MAIN = " + ip.inspCheckItemMaster.PK_ID_AREA_MAIN + " and VEHICLE_INSPECTION_CHECK_ITEM = '" + itemName + "' and PK_ID_MODEL_CODE = " + ip.inspCheckItemMaster.PK_ID_MODEL_CODE + " and PK_ID_DIVISION = " + ip.inspCheckItemMaster.PK_ID_DIVISION;


                rc = dbc.Select(ref errorMessage, whereCondition, ref tmp);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                if (tmp.Count > 0)
                {
                    op.returnValue = -5;
                    op.returnMessage = "Duplicate Entry";
                    return -1;
                }
            }

            string photoPath = string.Empty;
            if (!string.IsNullOrEmpty(ip.photoFile))
            {
                string oTempFilePath = string.Empty;
                oTempFilePath = ip.checkItemImagePath + op.inspCheckItemMaster.PK_ID + ".jpg";
                oTempFilePath = tmpInspCheckItem[0].PHOTO_PATH;
                if (!string.IsNullOrEmpty(tmpInspCheckItem[0].PHOTO_PATH))
                {
                    if ((System.IO.File.Exists(oTempFilePath)))
                    {
                        string[] imageName = oTempFilePath.Split('.');
                        string finalImageName = imageName[imageName.Length - 2];
                        char lastCharcter = finalImageName[finalImageName.Length - 1];
                        if (lastCharcter == 'm')
                        {
                            oTempFilePath = ip.checkItemImagePath + tmpInspCheckItem[0].PK_ID + "_CheckItem_1" + ".jpg";
                            tmpInspCheckItem[0].PHOTO_PATH = ip.checkItemImagePath + tmpInspCheckItem[0].PK_ID + "_CheckItem_1" + ".jpg";
                        }
                        else
                        {
                            string[] imageNum = finalImageName.Split('_');
                            int num = Convert.ToInt32(imageNum[imageNum.Length - 1]);
                            int nextNum = num + 1;
                            oTempFilePath = ip.checkItemImagePath + tmpInspCheckItem[0].PK_ID + "_CheckItem_" + nextNum + ".jpg";
                            tmpInspCheckItem[0].PHOTO_PATH = ip.checkItemImagePath + tmpInspCheckItem[0].PK_ID + "_CheckItem_" + nextNum + ".jpg";
                        }
                        byte[] imgarr = Convert.FromBase64String(ip.photoFile);
                        System.IO.File.WriteAllBytes(oTempFilePath, imgarr);
                        //System.IO.File.Delete(op.inspCheckItemMaster.PK_ID + ".jpg");
                    }
                    else
                    {
                        oTempFilePath = ip.checkItemImagePath + tmpInspCheckItem[0].PK_ID + "_CheckItem" + ".jpg";
                        byte[] imgarr = Convert.FromBase64String(ip.photoFile);
                        System.IO.File.WriteAllBytes(oTempFilePath, imgarr);
                        tmpInspCheckItem[0].PHOTO_PATH = ip.checkItemImagePath + tmpInspCheckItem[0].PK_ID + "_CheckItem" + ".jpg";
                    }
                }
                else
                {
                    oTempFilePath = ip.checkItemImagePath + tmpInspCheckItem[0].PK_ID + "_CheckItem" + ".jpg";
                    byte[] imgarr = Convert.FromBase64String(ip.photoFile);
                    System.IO.File.WriteAllBytes(oTempFilePath, imgarr);
                    tmpInspCheckItem[0].PHOTO_PATH = ip.checkItemImagePath + tmpInspCheckItem[0].PK_ID + "_CheckItem" + ".jpg";
                }

                //byte[] imgarr = Convert.FromBase64String(ip.photoFile);
                //System.IO.File.WriteAllBytes(oTempFilePath, imgarr);
            }

            if (string.IsNullOrEmpty(tmpInspCheckItem[0].PHOTO_PATH))
            {
                tmpInspCheckItem[0].PHOTO_PATH = "";
            }
            tmpInspCheckItem[0].PK_ID_DEPARTMENT = ip.inspCheckItemMaster.PK_ID_DEPARTMENT;
            tmpInspCheckItem[0].PK_ID_PLANT = ip.inspCheckItemMaster.PK_ID_PLANT;
            tmpInspCheckItem[0].PK_ID_DIVISION = ip.inspCheckItemMaster.PK_ID_DIVISION;
            tmpInspCheckItem[0].PK_ID_INSPECTION_LINE = ip.inspCheckItemMaster.PK_ID_INSPECTION_LINE;
            tmpInspCheckItem[0].PK_ID_MODEL_CODE = ip.inspCheckItemMaster.PK_ID_MODEL_CODE;
            tmpInspCheckItem[0].PK_ID_VEHICLE_AREA = ip.inspCheckItemMaster.PK_ID_VEHICLE_AREA;
            tmpInspCheckItem[0].PK_ID_AREA_MAIN = ip.inspCheckItemMaster.PK_ID_AREA_MAIN;
            tmpInspCheckItem[0].PK_ID_INSPECTION_FREQUENCY = ip.inspCheckItemMaster.PK_ID_INSPECTION_FREQUENCY;
            tmpInspCheckItem[0].PK_ID_DEFECT_PRIORITY = ip.inspCheckItemMaster.PK_ID_DEFECT_PRIORITY;
            tmpInspCheckItem[0].PK_ID_VEHICLE_ZONE = ip.inspCheckItemMaster.PK_ID_VEHICLE_ZONE;
            tmpInspCheckItem[0].PK_ID_VEHICLE_SYSTEM = ip.inspCheckItemMaster.PK_ID_VEHICLE_SYSTEM;
            tmpInspCheckItem[0].PK_ID_VEHICLE_FUNCTION = ip.inspCheckItemMaster.PK_ID_VEHICLE_FUNCTION;
            tmpInspCheckItem[0].PK_ID_RE_INSPECTION_LOCATION = ip.inspCheckItemMaster.PK_ID_RE_INSPECTION_LOCATION;
            tmpInspCheckItem[0].VEHICLE_INSPECTION_CHECK_ITEM = ip.inspCheckItemMaster.VEHICLE_INSPECTION_CHECK_ITEM;
            tmpInspCheckItem[0].CVIS_NO = ip.inspCheckItemMaster.CVIS_NO;
            tmpInspCheckItem[0].MANUFACTURING_LINE = ip.inspCheckItemMaster.MANUFACTURING_LINE;
            tmpInspCheckItem[0].MANUFACTURING_PROCESS = ip.inspCheckItemMaster.MANUFACTURING_PROCESS;
            tmpInspCheckItem[0].MANUFACTURING_PROCESS_CATEGORY = string.Empty;
            tmpInspCheckItem[0].PK_ID_MANUFACTURING_PROCESS_CATEGORY = ip.inspCheckItemMaster.PK_ID_MANUFACTURING_PROCESS_CATEGORY;
            tmpInspCheckItem[0].TEBA = ip.inspCheckItemMaster.TEBA;
            tmpInspCheckItem[0].JKK = ip.inspCheckItemMaster.JKK;
            tmpInspCheckItem[0].WISNO = ip.inspCheckItemMaster.WISNO;
            tmpInspCheckItem[0].REMARKS = ip.inspCheckItemMaster.REMARKS;
            tmpInspCheckItem[0].IS_PHOTOGRID = ip.inspCheckItemMaster.IS_PHOTOGRID;
            tmpInspCheckItem[0].IS_ACTIVE = ip.inspCheckItemMaster.IS_ACTIVE;
            tmpInspCheckItem[0].UPDATE_BY = ip.inspCheckItemMaster.UPDATE_BY;
            tmpInspCheckItem[0].UPDATE_DATE = DateTime.Now;
            rc = dbc.Save(ref errorMessage, ref tmpInspCheckItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.inspCheckItemMaster = tmpInspCheckItem[0];
            return rc;
        }
    }
}
