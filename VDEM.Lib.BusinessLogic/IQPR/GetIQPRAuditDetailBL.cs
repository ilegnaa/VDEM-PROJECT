using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.IQPR;
using System;
using System.Data;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.IQPR
{
    public class GetIQPRAuditDetailBL : BusinessLogicBC
    {
        public GetIQPRAuditDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific IQPR.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing IQPR data</returns>
        public int GetIQPRAuditDetail(ref GetIQPRAuditDetailIP ip, ref GetIQPRAuditDetailOP op)
        {
            TB_M_IQPR_AUDIT tmpIqpr = new TB_M_IQPR_AUDIT();
            whereCondition = "Where PK_ID_IQPR_GEN = " + ip.pkId.ToString() + " and IS_ACTIVE = 1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpIqpr);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.iqprAudit = tmpIqpr;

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
            List<TB_M_SHIFT_MASTER> shiftMaster = new List<TB_M_SHIFT_MASTER>();
            whereCondition = "Where IS_ACTIVE = 1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref shiftMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.shiftMaster= shiftMaster;

            op.iqprStatus = tmpSTatus;

            GetIQPRGenerationDetailBL BL = new GetIQPRGenerationDetailBL(ref dbc);
            op.headerData = BL.getIqprHeaderData(ip.pkId);

            op.shiftCode = GetShiftName();

            return rc;
        }

        public string GetShiftName() 
        {
            DataTable oData = new DataTable();
            string shiftName = string.Empty;

            string strQuery = @"SELECT SHIFT_NAME FROM TB_M_SHIFT_MASTER WHERE PK_ID = 
	                            (SELECT PK_ID_SHIFT FROM TB_M_CALENDER_MASTER
	                            WHERE FROM_DATE <= getdate() AND TO_DATE >= getdate() AND PK_ID_SHIFT_TIMING = (SELECT TOP 1 PK_ID FROM TB_M_SHIFT_TIMING_MASTER
	                             WHERE SHIFT_YEAR= YEAR(getdate()) AND CONVERT(TIME,FROM_TIME) <= CAST(getdate() AS TIME) AND CONVERT(TIME,TO_TIME) >= CAST(getdate() AS TIME)))";
            rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oData);

            if (oData.Rows != null && oData.Rows.Count > 0)
            {
                foreach (DataRow row in oData.Rows)
                {
                    shiftName = row["SHIFT_NAME"].ToString();
                }
            }

            return shiftName;
        }
    }
}
