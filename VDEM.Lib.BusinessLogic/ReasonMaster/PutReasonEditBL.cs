using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ReasonMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.ReasonMaster
{
    public class PutReasonEditBL : BusinessLogicBC
    {
        public PutReasonEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a Reason master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutReasonEdit(ref PutReasonEditIP ip, ref PutReasonEditOP op)
        {
            
            if (ip.reasonMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.reasonMaster.PK_ID.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_M_REASON_MASTER> tmpReason = new List<TB_M_REASON_MASTER>();
            whereCondition = "WHERE PK_ID = " + ip.reasonMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpReason);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpReason.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.reasonMaster.PK_ID.ToString();
                op.returnValue = -2;
                log.Error("Error: " + op.returnMessage);
                return -2;
            }

            if (tmpReason[0].IS_ACTIVE != ip.reasonMaster.IS_ACTIVE)
            {
                if (ip.reasonMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpDefectH from TB_R_VEH_DEFECT_H where PK_ID_REASON = " + ip.reasonMaster.PK_ID);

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
                        if (Convert.ToInt32(tmpData.Tables["Table1"].Rows[0]["tmpDefectH"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", transaction";
                            }
                            else
                            {
                                op.returnMessage = "This reason is referenced to transaction";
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

            if (ip.reasonMaster.REASON.ToUpper() != tmpReason[0].REASON.ToUpper())
            {
                List<TB_M_REASON_MASTER> tmp = new List<TB_M_REASON_MASTER>();
                whereCondition = " Where REASON = '" + ip.reasonMaster.REASON + "' and PK_ID_DEFECT_RESPONSIBILITY = " + ip.reasonMaster.PK_ID_DEFECT_RESPONSIBILITY + " and PK_ID_DIVISION = " + ip.reasonMaster.PK_ID_DIVISION;
                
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
            tmpReason[0].PK_ID_PLANT = ip.reasonMaster.PK_ID_PLANT;
            tmpReason[0].PK_ID_DIVISION = ip.reasonMaster.PK_ID_DIVISION;
            tmpReason[0].PK_ID_DEFECT_RESPONSIBILITY = ip.reasonMaster.PK_ID_DEFECT_RESPONSIBILITY;
            tmpReason[0].REASON = ip.reasonMaster.REASON;
            tmpReason[0].IS_ACTIVE = ip.reasonMaster.IS_ACTIVE;
            tmpReason[0].UPDATE_BY = ip.reasonMaster.UPDATE_BY;
            tmpReason[0].UPDATE_DATE = DateTime.Now;

            rc = dbc.Save(ref errorMessage, ref tmpReason);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.reasonMaster = tmpReason[0];

            return rc;
        }
    }
}
