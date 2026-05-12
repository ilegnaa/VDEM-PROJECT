using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DefinedHenkathenMaster;
using System.IO;
using System;

namespace VDEM.Lib.BusinessLogic.DefinedHenkathenMaster
{
    public class GetDefinedHenkathenDetailBL : BusinessLogicBC
    {
        public GetDefinedHenkathenDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific Defined Henkathen.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Defined Henkathen data</returns>
        public int GetDefinedHenkathenDetail(ref GetDefinedHenkathenDetailIP ip, ref GetDefinedHenkathenDetailOP op)
        {

            TB_M_DEFINED_HENKATHEN tmpDefinedHenkathen = new TB_M_DEFINED_HENKATHEN();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefinedHenkathen);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.definedHenkathenMaster = tmpDefinedHenkathen;

            TB_M_HENKATHEN_CONDITION tmpCondition = new TB_M_HENKATHEN_CONDITION();
            whereCondition = " Where PK_ID = " + tmpDefinedHenkathen.PK_ID_HENKATHEN_CONDITION;

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCondition);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.definedHenkathenCondition = tmpCondition;

            System.IO.FileInfo syncFile = new System.IO.FileInfo( ip.definedHenkathenImagePath + tmpDefinedHenkathen.PK_ID + ".jpg");

            if (syncFile.Exists)
            {
                byte[] filebyteArr = System.IO.File.ReadAllBytes( ip.definedHenkathenImagePath + tmpDefinedHenkathen.PK_ID + ".jpg");
                op.definedHenkathenImage = Convert.ToBase64String(filebyteArr);
            }

            return rc;
        }
    }
}
