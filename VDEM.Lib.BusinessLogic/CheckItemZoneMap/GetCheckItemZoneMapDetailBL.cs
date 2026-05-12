using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.CheckItemZoneMap;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.CheckItemZoneMap
{
    public class GetCheckItemZoneMapDetailBL : BusinessLogicBC
    {
        public GetCheckItemZoneMapDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of CheckItemZoneMapDetail.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing CheckItemZoneMapDetail data</returns>
        public int GetCheckItemZoneMapDetail(ref GetCheckItemZoneMapDetailIP ip, ref GetCheckItemZoneMapDetailOP op)
        {
            List<TB_M_INSP_CHECKITEM_PHOTOGRID> tmCheckItemZone = new List<TB_M_INSP_CHECKITEM_PHOTOGRID>();
            whereCondition = " Where PK_ID_CHECKITEM = '" + ip.pkId + "' and IS_ACTIVE = 1 order by ROW_SEQUENCE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmCheckItemZone);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.checkItemZones = tmCheckItemZone;
            return rc;
        }
    }
}
