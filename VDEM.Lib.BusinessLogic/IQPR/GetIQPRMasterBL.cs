using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.IQPR;
using System.Collections.Generic;
using System.Linq;

namespace VDEM.Lib.BusinessLogic.IQPR
{
    public class GetIQPRMasterBL : BusinessLogicBC
    {
        public GetIQPRMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch master data for IQPR
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing master data for IQPR</returns>
        public int GetIQPRMaster(ref GetIQPRMasterIP ip, ref GetIQPRMasterOP op)
        {
            List<TB_M_PLANT_MASTER> tmpPlant = new List<TB_M_PLANT_MASTER>();
            whereCondition = " Where PK_ID > 0 order by PLANT_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpPlant);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.plantMaster = tmpPlant;

            List<TB_M_MODEL_MASTER> tmpModel = new List<TB_M_MODEL_MASTER>();
            whereCondition = " Where PK_ID > 0 order by MODEL_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpModel);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.modelMaster = tmpModel;

            List<TB_M_SHIFT_MASTER> tmpShift = new List<TB_M_SHIFT_MASTER>();
            whereCondition = " Where PK_ID > 0 order by SHIFT_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpShift);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.shiftMaster = tmpShift;

            List<TB_M_COLOR_MASTER> tmpColour = new List<TB_M_COLOR_MASTER>();
            whereCondition = " Where PK_ID > 0 order by COLOR_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpColour);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.colorMaster = tmpColour;

            List<TB_M_SUFFIX_MASTER> tmpSuffix = new List<TB_M_SUFFIX_MASTER>();
            whereCondition = " Where PK_ID > 0 AND IS_ACTIVE = 1  order by VEHICLE_SUFFIX_CODE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSuffix);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<TB_M_MANUAL_SFX_MAP> tmpManual = new List<TB_M_MANUAL_SFX_MAP>();
            whereCondition = " Where PK_ID > 0 AND IS_ACTIVE = 1 order by VEHICLE_MANUAL_CODE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpManual);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            foreach (var item in tmpManual)
            {
                item.VEHICLE_MANUAL_CODE = tmpSuffix.FirstOrDefault(x => x.PK_ID == item.PK_ID_SUFFIX).VEHICLE_SUFFIX_CODE + item.VEHICLE_MANUAL_CODE;
            }
            op.suffixMaster = tmpManual;

            List<TB_M_DEFECT_RESP_MASTER> tmpDefectResp = new List<TB_M_DEFECT_RESP_MASTER>();
            whereCondition = " Where PK_ID > 0 AND IS_ACTIVE = 1 order by DEFECT_RESP_SHOP_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectResp);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.respMaster = tmpDefectResp;

            List<TB_M_DEFECT_RANK_MASTER> tmpRank = new List<TB_M_DEFECT_RANK_MASTER>();
            whereCondition = " Where PK_ID > 0 AND IS_ACTIVE = 1 order by DISPLAY_SEQUENCE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpRank);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.rankMaster = tmpRank;

            List<TB_M_DEFECT_CATAGORY_MASTER> tmpCategory = new List<TB_M_DEFECT_CATAGORY_MASTER>();
            whereCondition = " Where PK_ID > 0 AND IS_ACTIVE = 1 order by DEFECT_CATAGORY_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCategory);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.categoryMaster = tmpCategory;

            List<TB_M_LINE_MASTER> tmpLine = new List<TB_M_LINE_MASTER>();
            whereCondition = $" Where PK_ID > 0 AND IS_ACTIVE = 1 AND PK_ID_DIVISION = {ip.DivisionID} order by DISPLAY_SEQUENCE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLine);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.lineMaster = tmpLine;

            List<TB_M_ABNORMAL_CONDITION> tmpAbnormal = new List<TB_M_ABNORMAL_CONDITION>();
            whereCondition = " Where PK_ID > 0 AND IS_ACTIVE = 1 order by ABNORMAL_CONDITION_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpAbnormal);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.abnormalMaster = tmpAbnormal;

            return rc;
        }
    }
}
