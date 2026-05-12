using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ZoneMaster;

namespace VDEM.Lib.BusinessLogic.ZoneMaster
{
    public class GetZoneDetailBL : BusinessLogicBC
    {
        public GetZoneDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific zone.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing zone data</returns>
        public int GetZoneDetail(ref GetZoneDetailIP ip, ref GetZoneDetailOP op)
        {
            
            TB_M_ZONE_MASTER tmpZone = new TB_M_ZONE_MASTER();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpZone);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.zoneMaster = tmpZone;
            return rc;
        }

        public int GetTransactionCode(ref GetZoneDetailIP ip, ref GetZoneDetailOP op)
        {
            TB_M_APP_SETTINGS tmpApp = new TB_M_APP_SETTINGS();
            whereCondition = "Where PK_ID = 1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpApp);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.appMaster = tmpApp;
            return rc;
        }
    }
}
