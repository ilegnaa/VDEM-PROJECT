using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ExportInspCheckItemMaster;
using System.IO;
using System;

namespace VDEM.Lib.BusinessLogic.ExportInspCheckItemMaster
{
    public class GetExportInspCheckItemDetailBL : BusinessLogicBC
    {
        public GetExportInspCheckItemDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific area.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing area data</returns>
        public int GetExportInspCheckItemDetail(ref GetExportInspCheckItemDetailIP ip, ref GetExportInspCheckItemDetailOP op)
        {
            TB_M_INSP_CHECKITEM tmpInspCheckItem = new TB_M_INSP_CHECKITEM();
            whereCondition = " Where PK_ID = " + ip.pkId;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpInspCheckItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if (!string.IsNullOrWhiteSpace(tmpInspCheckItem.PHOTO_PATH))
            {
                System.IO.FileInfo syncFile = new System.IO.FileInfo(tmpInspCheckItem.PHOTO_PATH);

                if (syncFile.Exists)
                {
                    byte[] filebyteArr = System.IO.File.ReadAllBytes(tmpInspCheckItem.PHOTO_PATH);
                    op.checkItemImage = Convert.ToBase64String(filebyteArr);
                }
            }
            TB_M_CHECK_ITEM_SFX_PR_MAP tmpCheckItem = new TB_M_CHECK_ITEM_SFX_PR_MAP();
            whereCondition = " Where PK_ID_INSP_CHECK_ITEM = " + tmpInspCheckItem.PK_ID + " and IS_ACTIVE = 1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCheckItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpCheckItem.PK_ID == 0)
            {
                op.isMapped = false;
            }

            op.inspCheckItemMaster = tmpInspCheckItem;
            return rc;
        }
    }
}
