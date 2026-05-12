using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.VehicleManualMaster;
using System.Collections.Generic;
using System.Data;

namespace VDEM.Lib.BusinessLogic.VehicleManualMaster
{
    public class GetVehicleManualMasterBL : BusinessLogicBC
    {
        public GetVehicleManualMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Vehicle Manual data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Vehicle Manual data</returns>
        public int GetVehicleManualMaster(ref GetVehicleManualMasterIP ip, ref GetVehicleManualMasterOP op)
        {
            List<TB_M_MANUAL_SFX_MAP> tmpVehicleManual = new List<TB_M_MANUAL_SFX_MAP>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by VEHICLE_MANUAL_CODE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicleManual);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.vehManualMaster = tmpVehicleManual;

            List<TB_M_MANUAL_MASTER> tmpCodes = new List<TB_M_MANUAL_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by MANUAL_CODE ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCodes);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.manualCodes = tmpCodes;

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

            DataTable tmpVehManual = new DataTable();
            string SqlQuery = @"SELECT  MC.VEHICLE_MANUAL_CODE, SM.VEHICLE_SUFFIX_CODE ,KM.KATASHIKI_CD,SM.PK_ID_PLANT FROM TB_M_MANUAL_SFX_MAP MC
                             left join  TB_M_SUFFIX_MASTER SM on SM.PK_ID = MC.PK_ID_SUFFIX
                             left join  TB_M_KATASHIKI_MASTER KM on KM.PK_ID = MC.PK_ID_KATASHIKI where MC.IS_ACTIVE = 1 and KM.IS_ACTIVE = 1 AND SM.IS_ACTIVE = 1
                             order by SM.VEHICLE_SUFFIX_CODE";
            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpVehManual);
            if (rc < 0)
            {
                
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<ManualCode> VehManualList = new List<ManualCode>();

            if (tmpVehManual.Rows != null && tmpVehManual.Rows.Count > 0)
            {
                foreach (DataRow row in tmpVehManual.Rows)
                {
                    ManualCode tmp = new ManualCode();
                    tmp.vehSuffixCode = row["VEHICLE_SUFFIX_CODE"].ToString();
                    tmp.vehManualCode = row["VEHICLE_MANUAL_CODE"].ToString();
                    tmp.VehkatashikiCode = row["KATASHIKI_CD"].ToString();
                    tmp.PK_ID_PLANT = row["PK_ID_PLANT"].ToString();
                    VehManualList.Add(tmp);
                }
            }

            op.manualList = VehManualList;

            return rc;
        }
    }
}
