using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.TransactionWeb;
using System;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.TransactionWeb
{
    public class GetTransactionDefectPhotoBL : BusinessLogicBC
    {
        public GetTransactionDefectPhotoBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch defect image of specific defect.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing defect image data</returns>
        public int GetTransactionDefectPhoto(ref GetTransactionDefectPhotoIP ip, ref GetTransactionDefectPhotoOP op)
        {

            TB_R_VEH_DEFECT_H tmpDefect = new TB_R_VEH_DEFECT_H();
            whereCondition = " Where PK_ID = " + ip.pkId;

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefect);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpDefect.PK_ID == 0)
            {
                TB_R0_VEH_DEFECT_H Defect = new TB_R0_VEH_DEFECT_H();
                rc = dbc.Select(ref errorMessage, whereCondition, ref Defect);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                tmpDefect.DEFECT_PHOTO_PATH = Defect.DEFECT_PHOTO_PATH;
                tmpDefect.DECLARATION_TYPE = Defect.DECLARATION_TYPE;
                tmpDefect.PK_ID_CHECKITEM = Defect.PK_ID_CHECKITEM;
            }

            if (tmpDefect.DECLARATION_TYPE == 1 && tmpDefect.DEFECT_PHOTO_PATH.Contains("DefectImages"))
            {
                List<TB_M_INSP_CHECKITEM_PHOTOGRID> tmpGrid = new List<TB_M_INSP_CHECKITEM_PHOTOGRID>();
                whereCondition = " Where PK_ID_CHECKITEM = " + tmpDefect.PK_ID_CHECKITEM + " and IS_ACTIVE = 1 order by ROW_SEQUENCE asc";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpGrid);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                op.checkitemGrid = tmpGrid;
                op.isPhotoGrid = true;
            }
            if (!string.IsNullOrWhiteSpace(tmpDefect.DEFECT_PHOTO_PATH))
            {
                System.IO.FileInfo syncFile = new System.IO.FileInfo(tmpDefect.DEFECT_PHOTO_PATH);

                if (syncFile.Exists)
                {
                    byte[] filebyteArr = System.IO.File.ReadAllBytes(tmpDefect.DEFECT_PHOTO_PATH);
                    op.defectImage = Convert.ToBase64String(filebyteArr);
                }
            }
            return rc;
        }
    }
}
