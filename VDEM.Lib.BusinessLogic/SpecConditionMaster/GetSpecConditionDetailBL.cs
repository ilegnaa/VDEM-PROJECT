using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SpecConditionMaster;
using System;

namespace VDEM.Lib.BusinessLogic.SpecConditionMaster
{
    public class GetSpecConditionDetailBL : BusinessLogicBC
    {
        public GetSpecConditionDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific SpecCondition.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing SpecCondition data</returns>
        public int GetSpecConditionDetail(ref GetSpecConditionDetailIP ip, ref GetSpecConditionDetailOP op)
        {
            
            TB_M_SPEC_CONDITION tmpSpecCondition = new TB_M_SPEC_CONDITION();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecCondition);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.specConditionMaster = tmpSpecCondition;

            //System.IO.FileInfo syncFile = new System.IO.FileInfo(ip.applicationPath + ip.specConImagePath + tmpSpecCondition.PK_ID + "_SpecCon" + ".jpg");
            if (!string.IsNullOrWhiteSpace(tmpSpecCondition.PHOTO_PATH))
            {
                System.IO.FileInfo syncFile = new System.IO.FileInfo(tmpSpecCondition.PHOTO_PATH);

                if (syncFile.Exists)
                {
                    byte[] filebyteArr = System.IO.File.ReadAllBytes(tmpSpecCondition.PHOTO_PATH);
                    op.specConImage = Convert.ToBase64String(filebyteArr);
                }
            }
            return rc;
        }
    }
}
