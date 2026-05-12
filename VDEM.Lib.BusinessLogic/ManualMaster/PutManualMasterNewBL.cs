using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ManualMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.ManualMaster
{
    public class PutManualMasterNewBL : BusinessLogicBC
    {
        public PutManualMasterNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new Manual master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutManualMasterNew(ref PutManualMasterNewIP ip, ref PutManualMasterNewOP op)
        {
            if (ip.ManualMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.ManualMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_MANUAL_MASTER> tmp = new List<TB_M_MANUAL_MASTER>();
            whereCondition = " Where MANUAL_CODE = '" + ip.ManualMaster.MANUAL_CODE + "' AND PK_ID_PLANT = " + ip.ManualMaster.PK_ID_PLANT;
            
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
                op.returnValue = -2;
                op.returnMessage = "Duplicate Code Entry";
                return -1;
            }

            List<TB_M_MANUAL_MASTER> tmpManualMaster = new List<TB_M_MANUAL_MASTER>();
            ip.ManualMaster.UPDATE_DATE = DateTime.Now;
            ip.ManualMaster.CREATED_DATE = DateTime.Now;
            ip.ManualMaster.IS_ACTIVE = true;
            tmpManualMaster.Add(ip.ManualMaster);

            rc = dbc.Save(ref errorMessage, ref tmpManualMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.ManualMaster = tmpManualMaster[0];
            return rc;
        }
    }
}
