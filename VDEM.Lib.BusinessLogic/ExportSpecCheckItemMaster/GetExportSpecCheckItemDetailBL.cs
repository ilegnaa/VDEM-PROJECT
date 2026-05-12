using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ExportSpecCheckItemMaster;
using System.IO;
using System;
using System.Collections.Generic;
using System.Data;

namespace VDEM.Lib.BusinessLogic.ExportSpecCheckItemMaster
{
    public class ExportGetSpecCheckItemDetailBL : BusinessLogicBC
    {
        public ExportGetSpecCheckItemDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific Spec CheckItem.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Spec CheckItem data</returns>
        public int ExportGetSpecCheckItemDetail(ref GetExportSpecCheckItemDetailIP ip, ref GetExportSpecCheckItemDetailOP op)
        {
            
            TB_M_SPEC_CHECKLIST_MASTER tmpSpecCheckItem = new TB_M_SPEC_CHECKLIST_MASTER();
            whereCondition = " Where PK_ID = " + ip.pkId;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecCheckItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            TB_M_SPEC_CHECKLIST_MAPPING tmpSpecItem = new TB_M_SPEC_CHECKLIST_MAPPING();
            whereCondition = " Where PK_ID_SPEC_CHECK_ITEM = " + tmpSpecCheckItem.PK_ID + " and IS_ACTIVE = 1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpSpecItem.PK_ID == 0)
            {
                op.isMapped = false;
            }

            op.specCheckItemMaster = tmpSpecCheckItem;
            return rc;
        }


    }
}
