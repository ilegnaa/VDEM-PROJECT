using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using System.Collections.Generic;
using VDEM.Lib.Interface.SpecCheckItemFamily;
using System;

namespace VDEM.Lib.BusinessLogic.SpecCheckItemFamily
{
    public class DeleteSpecCheckItemFamilyBL : BusinessLogicBC
    {
        public DeleteSpecCheckItemFamilyBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch SpecCheckItem Family data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing SpecCheckItem Family data</returns>
        public int DeleteSpecCheckItemFamily(ref DeleteSpecCheckItemFamilyIP ip, ref DeleteSpecCheckItemFamilyOP op)
        {
            List<TB_M_SPECITEM_FAMILY> tmpmap = new List<TB_M_SPECITEM_FAMILY>();
            whereCondition = "WHERE PK_ID = " + ip.pkid;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpmap);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<TB_M_SPECITEM_FAMILY> tmpfamily = new List<TB_M_SPECITEM_FAMILY>();
            whereCondition = "WHERE FAMILY_NAME = '" + tmpmap[0].FAMILY_NAME + "' and IS_ACTIVE = 1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpfamily);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            foreach (var item in tmpfamily)
            {
                item.IS_ACTIVE = false;
                item.UPDATE_BY = ip.userId;
                item.UPDATE_DATE = DateTime.Now;
            }

            rc = dbc.Save(ref errorMessage, ref tmpfamily);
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

