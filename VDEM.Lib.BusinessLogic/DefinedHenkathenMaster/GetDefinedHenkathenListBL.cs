using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DefinedHenkathenMaster;
using System.Collections.Generic;
using System.Data;
using System;

namespace VDEM.Lib.BusinessLogic.DefinedHenkathenMaster
{
    public class GetDefinedHenkathenListBL : BusinessLogicBC
    {
        public GetDefinedHenkathenListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Defined Henkathen master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Defined Henkathen master data</returns>
        public int GetDefinedHenkathenList(ref GetDefinedHenkathenListIP ip, ref GetDefinedHenkathenListOP op)
        {
            
            List<TB_M_DEFINED_HENKATHEN> tmpDefinedHenkathen = new List<TB_M_DEFINED_HENKATHEN>();

            if (ip.isActive == "Deactivated")
            {
                ip.isActive = "0";
            }
            if (ip.isActive == "Active")
            {
                ip.isActive = "1";
            }

            

            if (ip.isMobileDisplay != "ALL")
            {
                if (ip.isMobileDisplay == "YES")
                {
                    ip.isMobileDisplay = "1";
                }
                else
                {
                    ip.isMobileDisplay = "0";

                }
            }

            whereCondition = "where DH.PK_ID > 0";


            if (ip.plantName != "ALL")
            {
                whereCondition += " and  DH.PK_ID_PLANT = " + ip.plantName;
            }

            if (ip.division != "ALL")
            {
                whereCondition += " and  DH.PK_ID_DIVISION = " + ip.division;
            }

            if (ip.henkathenCategoryId != "ALL")
            {
                whereCondition += " and HG.PK_ID = " + ip.henkathenCategoryId;
            }

            if (ip.henkathenConditionId != "ALL")
            {
                whereCondition += " and HC.PK_ID = " + ip.henkathenConditionId;
            }

            if (ip.definedHenkathenName != "")
            {
                whereCondition += " and DH.DEFINED_HENKATHEN_NAME = '" + ip.definedHenkathenName + "'";
            }

            if (ip.isActive != "ALL")
            {
                whereCondition += " and DH.IS_ACTIVE = " + ip.isActive;
            }

            if (ip.isMobileDisplay != "ALL")
            {
                whereCondition += " and DH.IS_MOBILE_STATUS = " + ip.isMobileDisplay;
            }

            whereCondition += " order by DEFINED_HENKATHEN_NAME ASC";

            DataTable tmpDefinedHenkaten = new DataTable();
            string SqlQuery = @"SELECT DH.PK_ID, HG.HENKATHEN_CATEGORY_NAME, HC.HENKATHEN_CONDITION_NAME, DH.DEFINED_HENKATHEN_NAME, 
                                DH.HENKATHEN_DESCRIPTION, DH.IS_ACTIVE, DH.CREATED_BY, DH.UPDATE_BY, DH.UPDATE_DATE,DH.CREATED_DATE,IS_MOBILE_STATUS 
                                FROM TB_M_DEFINED_HENKATHEN DH JOIN TB_M_HENKATHEN_CONDITION HC ON HC.PK_ID = DH.PK_ID_HENKATHEN_CONDITION 
                                JOIN TB_M_HENKATHEN_CATEGORY HG ON HG.PK_ID= DH.PK_ID_HENKATHEN_CATEGORY " + whereCondition;
            
            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpDefinedHenkaten);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpDefinedHenkaten.Rows != null && tmpDefinedHenkaten.Rows.Count > 0)
            {
                foreach (DataRow row in tmpDefinedHenkaten.Rows)
                {
                    DEFINED_HENKATHEN_MASTER tmpkt = new DEFINED_HENKATHEN_MASTER();
                    tmpkt.PK_ID = (decimal)row["PK_ID"];
                    tmpkt.HENKATHEN_CATEGORY_NAME = row["HENKATHEN_CATEGORY_NAME"].ToString();
                    tmpkt.HENKATHEN_CONDITION_NAME = row["HENKATHEN_CONDITION_NAME"].ToString();
                    tmpkt.DEFINED_HENKATHEN_NAME = row["DEFINED_HENKATHEN_NAME"].ToString();            
                    tmpkt.HENKATHEN_DESCRIPTION = row["HENKATHEN_DESCRIPTION"].ToString();
                    tmpkt.IS_ACTIVE = (bool)row["IS_ACTIVE"];
                    tmpkt.CREATED_BY = row["CREATED_BY"].ToString();
                    tmpkt.UPDATE_BY = row["UPDATE_BY"].ToString();
                    tmpkt.UPDATE_DATE = row["UPDATE_DATE"].ToString()==null|| row["UPDATE_DATE"].ToString() == "" ?null: Convert.ToDateTime(row["UPDATE_DATE"]);
                    tmpkt.CREATED_DATE = row["CREATED_DATE"].ToString() == null || row["CREATED_DATE"].ToString() == "" ? null : Convert.ToDateTime(row["CREATED_DATE"]);
                    tmpkt.IS_MOBILE_STATUS = (bool)row["IS_MOBILE_STATUS"];
                    op.definedHenkathenMaster.Add(tmpkt);
                }
            }
            return rc;
        }
    }
}