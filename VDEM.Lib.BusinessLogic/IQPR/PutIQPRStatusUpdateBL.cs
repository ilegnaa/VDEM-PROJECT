using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.IQPR;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.IQPR
{
    public class PutIQPRStatusUpdateBL : BusinessLogicBC
    {
        public PutIQPRStatusUpdateBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to update a IQPR.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutIQPRStatusUpdate(ref PutIQPRStatusUpdateIP ip, ref PutIQPRStatusUpdateOP op)
        {
            List<TB_M_IQPR_STATUS> tmpStatus = new List<TB_M_IQPR_STATUS>();
            ip.iqprStatus.UPDATE_DATE = DateTime.Now;
            tmpStatus.Add(ip.iqprStatus);
            rc = dbc.Save(ref errorMessage, ref tmpStatus);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.iqprStatus = tmpStatus[0];

            if (ip.isNgCondition)
            {
                List<TB_M_IQPR_AUDIT> tmpIqpr = new List<TB_M_IQPR_AUDIT>();
                whereCondition = "WHERE PK_ID_IQPR_GEN = " + ip.pk_id + " and IS_ACTIVE = 1";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpIqpr);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                string updateQuery = $"UPDATE TB_M_IQPR_REPLY SET NAV_UPDATE_DATE = NULL WHERE PK_ID_IQPR_GEN = {ip.iqprStatus.PK_ID_IQPR_GEN}";
                rc = dbc.ExecuteSql(ref errorMessage, updateQuery);
                if (rc < 0)
                {
                    log.Error("Failed to update TB_M_IQPR_REPLY: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                if (tmpIqpr.Count == 1)
                {
                    tmpIqpr[0].IS_ACTIVE = false;
                    tmpIqpr[0].UPDATE_BY = ip.userId;
                    tmpIqpr[0].UPDATE_DATE = DateTime.Now;

                    rc = dbc.Save(ref errorMessage, ref tmpIqpr);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                }
            }

            PutIQPRGenerationNewBL BLnew = new PutIQPRGenerationNewBL(ref dbc);
            ip.iqprTransaction.PK_ID_IQPR_GEN = op.iqprStatus.PK_ID_IQPR_GEN;
            Tuple<int, string> tempValue = BLnew.PutIqprTransaction(ip.iqprTransaction);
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
