using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.IQPR;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.IQPR
{
    public class PutIQPRAuditNewBL : BusinessLogicBC
    {
        public PutIQPRAuditNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new IQPR.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutIQPRAuditNew(ref PutIQPRAuditNewIP ip, ref PutIQPRAuditNewOP op)
        {
            if (ip.iqprAudit.PK_ID != 0)
            {
                rc = PutIQPRAuditEdit(ref ip, ref op);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                return rc;
            }

            List<TB_M_IQPR_AUDIT> tmpIqpr = new List<TB_M_IQPR_AUDIT>();
            ip.iqprAudit.UPDATE_DATE = DateTime.Now;
            ip.iqprAudit.CREATED_DATE = DateTime.Now;
            ip.iqprAudit.IS_ACTIVE = true;
            if (ip.isSaveW)
            {
                ip.iqprAudit.UPDATE_DATE_W = DateTime.Now;
            }
            else if (ip.isSaveY)
            {
                ip.iqprAudit.UPDATE_DATE_Y = DateTime.Now;
            }
            else
            {
                ip.iqprAudit.UPDATE_DATE_O = DateTime.Now;
            }
            tmpIqpr.Add(ip.iqprAudit);
            rc = dbc.Save(ref errorMessage, ref tmpIqpr);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.iqprAudit = tmpIqpr[0];

            PutIQPRGenerationNewBL BL = new PutIQPRGenerationNewBL(ref dbc);
            ip.iqprTransaction.PK_ID_IQPR_GEN = op.iqprAudit.PK_ID_IQPR_GEN;
            Tuple<int, string> tempValue = BL.PutIqprTransaction(ip.iqprTransaction);
            if (tempValue.Item1 < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = tempValue.Item2;
                op.returnValue = tempValue.Item1;
                return rc;
            }

            return rc;
        }

        public int PutIQPRAuditEdit(ref PutIQPRAuditNewIP ip, ref PutIQPRAuditNewOP op)
        {
            List<TB_M_IQPR_AUDIT> tmpIqpr = new List<TB_M_IQPR_AUDIT>();
            whereCondition = "WHERE PK_ID = " + ip.iqprAudit.PK_ID.ToString();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpIqpr);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            tmpIqpr[0].SHIFT_NAME_W = ip.iqprAudit.SHIFT_NAME_W;
            tmpIqpr[0].RESULT_W = ip.iqprAudit.RESULT_W;
            tmpIqpr[0].COMMENTS_W = ip.iqprAudit.COMMENTS_W;
            tmpIqpr[0].SHIFT_NAME_Y = ip.iqprAudit.SHIFT_NAME_Y;
            tmpIqpr[0].RESULT_Y = ip.iqprAudit.RESULT_Y;
            tmpIqpr[0].COMMENTS_Y = ip.iqprAudit.COMMENTS_Y;
            tmpIqpr[0].SHIFT_NAME_O = ip.iqprAudit.SHIFT_NAME_O;
            tmpIqpr[0].RESULT_O = ip.iqprAudit.RESULT_O;
            tmpIqpr[0].COMMENTS_O = ip.iqprAudit.COMMENTS_O;
            tmpIqpr[0].UPDATE_BY = ip.iqprAudit.UPDATE_BY;
            tmpIqpr[0].UPDATE_DATE = DateTime.Now;

            if (ip.isSaveW)
            {
                tmpIqpr[0].UPDATE_DATE_W = DateTime.Now;
            }
            else if (ip.isSaveY)
            {
                tmpIqpr[0].UPDATE_DATE_Y = DateTime.Now;
            }
            else
            {
                tmpIqpr[0].UPDATE_DATE_O = DateTime.Now;
            }

            rc = dbc.Save(ref errorMessage, ref tmpIqpr);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.iqprAudit = tmpIqpr[0];

            PutIQPRGenerationNewBL BL = new PutIQPRGenerationNewBL(ref dbc);
            ip.iqprTransaction.PK_ID_IQPR_GEN = op.iqprAudit.PK_ID_IQPR_GEN;
            Tuple<int, string> tempValue = BL.PutIqprTransaction(ip.iqprTransaction);
            if (tempValue.Item1 < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = tempValue.Item2;
                op.returnValue = tempValue.Item1;
                return rc;
            }

            return rc;
        }
    }
}
