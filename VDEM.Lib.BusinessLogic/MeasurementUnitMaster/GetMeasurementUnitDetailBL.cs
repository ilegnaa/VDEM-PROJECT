using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.MeasurementUnitMaster;

namespace VDEM.Lib.BusinessLogic.MeasurementUnitMaster
{
    public class GetMeasurementUnitDetailBL : BusinessLogicBC
    {
        public GetMeasurementUnitDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific area.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing area data</returns>
        public int GetMeasurementUnitDetail(ref GetMeasurementUnitDetailIP ip, ref GetMeasurementUnitDetailOP op)
        {
            
            TB_M_UOM_MASTER tmpUomMaster = new TB_M_UOM_MASTER();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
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
