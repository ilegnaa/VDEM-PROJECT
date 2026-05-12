using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.CompanyMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.CompanyMaster
{
    public class GetCompanyListBL : BusinessLogicBC
    {
        public GetCompanyListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch company master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing company master data</returns>
        public int GetCompanyList(ref GetCompanyListIP ip, ref GetCompanyListOP op)
        {
            

            List<TB_M_COMPANY_MASTER> tmpCompany = new List<TB_M_COMPANY_MASTER>();

            if (ip.isActive == "Deactivated")
            {
                ip.isActive = "0";
            }
            if (ip.isActive == "Active")
            {
                ip.isActive = "1";
            }

            whereCondition = "where PK_ID > 0";
            
            if (ip.companyPkId != "ALL")
            {
                whereCondition += " and PK_ID = " + ip.companyPkId;
            }
            if (ip.isActive != "ALL")
            {
                whereCondition += " and IS_ACTIVE = " + ip.isActive;
            }

            whereCondition += " order by COMPANY_NAME ASC";
            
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
