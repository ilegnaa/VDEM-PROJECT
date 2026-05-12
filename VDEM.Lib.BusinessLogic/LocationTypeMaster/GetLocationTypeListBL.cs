using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.LocationTypeMaster;
using System.Collections.Generic;
using VDEM.Lib.Interface.LocationTypeMaster;

namespace VDEM.Lib.BusinessLogic.LocationTypeMaster
{
    public class GetLocationTypeListBL : BusinessLogicBC
    {
        public GetLocationTypeListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Engine Type master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Engine Type master data</returns>
        public int GetLocationTypeList(ref GetLocationTypeListIP ip, ref GetLocationTypeListOP op)
        {

            List<TB_M_LOCATION_TYPE> tmpLocationType = new List<TB_M_LOCATION_TYPE>();

            if (ip.isActive == "Deactivated")
            {
                ip.isActive = "0";
            }
            if (ip.isActive == "Active")
            {
                ip.isActive = "1";
            }

            whereCondition = "where PK_ID > 0 and PK_ID_PLANT = " + ip.plantName;

            if (ip.isActive != "ALL")
            {
                whereCondition += " and IS_ACTIVE = " + ip.isActive;
            }

            whereCondition += " order by LOCATION_NAME ASC";


            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLocationType);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.locationTypeMaster = tmpLocationType;

            return rc;
        }
    }
}
