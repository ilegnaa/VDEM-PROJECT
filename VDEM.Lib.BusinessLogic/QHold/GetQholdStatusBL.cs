using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.QHold;

namespace VDEM.Lib.BusinessLogic.QHold
{
    public class GetQholdStatusBL : BusinessLogicBC
    {
        public GetQholdStatusBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
        public int GetQholdStatus(ref GetQholdStatusIP ip, ref GetQholdStatusOP op)
        {


            return rc;
        }
    }
}
