using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.MfgProcessCategory;
using System.Collections.Generic;
using System.Data;
using System;
using System.IO;
using System.Linq;

namespace VDEM.Lib.BusinessLogic.MfgProcessCategory
{
    public class GetMfgProcessCatListForDownloadBL : BusinessLogicBC
    {
        public GetMfgProcessCatListForDownloadBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch area master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing area master data</returns>
        public int GetMfgProcessCatListForDownload(ref GetMfgProcessCatListIP ip, ref GetMfgProcessCatListForDownloadOP op)
        {
            DataTable tmpDefectsForLine = new DataTable();
            string SqlQuery = @"select MFG.PK_ID,MFG.MFG_PROCESS_CATAGORY_NAME,MFG.MFG_PROCESS_CATAGORY_CD,MFG.IS_ACTIVE, PM.PLANT_NAME, DIM.DIVISION_NAME
                                from TB_M_MFG_PROCESS_CAT_MASTER MFG
                                left join TB_M_PLANT_MASTER PM on MFG.PK_ID_PLANT = PM.PK_ID
                                left join TB_M_DIVISION_MASTER DIM on MFG.PK_ID_DIVISION = DIM.PK_ID
                               ";

            SqlQuery += " where MFG.PK_ID > 0";

            if (ip.isActive == "Deactivated")
            {
                ip.isActive = "0";
            }
            if (ip.isActive == "Active")
            {
                ip.isActive = "1";
            }
            if (ip.plantPkId != "ALL")
            {
                SqlQuery += " and MFG.PK_ID_PLANT = " + ip.plantPkId;
            }
            if (ip.divisionPkId != "ALL")
            {
                SqlQuery += " and MFG.PK_ID_DIVISION = " + ip.divisionPkId;
            }
           

            SqlQuery += " order by MFG.PK_ID_DIVISION,MFG_PROCESS_CATAGORY_NAME ASC";

            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpDefectsForLine);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<MfgProcessCat> mfgprocessList = new List<MfgProcessCat>();
           
            if (tmpDefectsForLine.Rows != null && tmpDefectsForLine.Rows.Count > 0)
            {
                int i = 0;
                foreach (DataRow row in tmpDefectsForLine.Rows)
                {
                    MfgProcessCat tmp = new MfgProcessCat();
                    i += 1;
                    tmp.slNo = i.ToString();
                    tmp.plantName = row["PLANT_NAME"].ToString();
                    tmp.divisionName = row["DIVISION_NAME"].ToString();
                    tmp.mfgProcessCatCode = row["MFG_PROCESS_CATAGORY_CD"].ToString();
                    tmp.mfgProcessCatName = row["MFG_PROCESS_CATAGORY_NAME"].ToString();
                    tmp.Active = (row["IS_ACTIVE"].ToString().ToLower() == "true") ? "YES" : "NO";
                    mfgprocessList.Add(tmp);
                 
                }
            }

            op.mfgProcessCatMaster = mfgprocessList;
                    return rc;
        }
    }
}
