using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.RoleMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.RoleMaster
{
    public class PutRoleEditBL : BusinessLogicBC
    {
        public PutRoleEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a role master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutRoleEdit(ref PutRoleEditIP ip, ref PutRoleEditOP op)
        {
            
            if (ip.roleMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.roleMaster.PK_ID.ToString();
                log.Error("Error: " + op.returnMessage);
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_ROLE_MASTER> tmpRole = new List<TB_M_ROLE_MASTER>();
            whereCondition = "WHERE PK_ID = " + ip.roleMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpRole);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpRole.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.roleMaster.PK_ID.ToString();
                log.Error("Error: " + op.returnMessage);
                op.returnValue = -2;
                return -2;
            }

            if (tmpRole[0].IS_ACTIVE != ip.roleMaster.IS_ACTIVE)
            {
                if (ip.roleMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpUser from TB_M_USER_MASTER where PK_ID_USER_ROLE = " + ip.roleMaster.PK_ID + " and IS_ACTIVE = 1");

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
                        if (Convert.ToInt32(tmpData.Tables["Table1"].Rows[0]["tmpUser"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", User";
                            }
                            else
                            {
                                op.returnMessage = "This Role is referenced to user";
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

            if (ip.roleMaster.ROLE_NAME.ToUpper() != tmpRole[0].ROLE_NAME.ToUpper())
            {
                List<TB_M_ROLE_MASTER> tmp = new List<TB_M_ROLE_MASTER>();
                whereCondition = " Where ROLE_NAME = '" + ip.roleMaster.ROLE_NAME + "'";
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
                    op.returnMessage = "Duplicate Role Name";
                    return -1;
                }
            }

            tmpRole[0].PK_ID_COMPANY = ip.roleMaster.PK_ID_COMPANY;
            tmpRole[0].PK_ID_PLANT = ip.roleMaster.PK_ID_PLANT;
            tmpRole[0].ROLE_NAME = ip.roleMaster.ROLE_NAME;
            tmpRole[0].IS_ACTIVE = ip.roleMaster.IS_ACTIVE;
            tmpRole[0].UPDATE_BY = ip.roleMaster.UPDATE_BY;
            tmpRole[0].UPDATE_DATE = DateTime.Now;

            rc = dbc.Save(ref errorMessage, ref tmpRole);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.roleMaster = tmpRole[0];

            return rc;
        }
    }
}
