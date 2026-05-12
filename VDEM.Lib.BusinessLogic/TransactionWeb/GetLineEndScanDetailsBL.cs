using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.TransactionWeb;
using System.Collections.Generic;
using System.Linq;
using VDEM.Lib.Database.Enumerators;
using System.Data;
using System;
using Newtonsoft.Json;

namespace VDEM.Lib.BusinessLogic.TransactionWeb
{
    public class GetLineEndScanDetailsBL : BusinessLogicBC
    {
        public GetLineEndScanDetailsBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch TransactionWeb master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing TransactionWeb master data</returns>
        public int GetLineEndScanDetails(ref GetLineEndScanDetailsIP ip, ref GetLineEndScanDetailsOP op)
        {
            List<TB_R_VEH_PR_SCAN_HIST> tmpScanHistory = new List<TB_R_VEH_PR_SCAN_HIST>();
            whereCondition = "Where SCAN_TYPE='LINE END' AND PK_ID_PROCESS=0 and PK_ID_VEHICLE =" +ip.vehiclePkId+" AND PK_ID_DIVISION="+ ip.Divisionid;

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpScanHistory);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.scanHistory = tmpScanHistory;

            return rc;
        }
        
    }
}
