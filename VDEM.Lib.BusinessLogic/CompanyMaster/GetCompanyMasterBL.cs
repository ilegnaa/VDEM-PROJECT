using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.CompanyMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.CompanyMaster
{
    public class GetCompanyMasterBL : BusinessLogicBC
    {
        public GetCompanyMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch company master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing company master data</returns>
        public int GetCompanyMaster(ref GetCompanyMasterIP ip, ref GetCompanyMasterOP op)
        {
            

            List<TB_M_COMPANY_MASTER> tmpCompany = new List<TB_M_COMPANY_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by COMPANY_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCompany);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.companyMaster = tmpCompany;

            return rc;
        }
    }
}
