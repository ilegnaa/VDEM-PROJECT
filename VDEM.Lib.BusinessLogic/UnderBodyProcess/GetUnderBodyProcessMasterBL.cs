using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.UnderBodyProcess;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.UnderBodyProcess
{
    public class GetUnderBodyProcessMasterBL : BusinessLogicBC
    {
        public GetUnderBodyProcessMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch UnderBodyProcess master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing UnderBodyProcess master data</returns>
        public int GetUnderBodyProcessMaster(ref GetUnderBodyProcessMasterIP ip, ref GetUnderBodyProcessMasterOP op)
        {
            List<TB_M_DIVISION_MASTER> tmpDivision = new List<TB_M_DIVISION_MASTER>();
            whereCondition = "Where PK_ID > 0 and IS_ACTIVE = 1 order by DIVISION_NAME ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDivision);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.divisionMaster = tmpDivision;

            List<TB_M_LINE_MASTER> tmpLine = new List<TB_M_LINE_MASTER>();
            //whereCondition = "Where PK_ID > 0 and IS_ACTIVE = 1 and IS_MULTILINE = 1 order by DISPLAY_SEQUENCE ASC";
            whereCondition = "Where PK_ID > 0 and IS_ACTIVE = 1 and IS_SUBLINE=0 order by DISPLAY_SEQUENCE ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLine);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.lineMaster = tmpLine;

            List<TB_M_LINE_PITCH_MASTER> tmpPitch = new List<TB_M_LINE_PITCH_MASTER>();
            whereCondition = "Where PK_ID > 0";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpPitch);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.pitchMaster = tmpPitch;

            List<TB_M_PROCESS_MASTER> tmpProcess = new List<TB_M_PROCESS_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 and PROCESS_CATEGORY='Inspection Process' order by PROCESS_CODE ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpProcess);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.processMaster = tmpProcess;

            List<TB_M_LINE_MASTER> tmpLineCode = new List<TB_M_LINE_MASTER>();
            whereCondition = "Where PK_ID > 0 and IS_ACTIVE = 1 order by LINE_CODE ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLineCode);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.lineCodeMaster = tmpLineCode;

           
            List<TB_M_UNDERBODY_PROCESS> tmpUnderProcess = new List<TB_M_UNDERBODY_PROCESS>();
            whereCondition = " Where PK_ID > 0 ";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpUnderProcess);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.underBodyProcess = tmpUnderProcess;

            return rc;
        }
    }
}
