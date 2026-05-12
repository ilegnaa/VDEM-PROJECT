using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DivisionMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.DivisionMaster
{
    public class PutDivisionEditBL : BusinessLogicBC
    {
        public PutDivisionEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to edit a division master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutDivisionEdit(ref PutDivisionEditIP ip, ref PutDivisionEditOP op)
        {
            
            if (ip.divisionMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.divisionMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_DIVISION_MASTER> tmpDivision = new List<TB_M_DIVISION_MASTER>();
            whereCondition = "WHERE PK_ID = " + ip.divisionMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDivision);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpDivision.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.divisionMaster.PK_ID.ToString();
                op.returnValue = -2;
                return -2;
            }

            if (tmpDivision[0].IS_ACTIVE != ip.divisionMaster.IS_ACTIVE)
            {
                if (ip.divisionMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpDept from TB_M_USER_DEPT_MASTER where PK_ID_DIVISION = " + ip.divisionMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpLine from TB_M_LINE_MASTER where PK_ID_DIVISION = " + ip.divisionMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpLinePitch from TB_M_LINE_PITCH_MASTER where PK_ID_DIVISION = " + ip.divisionMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpProcess from TB_M_PROCESS_MASTER where PK_ID_DIVISION = " + ip.divisionMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpUser from TB_M_USER_MASTER where PK_ID_USER_DIVISON = " + ip.divisionMaster.PK_ID + " and IS_ACTIVE = 1");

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
                        if (Convert.ToInt32(tmpData.Tables["Table1"].Rows[0]["tmpdept"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Department";
                            }
                            else
                            {
                                op.returnMessage = "This divison is referenced to Department";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table2"].Rows[0]["tmpLine"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Line";
                            }
                            else
                            {
                                op.returnMessage = "This divison is referenced to Line";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table3"].Rows[0]["tmpLinePitch"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Pitch";
                            }
                            else
                            {
                                op.returnMessage = "This divison is referenced to Pitch";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table4"].Rows[0]["tmpProcess"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Process";
                            }
                            else
                            {
                                op.returnMessage = "This divison is referenced to Process";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table5"].Rows[0]["tmpUser"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", User";
                            }
                            else
                            {
                                op.returnMessage = "This divison is referenced to User";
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

            if (ip.divisionMaster.DIVISION_NAME.ToUpper() != tmpDivision[0].DIVISION_NAME.ToUpper())
            {
                List<TB_M_DIVISION_MASTER> tmp = new List<TB_M_DIVISION_MASTER>();
                whereCondition = " Where DIVISION_NAME = '" + ip.divisionMaster.DIVISION_NAME + "'";
                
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

            decimal preRespID=0;

            if (tmpDivision[0].PK_ID_DEFECT_RESP_SHOP != ip.divisionMaster.PK_ID_DEFECT_RESP_SHOP && 
                ip.divisionMaster.PK_ID_DEFECT_RESP_SHOP >0 ) {
                preRespID = tmpDivision[0].PK_ID_DEFECT_RESP_SHOP ?? 0;
            }

            tmpDivision[0].PK_ID_COMPANY = ip.divisionMaster.PK_ID_COMPANY;
            tmpDivision[0].PK_ID_PLANT = ip.divisionMaster.PK_ID_PLANT;
            tmpDivision[0].DIVISION_NAME = ip.divisionMaster.DIVISION_NAME;
            tmpDivision[0].DIVISION_CODE = ip.divisionMaster.DIVISION_CODE;
            tmpDivision[0].PK_ID_DEFECT_RESP_SHOP = ip.divisionMaster.IS_ACTIVE == false ? (decimal?)null : ip.divisionMaster.PK_ID_DEFECT_RESP_SHOP;
            tmpDivision[0].IS_ACTIVE = ip.divisionMaster.IS_ACTIVE;
            tmpDivision[0].UPDATE_BY = ip.divisionMaster.UPDATE_BY;
            tmpDivision[0].UPDATE_DATE = DateTime.Now;
            tmpDivision[0].EMAIL = ip.divisionMaster.EMAIL;

            rc = dbc.Save(ref errorMessage, ref tmpDivision);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.divisionMaster = tmpDivision[0];

            List<string> updateQuery = new List<string>();
            string InsertQry;

            if (ip.divisionMaster.IS_ACTIVE == false)
            {

                 InsertQry = @"UPDATE TB_M_DEFECT_RESP_MASTER SET IS_MAPPED = 0 where PK_ID = {0}";
            }
            else
            {
                 InsertQry = @"UPDATE TB_M_DEFECT_RESP_MASTER SET IS_MAPPED = 1 where PK_ID = {0}";
                if (preRespID > 0)
                {
                    updateQuery.Add(@"UPDATE TB_M_DEFECT_RESP_MASTER SET IS_MAPPED = 0 where PK_ID = " + preRespID);
                }
            }

            List<string> param = new List<string>();
            param.Add(ip.divisionMaster.PK_ID_DEFECT_RESP_SHOP.ToString());

            InsertQry = string.Format(InsertQry, param.ToArray());

            updateQuery.Add(InsertQry);

            rc = dbc.ExecuteSql(ref errorMessage, updateQuery);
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
