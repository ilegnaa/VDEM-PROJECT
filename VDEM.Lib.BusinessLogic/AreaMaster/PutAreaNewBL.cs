using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.AreaMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.AreaMaster
{
    public class PutAreaNewBL : BusinessLogicBC
    {
        public PutAreaNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new area master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutAreaNew(ref PutAreaNewIP ip, ref PutAreaNewOP op)
        {
            string oTempFilePath = string.Empty;
            
            if (ip.areaMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.areaMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_AREA_MASTER> tmp = new List<TB_M_AREA_MASTER>();
            whereCondition = " Where AREA_CODE = '" + ip.areaMaster.AREA_CODE + "' and PK_ID_DIVISION = " + ip.areaMaster.PK_ID_DIVISION; 
            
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
                op.returnValue = -2;
                op.returnMessage = "Duplicate Code Entry";
                return -1;
            }

            List<TB_M_AREA_MASTER> tmpName = new List<TB_M_AREA_MASTER>();
            whereCondition = "Where AREA_NAME = '" + ip.areaMaster.AREA_NAME + "' and PK_ID_DIVISION = " + ip.areaMaster.PK_ID_DIVISION;

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpName);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpName.Count > 0)
            {
                op.returnValue = -3;
                op.returnMessage = "Duplicate Area Name";
                return -1;
            }

            TB_M_AREA_MASTER tmpAreaCd = new TB_M_AREA_MASTER();
            whereCondition = "order by PK_ID desc";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpAreaCd);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            string code = "VAE";
            int number = 0;
            if (tmpAreaCd.AREA_CODE != null)
            {
                number = Convert.ToInt32(tmpAreaCd.AREA_CODE.Replace("VAE", ""));
            }
            int incrementednumber = number + 1;
            if (incrementednumber < 10)
            {
                code = code.PadRight(4, '0');
            }
            code = code + incrementednumber.ToString();

            List<TB_M_AREA_MASTER> tmpArea = new List<TB_M_AREA_MASTER>();
            ip.areaMaster.PHOTO_PATH = "";
            ip.areaMaster.UPDATE_DATE = DateTime.Now;
            ip.areaMaster.CREATED_DATE = DateTime.Now;
            ip.areaMaster.IS_ACTIVE = true;
            ip.areaMaster.AREA_CODE = code;
            tmpArea.Add(ip.areaMaster);
            log.Info("SavingObject :  " + Serialize(tmpArea));
            rc = dbc.Save(ref errorMessage, ref tmpArea);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.areaMaster = tmpArea[0];

            if (!string.IsNullOrEmpty(ip.photoFile)) 
            {
                List<TB_M_AREA_MASTER> tmpArea1 = new List<TB_M_AREA_MASTER>();

                oTempFilePath = ip.areaImagePath + op.areaMaster.PK_ID + "_Area" + ".jpg";
                byte[] imgarr = Convert.FromBase64String(ip.photoFile);
                System.IO.File.WriteAllBytes(oTempFilePath, imgarr);

                tmpArea1.Add(op.areaMaster);
                tmpArea1[0].PHOTO_PATH = ip.areaImagePath + op.areaMaster.PK_ID + "_Area" + ".jpg";
                rc = dbc.Save(ref errorMessage, ref tmpArea1);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                op.areaMaster = tmpArea1[0];
            }

            return rc;
        }
    }
}
