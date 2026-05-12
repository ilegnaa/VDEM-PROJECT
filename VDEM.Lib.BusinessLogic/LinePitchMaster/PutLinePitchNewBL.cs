using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.LinePitchMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.LinePitchMaster
{
    public class PutLinePitchNewBL : BusinessLogicBC
    {
        public PutLinePitchNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new division.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutLinePitchNew(ref PutLinePitchNewIP ip, ref PutLinePitchNewOP op)
        {
            
            if (ip.linePitchMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.linePitchMaster.PK_ID.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_M_LINE_PITCH_MASTER> tmp = new List<TB_M_LINE_PITCH_MASTER>();
            whereCondition = " Where PK_ID_LINE = " + ip.linePitchMaster.PK_ID_LINE + " and PITCH_NAME = '" + ip.linePitchMaster.PITCH_NAME + "'";
            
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

            List<TB_M_LINE_PITCH_MASTER> tmpPitch = new List<TB_M_LINE_PITCH_MASTER>();
            ip.linePitchMaster.CREATED_DATE = DateTime.Now;
            ip.linePitchMaster.UPDATE_DATE = DateTime.Now;
            ip.linePitchMaster.IS_ACTIVE = true;
            tmpPitch.Add(ip.linePitchMaster);

            rc = dbc.Save(ref errorMessage, ref tmpPitch);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.linePitchMaster = tmpPitch[0];
            return rc;
        }
    }
}
