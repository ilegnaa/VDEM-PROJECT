using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.InspectionMethodMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.InspectionMethodMaster
{
    public class PutInspectionMethodEditBL : BusinessLogicBC
    {
        public PutInspectionMethodEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a Inspection Location Master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutInspectionMethodEdit(ref PutInspectionMethodEditIP ip, ref PutInspectionMethodEditOP op)
        {
            
            if (ip.inspMethodMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.inspMethodMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_INSPECTION_METHOD_MASTER> tmpInspMethodMaster = new List<TB_M_INSPECTION_METHOD_MASTER>();
            whereCondition = "WHERE PK_ID = " + ip.inspMethodMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpInspMethodMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpInspMethodMaster.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.inspMethodMaster.PK_ID.ToString();
                op.returnValue = -2;
                return -2;
            }

            if (tmpInspMethodMaster[0].IS_ACTIVE != ip.inspMethodMaster.IS_ACTIVE)
            {
                if (ip.inspMethodMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpCheckItem from TB_M_INSP_CHECKITEM where PK_ID_INSPECTION_METHOD = " + ip.inspMethodMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpCheckAbnormalConMap from TB_M_CHKITEM_GR_ABNORML_CON_MAP where PK_ID_INSPECTION_METHOD = " + ip.inspMethodMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpSpecItem from TB_M_SPEC_CHECKLIST_MASTER where PK_ID_INSPECTION_METHOD = " + ip.inspMethodMaster.PK_ID + " and IS_ACTIVE = 1");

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
                                op.returnMessage = op.returnMessage + ", check item";
                            }
                            else
                            {
                                op.returnMessage = "This insp method is referenced to check item";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table2"].Rows[0]["tmpCheckAbnormalConMap"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", abnormal groups";
                            }
                            else
                            {
                                op.returnMessage = "This insp method is referenced to abnormal groups";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table3"].Rows[0]["tmpSpecItem"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", spec item";
                            }
                            else
                            {
                                op.returnMessage = "This insp method is referenced to spec item";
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

            if (ip.inspMethodMaster.INSPECTION_METHOD_CD != tmpInspMethodMaster[0].INSPECTION_METHOD_CD)
            {
                List<TB_M_INSPECTION_METHOD_MASTER> tmp = new List<TB_M_INSPECTION_METHOD_MASTER>();
                whereCondition = " Where INSPECTION_METHOD_CD = '" + ip.inspMethodMaster.INSPECTION_METHOD_CD + "' AND PK_ID_PLANT = " + ip.inspMethodMaster.PK_ID_PLANT;
                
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

            if (ip.inspMethodMaster.INSPECTION_METHOD_NAME.ToUpper() != tmpInspMethodMaster[0].INSPECTION_METHOD_NAME.ToUpper())
            {
                List<TB_M_INSPECTION_METHOD_MASTER> tmp = new List<TB_M_INSPECTION_METHOD_MASTER>();
                whereCondition = " Where INSPECTION_METHOD_NAME = '" + ip.inspMethodMaster.INSPECTION_METHOD_NAME + "' AND PK_ID_PLANT = " + ip.inspMethodMaster.PK_ID_PLANT;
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
                    op.returnMessage = "Duplicate Ins Method Name";
                    return -1;
                }
            }

            tmpInspMethodMaster[0].PK_ID_PLANT = ip.inspMethodMaster.PK_ID_PLANT;
            tmpInspMethodMaster[0].INSPECTION_METHOD_NAME = ip.inspMethodMaster.INSPECTION_METHOD_NAME;
            tmpInspMethodMaster[0].INSPECTION_METHOD_CD = ip.inspMethodMaster.INSPECTION_METHOD_CD;
            tmpInspMethodMaster[0].IS_ACTIVE = ip.inspMethodMaster.IS_ACTIVE;
            tmpInspMethodMaster[0].UPDATE_BY = ip.inspMethodMaster.UPDATE_BY;
            tmpInspMethodMaster[0].UPDATE_DATE = DateTime.Now;

            rc = dbc.Save(ref errorMessage, ref tmpInspMethodMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.inspMethodMaster = tmpInspMethodMaster[0];

            return rc;
        }
    }
}
