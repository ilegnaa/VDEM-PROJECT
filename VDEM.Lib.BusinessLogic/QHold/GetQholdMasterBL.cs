using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using System.Collections.Generic;
using VDEM.Lib.Interface.QHold;
using System.Linq;
using System;

namespace VDEM.Lib.BusinessLogic.QHold
{
    public class GetQholdMasterBL : BusinessLogicBC
    {
        public GetQholdMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch master data for Qhold
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing master data for Qhold</returns>
        public int GetQholdMaster(ref GetQholdMasterIP ip, ref GetQholdMasterOP op)
        {
            List<TB_M_PLANT_MASTER> tmpPlant = new List<TB_M_PLANT_MASTER>();
            whereCondition = " Where PK_ID > 0 AND IS_ACTIVE = 1 order by PLANT_NAME ASC";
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
            whereCondition = " Where PK_ID > 0 AND IS_ACTIVE = 1 order by MODEL_NAME ASC";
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
            whereCondition = " Where PK_ID > 0 AND IS_ACTIVE = 1 order by SHIFT_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpShift);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.shiftMaster = tmpShift;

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
            op.suffixMaster = tmpSuffix;

            List<TB_M_BRAND_NAME> tmpBrandName = new List<TB_M_BRAND_NAME>();
            whereCondition = " Where PK_ID > 0 AND IS_ACTIVE = 1 order by BRAND_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpBrandName);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.brandMaster = tmpBrandName;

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

            List<TB_M_MODEL_COLOR> tmpModelColor = new List<TB_M_MODEL_COLOR>();
            whereCondition = " Where PK_ID > 0 AND IS_ACTIVE = 1  order by VEHICLE_COLOR_CODE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpModelColor);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.colorMaster = tmpModelColor;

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

            List<TB_M_LINE_MASTER> tmpLine = new List<TB_M_LINE_MASTER>();
            whereCondition = " Where PK_ID > 0 AND IS_ACTIVE = 1 order by DISPLAY_SEQUENCE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLine);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.lineMaster = tmpLine;

            List<TB_M_KATASHIKI_MASTER> tmpKatashiki = new List<TB_M_KATASHIKI_MASTER>();
            whereCondition = " Where PK_ID > 0 AND IS_ACTIVE = 1 order by KATASHIKI_CD ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpKatashiki);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.katashikiMaster = tmpKatashiki;

            List<TB_M_ENGINE_TYPE> tmpEngine = new List<TB_M_ENGINE_TYPE>();
            whereCondition = " Where PK_ID > 0 AND IS_ACTIVE = 1 order by ENGINE_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpEngine);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.engineMaster = tmpEngine;

            List<TB_M_MANUAL_SFX_MAP> tmpManual = new List<TB_M_MANUAL_SFX_MAP>();
            whereCondition = " Where PK_ID > 0 order by VEHICLE_MANUAL_CODE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpManual);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.manualMaster = tmpManual;

            List<TB_M_MANUAL_SFX_MAP> tmpMan = new List<TB_M_MANUAL_SFX_MAP>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE=1 order by VEHICLE_MANUAL_CODE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpMan);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            foreach (var item in tmpMan)
            {
                item.VEHICLE_MANUAL_CODE = tmpSuffix.FirstOrDefault(x => x.PK_ID == item.PK_ID_SUFFIX).VEHICLE_SUFFIX_CODE + item.VEHICLE_MANUAL_CODE;
            }

            op.tmpMaster = tmpMan.OrderBy(x => x.VEHICLE_MANUAL_CODE).ToList();

            List<TB_M_DEFECT_PRIORITY_MASTER> tmpDefectPriority = new List<TB_M_DEFECT_PRIORITY_MASTER>();
            whereCondition = " Where PK_ID > 0 AND IS_ACTIVE = 1 order by DEFECT_PRIORITY_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectPriority);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.defPriorityMaster = tmpDefectPriority;

            List<TB_M_AREA_MAIN> tmpAreaMan = new List<TB_M_AREA_MAIN>();
            whereCondition = " Where PK_ID > 0 order by AREA_MAIN_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpAreaMan);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.areaMainMaster = tmpAreaMan;

            List<TB_M_ZONE_MASTER> tmpZone = new List<TB_M_ZONE_MASTER>();
            whereCondition = " Where PK_ID > 0 order by ZONE_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpZone);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.zoneMaster = tmpZone;

            List<TB_M_ABNORMAL_CONDITION> tmpAbnormal = new List<TB_M_ABNORMAL_CONDITION>();
            whereCondition = " Where PK_ID > 0 order by ABNORMAL_CONDITION_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpAbnormal);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.abnormalConditionMaster = tmpAbnormal;

            List<TB_M_REASON_QHOLD> tmpreason = new List<TB_M_REASON_QHOLD>();
            whereCondition = "WHERE PK_ID > 0 order by QHOLD_NO ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpreason);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            foreach (var reason in tmpreason)
            {
                if (!string.IsNullOrWhiteSpace(reason.DEFECT_IMAGE))
                {
                    System.IO.FileInfo syncFile = new System.IO.FileInfo(reason.DEFECT_IMAGE);

                    if (syncFile.Exists)
                    {
                        byte[] filebyteArr = System.IO.File.ReadAllBytes(reason.DEFECT_IMAGE);
                        reason.DEFECT_IMAGE = Convert.ToBase64String(filebyteArr);
                    }
                }
            }
            op.reasonQhold = tmpreason;

            List<TB_M_QHOLDLOG_VIN> tmpqholdlogVin = new List<TB_M_QHOLDLOG_VIN>();
            whereCondition = " Where PK_ID > 0 ";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpqholdlogVin);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.qholdlogVin = tmpqholdlogVin;

            List<TB_M_COLOR_MASTER> tmpColor = new List<TB_M_COLOR_MASTER>();
            whereCondition = "where PK_ID > 0 order by COLOR_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpColor);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.originalcolorMaster = tmpColor;

            return rc;
        }
    }
}

