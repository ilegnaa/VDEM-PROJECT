using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SpecCheckItemMappingMaster;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using VDEM.Lib.Interface.CheckItemMappingMaster;
using System;

namespace VDEM.Lib.BusinessLogic.SpecCheckItemMappingMaster
{
    public class GetSpecCheckItemMappingMasterBL : BusinessLogicBC
    {
        public GetSpecCheckItemMappingMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch master data for Spec CheckItem Mapping
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing master data for Spec CheckItem Mapping</returns>
        public int GetSpecCheckItemMappingMaster(ref GetSpecCheckItemMappingMasterIP ip, ref GetSpecCheckItemMappingMasterOP op)
        {
            List<Modifiedbydata> tmpModifiedvalues = new List<Modifiedbydata>();
            List<TB_M_MODEL_COLOR> tmpModelColor = new List<TB_M_MODEL_COLOR>();
            whereCondition = " Where PK_ID > 0  order by VEHICLE_COLOR_CODE ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpModelColor);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.modelColorMaster = tmpModelColor;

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

            List<TB_M_DIVISION_MASTER> tmpDivision = new List<TB_M_DIVISION_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by DIVISION_NAME ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDivision);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.divisionMaster = tmpDivision;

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

            DataTable tmpData = new DataTable();
            string SqlQuery = @"SELECT KM.PK_ID,KM.PK_ID_PLANT,KM.PK_ID_MODEL,KM.PK_ID_KATASHIKI,KM.IS_ACTIVE,ET.ENGINE_NAME,BN.BRAND_NAME, SMT.SEAT_NAME,
                        TT.TRANSMISSION_NAME,HT.HANDLE_NAME,FT.FUEL_NAME,GT.GRADE_NAME,DS.DESTINATION_NAME,EMT.EMISSION_NAME,DT.DRIVE_NAME, KM.VEHICLE_SUFFIX_CODE
                        FROM TB_M_SUFFIX_MASTER KM
                        LEFT JOIN TB_M_ENGINE_TYPE ET ON ET.PK_ID = KM.PK_ID_ENGINE_TYPE
                        LEFT JOIN TB_M_BRAND_NAME BN ON BN.PK_ID = KM.PK_ID_BRAND_NAME
                        LEFT JOIN TB_M_TRANSMISSION_TYPE TT ON TT.PK_ID = KM.PK_ID_TRANSMISSION_TYPE
                        LEFT JOIN TB_M_HANDLE_TYPE HT ON HT.PK_ID = KM.PK_ID_HANDLE_TYPE
                        LEFT JOIN TB_M_FUEL_TYPE FT ON FT.PK_ID = KM.PK_ID_FUEL_TYPE
                        LEFT JOIN TB_M_GRADE_TYPE GT ON GT.PK_ID = KM.PK_ID_GRADE_TYPE
                        LEFT JOIN TB_M_DESTINATION DS ON DS.PK_ID = KM.PK_ID_DESTINATION
                        LEFT JOIN TB_M_EMISSION_TYPE EMT ON EMT.PK_ID = KM.PK_ID_EMISSION_TYPE
                        LEFT JOIN TB_M_SEAT_MASTER SMT ON SMT.PK_ID = KM.PK_ID_SEAT_TYPE
                        LEFT JOIN TB_M_DRIVE_TYPE DT ON DT.PK_ID = KM.PK_ID_DRIVE_TYPE where KM.IS_ACTIVE = 1";
            log.Info("whereCondition :  " + SqlQuery);
            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpData);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpData.Rows != null && tmpData.Rows.Count > 0)
            {
                foreach (DataRow row in tmpData.Rows)
                {
                    SUFFIX_MASTER_NEW_DATA tmpkt = new SUFFIX_MASTER_NEW_DATA();
                    tmpkt.PK_ID = (decimal)row["PK_ID"];
                    tmpkt.PK_ID_PLANT = (decimal)row["PK_ID_PLANT"];
                    tmpkt.PK_ID_MODEL = (decimal)row["PK_ID_MODEL"];
                    tmpkt.PK_ID_KATASHIKI = (decimal)row["PK_ID_KATASHIKI"];
                    tmpkt.IS_ACTIVE = (bool)row["IS_ACTIVE"];
                    tmpkt.VEHICLE_SUFFIX_CODE = row["VEHICLE_SUFFIX_CODE"].ToString();
                    tmpkt.ENGINE_TYPE = row["ENGINE_NAME"].ToString();
                    tmpkt.TRANSMISSION_TYPE = row["TRANSMISSION_NAME"].ToString();
                    tmpkt.DRIVE_TYPE = row["DRIVE_NAME"].ToString();
                    tmpkt.HANDLE_TYPE = row["HANDLE_NAME"].ToString();
                    tmpkt.BRAND_NAME = row["BRAND_NAME"].ToString();
                    tmpkt.FUEL_NAME = row["FUEL_NAME"].ToString();
                    tmpkt.GRADE_NAME = row["GRADE_NAME"].ToString();
                    tmpkt.DESTINATION_NAME = row["DESTINATION_NAME"].ToString();
                    tmpkt.SEAT_NAME = row["SEAT_NAME"].ToString();
                    tmpkt.EMISSION_NAME = row["EMISSION_NAME"].ToString();
                    op.suffixMasterData.Add(tmpkt);
                }
            }

            List<TB_M_KATASHIKI_MASTER> tmpKatashiki = new List<TB_M_KATASHIKI_MASTER>();
            whereCondition = " Where PK_ID > 0  and IS_ACTIVE = 1 order by KATASHIKI_CD ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpKatashiki);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.katashikiMaster = tmpKatashiki;

            List<TB_M_SUFFIX_MASTER> tmpSuffix = new List<TB_M_SUFFIX_MASTER>();
            whereCondition = " Where PK_ID > 0 order by VEHICLE_SUFFIX_CODE ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSuffix);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.suffixMaster = tmpSuffix;

            List<TB_M_LINE_MASTER> tmpLine = new List<TB_M_LINE_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by DISPLAY_SEQUENCE ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLine);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.lineMaster = tmpLine;

            List<TB_M_PROCESS_MASTER> tmpProcess = new List<TB_M_PROCESS_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 and PROCESS_CATEGORY = 'Inspection Process' order by PROCESS_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpProcess);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.processMaster = tmpProcess;

            List<TB_M_SPEC_CHECKLIST_MASTER> tmpSpecChekItem = new List<TB_M_SPEC_CHECKLIST_MASTER>();
            whereCondition = " Where PK_ID > 0  order by SPEC_CHECK_ITEM_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecChekItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.specCheckItemMaster = tmpSpecChekItem;

            List<TB_M_SPEC_CONDITION> tmpSpecCondition = new List<TB_M_SPEC_CONDITION>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by SPEC_CONDITION ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecCondition);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.specConMaster = tmpSpecCondition;

            List<TB_M_SPEC_ELEMENT_MASTER> tmpSpec = new List<TB_M_SPEC_ELEMENT_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by SPEC_ELEMENT_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpec);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.specElementMaster = tmpSpec;

            List<TB_M_MANUAL_SFX_MAP> tmpManual = new List<TB_M_MANUAL_SFX_MAP>();
            whereCondition = " Where PK_ID > 0  order by VEHICLE_MANUAL_CODE ASC";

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
            whereCondition = " Where PK_ID > 0  order by VEHICLE_MANUAL_CODE ASC";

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

            if (ip.isSchedule)
            {
                DataTable Omodifieddata = new DataTable();
                string strQuerynew = @"
                SELECT DISTINCT 
                    sfx.PK_ID_MODEL,
                    PM.PK_ID,
                    CASE 
                        WHEN sfx.END_SCHEDULE_PK_ID = " + ip.PK_ID_SCHEDULE + @" THEN sfx.UPDATE_BY
                        WHEN sfx.START_SCHEDULE_PK_ID = " + ip.PK_ID_SCHEDULE + @" THEN sfx.CREATED_BY
                        ELSE NULL
                    END AS MODIFIED_BY
                FROM TB_M_SPEC_CHECKLIST_MAPPING sfx
                JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = sfx.PK_ID_PROCESS
                WHERE sfx.START_SCHEDULE_PK_ID = " + ip.PK_ID_SCHEDULE + @" 
                   OR sfx.END_SCHEDULE_PK_ID = " + ip.PK_ID_SCHEDULE;
                rc = dbc.ExecuteSql(ref errorMessage, strQuerynew, ref Omodifieddata);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnValue = rc;
                    op.returnMessage = errorMessage;
                    return rc;
                }
                if (Omodifieddata.Rows.Count > 0)
                {
                    foreach (DataRow row in Omodifieddata.Rows)
                    {
                        Modifiedbydata data = new Modifiedbydata();
                        data.PK_ID_MODEL = Convert.ToDecimal(row["PK_ID_MODEL"]);
                        data.PK_ID_PROCESS = Convert.ToDecimal(row["PK_ID"]);
                        data.MODIFIED_BY = row["MODIFIED_BY"].ToString();
                        tmpModifiedvalues.Add(data);
                    }
                    op.IsScheduleModified = true;
                }
                op.Modifedbydata = tmpModifiedvalues;
            }

            return rc;
        }
    }
}
