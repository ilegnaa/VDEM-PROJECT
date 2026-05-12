using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ModelMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.ModelMaster
{
    public class GetModelMasterBL : BusinessLogicBC
    {
        public GetModelMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch company master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing company master data</returns>
        public int GetModelMaster(ref GetModelMasterIP ip, ref GetModelMasterOP op)
        {
            
            List<TB_M_MODEL_MASTER> tmpModel = new List<TB_M_MODEL_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by MODEL_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpModel);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.modelMaster = tmpModel;

            List<TB_M_PLANT_MASTER> tmpPlant = new List<TB_M_PLANT_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by PLANT_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpPlant);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.plantMaster = tmpPlant;

            List<TB_M_SHIFT_MASTER> tmpShift = new List<TB_M_SHIFT_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by SHIFT_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpShift);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.shiftMaster = tmpShift;

            List<TB_M_SHIFT_TIMING_MASTER> tmpShiftTime = new List<TB_M_SHIFT_TIMING_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 AND SHIFT_YEAR = YEAR(GETDATE())";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpShiftTime);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.shiftTiming = tmpShiftTime;

            List<TB_M_LINE_MASTER> tmpLineCode = new List<TB_M_LINE_MASTER>();
            whereCondition = "Where PK_ID > 0 and IS_ACTIVE = 1 and PK_ID_DIVISION="+ ip.divisionId+" order by LINE_CODE ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLineCode);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.lineCodeMaster = tmpLineCode;

            return rc;
        }
    }
}
