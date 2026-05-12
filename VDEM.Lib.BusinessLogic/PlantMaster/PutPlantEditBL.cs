using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.PlantMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.PlantMaster
{
    public class PutPlantEditBL : BusinessLogicBC
    {
        public PutPlantEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a plant master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutPlantEdit(ref PutPlantEditIP ip, ref PutPlantEditOP op)
        {

            if (ip.plantMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.plantMaster.PK_ID.ToString();
                log.Error("Error: " + op.returnMessage);
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_PLANT_MASTER> tmpPlant = new List<TB_M_PLANT_MASTER>();
            whereCondition = "WHERE PK_ID = " + ip.plantMaster.PK_ID.ToString();

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpPlant);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpPlant.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.plantMaster.PK_ID.ToString();
                log.Error("Error: " + op.returnMessage);
                op.returnValue = -2;
                return -2;
            }

            if (tmpPlant[0].IS_ACTIVE != ip.plantMaster.IS_ACTIVE)
            {
                if (ip.plantMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;
                    
                    QuerLists.Add("select Count(*) as tmpDivision from TB_M_DIVISION_MASTER where PK_ID_PLANT = " + ip.plantMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpDept from TB_M_USER_DEPT_MASTER where PK_ID_PLANT = " + ip.plantMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpLine from TB_M_LINE_MASTER where PK_ID_PLANT = " + ip.plantMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpLinePitch from TB_M_LINE_PITCH_MASTER where PK_ID_PLANT = " + ip.plantMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpProcess from TB_M_PROCESS_MASTER where PK_ID_PLANT = " + ip.plantMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpShift from TB_M_SHIFT_MASTER where PK_ID_PLANT = " + ip.plantMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpUser from TB_M_USER_MASTER where PK_ID_PLANT = " + ip.plantMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpModel from TB_M_MODEL_MASTER where PK_ID_PLANT = " + ip.plantMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpKatashiki from TB_M_KATASHIKI_MASTER where PK_ID_PLANT = " + ip.plantMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpSuffix from TB_M_SUFFIX_MASTER where PK_ID_PLANT = " + ip.plantMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpModelColor from TB_M_MODEL_COLOR where PK_ID_PLANT = " + ip.plantMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpInspCheckItem from TB_M_INSP_CHECKITEM where PK_ID_PLANT = " + ip.plantMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpSpecCheckItem from TB_M_SPEC_CHECKLIST_MASTER where PK_ID_PLANT = " + ip.plantMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpCalender from TB_M_CALENDER_MASTER where PK_ID_PLANT = " + ip.plantMaster.PK_ID);

                    rc = dbc.ExecuteSql(ref errorMessage, QuerLists, ref tmpData);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnValue = rc;
                        op.returnMessage = errorMessage;
                        return rc;
                    }

                    int RowCount = Convert.ToInt32(tmpData.Tables["Table1"].Rows[0]["tmpDivision"]);
                    if (tmpData.Tables.Count>0)
                    {
                        bool isReturn = false;
                        if (Convert.ToInt32(tmpData.Tables["Table1"].Rows[0]["tmpDivision"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", divison";
                            }
                            else
                            {
                                op.returnMessage = "This Plant is referenced to divison";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table2"].Rows[0]["tmpDept"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", department";
                            }
                            else
                            {
                                op.returnMessage = "This Plant is referenced to department";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table3"].Rows[0]["tmpLine"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Line";
                            }
                            else
                            {
                                op.returnMessage = "This Plant is referenced to Line";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table4"].Rows[0]["tmpLinePitch"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Pitch";
                            }
                            else
                            {
                                op.returnMessage = "This Plant is referenced to Pitch";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table5"].Rows[0]["tmpProcess"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Process";
                            }
                            else
                            {
                                op.returnMessage = "This Plant is referenced to Process";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table6"].Rows[0]["tmpShift"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Shift";
                            }
                            else
                            {
                                op.returnMessage = "This Plant is referenced to Shift";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table7"].Rows[0]["tmpUser"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", User";
                            }
                            else
                            {
                                op.returnMessage = "This Plant is referenced to User";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table8"].Rows[0]["tmpModel"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Model";
                            }
                            else
                            {
                                op.returnMessage = "This Plant is referenced to model";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table9"].Rows[0]["tmpKatashiki"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Katashiki";
                            }
                            else
                            {
                                op.returnMessage = "This Plant is referenced to Katashiki";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table10"].Rows[0]["tmpSuffix"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Suffix";
                            }
                            else
                            {
                                op.returnMessage = "This Plant is referenced to Suffix";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table11"].Rows[0]["tmpModelColor"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Color";
                            }
                            else
                            {
                                op.returnMessage = "This Plant is referenced to Color";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table12"].Rows[0]["tmpInspCheckItem"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Insp Check Item";
                            }
                            else
                            {
                                op.returnMessage = "This Plant is referenced to Insp Check Item";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table13"].Rows[0]["tmpSpecCheckItem"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Spec Check Item";
                            }
                            else
                            {
                                op.returnMessage = "This Plant is referenced to Spec Check Item";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table14"].Rows[0]["tmpCalender"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Calender";
                            }
                            else
                            {
                                op.returnMessage = "This Plant is referenced to Calender";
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

            if (ip.plantMaster.PLANT_CD != tmpPlant[0].PLANT_CD)
            {
                List<TB_M_PLANT_MASTER> tmp = new List<TB_M_PLANT_MASTER>();
                whereCondition = " Where PLANT_CD = '" + ip.plantMaster.PLANT_CD + "'";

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
                    log.Error("Error: " + op.returnMessage);
                    return -1;
                }
            }

            if (ip.plantMaster.PLANT_NAME.ToUpper() != tmpPlant[0].PLANT_NAME.ToUpper())
            {
                List<TB_M_PLANT_MASTER> tmp = new List<TB_M_PLANT_MASTER>();
                whereCondition = " Where PLANT_NAME = '" + ip.plantMaster.PLANT_NAME + "'";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmp);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                if (tmp.Count > 0)
                {
                    op.returnValue = -3;
                    op.returnMessage = "Duplicate Plant Name";
                    return -1;
                }
            }

            tmpPlant[0].PK_ID_COMPANY = ip.plantMaster.PK_ID_COMPANY;
            tmpPlant[0].PLANT_CD = ip.plantMaster.PLANT_CD;
            tmpPlant[0].PLANT_NAME = ip.plantMaster.PLANT_NAME;
            tmpPlant[0].IS_ACTIVE = ip.plantMaster.IS_ACTIVE;
            tmpPlant[0].UPDATE_BY = ip.plantMaster.UPDATE_BY;
            tmpPlant[0].UPDATE_DATE = DateTime.Now;

            rc = dbc.Save(ref errorMessage, ref tmpPlant);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.plantMaster = tmpPlant[0];

            return rc;
        }
    }
}
