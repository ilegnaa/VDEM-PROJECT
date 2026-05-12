using System;
using VDEM.Lib.Database;
using System.Collections.Generic;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.CheckItemZoneMap;
using System.Linq;

namespace VDEM.Lib.BusinessLogic.CheckItemZoneMap
{
    public class PutCheckItemZoneMapNewBL : BusinessLogicBC
    {
        public PutCheckItemZoneMapNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Save check
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Check Item zone data</returns>
        public int PutCheckItemZoneMapNew(ref PutCheckItemZoneMapNewIP ip, ref PutCheckItemZoneMapNewOP op)
        {
            List<TB_M_INSP_CHECKITEM_PHOTOGRID> tmpmap = new List<TB_M_INSP_CHECKITEM_PHOTOGRID>();
            whereCondition = "WHERE PK_ID_CHECKITEM = '" + ip.checkItemZone[0].PK_ID_CHECKITEM.ToString() + "' and IS_ACTIVE = 1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpmap);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            foreach (var item in tmpmap) 
            {
                item.IS_ACTIVE = false;
            }

            rc = dbc.Save(ref errorMessage, ref tmpmap);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<TB_M_INSP_CHECKITEM_PHOTOGRID> tmpAddList = new List<TB_M_INSP_CHECKITEM_PHOTOGRID>();
            tmpAddList = ip.checkItemZone;

            for (int j = 0; j < tmpAddList.Count; j++)
            {
                tmpAddList[j].CREATED_DATE = DateTime.Now;
                tmpAddList[j].IS_ACTIVE = true;
                tmpAddList[j].UPDATE_DATE = DateTime.Now;
            }
            rc = dbc.Save(ref errorMessage, ref tmpAddList);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            return rc;
        }
    }
}
