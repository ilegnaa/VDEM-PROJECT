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
    public class GetVinQHoldBL : BusinessLogicBC
    {
        public GetVinQHoldBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        public int GetVinQHold(ref GetQHoldVinIP ip, ref GetQHoldVinOP op)
        {
            List<TB_M_REASON_QHOLD> tmpVin = new List<TB_M_REASON_QHOLD>();
            string sqlQuery = @"SELECT  r.*,QHoldDefects.PK_ID
            FROM TB_M_REASON_QHOLD r
            LEFT JOIN TB_M_QHOLDLOG_VIN v ON r.PK_ID = v.PK_ID_REASON
            LEFT JOIN TB_R_VEHICLE VE ON v.VIN = VE.VIN
			outer apply(
			select PK_ID from TB_R_VEH_DEFECT_H where PK_ID_VEHICLE = VE.PK_ID and DECLARATION_TYPE = 7 and PK_ID_QHOLD_NO = r.PK_ID
			) QHoldDefects
            WHERE v.PK_ID > 0  AND v.VIN = '"+ip.vinNo+@"' AND VE.IS_VEHICLE_IN_QI = 1    AND v.QHOLD_APPLY_STATUS = 'Apply pending' 
			and QHoldDefects.PK_ID is null";
           
            DataTable tmpVinTable = new DataTable();
            rc = dbc.ExecuteSql(ref errorMessage, sqlQuery, ref tmpVinTable);

            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            foreach (DataRow row in tmpVinTable.Rows)
            {
              
                TB_M_REASON_QHOLD reasonQHold = new TB_M_REASON_QHOLD
                {
                    PK_ID = row.Field<Decimal>("PK_ID"),
                    VEHICLE_AREA = row.Field<String>("VEHICLE_AREA"),

                };

              
                tmpVin.Add(reasonQHold);
            }

         
            op.vinqhold = tmpVin;
            op.returnValue = rc;

            return rc;
        }

    }
}