using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.KatashikiMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.KatashikiMaster
{
    public class PutKatashikiNewBL : BusinessLogicBC
    {
        public PutKatashikiNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new katashiki master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutKatashikiNew(ref PutKatashikiNewIP ip, ref PutKatashikiNewOP op)
        {
            
            if (ip.katashikiMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.katashikiMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_KATASHIKI_MASTER> tmp = new List<TB_M_KATASHIKI_MASTER>();
            whereCondition = " Where KATASHIKI_CD = '" + ip.katashikiMaster.KATASHIKI_CD + "'";
            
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
                return -1;
            }

            List<TB_M_KATASHIKI_MASTER> tmpKatashiki = new List<TB_M_KATASHIKI_MASTER>();
            ip.katashikiMaster.CREATED_DATE = DateTime.Now;
            ip.katashikiMaster.UPDATE_DATE = DateTime.Now;
            ip.katashikiMaster.IS_ACTIVE = true;
            ip.katashikiMaster.DATA_SOURCE = "M";
            ip.katashikiMaster.UPLOAD_FILE_PATH = "path";

            tmpKatashiki.Add(ip.katashikiMaster);
            rc = dbc.Save(ref errorMessage, ref tmpKatashiki);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.katashikiMaster = tmpKatashiki[0];
            return rc;
        }
    }
}
