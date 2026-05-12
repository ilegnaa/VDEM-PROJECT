using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SpecCheckItemMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.SpecCheckItemMaster
{
    public class PutSpecCheckItemNewBL : BusinessLogicBC
    {
        public PutSpecCheckItemNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new SpecCheckItem master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutSpecCheckItemNew(ref PutSpecCheckItemNewIP ip, ref PutSpecCheckItemNewOP op)
        {
            
            if (ip.specCheckItemMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.specCheckItemMaster.PK_ID.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_M_SPEC_CHECKLIST_MASTER> tmp = new List<TB_M_SPEC_CHECKLIST_MASTER>();
            whereCondition = " Where SPEC_CHECK_ITEM_NAME = '" + ip.specCheckItemMaster.SPEC_CHECK_ITEM_NAME.Replace("'", "''") + "'and PK_ID_MODEL_CODE = " + ip.specCheckItemMaster.PK_ID_MODEL_CODE + " and PK_ID_DIVISION = " + ip.specCheckItemMaster.PK_ID_DIVISION;

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmp);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmp.Count > 0)
            {
                op.returnValue = -5;
                op.returnMessage = "Duplicate Entry";
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_M_SPEC_CHECKLIST_MASTER> tmpSpecCheckItem = new List<TB_M_SPEC_CHECKLIST_MASTER>();
            ip.specCheckItemMaster.UPDATE_DATE = DateTime.Now;
            ip.specCheckItemMaster.CREATED_DATE = DateTime.Now;
            ip.specCheckItemMaster.IS_ACTIVE = true;
            ip.specCheckItemMaster.MANUFACTURING_PROCESS_CATEGORY = string.Empty;
            tmpSpecCheckItem.Add(ip.specCheckItemMaster);

            rc = dbc.Save(ref errorMessage, ref tmpSpecCheckItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.specCheckItemMaster = tmpSpecCheckItem[0];

            return rc;
        }
    }
}
