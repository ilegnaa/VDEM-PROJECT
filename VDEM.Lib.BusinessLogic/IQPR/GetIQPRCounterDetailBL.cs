using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.IQPR;
using System;
using System.Data;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.IQPR
{
    public class GetIQPRCounterDetailBL : BusinessLogicBC
    {
        public GetIQPRCounterDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific IQPR.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing IQPR data</returns>
        public int GetIQPRCounterDetail(ref GetIQPRCounterDetailIP ip, ref GetIQPRCounterDetailOP op)
        {
            List<TB_M_IQPR_COUNTERMEASURE> tmpIqpr = new List<TB_M_IQPR_COUNTERMEASURE>();
            whereCondition = "Where PK_ID_IQPR_GEN = " + ip.pkId.ToString() + " order by COUNTER_DATE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpIqpr);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.iqprCounter = tmpIqpr;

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

            List<TB_M_CALENDER_MASTER> tmpcalender = new List<TB_M_CALENDER_MASTER>();
            whereCondition = " Where PK_ID > 0";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpcalender);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.Calendermaster = tmpcalender;

            GetIQPRGenerationDetailBL BL = new GetIQPRGenerationDetailBL(ref dbc);
            op.headerData = BL.getIqprHeaderData(ip.pkId);

            GetIQPRAuditDetailBL BL1 = new GetIQPRAuditDetailBL(ref dbc);
            op.shiftCode = BL1.GetShiftName();

            List<TB_M_SHIFT_MASTER> tmpshift = new List<TB_M_SHIFT_MASTER>();
            whereCondition = "Where PK_ID>0 AND SHIFT_NAME='"+op.shiftCode+"'";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpshift);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.shiftID = tmpshift[0].PK_ID;

            return rc;
        }
    }
}
