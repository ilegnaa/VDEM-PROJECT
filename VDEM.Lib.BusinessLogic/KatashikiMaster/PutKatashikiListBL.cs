using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.KatashikiMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.KatashikiMaster
{
    public class PutKatashikiListBL : BusinessLogicBC
    {
        public PutKatashikiListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a list of katashiki
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutKatashikiList(ref PutKatashikiListIP ip, ref PutKatashikiListOP op)
        {

            List<TB_M_KATASHIKI_MASTER> tmpKatashikiList = new List<TB_M_KATASHIKI_MASTER>();
            for (int i = 0; i < ip.katashikiMaster.Count; i++)
            {
                ip.katashikiMaster[i].UPDATE_BY = "Chethan";
                ip.katashikiMaster[i].UPDATE_DATE = DateTime.Now;
                ip.katashikiMaster[i].CREATED_DATE = DateTime.Now;
                ip.katashikiMaster[i].CREATED_BY = "Chethan";
                ip.katashikiMaster[i].IS_ACTIVE = true;
                ip.katashikiMaster[i].DATA_SOURCE = "ds";
                ip.katashikiMaster[i].UPLOAD_FILE_PATH = "path";
            }
            tmpKatashikiList = ip.katashikiMaster;

            rc = dbc.Save(ref errorMessage, ref tmpKatashikiList);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.katashikiMaster = tmpKatashikiList;

            //List<TB_M_INSP_CHECKITEM> tmpInspCheck = new List<TB_M_INSP_CHECKITEM>();

            //oTempFilePath = ip.applicationPath + ip.checkItemImagePath + op.inspCheckItemMaster.PK_ID + ".jpg";
            //byte[] imgarr = Convert.FromBase64String(ip.photoFile);
            //System.IO.File.WriteAllBytes(oTempFilePath, imgarr);

            //tmpInspCheck.Add(op.inspCheckItemMaster);
            //tmpInspCheck[0].PHOTO_PATH = ip.checkItemImagePath +  op.inspCheckItemMaster.PK_ID + ".jpg";
            //rc = dbc.Save(ref errorMessage, ref tmpInspCheck);
            //if (rc < 0)
            //{
            //    op.returnMessage = errorMessage;
            //    op.returnValue = rc;
            //    return rc;
            //}

            //op.inspCheckItemMaster = tmpInspCheck[0];

            return rc;
        }
    }
}
