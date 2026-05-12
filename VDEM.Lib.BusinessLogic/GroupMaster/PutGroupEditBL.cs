using System;
using System.Collections.Generic;
using System.Data;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.GroupMaster;

namespace VDEM.Lib.BusinessLogic.GroupMaster
{
    public class PutGroupEditBL : BusinessLogicBC
    {
        public PutGroupEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to edit a Group master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutGroupEdit(ref PutGroupEditIP ip, ref PutGroupEditOP op)
        {
            if (ip.groupMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.groupMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_GROUP_MASTER> tmpGroup = new List<TB_M_GROUP_MASTER>();
            whereCondition = "WHERE PK_ID = " + ip.groupMaster.PK_ID.ToString();

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpGroup);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpGroup.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.groupMaster.PK_ID.ToString();
                op.returnValue = -2;
                return -2;
            }




            if (ip.groupMaster.GROUP_CODE != tmpGroup[0].GROUP_CODE)
            {
                List<TB_M_GROUP_MASTER> tmp = new List<TB_M_GROUP_MASTER>();
                whereCondition = " Where GROUP_CODE = '" + ip.groupMaster.GROUP_CODE + "' AND PK_ID_DIVISION = " + ip.groupMaster.PK_ID_DIVISION;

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

            if (ip.groupMaster.GROUP_NAME.ToUpper() != tmpGroup[0].GROUP_NAME.ToUpper())
            {
                List<TB_M_GROUP_MASTER> tmp = new List<TB_M_GROUP_MASTER>();
                whereCondition = " Where GROUP_NAME = '" + ip.groupMaster.GROUP_NAME + "' AND PK_ID_DIVISION = " + ip.groupMaster.PK_ID_DIVISION;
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

            if (tmpGroup[0].IS_ACTIVE != ip.groupMaster.IS_ACTIVE)
            {
                if (ip.groupMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();

                    QuerLists.Add("select Count(*) as tmpProcessMap from TB_M_PROCESS_GROUP_MAP where PK_ID_GROUP = " + ip.groupMaster.PK_ID + " and IS_ACTIVE = 1");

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
                        if (Convert.ToInt32(tmpData.Tables["Table1"].Rows[0]["tmpProcessMap"]) > 0)
                        {
                            op.returnMessage = "This group cannot be deactivated due to processes assigned";
                            op.returnValue = -9;
                            return -1;
                        }
                    }
                }
            }

            tmpGroup[0].PK_ID_PLANT = ip.groupMaster.PK_ID_PLANT;
            tmpGroup[0].PK_ID_DIVISION = ip.groupMaster.PK_ID_DIVISION;
            tmpGroup[0].PK_ID_DEPT = ip.groupMaster.PK_ID_DEPT;
            tmpGroup[0].GROUP_NAME = ip.groupMaster.GROUP_NAME;
            tmpGroup[0].GROUP_CODE = ip.groupMaster.GROUP_CODE;
            tmpGroup[0].IS_ACTIVE = ip.groupMaster.IS_ACTIVE;
            tmpGroup[0].UPDATE_BY = ip.groupMaster.UPDATE_BY;
            tmpGroup[0].QR_CODE = ip.groupMaster.QR_CODE;
            tmpGroup[0].UPDATE_DATE = DateTime.Now;

            rc = dbc.Save(ref errorMessage, ref tmpGroup);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.groupMaster = tmpGroup[0];
            return rc;
        }
    }
}
