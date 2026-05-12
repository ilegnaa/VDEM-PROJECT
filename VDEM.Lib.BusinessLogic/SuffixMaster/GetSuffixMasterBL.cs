using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SuffixMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.SuffixMaster
{
    public class GetSuffixMasterBL : BusinessLogicBC
    {
        public GetSuffixMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch master data required
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing company and role master data</returns>
        public int GetSuffixMaster(ref GetSuffixMasterIP ip, ref GetSuffixMasterOP op)
        {
            
            List<TB_M_SUFFIX_MASTER> tmpSuffix = new List<TB_M_SUFFIX_MASTER>();
            whereCondition = " Where PK_ID > 0 AND IS_ACTIVE =1 order by VEHICLE_SUFFIX_CODE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSuffix);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.suffixMaster = tmpSuffix;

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

            List<TB_M_KATASHIKI_MASTER> tmpKatashiki = new List<TB_M_KATASHIKI_MASTER>();
            whereCondition = " Where PK_ID > 0 AND IS_ACTIVE =1 order by KATASHIKI_CD ASC";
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
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by ENGINE_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpEngine);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.engineType = tmpEngine;

            List<TB_M_BRAND_NAME> tmpBrand = new List<TB_M_BRAND_NAME>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by BRAND_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpBrand);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.brandName = tmpBrand;

            List<TB_M_TRANSMISSION_TYPE> tmpTransmission = new List<TB_M_TRANSMISSION_TYPE>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by TRANSMISSION_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpTransmission);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.transmissionType = tmpTransmission;

            List<TB_M_DRIVE_TYPE> tmpDrive = new List<TB_M_DRIVE_TYPE>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by DRIVE_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDrive);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.driveType = tmpDrive;

            List<TB_M_HANDLE_TYPE> tmpHandle = new List<TB_M_HANDLE_TYPE>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by HANDLE_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpHandle);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.handleType = tmpHandle;

            List<TB_M_FUEL_TYPE> tmpFuel = new List<TB_M_FUEL_TYPE>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by FUEL_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpFuel);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.fuelType = tmpFuel;

            List<TB_M_GRADE_TYPE> tmpGrade = new List<TB_M_GRADE_TYPE>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by GRADE_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpGrade);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.gradeType = tmpGrade;

            List<TB_M_DESTINATION> tmpDestination = new List<TB_M_DESTINATION>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by DESTINATION_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDestination);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.destination = tmpDestination;

            List<TB_M_SEAT_MASTER> tmpSeat = new List<TB_M_SEAT_MASTER>();
            whereCondition = " Where PK_ID > 0  AND IS_ACTIVE =1 order by SEAT_NAME ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSeat);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.seatType = tmpSeat;

            List<TB_M_EMISSION_TYPE> tmpEmission = new List<TB_M_EMISSION_TYPE>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by EMISSION_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpEmission);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.emissionType = tmpEmission;

            return rc;

        }
    }
}
