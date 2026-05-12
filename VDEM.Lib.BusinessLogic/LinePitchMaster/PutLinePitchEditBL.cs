using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.LinePitchMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.LinePitchMaster
{
    public class PutLinePitchEditBL : BusinessLogicBC
    {
        public PutLinePitchEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to edit a linePitch master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutLinePitchEdit(ref PutLinePitchEditIP ip, ref PutLinePitchEditOP op)
        {
            
            if (ip.linePitchMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.linePitchMaster.PK_ID.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_M_LINE_PITCH_MASTER> tmpPitch = new List<TB_M_LINE_PITCH_MASTER>();
            whereCondition = "WHERE PK_ID = " + ip.linePitchMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpPitch);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpPitch.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.linePitchMaster.PK_ID.ToString();
                op.returnValue = -2;
                return -2;
            }

            if (tmpPitch[0].IS_ACTIVE != ip.linePitchMaster.IS_ACTIVE  || tmpPitch[0].PK_ID_LINE != ip.linePitchMaster.PK_ID_LINE)
            {
                //if (ip.linePitchMaster.IS_ACTIVE == false)
                //{
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpProcess from TB_M_PROCESS_MASTER where PK_ID_PITCH = " + ip.linePitchMaster.PK_ID + " and IS_ACTIVE = 1");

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
                        if (Convert.ToInt32(tmpData.Tables["Table1"].Rows[0]["tmpProcess"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Process";
                            }
                            else
                            {
                                op.returnMessage = "This Pitch is referenced to Process";
                            }
                        }
                        if (isReturn == true)
                        {
                            op.returnValue = -9;
                            return -1;
                        }
                    }
                //}
            }

            if (ip.linePitchMaster.PITCH_NAME.ToLower() != tmpPitch[0].PITCH_NAME.ToLower() || ip.linePitchMaster.PK_ID_LINE != tmpPitch[0].PK_ID_LINE)
            {
                List<TB_M_LINE_PITCH_MASTER> tmp = new List<TB_M_LINE_PITCH_MASTER>();
                whereCondition = " Where PK_ID_LINE = " + ip.linePitchMaster.PK_ID_LINE + " and PITCH_NAME = '" + ip.linePitchMaster.PITCH_NAME + "'";
                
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
                    log.Error("Error: " + op.returnMessage);
                    return -1;
                }
            }

            tmpPitch[0].PK_ID_COMPANY = ip.linePitchMaster.PK_ID_COMPANY;
            tmpPitch[0].PK_ID_PLANT = ip.linePitchMaster.PK_ID_PLANT;
            tmpPitch[0].PK_ID_DIVISION = ip.linePitchMaster.PK_ID_DIVISION;
            tmpPitch[0].PK_ID_DEPT = ip.linePitchMaster.PK_ID_DEPT;
            tmpPitch[0].PK_ID_LINE = ip.linePitchMaster.PK_ID_LINE;
            tmpPitch[0].PITCH_NAME = ip.linePitchMaster.PITCH_NAME;
            tmpPitch[0].IS_ACTIVE = ip.linePitchMaster.IS_ACTIVE;
            tmpPitch[0].UPDATE_BY = ip.linePitchMaster.UPDATE_BY;
            tmpPitch[0].UPDATE_DATE = DateTime.Now;

            rc = dbc.Save(ref errorMessage, ref tmpPitch);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.linePitchMaster = tmpPitch[0];

            return rc;
        }
    }
}
