using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SystemMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.SystemMaster
{
    public class PutSystemEditBL : BusinessLogicBC
    {
        public PutSystemEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a Inspection Location Master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutSystemEdit(ref PutSystemEditIP ip, ref PutSystemEditOP op)
        {
            
            if (ip.systemMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.systemMaster.PK_ID.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_M_SYSTEM_MASTER> tmpSystemMaster = new List<TB_M_SYSTEM_MASTER>();
            whereCondition = "WHERE PK_ID = " + ip.systemMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSystemMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpSystemMaster.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.systemMaster.PK_ID.ToString();
                op.returnValue = -2;
                log.Error("Error: " + op.returnMessage);
                return -2;
            }

            if (tmpSystemMaster[0].IS_ACTIVE != ip.systemMaster.IS_ACTIVE)
            {
                if (ip.systemMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpCheckItem from TB_M_INSP_CHECKITEM where PK_ID_VEHICLE_SYSTEM = " + ip.systemMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpSpecItem from TB_M_SPEC_CHECKLIST_MASTER where PK_ID_VEHICLE_SYSTEM = " + ip.systemMaster.PK_ID + " and IS_ACTIVE = 1");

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
                                op.returnMessage = op.returnMessage + ", Check Item";
                            }
                            else
                            {
                                op.returnMessage = "This system is referenced to Check Item";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table2"].Rows[0]["tmpSpecItem"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Spec Item";
                            }
                            else
                            {
                                op.returnMessage = "This system is referenced to Spec Item";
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

            if (ip.systemMaster.VEHICLE_SYSTEM_CD != tmpSystemMaster[0].VEHICLE_SYSTEM_CD)
            {
                List<TB_M_SYSTEM_MASTER> tmp = new List<TB_M_SYSTEM_MASTER>();
                whereCondition = " Where VEHICLE_SYSTEM_CD = '" + ip.systemMaster.VEHICLE_SYSTEM_CD + "' AND PK_ID_PLANT = " + ip.systemMaster.PK_ID_PLANT; ;
                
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

            if (ip.systemMaster.VEHICLE_SYSTEM_NAME.ToUpper() != tmpSystemMaster[0].VEHICLE_SYSTEM_NAME.ToUpper())
            {
                List<TB_M_SYSTEM_MASTER> tmp = new List<TB_M_SYSTEM_MASTER>();
                whereCondition = " Where VEHICLE_SYSTEM_NAME = '" + ip.systemMaster.VEHICLE_SYSTEM_NAME + "' AND PK_ID_PLANT = " + ip.systemMaster.PK_ID_PLANT; 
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
                    op.returnMessage = "Duplicate System Name";
                    return -1;
                }
            }

            tmpSystemMaster[0].PK_ID_PLANT = ip.systemMaster.PK_ID_PLANT;
            tmpSystemMaster[0].VEHICLE_SYSTEM_NAME = ip.systemMaster.VEHICLE_SYSTEM_NAME;
            tmpSystemMaster[0].VEHICLE_SYSTEM_CD = ip.systemMaster.VEHICLE_SYSTEM_CD;
            tmpSystemMaster[0].IS_ACTIVE = ip.systemMaster.IS_ACTIVE;
            tmpSystemMaster[0].UPDATE_BY = ip.systemMaster.UPDATE_BY;
            tmpSystemMaster[0].UPDATE_DATE = DateTime.Now;

            rc = dbc.Save(ref errorMessage, ref tmpSystemMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.systemMaster = tmpSystemMaster[0];

            return rc;
        }
    }
}
