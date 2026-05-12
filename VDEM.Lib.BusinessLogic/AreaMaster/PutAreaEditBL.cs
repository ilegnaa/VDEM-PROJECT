using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.AreaMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.AreaMaster
{
    public class PutAreaEditBL : BusinessLogicBC
    {
        public PutAreaEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a area master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutAreaEdit(ref PutAreaEditIP ip, ref PutAreaEditOP op)
        {
            
            if (ip.areaMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.areaMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_AREA_MASTER> tmpArea = new List<TB_M_AREA_MASTER>();
            whereCondition = "WHERE PK_ID = " + ip.areaMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpArea);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpArea[0].IS_ACTIVE != ip.areaMaster.IS_ACTIVE)
            {
                if (ip.areaMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpCheckItem from TB_M_INSP_CHECKITEM where PK_ID_VEHICLE_AREA = " + ip.areaMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpSpecItem from TB_M_SPEC_CHECKLIST_MASTER where PK_ID_VEHICLE_AREA = " + ip.areaMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpcheckMap from TB_M_CHECK_ITEM_SFX_PR_MAP where PK_ID_AREA = " + ip.areaMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpVehDefectH from TB_R_VEH_DEFECT_H where PK_ID_AREA = " + ip.areaMaster.PK_ID + "and DECLARATION_TYPE in(1,2,7,5,6)");

                    rc = dbc.ExecuteSql(ref errorMessage, QuerLists, ref tmpData);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnValue = rc;
                        op.returnMessage = errorMessage;
                        return rc;
                    }

                    if (tmpData.Tables.Count > 0)
                    {
                        bool isReturn = false;
                        if (Convert.ToInt32(tmpData.Tables["Table1"].Rows[0]["tmpCheckItem"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Check Item";
                            }
                            else
                            {
                                op.returnMessage = "This area element is referenced to Check Item";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table2"].Rows[0]["tmpSpecItem"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Spec Item";
                            }
                            else
                            {
                                op.returnMessage = "This area element is referenced to Spec Item";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table3"].Rows[0]["tmpcheckMap"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Check item mapping";
                            }
                            else
                            {
                                op.returnMessage = "This area element is referenced to Check item mapping";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table4"].Rows[0]["tmpVehDefectH"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", transaction";
                            }
                            else
                            {
                                op.returnMessage = "This area element is referenced to transaction";
                            }
                        }

                        if (isReturn == true)
                        {
                            op.returnValue = -9;
                            return -1;
                        }
                    }
                }
            }

            if (ip.areaMaster.AREA_CODE != tmpArea[0].AREA_CODE)
            {
                List<TB_M_AREA_MASTER> tmp = new List<TB_M_AREA_MASTER>();
                whereCondition = " Where AREA_CODE = '" + ip.areaMaster.AREA_CODE + "' and PK_ID_DIVISION = " + ip.areaMaster.PK_ID_DIVISION;
                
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
                    op.returnValue = -2;
                    op.returnMessage = "Duplicate Code Entry";
                    return -1;
                }
               
            }

            if(ip.areaMaster.AREA_NAME.ToUpper() != tmpArea[0].AREA_NAME.ToUpper())
            {
                List<TB_M_AREA_MASTER> tmpName = new List<TB_M_AREA_MASTER>();
                whereCondition = " Where AREA_NAME = '" + ip.areaMaster.AREA_NAME + "' and PK_ID_DIVISION = " + ip.areaMaster.PK_ID_DIVISION;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpName);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                if (tmpName.Count > 0)
                {
                    op.returnValue = -3;
                    op.returnMessage = "Duplicate Area Name";
                    return -1;
                }
            }

            if (tmpArea.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.areaMaster.PK_ID.ToString();
                op.returnValue = -2;
                return -2;
            }

            if (string.IsNullOrEmpty(tmpArea[0].PHOTO_PATH))
            {
                tmpArea[0].PHOTO_PATH = "";
            }
            if (!string.IsNullOrEmpty(ip.photoFile))
            {
                string oTempFilePath = string.Empty;
                oTempFilePath = ip.areaImagePath + tmpArea[0].PK_ID + "_Area" + ".jpg";
                if ((System.IO.File.Exists(oTempFilePath)))
                {
                    System.IO.File.Delete(tmpArea[0].PK_ID + "_Area" + ".jpg");
                }
                byte[] imgarr = Convert.FromBase64String(ip.photoFile);
                System.IO.File.WriteAllBytes(oTempFilePath, imgarr);
            }
            tmpArea[0].PK_ID_PLANT = ip.areaMaster.PK_ID_PLANT;
            tmpArea[0].PK_ID_DIVISION = ip.areaMaster.PK_ID_DIVISION;
            tmpArea[0].PK_ID_AREA_MAIN = ip.areaMaster.PK_ID_AREA_MAIN;
            tmpArea[0].AREA_CODE = ip.areaMaster.AREA_CODE;
            tmpArea[0].AREA_NAME = ip.areaMaster.AREA_NAME;
            tmpArea[0].IS_ACTIVE = ip.areaMaster.IS_ACTIVE;
            tmpArea[0].UPDATE_BY = ip.areaMaster.UPDATE_BY;
            tmpArea[0].UPDATE_DATE = DateTime.Now;
            log.Info("SavingObject :  " + Serialize(tmpArea));
            rc = dbc.Save(ref errorMessage, ref tmpArea);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.areaMaster = tmpArea[0];

            

            return rc;
        }
    }
}
