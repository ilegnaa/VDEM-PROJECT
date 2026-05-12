using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SuffixMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.SuffixMaster
{
    public class GetSuffixListBL : BusinessLogicBC
    {
        public GetSuffixListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch suffix master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing suffix master data</returns>
        public int GetSuffixList(ref GetSuffixListIP ip, ref GetSuffixListOP op)
        {
            
            List<TB_M_SUFFIX_MASTER> tmpSuffix = new List<TB_M_SUFFIX_MASTER>();

            if (ip.isActive == "Deactivated")
            {
                ip.isActive = "0";
            }
            if (ip.isActive == "Active")
            {
                ip.isActive = "1";
            }

            whereCondition = "where PK_ID > 0";

            if (ip.suffixPkId != "ALL")
            {
                whereCondition += " and VEHICLE_SUFFIX_CODE = '" + ip.suffixPkId + "'";
            }
            if (ip.katashikiPkId != "ALL")
            {
                whereCondition += " and PK_ID_KATASHIKI = " + ip.katashikiPkId;
            }
            if (ip.plantCode != "ALL")
            {
                whereCondition += " and PK_ID_PLANT = " + ip.plantCode;
            }
            if (ip.modelCode != "ALL")
            {
                whereCondition += " and PK_ID_MODEL = " + ip.modelCode;
            }
            if (ip.engineType != "ALL")
            {
                whereCondition += " and PK_ID_ENGINE_TYPE = " + ip.engineType;
            }
            if (ip.brandName != "ALL")
            {
                whereCondition += " and PK_ID_BRAND_NAME = " + ip.brandName;
            }
            if (ip.transType != "ALL")
            {
                whereCondition += " and PK_ID_TRANSMISSION_TYPE = " + ip.transType;
            }
            if (ip.driveType != "ALL")
            {
                whereCondition += " and PK_ID_DRIVE_TYPE = " + ip.driveType;
            }
            if (ip.handleType != "ALL")
            {
                whereCondition += " and PK_ID_HANDLE_TYPE = " + ip.handleType;
            }
            if (ip.fuelType != "ALL")
            {
                whereCondition += " and PK_ID_FUEL_TYPE = " + ip.fuelType;
            }
            if (ip.gradeType != "ALL")
            {
                whereCondition += " and PK_ID_GRADE_TYPE = " + ip.gradeType;
            }
            if (ip.destination != "ALL")
            {
                whereCondition += " and PK_ID_DESTINATION = " + ip.destination;
            }
            if (ip.emissionType != "ALL")
            {
                whereCondition += " and PK_ID_EMISSION_TYPE = " + ip.emissionType;
            }
            if (ip.seatType != "ALL")
            {
                whereCondition += " and PK_ID_SEAT_TYPE = " + ip.seatType;
            }
            if (ip.isActive != "ALL")
            {
                whereCondition += " and IS_ACTIVE = " + ip.isActive;
            }


            whereCondition += " order by PK_ID_MODEL,VEHICLE_SUFFIX_CODE";


            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSuffix);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.suffixMaster = tmpSuffix;

            return rc;
        }
    }
}
