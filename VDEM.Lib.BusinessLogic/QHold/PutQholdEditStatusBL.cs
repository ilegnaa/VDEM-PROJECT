using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.QHold;
using System.Data;


namespace VDEM.Lib.BusinessLogic.QHold
{
    public class PutQholdEditStatusBL: BusinessLogicBC
    {
        public PutQholdEditStatusBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        public int PutQholdEditStatus(ref PutQholdEditStatusIP ip, ref PutQholdEditStatusOP op)
        {
            if (ip.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.PK_ID;
                op.returnValue = -1;
                return -1;
            }
            TB_M_REASON_QHOLD tmpReasonQhold = new TB_M_REASON_QHOLD();
            whereCondition = "WHERE PK_ID = " + ip.PK_ID;

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpReasonQhold);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            tmpReasonQhold.QHOLD_STATUS = "CLOSED";
            tmpReasonQhold.UPDATE_BY = ip.UPDATE_BY;
            tmpReasonQhold.UPDATE_DATE = DateTime.Now;
            rc = dbc.Save(ref errorMessage, ref tmpReasonQhold);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.QHOLD_STATUS = tmpReasonQhold.QHOLD_STATUS;
            return rc;
        }
    }
}
