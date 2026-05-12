using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.AreaMainMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.AreaMainMaster
{
    public class GetAreaMainListBL : BusinessLogicBC
    {
        public GetAreaMainListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Area Main master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Area Main master data</returns>
        public int GetAreaMainList(ref GetAreaMainListIP ip, ref GetAreaMainListOP op)
        {
            
            List<TB_M_AREA_MAIN> tmpAreaMain = new List<TB_M_AREA_MAIN>();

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

            /*if (ip.division != "ALL")
            {
                whereCondition += " and PK_ID_DIVISION = " + ip.division;
            }*/

            if (ip.isActive != "ALL")
            {
                whereCondition += " and IS_ACTIVE = " + ip.isActive;
            }

            whereCondition += " order by AREA_MAIN_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpAreaMain);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.areaMainMaster = tmpAreaMain;

            return rc;
        }
    }
}
