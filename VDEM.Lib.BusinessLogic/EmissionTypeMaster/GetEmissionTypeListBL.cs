using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.EmissionTypeMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.EmissionTypeMaster
{
    public class GetEmissionTypeListBL : BusinessLogicBC
    {
        public GetEmissionTypeListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Emission Type master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Emission Type master data</returns>
        public int GetEmissionTypeList(ref GetEmissionTypeListIP ip, ref GetEmissionTypeListOP op)
        {
            
            List<TB_M_EMISSION_TYPE> tmpEmissionType = new List<TB_M_EMISSION_TYPE>();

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

            whereCondition += " order by EMISSION_NAME ASC";

            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpEmissionType);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.EmissionTypeMaster = tmpEmissionType;

            return rc;
        }
    }
}
