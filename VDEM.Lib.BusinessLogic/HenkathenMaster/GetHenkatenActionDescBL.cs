using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.HenkathenMaster;

namespace VDEM.Lib.BusinessLogic.HenkathenMaster
{
    public class GetHenkatenActionDescBL : BusinessLogicBC
    {
        public GetHenkatenActionDescBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        public int GetHenkatenActionDesc(ref GetHenkatenActionDetailsIP ip, ref GetHenkatenActionDetailsOP op)
        {
            List<TB_R_HENKATEN_ACTION> henkatenaction = new List<TB_R_HENKATEN_ACTION>();
            whereCondition = " Where PK_ID>0 AND PK_ID_HENKATEN='" + ip.HenkatenId + "' ORDER BY Created_Date DESC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref henkatenaction);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.henkatenaction = henkatenaction;
            return rc;
        }
    }
}
