using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ModelColorMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.ModelColorMaster
{
    public class PutModelColorListBL : BusinessLogicBC
    {
        public PutModelColorListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a list of model color
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutModelColorList(ref PutModelColorListIP ip, ref PutModelColorListOP op)
        {

            List<TB_M_MODEL_COLOR> tmpModelClrList = new List<TB_M_MODEL_COLOR>();
            for (int i = 0; i < ip.modelColorMaster.Count; i++)
            {
                ip.modelColorMaster[i].UPDATE_BY = "Chethan";
                ip.modelColorMaster[i].UPDATE_DATE = DateTime.Now;
                ip.modelColorMaster[i].CREATED_DATE = DateTime.Now;
                ip.modelColorMaster[i].CREATED_BY = "Chethan";
                ip.modelColorMaster[i].IS_ACTIVE = true;
            }
            tmpModelClrList = ip.modelColorMaster;

            rc = dbc.Save(ref errorMessage, ref tmpModelClrList);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.modelColorMaster = tmpModelClrList;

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
