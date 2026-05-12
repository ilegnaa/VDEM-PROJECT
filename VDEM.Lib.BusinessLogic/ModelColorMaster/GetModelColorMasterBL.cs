using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ModelColorMaster;
using System.Collections.Generic;
using System.Data;

namespace VDEM.Lib.BusinessLogic.ModelColorMaster
{
    public class GetModelColorMasterBL : BusinessLogicBC
    {
        public GetModelColorMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch model color master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing model color master data</returns>
        public int GetModelColorMaster(ref GetModelColorMasterIP ip, ref GetModelColorMasterOP op)
        {

            List<TB_M_MODEL_COLOR> tmpModelColor = new List<TB_M_MODEL_COLOR>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by VEHICLE_COLOR_CODE ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpModelColor);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.modelColorMaster = tmpModelColor;

            List<TB_M_COLOR_MASTER> tmpCodes = new List<TB_M_COLOR_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by COLOR_CODE ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCodes);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.colorCodes = tmpCodes;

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

            DataTable tmpModelClr = new DataTable();
            string SqlQuery = @"SELECT  MC.VEHICLE_COLOR_CODE, SM.VEHICLE_SUFFIX_CODE ,KM.KATASHIKI_CD,SM.PK_ID_PLANT FROM TB_M_MODEL_COLOR MC
                             left join  TB_M_SUFFIX_MASTER SM on SM.PK_ID = MC.PK_ID_SUFFIX
                             left join  TB_M_KATASHIKI_MASTER KM on KM.PK_ID = MC.PK_ID_KATASHIKI
                             WHERE MC.IS_ACTIVE=1 order by SM.VEHICLE_SUFFIX_CODE, MC.VEHICLE_COLOR_CODE";
            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpModelClr);
            if (rc < 0)
            {

                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<ColorCode> colorCodeList = new List<ColorCode>();

            if (tmpModelClr.Rows != null && tmpModelClr.Rows.Count > 0)
            {
                foreach (DataRow row in tmpModelClr.Rows)
                {
                    ColorCode tmp = new ColorCode();
                    tmp.vehSuffixCode = row["VEHICLE_SUFFIX_CODE"].ToString();
                    tmp.vehColorCode = row["VEHICLE_COLOR_CODE"].ToString();
                    tmp.VehkatashikiCode = row["KATASHIKI_CD"].ToString();
                    tmp.PK_ID_PLANT = row["PK_ID_PLANT"].ToString();
                    colorCodeList.Add(tmp);
                }
            }

            op.colorList = colorCodeList;

            return rc;
        }
    }
}