using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ShiftMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.ShiftMaster
{
    public class PutShiftEditBL : BusinessLogicBC
    {
        public PutShiftEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a shift master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutShifttEdit(ref PutShiftEditIP ip, ref PutShiftEditOP op)
        {
            
            if (ip.shiftMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.shiftMaster.PK_ID.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_M_SHIFT_MASTER> tmpShift = new List<TB_M_SHIFT_MASTER>();
            whereCondition = "WHERE PK_ID = " + ip.shiftMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpShift);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpShift.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.shiftMaster.PK_ID.ToString();
                op.returnValue = -2;
                log.Error("Error: " + op.returnMessage);
                return -2;
            }

            if (tmpShift[0].IS_ACTIVE != ip.shiftMaster.IS_ACTIVE)
            {
                if (ip.shiftMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpUser from TB_M_USER_MASTER where PK_ID_SHIFT = " + ip.shiftMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpShift from TB_M_CALENDER_MASTER where PK_ID_SHIFT = " + ip.shiftMaster.PK_ID);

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
                                op.returnMessage = "This Shift is referenced to user";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table2"].Rows[0]["tmpShift"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", calender";
                            }
                            else
                            {
                                op.returnMessage = "This Shift is referenced to calender";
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

            if (ip.shiftMaster.SHIFT_NAME.ToUpper() != tmpShift[0].SHIFT_NAME.ToUpper())
            {
                List<TB_M_SHIFT_MASTER> tmp = new List<TB_M_SHIFT_MASTER>();
                whereCondition = " Where SHIFT_NAME = '" + ip.shiftMaster.SHIFT_NAME + "' AND PK_ID_PLANT = " + ip.shiftMaster.PK_ID_PLANT;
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
                    op.returnMessage = "Duplicate Shift Name";
                    return -1;
                }
            }

            tmpShift[0].PK_ID_COMPANY = ip.shiftMaster.PK_ID_COMPANY;
            tmpShift[0].PK_ID_PLANT = ip.shiftMaster.PK_ID_PLANT;
            tmpShift[0].SHIFT_NAME = ip.shiftMaster.SHIFT_NAME;
            tmpShift[0].IS_ACTIVE = ip.shiftMaster.IS_ACTIVE;
            tmpShift[0].UPDATE_BY = ip.shiftMaster.UPDATE_BY;
            tmpShift[0].UPDATE_DATE = DateTime.Now;

            rc = dbc.Save(ref errorMessage, ref tmpShift);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.shiftMaster = tmpShift[0];

            return rc;
        }
    }
}
