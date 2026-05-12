using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.MeasurementUnitMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.MeasurementUnitMaster
{
    public class GetMeasurementUnitListBL : BusinessLogicBC
    {
        public GetMeasurementUnitListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch area master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing area master data</returns>
        public int GetMeasurementUnitList(ref GetMeasurementUnitListIP ip, ref GetMeasurementUnitListOP op)
        {
            
            List<TB_M_UOM_MASTER> tmpUomMaster = new List<TB_M_UOM_MASTER>();

            if (ip.isActive == "Deactivated")
            {
                ip.isActive = "0";
            }
            if (ip.isActive == "Active")
            {
                ip.isActive = "1";
            }

            

            whereCondition = "where PK_ID > 0";

            if (ip.plantName != "ALL")
            {
                whereCondition += " and PK_ID_PLANT = " + ip.plantName;
            }

        

            if (ip.isActive != "ALL")
            {
                whereCondition += " and IS_ACTIVE = " + ip.isActive;
            }

            whereCondition += " order by UOM_NAME ASC";
            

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
