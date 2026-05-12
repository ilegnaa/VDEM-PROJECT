using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.QHold;
using System.Collections.Generic;
using System;
using System.Data;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Linq;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;

namespace VDEM.Lib.BusinessLogic.QHold
{
    public class GetQHoldVinBL : BusinessLogicBC
    {
        public GetQHoldVinBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        public int GetQHoldVin(ref GetQHoldVinIP ip, ref GetQHoldVinOP op)
        {
            List<TB_M_QHOLDLOG_VIN> tmpVin = new List<TB_M_QHOLDLOG_VIN>();
            string sqlQuery = @"
                        SELECT r.QHOLD_NO, v.VIN
                        FROM TB_M_QHOLDLOG_VIN v
                        JOIN TB_M_REASON_QHOLD r ON v.PK_ID_REASON = r.PK_ID
                        WHERE v.PK_ID > 0 AND r.QHOLD_NO = '" + ip.qholdNo + "'";
            rc = dbc.Select(ref errorMessage, sqlQuery, ref tmpVin);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.qholdvin = tmpVin;

            return rc;
        }
    }
}