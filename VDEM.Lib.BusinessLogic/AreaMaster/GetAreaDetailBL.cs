using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.AreaMaster;
using System.IO;
using System;

namespace VDEM.Lib.BusinessLogic.AreaMaster
{
    public class GetAreaDetailBL : BusinessLogicBC
    {
        public GetAreaDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific area.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing area data</returns>
        public int GetAreaDetail(ref GetAreaDetailIP ip, ref GetAreaDetailOP op)
        {
            
            TB_M_AREA_MASTER tmpArea = new TB_M_AREA_MASTER();
            whereCondition = " Where PK_ID = " + ip.pkId;

            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpArea);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.areaMaster = tmpArea;

            System.IO.FileInfo syncFile = new System.IO.FileInfo( ip.areaImagePath + tmpArea.PK_ID + "_Area" + ".jpg");

            if (syncFile.Exists)
            {
                byte[] filebyteArr = System.IO.File.ReadAllBytes( ip.areaImagePath + tmpArea.PK_ID + "_Area" + ".jpg");
                op.areaImage = Convert.ToBase64String(filebyteArr);
            }

            return rc;
        }
    }
}
