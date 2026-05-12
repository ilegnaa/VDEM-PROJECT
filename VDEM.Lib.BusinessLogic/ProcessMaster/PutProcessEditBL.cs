using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ProcessMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.ProcessMaster
{
    public class PutProcessEditBL : BusinessLogicBC
    {
        public PutProcessEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to edit a Process master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutProcessEdit(ref PutProcessEditIP ip, ref PutProcessEditOP op)
        {

            if (ip.processMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.processMaster.PK_ID.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_M_PROCESS_MASTER> tmpProcess = new List<TB_M_PROCESS_MASTER>();
            whereCondition = "WHERE PK_ID = " + ip.processMaster.PK_ID.ToString();

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpProcess);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpProcess.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.processMaster.PK_ID.ToString();
                op.returnValue = -2;
                log.Error("Error: " + op.returnMessage);
                return -2;
            }

            if (tmpProcess[0].IS_ACTIVE != ip.processMaster.IS_ACTIVE)
            {
                if (ip.processMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpCheckItemMap from TB_M_CHECK_ITEM_SFX_PR_MAP where PK_ID_PROCESS = " + ip.processMaster.PK_ID + " and IS_ACTIVE = 1 AND END_SCHEDULE_PK_ID IS NULL");
                    QuerLists.Add("select Count(*) as tmpvehDefectH from TB_R_VEH_DEFECT_H where PK_ID_PROCESS = " + ip.processMaster.PK_ID);
                    QuerLists.Add("select Count(*) as tmpScanHist from TB_R_VEH_PR_SCAN_HIST where PK_ID_PROCESS = " + ip.processMaster.PK_ID);
                    QuerLists.Add("select Count(*) as tmpSpecMap from TB_M_SPEC_CHECKLIST_MAPPING where PK_ID_PROCESS = " + ip.processMaster.PK_ID + " and IS_ACTIVE = 1 AND END_SCHEDULE_PK_ID IS NULL");
                    QuerLists.Add("select Count(*) as tmpGroupMaster from TB_M_PROCESS_GROUP_MAP where PK_ID_PROCESS = " + ip.processMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpRabbitChase from TB_M_RABBITCHASE_FAMILY where PK_ID_PROCESS = " + ip.processMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpChkFeedback from TB_M_PROCESS_AB_COND_MAP where PK_ID_PROCESS = " + ip.processMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpSpecFeedback from TB_M_PROCESS_SPEC_CONDITION_MAP where PK_ID_PROCESS = " + ip.processMaster.PK_ID + " and IS_ACTIVE = 1");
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
                        if (Convert.ToInt32(tmpData.Tables["Table1"].Rows[0]["tmpCheckItemMap"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Check item mapping";
                            }
                            else
                            {
                                op.returnMessage = "This Process is referenced to Check item mapping";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table2"].Rows[0]["tmpvehDefectH"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Transactions";
                            }
                            else
                            {
                                op.returnMessage = "This Process is referenced to Transactions";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table3"].Rows[0]["tmpScanHist"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Scan history";
                            }
                            else
                            {
                                op.returnMessage = "This Process is referenced to Scan history";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table4"].Rows[0]["tmpSpecMap"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", spec mapping";
                            }
                            else
                            {
                                op.returnMessage = "This Process is referenced to spec mapping";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table5"].Rows[0]["tmpGroupMaster"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", group process mapping";
                            }
                            else
                            {
                                op.returnMessage = "This process is referenced to group process mapping";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table6"].Rows[0]["tmpRabbitChase"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", rabbit chase family";
                            }
                            else
                            {
                                op.returnMessage = "This process is referenced to rabbit chase family";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table7"].Rows[0]["tmpChkFeedback"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", check item defect feedback";
                            }
                            else
                            {
                                op.returnMessage = "This process is referenced to check item defect feedback";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table8"].Rows[0]["tmpSpecFeedback"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", spec item defect feedback";
                            }
                            else
                            {
                                op.returnMessage = "This process is referenced to spec item defect feedback";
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
            if (tmpProcess[0].IS_MANDATORY != ip.processMaster.IS_MANDATORY)
            {
                if (ip.processMaster.IS_MANDATORY == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;


                    QuerLists.Add("select Count(*) as tmpSubAssembly from TB_M_SUB_ASSEMBLY_PART_MASTER where PK_ID_PROCESS_MASTER = " + ip.processMaster.PK_ID);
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
                        if (Convert.ToInt32(tmpData.Tables["Table1"].Rows[0]["tmpSubAssembly"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Sub assembly part";
                            }
                            else
                            {
                                op.returnMessage = "This Process is referenced to Sub Assembly Part";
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
            if (tmpProcess[0].PK_ID_LINE != ip.processMaster.PK_ID_LINE)
            {
                DataSet tmpData1 = new DataSet();
                List<string> QuerLists = new List<string>();

                QuerLists.Add("select Count(*) as tmpGroupMaster from TB_M_PROCESS_GROUP_MAP where PK_ID_PROCESS = " + ip.processMaster.PK_ID + " and IS_ACTIVE = 1");
                QuerLists.Add("select Count(*) as tmpRabbitChase from TB_M_RABBITCHASE_FAMILY where PK_ID_PROCESS = " + ip.processMaster.PK_ID + " and IS_ACTIVE = 1");
                QuerLists.Add("select Count(*) as tmpCheck from TB_M_CHECK_ITEM_SFX_PR_MAP where PK_ID_PROCESS = " + ip.processMaster.PK_ID);
                QuerLists.Add("select Count(*) as tmpSpec from TB_M_SPEC_CHECKLIST_MAPPING where PK_ID_PROCESS = " + ip.processMaster.PK_ID);
                rc = dbc.ExecuteSql(ref errorMessage, QuerLists, ref tmpData1);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnValue = rc;
                    op.returnMessage = errorMessage;
                    return rc;
                }

                if (tmpData1.Tables.Count > 0)
                {
                    bool isReturn = false;
                    if (Convert.ToInt32(tmpData1.Tables["Table1"].Rows[0]["tmpGroupMaster"]) > 0)
                    {
                        isReturn = true;
                        op.returnMessage = "This process is referenced to group process mapping";

                    }
                    if (Convert.ToInt32(tmpData1.Tables["Table2"].Rows[0]["tmpRabbitChase"]) > 0)
                    {
                        isReturn = true;
                        if (op.returnMessage != null)
                        {
                            op.returnMessage = op.returnMessage + ", rabbit chase family";
                        }
                        else
                        {
                            op.returnMessage = "This process is referenced to rabbit chase family";
                        }
                    }

                    if (Convert.ToInt32(tmpData1.Tables["Table3"].Rows[0]["tmpCheck"]) > 0)
                    {
                        isReturn = true;
                        if (op.returnMessage != null)
                        {
                            op.returnMessage = op.returnMessage + ", schedule Mapping";
                        }
                        else
                        {
                            op.returnMessage = "This process is referenced to schedule mapping";
                        }
                    }

                    if (Convert.ToInt32(tmpData1.Tables["Table4"].Rows[0]["tmpSpec"]) > 0)
                    {
                        isReturn = true;
                        if (op.returnMessage != null)
                        {
                            op.returnMessage = op.returnMessage + ", schedule Mapping";
                        }
                        else
                        {
                            op.returnMessage = "This process is referenced to schedule mapping";
                        }
                    }

                    if (isReturn == true)
                    {
                        op.returnValue = -9;
                        return -1;
                    }
                }
            }

            if (tmpProcess[0].PROCESS_CATEGORY == "Inspection Process" && tmpProcess[0].PROCESS_CATEGORY != ip.processMaster.PROCESS_CATEGORY)
            {
                DataSet tmpData2 = new DataSet();
                List<string> QuerLists = new List<string>();

                QuerLists.Add("select Count(*) as tmpCheckItemMap from TB_M_CHECK_ITEM_SFX_PR_MAP where PK_ID_PROCESS = " + ip.processMaster.PK_ID + " and IS_ACTIVE = 1");
                QuerLists.Add("select Count(*) as tmpRabbitChase from TB_M_RABBITCHASE_FAMILY where PK_ID_PROCESS = " + ip.processMaster.PK_ID + " and IS_ACTIVE = 1");
                QuerLists.Add("select Count(*) as tmpSpecMap from TB_M_SPEC_CHECKLIST_MAPPING where PK_ID_PROCESS = " + ip.processMaster.PK_ID + " and IS_ACTIVE = 1");

                rc = dbc.ExecuteSql(ref errorMessage, QuerLists, ref tmpData2);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnValue = rc;
                    op.returnMessage = errorMessage;
                    return rc;
                }

                if (tmpData2.Tables.Count > 0)
                {
                    bool isReturn = false;
                    if (Convert.ToInt32(tmpData2.Tables["Table1"].Rows[0]["tmpCheckItemMap"]) > 0)
                    {
                        isReturn = true;
                        if (op.returnMessage != null)
                        {
                            op.returnMessage = op.returnMessage + ", Check item mapping";
                        }
                        else
                        {
                            op.returnMessage = "This Process is referenced to Check item mapping";
                        }
                    }
                    if (Convert.ToInt32(tmpData2.Tables["Table2"].Rows[0]["tmpRabbitChase"]) > 0)
                    {
                        isReturn = true;
                        if (op.returnMessage != null)
                        {
                            op.returnMessage = op.returnMessage + ", rabbit chase family";
                        }
                        else
                        {
                            op.returnMessage = "This process is referenced to rabbit chase family";
                        }
                    }
                    if (Convert.ToInt32(tmpData2.Tables["Table3"].Rows[0]["tmpSpecMap"]) > 0)
                    {
                        isReturn = true;
                        if (op.returnMessage != null)
                        {
                            op.returnMessage = op.returnMessage + ", spec mapping";
                        }
                        else
                        {
                            op.returnMessage = "This Process is referenced to spec mapping";
                        }
                    }

                    if (isReturn == true)
                    {
                        op.returnValue = -9;
                        return -1;
                    }
                }

            }
            if (tmpProcess[0].PK_ID_LINE != ip.processMaster.PK_ID_LINE)
            {
                string whereCondition1 = "UPDATE TB_M_PROCESS_SPEC_CONDITION_MAP " +
                                "SET " +
                     "PK_ID_LINE = " + ip.processMaster.PK_ID_LINE +
                     "WHERE PK_ID_PROCESS = " + tmpProcess[0].PK_ID;
                rc = dbc.ExecureNonQuery(ref errorMessage, whereCondition1);

                string whereCondition2 = "UPDATE TB_M_PROCESS_AB_COND_MAP " +
                              "SET " +
                     "PK_ID_LINE = " + ip.processMaster.PK_ID_LINE +
                     "WHERE PK_ID_PROCESS = " + tmpProcess[0].PK_ID;

                rc = dbc.ExecureNonQuery(ref errorMessage, whereCondition2);


                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

            }

            if (ip.processMaster.PROCESS_CODE != tmpProcess[0].PROCESS_CODE)
            {
                List<TB_M_PROCESS_MASTER> tmp = new List<TB_M_PROCESS_MASTER>();
                whereCondition = " Where PROCESS_CODE = '" + ip.processMaster.PROCESS_CODE + "'";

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

            if (ip.processMaster.PROCESS_NAME.ToUpper() != tmpProcess[0].PROCESS_NAME.ToUpper())
            {
                List<TB_M_PROCESS_MASTER> tmp = new List<TB_M_PROCESS_MASTER>();
                whereCondition = " Where PROCESS_NAME = '" + ip.processMaster.PROCESS_NAME + "' AND PK_ID_DIVISION = " + ip.processMaster.PK_ID_DIVISION;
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
                    op.returnMessage = "Duplicate Process Name";
                    return -1;
                }
            }
            tmpProcess[0].PK_ID_PLANT = ip.processMaster.PK_ID_PLANT;
            tmpProcess[0].PK_ID_DIVISION = ip.processMaster.PK_ID_DIVISION;
            tmpProcess[0].PK_ID_DEPT = ip.processMaster.PK_ID_DEPT;
            tmpProcess[0].PK_ID_LINE = ip.processMaster.PK_ID_LINE;
            tmpProcess[0].PK_ID_PITCH = ip.processMaster.PK_ID_PITCH;
            tmpProcess[0].PK_ID_MFG_PROCESS_CAT = ip.processMaster.PK_ID_MFG_PROCESS_CAT;
            tmpProcess[0].PROCESS_CODE = ip.processMaster.PROCESS_CODE;
            tmpProcess[0].PROCESS_NAME = ip.processMaster.PROCESS_NAME;
            tmpProcess[0].PROCESS_QR_CODE = "QRCODE";
            if (tmpProcess[0].IS_MANDATORY == false && ip.processMaster.IS_MANDATORY == true)
            {
                tmpProcess[0].IS_MANDATORY_DATE = DateTime.Now;
            }
            tmpProcess[0].IS_MANDATORY = ip.processMaster.IS_MANDATORY;
            //tmpProcess[0].RANK_CATEGORY= ip.processMaster.RANK_CATEGORY;
            tmpProcess[0].PROCESS_CATEGORY = ip.processMaster.PROCESS_CATEGORY;
            tmpProcess[0].IS_ACTIVE = ip.processMaster.IS_ACTIVE;
            tmpProcess[0].UPDATE_BY = ip.processMaster.UPDATE_BY;
            tmpProcess[0].UPDATE_DATE = DateTime.Now;

            if (tmpProcess[0].IS_MANDATORY == false && ip.processMaster.IS_MANDATORY == true)
            {
                tmpProcess[0].IS_MANDATORY_DATE = DateTime.Now;
            }

            rc = dbc.Save(ref errorMessage, ref tmpProcess);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<TB_M_UNDERBODY_PROCESS> tmpUnderProcess = new List<TB_M_UNDERBODY_PROCESS>();
            whereCondition = " Where PK_ID_LINE = " + ip.processMaster.PK_ID_LINE;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpUnderProcess);

            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            TB_M_UNDERBODY_PROCESS tmpUnderProces1 = new TB_M_UNDERBODY_PROCESS();
            tmpUnderProces1.PROCESS_CODE = ip.processMaster.PROCESS_CODE;
            tmpUnderProces1.PK_ID_LINE = ip.processMaster.PK_ID_LINE;

            if (tmpUnderProcess.Count > 0)
            {
                TB_M_UNDERBODY_PROCESS existingRecord = tmpUnderProcess[0];
                existingRecord.PROCESS_CODE = tmpUnderProces1.PROCESS_CODE;
                existingRecord.PK_ID_LINE = tmpUnderProces1.PK_ID_LINE;
                rc = dbc.Save(ref errorMessage, ref existingRecord);
            }
            else
            {
                rc = dbc.Save(ref errorMessage, ref tmpUnderProces1);
            }

            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }


            op.processMaster = tmpProcess[0];

            return rc;
        }
    }
}
