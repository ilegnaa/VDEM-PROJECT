using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ModelMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.ModelMaster
{
    public class PutModelEditBL : BusinessLogicBC
    {
        public PutModelEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new model master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutModelEdit(ref PutModelEditIP ip, ref PutModelEditOP op)
        {
            
            if (ip.modelMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.modelMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_MODEL_MASTER> tmpModel = new List<TB_M_MODEL_MASTER>();
            whereCondition = "WHERE PK_ID = " + ip.modelMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpModel);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpModel.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.modelMaster.PK_ID.ToString();
                op.returnValue = -2;
                return -2;
            }

            if (tmpModel[0].IS_ACTIVE != ip.modelMaster.IS_ACTIVE)
            {
                if (ip.modelMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpKatashiki from TB_M_KATASHIKI_MASTER where PK_ID_MODEL = " + ip.modelMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpSuffix from TB_M_SUFFIX_MASTER where PK_ID_MODEL = " + ip.modelMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpModelColor from TB_M_MODEL_COLOR where PK_ID_MODEL = " + ip.modelMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpInspCheckItem from TB_M_INSP_CHECKITEM where PK_ID_MODEL_CODE = " + ip.modelMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpSpecCheckItem from TB_M_SPEC_CHECKLIST_MASTER where PK_ID_MODEL_CODE = " + ip.modelMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpCheckMap from TB_M_CHECK_ITEM_SFX_PR_MAP where PK_ID_MODEL = " + ip.modelMaster.PK_ID + " and IS_ACTIVE = 1 AND END_SCHEDULE_PK_ID IS NULL");
                    QuerLists.Add("select Count(*) as tmpSpecMap from TB_M_SPEC_CHECKLIST_MAPPING where PK_ID_MODEL = " + ip.modelMaster.PK_ID + " and IS_ACTIVE = 1 AND END_SCHEDULE_PK_ID IS NULL");
                    //QuerLists.Add("select Count(*) as tmpSpecMap from TB_M_SPEC_CHECKLIST_MAPPING where PK_ID_MODEL = " + ip.modelMaster.PK_ID + " and IS_ACTIVE = 1 AND END_SCHEDULE_PK_ID IS NULL");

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
                        if (Convert.ToInt32(tmpData.Tables["Table1"].Rows[0]["tmpKatashiki"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Katashiki";
                            }
                            else
                            {
                                op.returnMessage = "This Model is referenced to Katashiki";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table2"].Rows[0]["tmpSuffix"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Suffix";
                            }
                            else
                            {
                                op.returnMessage = "This Model is referenced to Suffix";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table3"].Rows[0]["tmpModelColor"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Model Color";
                            }
                            else
                            {
                                op.returnMessage = "This Model is referenced to Model Color";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table4"].Rows[0]["tmpInspCheckItem"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Insp Check Item";
                            }
                            else
                            {
                                op.returnMessage = "This Model is referenced to Insp Check Item";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table5"].Rows[0]["tmpSpecCheckItem"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Spec Check Item";
                            }
                            else
                            {
                                op.returnMessage = "This Model is referenced to Spec Check Item";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table6"].Rows[0]["tmpCheckMap"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Check Item mapping";
                            }
                            else
                            {
                                op.returnMessage = "This Model is referenced to Check Item mapping";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table7"].Rows[0]["tmpSpecMap"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", spec Item mapping";
                            }
                            else
                            {
                                op.returnMessage = "This Model is referenced to spec Item mapping";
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

            if (ip.modelMaster.MODEL_CODE != tmpModel[0].MODEL_CODE)
            {
                List<TB_M_MODEL_MASTER> tmp = new List<TB_M_MODEL_MASTER>();
                whereCondition = " Where MODEL_CODE = '" + ip.modelMaster.MODEL_CODE + "'";
                
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmp);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                if (tmp.Count > 0)
                {
                    op.returnValue = -5;
                    op.returnMessage = "Duplicate Code Entry";
                    return -1;
                }
            }

            if (ip.modelMaster.MODEL_NAME.ToUpper() != tmpModel[0].MODEL_NAME.ToUpper())
            {
                List<TB_M_MODEL_MASTER> tmp = new List<TB_M_MODEL_MASTER>();
                whereCondition = " Where MODEL_NAME = '" + ip.modelMaster.MODEL_NAME + "'";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmp);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                if (tmp.Count > 0)
                {
                    op.returnValue = -6;
                    op.returnMessage = "Duplicate Code Entry";
                    return -1;
                }
            }

            tmpModel[0].PK_ID_PLANT = ip.modelMaster.PK_ID_PLANT;
            tmpModel[0].MODEL_CODE = ip.modelMaster.MODEL_CODE;
            tmpModel[0].MODEL_NAME = ip.modelMaster.MODEL_NAME;
            tmpModel[0].IS_ACTIVE = ip.modelMaster.IS_ACTIVE;
            tmpModel[0].UPDATE_BY = ip.modelMaster.UPDATE_BY;
            tmpModel[0].UPDATE_DATE = DateTime.Now;

            rc = dbc.Save(ref errorMessage, ref tmpModel);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.modelMaster = tmpModel[0];

            return rc;
        }
    }
}
