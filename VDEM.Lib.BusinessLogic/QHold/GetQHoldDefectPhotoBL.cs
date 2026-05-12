using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.QHold;


namespace VDEM.Lib.BusinessLogic.QHold
{
    public class GetQHoldDefectPhotoBL: BusinessLogicBC
    {
        public GetQHoldDefectPhotoBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        public int GetQHoldDefectPhoto(ref GetQHoldDefectPhotoIP ip, ref GetQHoldDefectPhotoOP op)
        {
            TB_M_REASON_QHOLD tmpQHoldDefect = new TB_M_REASON_QHOLD();
            whereCondition = " Where PK_ID = " + ip.pkId;

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpQHoldDefect);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (!string.IsNullOrWhiteSpace(tmpQHoldDefect.DEFECT_IMAGE))
            {
                System.IO.FileInfo syncFile = new System.IO.FileInfo(tmpQHoldDefect.DEFECT_IMAGE);

                if (syncFile.Exists)
                {
                    byte[] filebyteArr = System.IO.File.ReadAllBytes(tmpQHoldDefect.DEFECT_IMAGE);
                    op.defectImage = Convert.ToBase64String(filebyteArr);
                }
            }
            return rc;
        }
    }
}
