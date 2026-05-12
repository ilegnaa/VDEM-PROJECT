using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.MfgProcessCategory;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.MfgProcessCategory
{
    public class PutMfgProcessCatEditBL : BusinessLogicBC
    {
        public PutMfgProcessCatEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a Inspection Location Master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutMfgProcessCatEdit(ref PutMfgProcessCatEditIP ip, ref PutMfgProcessCatEditOP op)
        {
            
            if (ip.mfgProcessCatMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.mfgProcessCatMaster.PK_ID.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_M_MFG_PROCESS_CAT_MASTER> tmpMfgProcessMaster = new List<TB_M_MFG_PROCESS_CAT_MASTER>();
            whereCondition = "WHERE PK_ID = " + ip.mfgProcessCatMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpMfgProcessMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpMfgProcessMaster.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.mfgProcessCatMaster.PK_ID.ToString();
                op.returnValue = -2;
                log.Error("Error: " + op.returnMessage);
                return -2;
            }

            if (tmpMfgProcessMaster[0].IS_ACTIVE != ip.mfgProcessCatMaster.IS_ACTIVE)
            {
                if (ip.mfgProcessCatMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpCheckItem from TB_M_INSP_CHECKITEM where PK_ID_MANUFACTURING_PROCESS_CATEGORY = " + ip.mfgProcessCatMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpSpecItem from TB_M_SPEC_CHECKLIST_MASTER where PK_ID_MANUFACTURING_PROCESS_CATEGORY = " + ip.mfgProcessCatMaster.PK_ID + " and IS_ACTIVE = 1");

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
                                op.returnMessage = "This MFG Proces is referenced to check item";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table2"].Rows[0]["tmpSpecItem"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", spec item";
                            }
                            else
                            {
                                op.returnMessage = "This MFG Procesis referenced to spec item";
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

            if (ip.mfgProcessCatMaster.MFG_PROCESS_CATAGORY_CD != tmpMfgProcessMaster[0].MFG_PROCESS_CATAGORY_CD)
            {
                List<TB_M_MFG_PROCESS_CAT_MASTER> tmp = new List<TB_M_MFG_PROCESS_CAT_MASTER>();
                whereCondition = " Where MFG_PROCESS_CATAGORY_CD = '" + ip.mfgProcessCatMaster.MFG_PROCESS_CATAGORY_CD + "' AND PK_ID_PLANT = " + ip.mfgProcessCatMaster.PK_ID_PLANT;
                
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

            if (ip.mfgProcessCatMaster.MFG_PROCESS_CATAGORY_NAME.ToUpper() != tmpMfgProcessMaster[0].MFG_PROCESS_CATAGORY_NAME.ToUpper())
            {
                List<TB_M_MFG_PROCESS_CAT_MASTER> tmp = new List<TB_M_MFG_PROCESS_CAT_MASTER>();
                whereCondition = " Where MFG_PROCESS_CATAGORY_NAME = '" + ip.mfgProcessCatMaster.MFG_PROCESS_CATAGORY_NAME + "' AND PK_ID_PLANT = " + ip.mfgProcessCatMaster.PK_ID_PLANT;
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
                    op.returnMessage = "Duplicate MFG Process Category Name";
                    return -1;
                }
            }

            tmpMfgProcessMaster[0].PK_ID_PLANT = ip.mfgProcessCatMaster.PK_ID_PLANT;
            tmpMfgProcessMaster[0].PK_ID_DIVISION = ip.mfgProcessCatMaster.PK_ID_DIVISION;
            tmpMfgProcessMaster[0].MFG_PROCESS_CATAGORY_NAME = ip.mfgProcessCatMaster.MFG_PROCESS_CATAGORY_NAME;
            tmpMfgProcessMaster[0].MFG_PROCESS_CATAGORY_CD = ip.mfgProcessCatMaster.MFG_PROCESS_CATAGORY_CD;
            tmpMfgProcessMaster[0].IS_ACTIVE = ip.mfgProcessCatMaster.IS_ACTIVE;
            tmpMfgProcessMaster[0].UPDATE_BY = ip.mfgProcessCatMaster.UPDATE_BY;
            tmpMfgProcessMaster[0].UPDATE_DATE = DateTime.Now;

            rc = dbc.Save(ref errorMessage, ref tmpMfgProcessMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.mfgProcessCatMaster = tmpMfgProcessMaster[0];

            return rc;
        }
    }
}
