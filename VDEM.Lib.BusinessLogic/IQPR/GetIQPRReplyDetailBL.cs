using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.IQPR;
using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.IQPR
{
    public class GetIQPRReplyDetailBL : BusinessLogicBC
    {
        public GetIQPRReplyDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific IQPR.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing IQPR data</returns>
        public int GetIQPRReplyDetail(ref GetIQPRReplyDetailIP ip, ref GetIQPRReplyDetailOP op)
        {
            TB_M_IQPR_REPLY tmpIqpr = new TB_M_IQPR_REPLY();
            whereCondition = "Where PK_ID_IQPR_GEN = " + ip.pkId.ToString();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpIqpr);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.iqprReply = tmpIqpr;

            TB_M_IQPR_STATUS tmpSTatus = new TB_M_IQPR_STATUS();
            whereCondition = "Where PK_ID_IQPR_GEN = " + ip.pkId.ToString();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSTatus);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.iqprStatus = tmpSTatus;

            TB_M_IQPR_GENERATION tmpGeneration = new TB_M_IQPR_GENERATION();
            whereCondition = "Where PK_ID = " + ip.pkId.ToString();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpGeneration);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.iqprGen = tmpGeneration;

            List<TB_M_LINE_MASTER> tmpLine = new List<TB_M_LINE_MASTER>();
            whereCondition = "Where PK_ID > 0 AND IS_ACTIVE = 1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLine);

            GetIQPRGenerationDetailBL BL = new GetIQPRGenerationDetailBL(ref dbc);
            op.headerData = BL.getIqprHeaderData(ip.pkId);

            return rc;
        }

        public int GetIQPRReplyForReport(ref GetIQPRReplyDetailIP ip, ref GetIQPRReplyDetailOP op)
        {
            TB_M_IQPR_REPLY tmpIqpr = new TB_M_IQPR_REPLY();
            whereCondition = "Where PK_ID_IQPR_GEN = " + ip.pkId.ToString();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpIqpr);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.iqprReply = tmpIqpr;

            return rc;
        }
    }
}
