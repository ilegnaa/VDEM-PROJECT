using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.BrandNameMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.BrandNameMaster
{
    public class GetBrandNameDetailBL : BusinessLogicBC
    {
        public GetBrandNameDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific Brand Name Master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Brand Name data</returns>
        public int GetBrandNameDetail(ref GetBrandNameDetailIP ip, ref GetBrandNameDetailOP op)
        {
            List<TB_M_MODEL_MASTER> tmpModel = new List<TB_M_MODEL_MASTER>();
            whereCondition = " Where PK_ID>0 and IS_ACTIVE=1 ";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpModel);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.modelMaster = tmpModel;

            TB_M_BRAND_NAME tmpBrandName = new TB_M_BRAND_NAME();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpBrandName);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.brandNameMaster = tmpBrandName;
            return rc;
        }
    }
}
