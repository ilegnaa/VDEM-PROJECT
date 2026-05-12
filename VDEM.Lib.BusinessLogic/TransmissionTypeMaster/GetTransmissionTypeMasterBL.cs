using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.TransmissionTypeMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.TransmissionTypeMaster
{
    public class GetTransmissionTypeMasterBL : BusinessLogicBC
    {
        public GetTransmissionTypeMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Transmission Type master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Transmission Type master data</returns>
        public int GetTransmissionTypeMaster(ref GetTransmissionTypeMasterIP ip, ref GetTransmissionTypeMasterOP op)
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

            List<TB_M_TRANSMISSION_TYPE> tmpTransmissionType = new List<TB_M_TRANSMISSION_TYPE>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by TRANSMISSION_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpTransmissionType);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.TransmissionTypeMaster = tmpTransmissionType;

            return rc;
        }
    }
}
