using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ReasonMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.ReasonMaster
{
    public class PutReasonNewBL : BusinessLogicBC
    {
        public PutReasonNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new Reason master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutReasonNew(ref PutReasonNewIP ip, ref PutReasonNewOP op)
        {
            
            if (ip.reasonMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.reasonMaster.PK_ID.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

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

            List<TB_M_REASON_MASTER> tmpReason = new List<TB_M_REASON_MASTER>();
            ip.reasonMaster.UPDATE_DATE = DateTime.Now;
            ip.reasonMaster.CREATED_DATE = DateTime.Now;
            ip.reasonMaster.IS_ACTIVE = true;
            tmpReason.Add(ip.reasonMaster);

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
