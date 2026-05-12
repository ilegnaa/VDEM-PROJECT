using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.InspCheckItemMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.InspCheckItemMaster
{
    public class PutInspCheckItemNewBL : BusinessLogicBC
    {
        public PutInspCheckItemNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new area master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutInspCheckItemNew(ref PutInspCheckItemNewIP ip, ref PutInspCheckItemNewOP op)
        {
            
            string oTempFilePath = string.Empty;

            //if (ip.inspCheckItemMaster.PK_ID != 0)
            //{
            //    op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.inspCheckItemMaster.PK_ID.ToString();
            //    op.returnValue = -1;
            //    return -1;
            //}

            List<TB_M_INSP_CHECKITEM> tmp = new List<TB_M_INSP_CHECKITEM>();
            whereCondition = " Where PK_ID_VEHICLE_AREA = " + ip.inspCheckItemMaster.PK_ID_VEHICLE_AREA + " and PK_ID_AREA_MAIN = " + ip.inspCheckItemMaster.PK_ID_AREA_MAIN + " and VEHICLE_INSPECTION_CHECK_ITEM = '" + ip.inspCheckItemMaster.VEHICLE_INSPECTION_CHECK_ITEM.Replace("'", "''") + "' and PK_ID_MODEL_CODE = " + ip.inspCheckItemMaster.PK_ID_MODEL_CODE + " and PK_ID_DIVISION = " + ip.inspCheckItemMaster.PK_ID_DIVISION;

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmp);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmp.Count > 0)
            {
                op.returnValue = -5;
                op.returnMessage = "Duplicate Entry";
                return -1;
            }

            List<TB_M_INSP_CHECKITEM> tmpInspCheckItem = new List<TB_M_INSP_CHECKITEM>();
            ip.inspCheckItemMaster.PHOTO_PATH = "";
            ip.inspCheckItemMaster.UPDATE_DATE = DateTime.Now;
            ip.inspCheckItemMaster.CREATED_DATE = DateTime.Now;
            ip.inspCheckItemMaster.IS_ACTIVE = true;
            ip.inspCheckItemMaster.IS_PHOTOGRID = false;
            ip.inspCheckItemMaster.MANUFACTURING_PROCESS_CATEGORY = string.Empty;
            tmpInspCheckItem.Add(ip.inspCheckItemMaster);
            rc = dbc.Save(ref errorMessage, ref tmpInspCheckItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.inspCheckItemMaster = tmpInspCheckItem[0];

            if (!string.IsNullOrEmpty(ip.photoFile))
            {
                List<TB_M_INSP_CHECKITEM> tmpInspCheck = new List<TB_M_INSP_CHECKITEM>();

                oTempFilePath =  ip.checkItemImagePath + op.inspCheckItemMaster.PK_ID + "_CheckItem" + ".jpg";
                byte[] imgarr = Convert.FromBase64String(ip.photoFile);
                System.IO.File.WriteAllBytes(oTempFilePath, imgarr);

                tmpInspCheck.Add(op.inspCheckItemMaster);
                tmpInspCheck[0].PHOTO_PATH = ip.checkItemImagePath + op.inspCheckItemMaster.PK_ID + "_CheckItem" + ".jpg";
                rc = dbc.Save(ref errorMessage, ref tmpInspCheck);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                op.inspCheckItemMaster = tmpInspCheck[0];
            }

            return rc;
        }
    }
}
