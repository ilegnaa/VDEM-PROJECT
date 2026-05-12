using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ShiftMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.ShiftMaster
{
    public class PutShiftNewBL : BusinessLogicBC
    {
        public PutShiftNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new shift master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutShiftNew(ref PutShiftNewIP ip, ref PutShiftNewOP op)
        {
            
            if (ip.shiftMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.shiftMaster.PK_ID.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_M_SHIFT_MASTER> tmp = new List<TB_M_SHIFT_MASTER>();
            whereCondition = " Where SHIFT_NAME = '" + ip.shiftMaster.SHIFT_NAME + "' AND PK_ID_PLANT = " + ip.shiftMaster.PK_ID_PLANT;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmp);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if (tmp.Count > 0)
            {
                op.returnValue = -5;
                op.returnMessage = "Duplicate Shift Entry";
                return -1;
            }

            List<TB_M_SHIFT_MASTER> tmpShift = new List<TB_M_SHIFT_MASTER>();
            ip.shiftMaster.CREATED_DATE = DateTime.Now;
            ip.shiftMaster.UPDATE_DATE = DateTime.Now;
            ip.shiftMaster.IS_ACTIVE = true;

            tmpShift.Add(ip.shiftMaster);

            rc = dbc.Save(ref errorMessage, ref tmpShift);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.shiftMaster = tmpShift[0];
            return rc;
        }
    }
}
