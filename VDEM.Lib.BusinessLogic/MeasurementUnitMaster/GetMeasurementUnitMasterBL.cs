using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.MeasurementUnitMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.MeasurementUnitMaster
{
    public class GetMeasurementUnitMasterBL : BusinessLogicBC
    {
        public GetMeasurementUnitMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch area master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing area master data</returns>
        public int GetMeasurementUnitMaster(ref GetMeasurementUnitMasterIP ip, ref GetMeasurementUnitMasterOP op)
        {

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


            List<TB_M_UOM_MASTER> tmpUomMaster = new List<TB_M_UOM_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by UOM_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpUomMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.measurementUnitMaster = tmpUomMaster;

            return rc;
        }
    }
}
