using System;
using System.Collections.Generic;
using System.Text;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.Report;

namespace VDEM.Lib.BusinessLogic.Report
{
    public class GetPrinterDetailsBL: BusinessLogicBC
    {
        public GetPrinterDetailsBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        public int GetPrinterDetails(ref GetPrinterDetailsIP ip, ref GetPrinterDetailsOP op)
        {
            List<TB_M_PRINTER_DETAILS> Printers = new List<TB_M_PRINTER_DETAILS>();
            if (!string.IsNullOrEmpty(ip.lineCode))
            {
                whereCondition = " WHERE LINE_CODE = '" + ip.lineCode + "'";
            }
            rc = dbc.Select(ref errorMessage, whereCondition, ref Printers);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.printers = Printers;
            return rc;
        }
    }
}
