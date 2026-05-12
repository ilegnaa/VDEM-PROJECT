using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.IQPR;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.IQPR
{
    public class PutIQPRReplyNewBL : BusinessLogicBC
    {
        public PutIQPRReplyNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new IQPR.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutIQPRReplyNew(ref PutIQPRReplyNewIP ip, ref PutIQPRReplyNewOP op)
        {
            if (ip.iqprReply.PK_ID != 0)
            {
                rc = PutIQPRReplyEdit(ref ip, ref op);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                return rc;
            }

            List<TB_M_IQPR_REPLY> tmpIqpr = new List<TB_M_IQPR_REPLY>();
            ip.iqprReply.UPDATE_DATE = DateTime.Now;
            ip.iqprReply.CREATED_DATE = DateTime.Now;
            ip.iqprReply.IS_ACTIVE = true;

            if (ip.iqprReplySaveFrom == "OUTFLOW")
            {
                ip.iqprReply.OUTFLOW_UPDATE_DATE = DateTime.Now;
            }
            else if (ip.iqprReplySaveFrom == "BUILTIN")
            {
                ip.iqprReply.BUILTIN_UPDATE_DATE = DateTime.Now;
            }
            else if (ip.iqprReplySaveFrom == "NAV")
            {
                ip.iqprReply.NAV_UPDATE_DATE = DateTime.Now;
            }

            tmpIqpr.Add(ip.iqprReply);
            rc = dbc.Save(ref errorMessage, ref tmpIqpr);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.iqprReply = tmpIqpr[0];

            PutIQPRGenerationNewBL BL = new PutIQPRGenerationNewBL(ref dbc);
            ip.iqprTransaction.PK_ID_IQPR_GEN = op.iqprReply.PK_ID_IQPR_GEN;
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

        public int PutIQPRReplyContent(ref GetIQPRReplyDetailIP ip, ref GetIQPRReplyDetailOP op)
        {
           
                List<TB_M_IQPR_REPLY> tmpIqpr = new List<TB_M_IQPR_REPLY>();
                whereCondition = "WHERE PK_ID_IQPR_GEN = " + ip.pkId.ToString();
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpIqpr);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
            if (tmpIqpr.Count > 0)
            {
                tmpIqpr[0].OUTFLOW_ROOT_CAUSE = null;
                tmpIqpr[0].OUTFLOW_COUNTER_MEASURE = null;
                tmpIqpr[0].OUTFLOW_PMR_LINKAGE = null;
                tmpIqpr[0].OUTFLOW_DATE = null;
                tmpIqpr[0].OUTFLOW_VIN_NO = null;
                tmpIqpr[0].BUILTIN_ROOT_CAUSE = null;
                tmpIqpr[0].BUILTIN_COUNTER_MEASURE = null;
                tmpIqpr[0].BUILTIN_PMR_LINKAGE = null;
                tmpIqpr[0].BUILTIN_DATE = null;
                tmpIqpr[0].BUILTIN_VIN_NO = null;
                tmpIqpr[0].TKM_LINE_STOP = null;
                tmpIqpr[0].IS_REPAIR_RECORD = null;
                tmpIqpr[0].REPAIR_RECORD = null;
                tmpIqpr[0].IS_PART_DEFECT = null;
                tmpIqpr[0].PART_DEFECT = null;
                tmpIqpr[0].IS_QA_NETWORK_ITEM = null;
                tmpIqpr[0].QA_NETWORK_ITEM = null;
                tmpIqpr[0].IS_ABNORMAL_CONDITION = null;
                tmpIqpr[0].ABNORMAL_CONDITION = null;
                tmpIqpr[0].IS_STANDARD_WORK = null;
                tmpIqpr[0].STANDARD_WORK = null;
                tmpIqpr[0].IS_SKILL = null;
                tmpIqpr[0].SKILL = null;
                tmpIqpr[0].IS_ENVIRONMENT = null;
                tmpIqpr[0].ENVIRONMENT = null;
                tmpIqpr[0].FEEDBACK = null;


                tmpIqpr[0].OUTFLOW_UPDATE_DATE = DateTime.Now;

                tmpIqpr[0].BUILTIN_UPDATE_DATE = DateTime.Now;

                tmpIqpr[0].NAV_UPDATE_DATE = DateTime.Now;

                tmpIqpr[0].UPDATE_DATE = DateTime.Now;

                rc = dbc.Save(ref errorMessage, ref tmpIqpr);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                op.iqprReply = tmpIqpr[0];
            }
            ////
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

        public int PutIQPRReplyEdit(ref PutIQPRReplyNewIP ip, ref PutIQPRReplyNewOP op)
        {
            List<TB_M_IQPR_REPLY> tmpIqpr = new List<TB_M_IQPR_REPLY>();
            whereCondition = "WHERE PK_ID = " + ip.iqprReply.PK_ID.ToString();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpIqpr);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            tmpIqpr[0].OUTFLOW_ROOT_CAUSE = ip.iqprReply.OUTFLOW_ROOT_CAUSE;
            tmpIqpr[0].OUTFLOW_COUNTER_MEASURE = ip.iqprReply.OUTFLOW_COUNTER_MEASURE;
            tmpIqpr[0].OUTFLOW_PMR_LINKAGE = ip.iqprReply.OUTFLOW_PMR_LINKAGE;
            tmpIqpr[0].OUTFLOW_DATE = ip.iqprReply.OUTFLOW_DATE;
            tmpIqpr[0].OUTFLOW_VIN_NO = ip.iqprReply.OUTFLOW_VIN_NO;
            tmpIqpr[0].BUILTIN_ROOT_CAUSE = ip.iqprReply.BUILTIN_ROOT_CAUSE;
            tmpIqpr[0].BUILTIN_COUNTER_MEASURE = ip.iqprReply.BUILTIN_COUNTER_MEASURE;
            tmpIqpr[0].BUILTIN_PMR_LINKAGE = ip.iqprReply.BUILTIN_PMR_LINKAGE;
            tmpIqpr[0].BUILTIN_DATE = ip.iqprReply.BUILTIN_DATE;
            tmpIqpr[0].BUILTIN_VIN_NO = ip.iqprReply.BUILTIN_VIN_NO;
            tmpIqpr[0].TKM_LINE_STOP = ip.iqprReply.TKM_LINE_STOP;
            tmpIqpr[0].IS_REPAIR_RECORD = ip.iqprReply.IS_REPAIR_RECORD;
            tmpIqpr[0].REPAIR_RECORD = ip.iqprReply.REPAIR_RECORD;
            tmpIqpr[0].IS_PART_DEFECT = ip.iqprReply.IS_PART_DEFECT;
            tmpIqpr[0].PART_DEFECT = ip.iqprReply.PART_DEFECT;
            tmpIqpr[0].IS_QA_NETWORK_ITEM = ip.iqprReply.IS_QA_NETWORK_ITEM;
            tmpIqpr[0].QA_NETWORK_ITEM = ip.iqprReply.QA_NETWORK_ITEM;
            tmpIqpr[0].IS_ABNORMAL_CONDITION = ip.iqprReply.IS_ABNORMAL_CONDITION;
            tmpIqpr[0].ABNORMAL_CONDITION = ip.iqprReply.ABNORMAL_CONDITION;
            tmpIqpr[0].IS_STANDARD_WORK = ip.iqprReply.IS_STANDARD_WORK;
            tmpIqpr[0].STANDARD_WORK = ip.iqprReply.STANDARD_WORK;
            tmpIqpr[0].IS_SKILL = ip.iqprReply.IS_SKILL;
            tmpIqpr[0].SKILL = ip.iqprReply.SKILL;
            tmpIqpr[0].IS_ENVIRONMENT = ip.iqprReply.IS_ENVIRONMENT;
            tmpIqpr[0].ENVIRONMENT = ip.iqprReply.ENVIRONMENT;
            tmpIqpr[0].FEEDBACK = ip.iqprReply.FEEDBACK;

            if (ip.iqprReplySaveFrom == "OUTFLOW")
            {
                tmpIqpr[0].OUTFLOW_UPDATE_DATE = DateTime.Now;
            }
            else if (ip.iqprReplySaveFrom == "BUILTIN")
            {
                tmpIqpr[0].BUILTIN_UPDATE_DATE = DateTime.Now;
            }
            else if (ip.iqprReplySaveFrom == "NAV")
            {
                tmpIqpr[0].NAV_UPDATE_DATE = DateTime.Now;
            }

            tmpIqpr[0].UPDATE_BY = ip.iqprReply.UPDATE_BY;
            tmpIqpr[0].UPDATE_DATE = DateTime.Now;

            rc = dbc.Save(ref errorMessage, ref tmpIqpr);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.iqprReply = tmpIqpr[0];

            PutIQPRGenerationNewBL BL = new PutIQPRGenerationNewBL(ref dbc);
            ip.iqprTransaction.PK_ID_IQPR_GEN = op.iqprReply.PK_ID_IQPR_GEN;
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
