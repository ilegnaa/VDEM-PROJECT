using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DepartmentMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.DepartmentMaster
{
    public class PutDepartmentEditBL : BusinessLogicBC
    {
        public PutDepartmentEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to edit a department master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutDepartmentEdit(ref PutDepartmentEditIP ip, ref PutDepartmentEditOP op)
        {
            
            if (ip.departmentMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.departmentMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_USER_DEPT_MASTER> tmpDepartment = new List<TB_M_USER_DEPT_MASTER>();
            whereCondition = "WHERE PK_ID = " + ip.departmentMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDepartment);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpDepartment.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.departmentMaster.PK_ID.ToString();
                op.returnValue = -2;
                return -2;
            }

            if (tmpDepartment[0].IS_ACTIVE != ip.departmentMaster.IS_ACTIVE)
            {
                if (ip.departmentMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpLine from TB_M_LINE_MASTER where PK_ID_DEPT = " + ip.departmentMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpLinePitch from TB_M_LINE_PITCH_MASTER where PK_ID_DEPT = " + ip.departmentMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpProcess from TB_M_PROCESS_MASTER where PK_ID_DEPT = " + ip.departmentMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpUser from TB_M_USER_MASTER where PK_ID_USER_DEPARTMENT = " + ip.departmentMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpInspCheckItem from TB_M_INSP_CHECKITEM where PK_ID_DEPARTMENT = " + ip.departmentMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpSpecCheckItem from TB_M_SPEC_CHECKLIST_MASTER where PK_ID_DEPARTMENT = " + ip.departmentMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpDefectH from TB_R_VEH_DEFECT_H where PK_ID_INSPECTION_DEPT = " + ip.departmentMaster.PK_ID);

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
                        if (Convert.ToInt32(tmpData.Tables["Table1"].Rows[0]["tmpLine"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Line";
                            }
                            else
                            {
                                op.returnMessage = "This department is referenced to Line";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table2"].Rows[0]["tmpLinePitch"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Pitch";
                            }
                            else
                            {
                                op.returnMessage = "This department is referenced to Pitch";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table3"].Rows[0]["tmpProcess"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Process";
                            }
                            else
                            {
                                op.returnMessage = "This department is referenced to Process";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table4"].Rows[0]["tmpUser"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", User";
                            }
                            else
                            {
                                op.returnMessage = "This department is referenced to User";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table5"].Rows[0]["tmpInspCheckItem"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Insp Check Item";
                            }
                            else
                            {
                                op.returnMessage = "This department is referenced to Insp Check Item";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table6"].Rows[0]["tmpSpecCheckItem"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Spec Check Item";
                            }
                            else
                            {
                                op.returnMessage = "This department is referenced to Spec Check Item";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table7"].Rows[0]["tmpDefectH"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", transaction";
                            }
                            else
                            {
                                op.returnMessage = "This department is referenced to transaction";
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

            if (ip.departmentMaster.USER_DEPARTMENT_NAME.ToUpper() != tmpDepartment[0].USER_DEPARTMENT_NAME.ToUpper())
            {
                List<TB_M_USER_DEPT_MASTER> tmp = new List<TB_M_USER_DEPT_MASTER>();
                whereCondition = " Where USER_DEPARTMENT_NAME = '" + ip.departmentMaster.USER_DEPARTMENT_NAME + "'";
                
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

            tmpDepartment[0].PK_ID_COMPANY = ip.departmentMaster.PK_ID_COMPANY;
            tmpDepartment[0].PK_ID_PLANT = ip.departmentMaster.PK_ID_PLANT;
            tmpDepartment[0].PK_ID_DIVISION = ip.departmentMaster.PK_ID_DIVISION;
            tmpDepartment[0].USER_DEPARTMENT_NAME = ip.departmentMaster.USER_DEPARTMENT_NAME;
            tmpDepartment[0].IS_ACTIVE = ip.departmentMaster.IS_ACTIVE;
            tmpDepartment[0].UPDATE_BY = ip.departmentMaster.UPDATE_BY;
            tmpDepartment[0].UPDATE_DATE = DateTime.Now;
            rc = dbc.Save(ref errorMessage, ref tmpDepartment);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.departmentMaster = tmpDepartment[0];

            return rc;
        }
    }
}
