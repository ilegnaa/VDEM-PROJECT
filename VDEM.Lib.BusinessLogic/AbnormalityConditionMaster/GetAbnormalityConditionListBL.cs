using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.AbnormalityConditionMaster;
using System.Collections.Generic;
using System.Data;
using System;

namespace VDEM.Lib.BusinessLogic.AbnormalityConditionMaster
{
    public class GetAbnormalityConditionListBL : BusinessLogicBC
    {
        public GetAbnormalityConditionListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Abnormal condition master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing abnormal condition master data</returns>
        public int GetAbnormalityConditionList(ref GetAbnormalityConditionListIP ip, ref GetAbnormalityConditionListOP op)
        {
            

            if (ip.isActive == "Deactivated")
            {
                ip.isActive = "0";
            }
            if (ip.isActive == "Active")
            {
                ip.isActive = "1";
            }


            whereCondition = "where AC.PK_ID > 0";

            if (ip.plantName != "ALL")
            {
                whereCondition += " and AC.PK_ID_PLANT = " + ip.plantName;
            }

           
           
            if (ip.abGroupPkId != "ALL")
            {
                whereCondition += " and AC.PK_ID_GROUP = " + ip.abGroupPkId;
            }

            if (ip.isActive != "ALL")
            {
                whereCondition += " and AC.IS_ACTIVE = " + ip.isActive;
            }

            if (ip.abConName != "")
            {
                whereCondition += " and AC.ABNORMAL_CONDITION_NAME = '" + ip.abConName + "'";
            }

            whereCondition += " order by AG.ABNORMAL_GROUP_NAME asc";

            DataTable tmpABNORMAL = new DataTable();
            string SqlQuery = @"SELECT AC.PK_ID,AC.PK_ID_GROUP,AG.ABNORMAL_GROUP_NAME,AC.ABNORMAL_CONDITION_CD,AC.ABNORMAL_CONDITION_NAME,
                                       AC.IS_ACTIVE,AC.CREATED_BY,AC.UPDATE_BY,AC.UPDATE_DATE,AC.CREATED_DATE FROM TB_M_ABNORMAL_CONDITION AC
                                       LEFT JOIN TB_M_ABNORMAL_GROUP AG ON AG.PK_ID = AC.PK_ID_GROUP " + whereCondition;
            
            
            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpABNORMAL);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpABNORMAL.Rows != null && tmpABNORMAL.Rows.Count > 0)
            {
                foreach (DataRow row in tmpABNORMAL.Rows)
                {
                    ABNORMAL_CONDITION tmpkt = new ABNORMAL_CONDITION();
                    tmpkt.PK_ID = (decimal)row["PK_ID"];
                    tmpkt.PK_ID_GROUP = (decimal)row["PK_ID_GROUP"];
                    tmpkt.PK_ID_GROUP_NAME = row["ABNORMAL_GROUP_NAME"].ToString();
                    tmpkt.ABNORMAL_CONDITION_CD = row["ABNORMAL_CONDITION_CD"].ToString();
                    tmpkt.ABNORMAL_CONDITION_NAME = row["ABNORMAL_CONDITION_NAME"].ToString();
                    tmpkt.IS_ACTIVE = (bool)row["IS_ACTIVE"];
                    tmpkt.CREATED_BY = row["CREATED_BY"].ToString();
                    tmpkt.UPDATE_BY = row["UPDATE_BY"].ToString();
                    tmpkt.UPDATE_DATE = Convert.ToDateTime(row["UPDATE_DATE"]);
                    tmpkt.CREATED_DATE = Convert.ToDateTime(row["CREATED_DATE"]);
                    op.abnormalityConditionMaster.Add(tmpkt);
                }
            }

            return rc;
        }
    }
}
