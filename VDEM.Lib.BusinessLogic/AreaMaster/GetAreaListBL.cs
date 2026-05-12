using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.AreaMaster;
using System.Collections.Generic;
using System.Data;
using System;

namespace VDEM.Lib.BusinessLogic.AreaMaster
{
    public class GetAreaListBL : BusinessLogicBC
    {
        public GetAreaListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch area master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing area master data</returns>
        public int GetAreaList(ref GetAreaListIP ip, ref GetAreaListOP op)
        {
            
            List<TB_M_AREA_MASTER> tmpArea = new List<TB_M_AREA_MASTER>();

            if (ip.isActive == "Deactivated")
            {
                ip.isActive = "0";
            }
            if (ip.isActive == "Active")
            {
                ip.isActive = "1";
            }


            whereCondition = "where AM.PK_ID > 0";


            if (ip.plantName != "ALL")
            {
                whereCondition += " and  AM.PK_ID_PLANT = " + ip.plantName;
            }

            if (ip.division != "ALL")
            {
                whereCondition += " and  AM.PK_ID_DIVISION = " + ip.division;
            }

            if (ip.areaMainPkId != "ALL")
            {
                whereCondition += " and AM.PK_ID_AREA_MAIN = " + ip.areaMainPkId;
            }

            if (ip.areaName != "")
            {
                whereCondition += " and AM.AREA_NAME = '" + ip.areaName + "'";
            }

            if (ip.isActive != "ALL")
            {
                whereCondition += " and AM.IS_ACTIVE = " + ip.isActive;
            }

            whereCondition += " order by AREA_MAIN_NAME ASC";

            DataTable tmpABNORMAL = new DataTable();
            string SqlQuery = @"SELECT AM.PK_ID,AM.AREA_CODE,AM.AREA_NAME,ISNULL(AM.PK_ID_AREA_MAIN,0) PK_ID_AREA_MAIN, ISNULL(AMM.AREA_MAIN_NAME,'') AREA_MAIN_NAME,AM.IS_ACTIVE,AM.CREATED_BY,AM.UPDATE_BY,AM.UPDATE_DATE,
                                       AM.CREATED_DATE FROM TB_M_AREA_MASTER AM
                                       LEFT JOIN TB_M_AREA_MAIN AMM ON AMM.PK_ID = AM.PK_ID_AREA_MAIN " + whereCondition;
            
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
                    AREA_MASTER tmpkt = new AREA_MASTER();
                    tmpkt.PK_ID = (decimal)row["PK_ID"];
                    tmpkt.AREA_CODE = row["AREA_CODE"].ToString();
                    tmpkt.AREA_NAME = row["AREA_NAME"].ToString();
                    tmpkt.PK_ID_AREA_MAIN = (decimal)row["PK_ID_AREA_MAIN"];
                    tmpkt.AREA_MAIN_NAME = row["AREA_MAIN_NAME"].ToString();
                    tmpkt.IS_ACTIVE = (bool)row["IS_ACTIVE"];
                    tmpkt.CREATED_BY = row["CREATED_BY"].ToString();
                    tmpkt.UPDATE_BY = row["UPDATE_BY"].ToString();
                    tmpkt.UPDATE_DATE = Convert.ToDateTime(row["UPDATE_DATE"]);
                    tmpkt.CREATED_DATE = Convert.ToDateTime(row["CREATED_DATE"]);
                    op.areaMaster.Add(tmpkt);
                }
            }
            return rc;
        }
    }
}
