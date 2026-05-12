using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.VehicleDefectList;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Microsoft.Extensions.Configuration;

namespace VDEM.Lib.BusinessLogic.VehicleDefectList
{
    public class GetVehicleDefectListMasterBL : BusinessLogicBC
    {
        public GetVehicleDefectListMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch master data for defects list
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing master data for defects list</returns>
        public int GetVehicleDefectListMaster(ref GetVehicleDefectListMasterIP ip, ref GetVehicleDefectListMasterOP op)
        {
            List<TB_M_DIVISION_MASTER> tmpdiv = new List<TB_M_DIVISION_MASTER>();
            whereCondition = "Where PK_ID>0 AND IS_ACTIVE=1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpdiv);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.divisionMaster = tmpdiv;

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

            List<TB_M_SHIFT_TIMING_MASTER> tmpShifttiming = new List<TB_M_SHIFT_TIMING_MASTER>();
            whereCondition = " Where PK_ID > 0 AND IS_ACTIVE = 1 order by SHIFT_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpShifttiming);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.shifttimingMaster = tmpShifttiming;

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

            List<TB_M_ZONE_MASTER> tmpZone = new List<TB_M_ZONE_MASTER>();
            whereCondition = " Where PK_ID > 0 AND IS_ACTIVE = 1 order by ZONE_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpZone);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.zoneMaster = tmpZone;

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

            List<TB_M_AREA_MAIN> tmpAreaMain = new List<TB_M_AREA_MAIN>();
            whereCondition = " Where PK_ID > 0 AND IS_ACTIVE = 1 order by AREA_MAIN_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpAreaMain);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.areaMainMaster = tmpAreaMain;

            List<TB_M_AREA_MASTER> tmpArea = new List<TB_M_AREA_MASTER>();
            whereCondition = " Where PK_ID > 0 AND IS_ACTIVE = 1 AND PK_ID_DIVISION="+ ip.DivisionId+" order by AREA_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpArea);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.areaMaster = tmpArea;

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
            whereCondition = " Where PK_ID > 0 AND IS_ACTIVE = 1 order by DISPLAY_SEQUENCE ASC";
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
            whereCondition = " Where PK_ID > 0 AND IS_ACTIVE = 1 AND PK_ID_DIVISION="+ip.DivisionId+" order by DISPLAY_SEQUENCE ASC";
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

            List<TB_M_PROCESS_MASTER> tmpProcess = new List<TB_M_PROCESS_MASTER>();
            whereCondition = " Where PK_ID > 0 AND IS_ACTIVE = 1 AND PK_ID_DIVISION="+ip.DivisionId+" order by PROCESS_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpProcess);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.processMaster = tmpProcess;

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
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by VEHICLE_MANUAL_CODE ASC";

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
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by VEHICLE_MANUAL_CODE ASC";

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

            op.tmpMaster = tmpMan.OrderBy(x=>x.VEHICLE_MANUAL_CODE).ToList();

            DataTable tmpDefectsForLine = new DataTable();
            string SqlQuery = @"select INC.PK_ID, AM.AREA_MAIN_NAME,
                                INC.MANUFACTURING_LINE,INC.MANUFACTURING_PROCESS ,INC.VEHICLE_INSPECTION_CHECK_ITEM
                                from TB_M_INSP_CHECKITEM INC
                                left join TB_M_AREA_MAIN AM on INC.PK_ID_AREA_MAIN = AM.PK_ID
                                where INC.PK_ID_DIVISION="+ip.DivisionId;
            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpDefectsForLine);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpDefectsForLine.Rows != null && tmpDefectsForLine.Rows.Count > 0)
            {
                foreach (DataRow row in tmpDefectsForLine.Rows)
                {
                    CheckItem_Master tmp = new CheckItem_Master();
                    tmp.PkID = row["PK_ID"].ToString();
                    tmp.vehAreaMain = row["AREA_MAIN_NAME"].ToString();
                    tmp.inspCheckItem = row["VEHICLE_INSPECTION_CHECK_ITEM"].ToString();
                    tmp.mfgLine = row["MANUFACTURING_LINE"].ToString();
                    tmp.mfgProcess = row["MANUFACTURING_PROCESS"].ToString();
                    op.CheckItem.Add(tmp);
                }
            }

            DataTable tmpDefectsForLineSpec = new DataTable();
            SqlQuery = @"select INC.PK_ID, AM.AREA_MAIN_NAME,
                        INC.MANUFACTURING_LINE,INC.MANUFACTURING_PROCESS ,INC.SPEC_CHECK_ITEM_NAME
                        from TB_M_SPEC_CHECKLIST_MASTER INC
                        left join TB_M_AREA_MAIN AM on INC.PK_ID_AREA_MAIN = AM.PK_ID
                        where INC.PK_ID_DIVISION=" + ip.DivisionId;
            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpDefectsForLineSpec);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpDefectsForLineSpec.Rows != null && tmpDefectsForLineSpec.Rows.Count > 0)
            {
                foreach (DataRow row in tmpDefectsForLineSpec.Rows)
                {
                    SpecItem_Master tmps = new SpecItem_Master();
                    tmps.PkID = row["PK_ID"].ToString();
                    tmps.vehAreaMain = row["AREA_MAIN_NAME"].ToString();
                    tmps.specItem = row["SPEC_CHECK_ITEM_NAME"].ToString();
                    tmps.mfgLine = row["MANUFACTURING_LINE"].ToString();
                    tmps.mfgProcess = row["MANUFACTURING_PROCESS"].ToString();
                    op.SpecItem.Add(tmps);
                }
            }

            List<TB_M_LINE_MASTER> tmpLineAllShop = new List<TB_M_LINE_MASTER>();
            whereCondition = " Where PK_ID > 0 AND IS_ACTIVE = 1 order by DISPLAY_SEQUENCE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLineAllShop);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.lineMasterAllShop = tmpLineAllShop;
            return rc;
        }
    }
}
