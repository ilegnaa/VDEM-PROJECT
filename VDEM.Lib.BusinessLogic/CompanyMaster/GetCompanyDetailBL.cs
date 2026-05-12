using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.CompanyMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.CompanyMaster
{
    public class GetCompanyDetailBL : BusinessLogicBC
    {
        public GetCompanyDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific company.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing company data</returns>
        public int GetCompanyDetail(ref GetCompanyDetailIP ip, ref GetCompanyDetailOP op)
        {
            

            TB_M_COMPANY_MASTER tmpCompany = new TB_M_COMPANY_MASTER();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCompany);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.companyDetail = tmpCompany;

            List<TB_M_COMPANY_MASTER> tmpCompany1 = new List<TB_M_COMPANY_MASTER>();
            whereCondition = " Where PK_ID > 0 ";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCompany1);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.companyMaster = tmpCompany1;
            return rc;

        }
    }
}
