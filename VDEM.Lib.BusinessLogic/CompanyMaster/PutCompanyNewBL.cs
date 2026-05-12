using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.CompanyMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.CompanyMaster
{
    public class PutCompanyNewBL : BusinessLogicBC
    {
        public PutCompanyNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new company master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutCompanyNew(ref PutCompanyNewIP ip, ref PutCompanyNewOP op)
        {
            

            if (ip.companyMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.companyMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_COMPANY_MASTER> tmp = new List<TB_M_COMPANY_MASTER>();
            whereCondition = " Where COMPANY_CD = '" + ip.companyMaster.COMPANY_CD + "'";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmp);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmp.Count > 0)
            {
                op.returnValue = -2;
                op.returnMessage = "Duplicate Code Entry";
                return -1;
            }

            List<TB_M_COMPANY_MASTER> tmp_Name = new List<TB_M_COMPANY_MASTER>();
            whereCondition = " Where COMPANY_NAME = '" + ip.companyMaster.COMPANY_NAME + "'";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmp_Name);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmp_Name.Count > 0)
            {
                op.returnValue = -3;
                op.returnMessage = "Duplicate Company Name";
                return -1;
            }



            List<TB_M_COMPANY_MASTER> tmpcompany = new List<TB_M_COMPANY_MASTER>();
            ip.companyMaster.CREATED_DATE = DateTime.Now;
            ip.companyMaster.UPDATE_DATE = DateTime.Now;
            ip.companyMaster.IS_ACTIVE = true;
            tmpcompany.Add(ip.companyMaster);

            rc = dbc.Save(ref errorMessage, ref tmpcompany);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.companyMaster = tmpcompany[0];
            return rc;
        }
    }
}
