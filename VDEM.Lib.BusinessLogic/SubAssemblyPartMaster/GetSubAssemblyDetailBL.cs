using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SubAssemblyMaster;
using System;
using System.Collections.Generic;
using System.Linq;

namespace VDEM.Lib.BusinessLogic.SubAssemblyMaster
{
    public class GetSubAssemblyDetailBL : BusinessLogicBC
    {
        public GetSubAssemblyDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific line.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing line data</returns>
        public int GetSubAssemblyDetail(ref GetSubAssemblyDetailIP ip, ref GetSubAssemblyDetailOP op)
        {
            TB_M_SUB_ASSEMBLY_PART_MASTER tmpLine = new TB_M_SUB_ASSEMBLY_PART_MASTER();
            whereCondition = " Where PK_ID = " + ip.pkId;

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLine);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.SubAssemblyMaster = tmpLine;

            System.IO.FileInfo syncFile = new System.IO.FileInfo(ip.subAssemblyImagePath + tmpLine.PK_ID + "_SubAssembly" + ".jpg");

            if (syncFile.Exists)
            {
                byte[] filebyteArr = System.IO.File.ReadAllBytes(ip.subAssemblyImagePath + tmpLine.PK_ID + "_SubAssembly" + ".jpg");
                op.subAssemblyImagePath = Convert.ToBase64String(filebyteArr);
            }

            List<TB_M_SUB_ASSEMBLY_SFX_MAP> tmpSuffix = new List<TB_M_SUB_ASSEMBLY_SFX_MAP>();
            whereCondition = " Where PK_ID_SUB_ASSEMBLY = " + op.SubAssemblyMaster.PK_ID + " AND IS_ACTIVE = 1 order by PK_ID ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSuffix);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.suffixforsubAssembly = tmpSuffix;


            return rc;
        }
    }
}