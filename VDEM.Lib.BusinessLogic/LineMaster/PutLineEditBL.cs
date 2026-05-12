using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.LineMaster;
using System.Collections.Generic;
using System;
using System.Data;
using System.Linq;

namespace VDEM.Lib.BusinessLogic.LineMaster
{
    public class PutLineEditBL : BusinessLogicBC
    {
        public PutLineEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to edit a line master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutLineEdit(ref PutLineEditIP ip, ref PutLineEditOP op)
        {
            if (ip.lineMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.lineMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_LINE_MASTER> tmpLine = new List<TB_M_LINE_MASTER>();
            whereCondition = "WHERE PK_ID = " + ip.lineMaster.PK_ID.ToString();

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLine);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpLine.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.lineMaster.PK_ID.ToString();
                op.returnValue = -2;
                return -2;
            }

            if (tmpLine[0].IS_SUBLINE != ip.lineMaster.IS_SUBLINE)
            {
                if (ip.lineMaster.IS_SUBLINE == true)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();

                    QuerLists.Add("select COUNT(*) as tmpInspCheckItemMap from TB_M_CHECK_ITEM_SFX_PR_MAP where PK_ID_PROCESS in (select PK_ID from TB_M_PROCESS_MASTER WHERE PK_ID_LINE = " + ip.lineMaster.PK_ID + ")");
                    QuerLists.Add("select COUNT(*) as tmpSpecCheckItemMap from TB_M_SPEC_CHECKLIST_MAPPING where PK_ID_PROCESS in (select PK_ID from TB_M_PROCESS_MASTER WHERE PK_ID_LINE = " + ip.lineMaster.PK_ID + ")");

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
                        if (Convert.ToInt32(tmpData.Tables["Table1"].Rows[0]["tmpInspCheckItemMap"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Insp Check Item";
                            }
                            else
                            {
                                op.returnMessage = "You can't make this a subline because it's linked to an Insp check item mapping.";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table2"].Rows[0]["tmpSpecCheckItemMap"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Spec Check Item";
                            }
                            else
                            {
                                op.returnMessage = "You can't make this a subline because it's linked to a spec check item mapping.";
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
            if (tmpLine[0].IS_MANDATORY != ip.lineMaster.IS_MANDATORY)
            {
                if (ip.lineMaster.IS_MANDATORY == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;
                    QuerLists.Add("select Count(*) as tmpSubAssembly from TB_M_SUB_ASSEMBLY_PART_MASTER where PK_ID_LINE_MASTER = " + ip.lineMaster.PK_ID);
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
                                op.returnMessage = op.returnMessage + ",  Sub Assembly Part";
                            }
                            else
                            {
                                op.returnMessage = "This line is referenced to Sub Assembly Part";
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
            if (tmpLine[0].IS_ACTIVE != ip.lineMaster.IS_ACTIVE)
            {
                if (ip.lineMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpLinePitch from TB_M_LINE_PITCH_MASTER where PK_ID_LINE = " + ip.lineMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpProcess from TB_M_PROCESS_MASTER where PK_ID_LINE = " + ip.lineMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpUser from TB_M_USER_MASTER where PK_ID_USER_LINE = " + ip.lineMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpInspCheckItem from TB_M_INSP_CHECKITEM where PK_ID_INSPECTION_LINE = " + ip.lineMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpSpecCheckItem from TB_M_SPEC_CHECKLIST_MASTER where PK_ID_INSPECTION_LINE = " + ip.lineMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpVehDefD from TB_R_VEH_DEFECT_D where PK_ID_LINE = " + ip.lineMaster.PK_ID);
                    QuerLists.Add("select Count(*) as tmpVehEntry from TB_R_VEH_ENTRY_COUNT where PK_ID_LINE = " + ip.lineMaster.PK_ID);
                    QuerLists.Add("select Count(*) as tmpSubAssembly from TB_M_SUB_ASSEMBLY_PART_MASTER where PK_ID_LINE = " + ip.lineMaster.PK_ID + " and IS_ACTIVE = 1");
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
                        if (Convert.ToInt32(tmpData.Tables["Table1"].Rows[0]["tmpLinePitch"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Pitch";
                            }
                            else
                            {
                                op.returnMessage = "This line is referenced to Pitch";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table2"].Rows[0]["tmpProcess"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Process";
                            }
                            else
                            {
                                op.returnMessage = "This line is referenced to Process";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table3"].Rows[0]["tmpUser"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", User";
                            }
                            else
                            {
                                op.returnMessage = "This line is referenced to User";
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
                                op.returnMessage = "This line is referenced to Insp Check Item";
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
                                op.returnMessage = "This line is referenced to Spec Check Item";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table6"].Rows[0]["tmpVehDefD"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Transactions";
                            }
                            else
                            {
                                op.returnMessage = "This line is referenced to transactions";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table7"].Rows[0]["tmpVehEntry"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Vehicle Entry";
                            }
                            else
                            {
                                op.returnMessage = "This line is referenced to Vehicle entry";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table8"].Rows[0]["tmpSubAssembly"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ",  Sub Assembly Part";
                            }
                            else
                            {
                                op.returnMessage = "This line is referenced to Sub Assembly Part";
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


            if (ip.lineMaster.LINE_CODE != tmpLine[0].LINE_CODE)
            {
                List<TB_M_LINE_MASTER> tmp = new List<TB_M_LINE_MASTER>();
                whereCondition = " Where LINE_CODE = '" + ip.lineMaster.LINE_CODE + "'";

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

            if (ip.lineMaster.LINE_NAME.ToUpper() != tmpLine[0].LINE_NAME.ToUpper())
            {
                List<TB_M_LINE_MASTER> tmp = new List<TB_M_LINE_MASTER>();
                whereCondition = " Where LINE_NAME = '" + ip.lineMaster.LINE_NAME + "'";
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
                    op.returnMessage = "Duplicate Line Name";
                    return -1;
                }
            }

            tmpLine[0].PK_ID_COMPANY = ip.lineMaster.PK_ID_COMPANY;
            tmpLine[0].PK_ID_PLANT = ip.lineMaster.PK_ID_PLANT;
            tmpLine[0].PK_ID_DIVISION = ip.lineMaster.PK_ID_DIVISION;
            tmpLine[0].PK_ID_DEPT = ip.lineMaster.PK_ID_DEPT;
            tmpLine[0].LINE_NAME = ip.lineMaster.LINE_NAME;
            tmpLine[0].LINE_CODE = ip.lineMaster.LINE_CODE;
            tmpLine[0].IS_MULTILINE = ip.lineMaster.IS_MULTILINE;
            tmpLine[0].IS_MANDATORY = ip.lineMaster.IS_MANDATORY;
            tmpLine[0].IS_DEFECT_STATUS_CHANGED = ip.lineMaster.IS_DEFECT_STATUS_CHANGED;
            tmpLine[0].CHANGE_DEFECT_STATUS_TO = ip.lineMaster.CHANGE_DEFECT_STATUS_TO;
            tmpLine[0].IS_ACTIVE = ip.lineMaster.IS_ACTIVE;
            tmpLine[0].UPDATE_BY = ip.lineMaster.UPDATE_BY;
            tmpLine[0].UPDATE_DATE = DateTime.Now;
            tmpLine[0].DISPLAY_SEQUENCE = ip.lineMaster.DISPLAY_SEQUENCE;
            tmpLine[0].IS_POSTPLANTISNP = ip.lineMaster.IS_POSTPLANTISNP;
            tmpLine[0].DEFECT_VALIDATION = ip.lineMaster.DEFECT_VALIDATION;
            tmpLine[0].IS_SUBLINE = ip.lineMaster.IS_SUBLINE;
            tmpLine[0].IS_COLOR_REQUIRED = ip.lineMaster.IS_COLOR_REQUIRED;
            tmpLine[0].IS_HENKATEN_MANDATORY = ip.lineMaster.IS_HENKATEN_MANDATORY;



            rc = dbc.Save(ref errorMessage, ref tmpLine);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.lineMaster = tmpLine[0];

            List<TB_M_LINE_SFX_MAP> tmpLineSfx = new List<TB_M_LINE_SFX_MAP>();
            whereCondition = "WHERE PK_ID_LINE = " + tmpLine[0].PK_ID.ToString();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLineSfx);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            string[] modelSuffixPairs = ip.lineSfxMap.SUFFIX_STR.Split(';');

            foreach (string pair in modelSuffixPairs)
            {
                string[] parts = pair.Split(':');
                if (parts.Length == 2)
                {
                    string modelID = parts[0];
                    string suffixes = parts[1];

                    TB_M_LINE_SFX_MAP existingRecord = tmpLineSfx.FirstOrDefault(x => x.PK_ID_MODEL == int.Parse(modelID));

                    if (existingRecord != null)
                    {
                        existingRecord.SUFFIX_STR = suffixes;
                        existingRecord.UPDATE_BY = ip.lineSfxMap.UPDATE_BY;
                        existingRecord.UPDATE_DATE = DateTime.Now;
                        if (string.IsNullOrWhiteSpace(suffixes))
                        {
                            existingRecord.IS_ACTIVE = false;
                        }
                        else
                        {
                            existingRecord.IS_ACTIVE = true;
                        }

                    }
                    else
                    {
                        TB_M_LINE_SFX_MAP newLineSfx = new TB_M_LINE_SFX_MAP
                        {
                            PK_ID_LINE = op.lineMaster.PK_ID,
                            PK_ID_MODEL = int.Parse(modelID),
                            SUFFIX_STR = suffixes,
                            CREATED_BY = op.lineMaster.CREATED_BY,
                            CREATED_DATE = DateTime.Now,
                            UPDATE_DATE = DateTime.Now,
                            UPDATE_BY = op.lineMaster.UPDATE_BY,
                            IS_ACTIVE = true
                        };
                        tmpLineSfx.Add(newLineSfx);
                    }
                }
            }

            rc = dbc.Save(ref errorMessage, ref tmpLineSfx);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            return rc;
        }
    }
}