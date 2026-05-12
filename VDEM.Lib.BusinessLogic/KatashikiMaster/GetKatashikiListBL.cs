using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.KatashikiMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.PlantMaster
{
    public class GetKatashikiListBL : BusinessLogicBC
    {
        public GetKatashikiListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch katashiki master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing katashiki master data</returns>
        public int GetKatashikiList(ref GetKatashikiListIP ip, ref GetKatashikiListOP op)
        {
            
            List<TB_M_KATASHIKI_MASTER> tmpKatashiki = new List<TB_M_KATASHIKI_MASTER>();

            if (ip.isActive == "Deactivated")
            {
                ip.isActive = "0";
            }
            if (ip.isActive == "Active")
            {
                ip.isActive = "1";
            }

            whereCondition = "where PK_ID > 0";

            if (ip.katashikiCode != "ALL")
            {
                whereCondition += " and PK_ID = " + ip.katashikiCode;
            }
            if (ip.plantCode != "ALL")
            {
                whereCondition += " and PK_ID_PLANT = " + ip.plantCode;
            }
            if (ip.modelCode != "ALL")
            {
                whereCondition += " and PK_ID_MODEL = " + ip.modelCode;
            }
            //if (ip.engineType != "ALL")
            //{
            //    whereCondition += " and PK_ID_ENGINE_TYPE = " + ip.engineType;
            //}
            //if (ip.brandName != "ALL")
            //{
            //    whereCondition += " and PK_ID_BRAND_NAME = " + ip.brandName;
            //}
            //if (ip.transmissionType != "ALL")
            //{
            //    whereCondition += " and PK_ID_TRANSMISSION_TYPE = " + ip.transmissionType;
            //}
            //if (ip.driveType != "ALL")
            //{
            //    whereCondition += " and PK_ID_DRIVE_TYPE = " + ip.driveType;
            //}
            //if (ip.handleType != "ALL")
            //{
            //    whereCondition += " and PK_ID_HANDLE_TYPE = " + ip.handleType;
            //}
            //if (ip.fuelType != "ALL")
            //{
            //    whereCondition += " and PK_ID_FUEL_TYPE = " + ip.fuelType;
            //}
            //if (ip.gradeType != "ALL")
            //{
            //    whereCondition += " and PK_ID_GRADE_TYPE = " + ip.gradeType;
            //}
            //if (ip.destination != "ALL")
            //{
            //    whereCondition += " and PK_ID_DESTINATION = " + ip.destination;
            //}
            //if (ip.emissionType != "ALL")
            //{
            //    whereCondition += " and PK_ID_EMISSION_TYPE = " + ip.emissionType;
            //}
            if (ip.isActive != "ALL")
            {
                whereCondition += " and IS_ACTIVE = " + ip.isActive;
            }
            

            whereCondition += " order by KATASHIKI_CD ASC";

            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpKatashiki);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.katashikiMaster = tmpKatashiki;

            return rc;
        }
    }
}
