using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using System.Collections.Generic;
using VDEM.Lib.Interface.SpecCheckItemFamily;
using System;

namespace VDEM.Lib.BusinessLogic.SpecCheckItemFamily
{
    public class PutSpecCheckItemFamilyEditBL : BusinessLogicBC
    {
        public PutSpecCheckItemFamilyEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch SpecCheckItem Family data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing SpecCheckItem Family data</returns>
        public int PutSpecCheckItemFamilyEdit(ref PutSpecCheckItemFamilyEditIP ip, ref PutSpecCheckItemFamilyEditOP op)
        {
            List<TB_M_SPECITEM_FAMILY> specItemDelete = new List<TB_M_SPECITEM_FAMILY>();
            for (int i = 0; i < ip.specItemDelete.Count; i++)
            {
                ip.specItemDelete[i].UPDATE_DATE = DateTime.Now;
                ip.specItemDelete[i].IS_ACTIVE = false;
            }
            specItemDelete = ip.specItemDelete;
            rc = dbc.Save(ref errorMessage, ref specItemDelete);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<TB_M_SPECITEM_FAMILY> specItem = new List<TB_M_SPECITEM_FAMILY>();
            for (int i = 0; i < ip.specItemFamily.Count; i++)
            {
                ip.specItemFamily[i].CREATED_DATE = DateTime.Now;
                ip.specItemFamily[i].UPDATE_DATE = DateTime.Now;
                ip.specItemFamily[i].IS_ACTIVE = true;
            }
            specItem = ip.specItemFamily;
            rc = dbc.Save(ref errorMessage, ref specItem);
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
