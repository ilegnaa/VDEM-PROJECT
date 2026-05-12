using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.IQPR;
using System.Collections.Generic;
using System;
using System.Data;
using System.Linq;

namespace VDEM.Lib.BusinessLogic.IQPR
{
    public class PutIQPRMappingBL : BusinessLogicBC
    {
        public PutIQPRMappingBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new IQPR.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutIQPRMapping(ref PutIQPRMappingIP ip, ref PutIQPRMappingOP op)
        {
            List<TB_M_IQPR_MAPPING> tmpIqpr = new List<TB_M_IQPR_MAPPING>();

            foreach (var item in ip.iqprMap)
            {
                item.UPDATE_DATE = DateTime.Now;
                item.CREATED_DATE = DateTime.Now;
                item.IS_ACTIVE = true;
            }

            tmpIqpr = ip.iqprMap;
            
            rc = dbc.Save(ref errorMessage, ref tmpIqpr);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            PutIQPRGenerationNewBL BL = new PutIQPRGenerationNewBL(ref dbc);
            ip.iqprTransaction.PK_ID_IQPR_GEN = tmpIqpr[0].PK_ID_IQPR_GEN;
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

        public int PutIQPRMappingDelete(ref PutIQPRMappingIP ip, ref PutIQPRMappingOP op)
        {
            List<TB_M_IQPR_MAPPING> tmpIqpr = new List<TB_M_IQPR_MAPPING>();
            whereCondition = "Where PK_ID_IQPR_GEN = " + ip.iqprId;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpIqpr);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<decimal> result = ip.deleteIds; 

            tmpIqpr = tmpIqpr.Where(t => result.Contains(t.MAPPED_PK_ID)).ToList();

            foreach (var item in tmpIqpr)
            {
                item.UPDATE_DATE = DateTime.Now;
                item.UPDATE_BY = ip.userId;
                item.IS_ACTIVE = false;
            }

            rc = dbc.Save(ref errorMessage, ref tmpIqpr);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            PutIQPRGenerationNewBL BL = new PutIQPRGenerationNewBL(ref dbc);
            ip.iqprTransaction.PK_ID_IQPR_GEN = tmpIqpr[0].PK_ID_IQPR_GEN;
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
