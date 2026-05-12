using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.CompanyMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.CompanyMaster
{
    public class PutCompanyEditBL : BusinessLogicBC
    {
        public PutCompanyEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a company master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutCompanyEdit(ref PutCompanyEditIP ip, ref PutCompanyEditOP op)
        {
            

            if (ip.companyMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.companyMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_COMPANY_MASTER> tmpCompany = new List<TB_M_COMPANY_MASTER>();
            whereCondition = "WHERE PK_ID = " + ip.companyMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCompany);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpCompany.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.companyMaster.PK_ID.ToString();
                op.returnValue = -2;
                return -2;
            }

            if (tmpCompany[0].IS_ACTIVE != ip.companyMaster.IS_ACTIVE)
            {
                if (ip.companyMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpPlant from TB_M_PLANT_MASTER where PK_ID_COMPANY = " + ip.companyMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpDivision from TB_M_DIVISION_MASTER where PK_ID_COMPANY = " + ip.companyMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpDept from TB_M_USER_DEPT_MASTER where PK_ID_COMPANY = " + ip.companyMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpLine from TB_M_LINE_MASTER where PK_ID_COMPANY = " + ip.companyMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpLinePitch from TB_M_LINE_PITCH_MASTER where PK_ID_COMPANY = " + ip.companyMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpShift from TB_M_SHIFT_MASTER where PK_ID_COMPANY = " + ip.companyMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpRole from TB_M_ROLE_MASTER where PK_ID_COMPANY = " + ip.companyMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpUser from TB_M_USER_MASTER where PK_ID_COMPANY = " + ip.companyMaster.PK_ID + " and IS_ACTIVE = 1");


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
                        if (Convert.ToInt32(tmpData.Tables["Table1"].Rows[0]["tmpPlant"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Plant";
                            }
                            else
                            {
                                op.returnMessage = "This Company is referenced to Plant";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table2"].Rows[0]["tmpDivision"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Division";
                            }
                            else
                            {
                                op.returnMessage = "This Company is referenced to Division";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table3"].Rows[0]["tmpDept"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Department";
                            }
                            else
                            {
                                op.returnMessage = "This Company is referenced to Department";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table4"].Rows[0]["tmpLine"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Line";
                            }
                            else
                            {
                                op.returnMessage = "This Company is referenced to Line";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table5"].Rows[0]["tmpLinePitch"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Pitch";
                            }
                            else
                            {
                                op.returnMessage = "This Company is referenced to Pitch";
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
                                op.returnMessage = "This Company is referenced to Shift";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table7"].Rows[0]["tmpRole"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Role";
                            }
                            else
                            {
                                op.returnMessage = "This Company is referenced to Role";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table8"].Rows[0]["tmpUser"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Role";
                            }
                            else
                            {
                                op.returnMessage = "This Company is referenced to Role";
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

            if (ip.companyMaster.COMPANY_CD != tmpCompany[0].COMPANY_CD)
            {
                List<TB_M_COMPANY_MASTER> tmp = new List<TB_M_COMPANY_MASTER>();
                whereCondition = " Where COMPANY_CD = '" + ip.companyMaster.COMPANY_CD + "'";
                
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

            if (ip.companyMaster.COMPANY_NAME.ToUpper() != tmpCompany[0].COMPANY_NAME.ToUpper())
            {
                List<TB_M_COMPANY_MASTER> tmp = new List<TB_M_COMPANY_MASTER>();
                whereCondition = " Where COMPANY_NAME = '" + ip.companyMaster.COMPANY_NAME + "'";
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
                    op.returnMessage = "Duplicate Company Name";
                    return -1;
                }
            }

            tmpCompany[0].COMPANY_CD = ip.companyMaster.COMPANY_CD;
            tmpCompany[0].COMPANY_NAME = ip.companyMaster.COMPANY_NAME;
            tmpCompany[0].IS_ACTIVE = ip.companyMaster.IS_ACTIVE;
            tmpCompany[0].UPDATE_BY = ip.companyMaster.UPDATE_BY;
            tmpCompany[0].UPDATE_DATE = DateTime.Now;

            rc = dbc.Save(ref errorMessage, ref tmpCompany);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.companyMaster = tmpCompany[0];

            return rc;
        }
    }
}
