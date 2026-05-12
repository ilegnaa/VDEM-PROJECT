using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SuffixMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.SuffixMaster
{
    public class PutSuffixListBL : BusinessLogicBC
    {
        public PutSuffixListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a list of suffix
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutSuffixList(ref PutSuffixListIP ip, ref PutSuffixListOP op)
        {

            List<TB_M_SUFFIX_MASTER> tmpSuffixList = new List<TB_M_SUFFIX_MASTER>();
            for (int i = 0; i < ip.suffixMaster.Count; i++)
            {
                ip.suffixMaster[i].UPDATE_BY = "Chethan";
                ip.suffixMaster[i].UPDATE_DATE = DateTime.Now;
                ip.suffixMaster[i].CREATED_DATE = DateTime.Now;
                ip.suffixMaster[i].CREATED_BY = "Chethan";
                ip.suffixMaster[i].IS_ACTIVE = true;
                ip.suffixMaster[i].VEHICLE_SUFFIX_QR_CODE = "qr";
            }
            tmpSuffixList = ip.suffixMaster;

            rc = dbc.Save(ref errorMessage, ref tmpSuffixList);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.suffixMaster = tmpSuffixList;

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

            List<TB_M_MODEL_COLOR> tmpModelColor = new List<TB_M_MODEL_COLOR>();


            for (int i = 0; i < op.suffixMaster.Count; i++)
            {
                TB_M_MODEL_COLOR modelColor1 = new TB_M_MODEL_COLOR
                {
                    PK_ID_PLANT = op.suffixMaster[i].PK_ID_PLANT,
                    PK_ID_MODEL = op.suffixMaster[i].PK_ID_MODEL,
                    PK_ID_KATASHIKI = op.suffixMaster[i].PK_ID_KATASHIKI,

                    PK_ID_SUFFIX = op.suffixMaster[i].PK_ID,
                    VEHICLE_COLOR_CODE = "NO COLOR",
                    IS_ACTIVE = op.suffixMaster[i].IS_ACTIVE,

                    CREATED_BY = "TKM00545",
                    CREATED_DATE = DateTime.Now,
                    UPDATE_BY = "TKM00545",
                    UPDATE_DATE = DateTime.Now

                };

                tmpModelColor.Add(modelColor1);
            }
               

            rc = dbc.Save(ref errorMessage, ref tmpModelColor);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }


            return rc;
        }
    }
}
