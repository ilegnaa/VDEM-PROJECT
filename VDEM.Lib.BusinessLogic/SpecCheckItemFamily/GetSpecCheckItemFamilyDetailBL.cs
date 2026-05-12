using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using System.Collections.Generic;
using VDEM.Lib.Interface.SpecCheckItemFamily;
using System.Linq;
using System.Data;

namespace VDEM.Lib.BusinessLogic.SpecCheckItemFamily
{
    public class GetSpecCheckItemFamilyDetailBL : BusinessLogicBC
    {
        public GetSpecCheckItemFamilyDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch SpecCheckItemFamily master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing SpecCheckItemFamily master data</returns>
        public int GetSpecCheckItemFamilyDetail(ref GetSpecCheckItemFamilyDetailIP ip, ref GetSpecCheckItemFamilyDetailOP op)
       {
            TB_M_SPECITEM_FAMILY temp = new TB_M_SPECITEM_FAMILY();
            whereCondition = " Where PK_ID = " + ip.pkid;
            rc = dbc.Select(ref errorMessage, whereCondition, ref temp);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<TB_M_SPECITEM_FAMILY> tmpFamily = new List<TB_M_SPECITEM_FAMILY>();
            whereCondition = "Where FAMILY_NAME = '" + temp.FAMILY_NAME  + "' AND IS_ACTIVE = 1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpFamily);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.specFamilyMaster = tmpFamily;

            string inputValues = string.Join("," , tmpFamily.Select(x=>x.PK_ID_SPECITEM));

            List<TB_M_SPEC_CHECKLIST_MASTER> tmpSpec= new List<TB_M_SPEC_CHECKLIST_MASTER>();
            whereCondition = "Where PK_ID IN (" + inputValues + ")";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpec);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.specCheckItemMaster = tmpSpec;

            return rc;
        }
    }
}
