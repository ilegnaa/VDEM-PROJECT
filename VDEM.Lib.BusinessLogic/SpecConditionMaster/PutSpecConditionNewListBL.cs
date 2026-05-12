using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SpecConditionMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.SpecConditionMaster
{
    public class PutSpecConditionNewListBL : BusinessLogicBC
    {
        public PutSpecConditionNewListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new SpecCondition master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutSpecConditionNewList(ref PutSpecConditionNewListIP ip, ref PutSpecConditionNewListOP op)
        {
            string oTempFilePath = string.Empty;

            //if (ip.specConditionMaster.PK_ID != 0)
            //{
            //    op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.specConditionMaster.PK_ID.ToString();
            //    op.returnValue = -1;
            //    return -1;
            //}
            List<TB_M_SPEC_CONDITION> tmpSpecCondition = new List<TB_M_SPEC_CONDITION>();
            for (int i = 0; i < ip.specConditionMaster.Count; i++)
            {
                ip.specConditionMaster[i].PHOTO_PATH = "";
                ip.specConditionMaster[i].UPDATE_DATE = DateTime.Now;
                ip.specConditionMaster[i].CREATED_DATE = DateTime.Now;
                ip.specConditionMaster[i].IS_ACTIVE = true;
            }

            tmpSpecCondition = ip.specConditionMaster;

            rc = dbc.Save(ref errorMessage, ref tmpSpecCondition);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.specConditionMaster = tmpSpecCondition[0];

            return rc;
        }
    }
}
