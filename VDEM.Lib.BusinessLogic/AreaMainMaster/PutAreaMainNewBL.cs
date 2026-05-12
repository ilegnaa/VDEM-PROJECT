using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.AreaMainMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.AreaMainMaster
{
    public class PutAreaMainNewBL : BusinessLogicBC
    {
        public PutAreaMainNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new area main master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutAreaMainNew(ref PutAreaMainNewIP ip, ref PutAreaMainNewOP op)
        {
            
            if (ip.areaMainMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.areaMainMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            //List<TB_M_AREA_MAIN> tmp = new List<TB_M_AREA_MAIN>();
            //whereCondition = " Where AREA_MAIN_CODE = '" + ip.areaMainMaster.AREA_MAIN_CODE + "'";
            //rc = dbc.Select(ref errorMessage, whereCondition, ref tmp);
            //if (rc < 0)
            //{
            //    op.returnMessage = errorMessage;
            //    op.returnValue = rc;
            //    return rc;
            //}

            //if (tmp.Count > 0)
            //{
            //    op.returnValue = -2;
            //    op.returnMessage = "Duplicate Code Entry";
            //    return -1;
            //}

            List<TB_M_AREA_MAIN> tmp_Name = new List<TB_M_AREA_MAIN>();
            whereCondition = " Where AREA_MAIN_NAME = '" + ip.areaMainMaster.AREA_MAIN_NAME + "' AND PK_ID_PLANT = " + ip.areaMainMaster.PK_ID_PLANT;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmp_Name);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmp_Name.Count > 0)
            {
                op.returnValue = -3;
                op.returnMessage = "Duplicate Area Name";
                return -1;
            }

            TB_M_AREA_MAIN tmpArea = new TB_M_AREA_MAIN();
            whereCondition = "order by PK_ID desc";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpArea);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            string code = "VAM";
            int number = Convert.ToInt32(tmpArea.AREA_MAIN_CODE.Replace("VAM", ""));
            int incrementednumber = number + 1;
            if (incrementednumber < 10)
            {
                code = code.PadRight(4, '0');
            }
            code = code + incrementednumber.ToString();

            List<TB_M_AREA_MAIN> tmpAreaMain = new List<TB_M_AREA_MAIN>();
            ip.areaMainMaster.UPDATE_DATE = DateTime.Now;
            ip.areaMainMaster.CREATED_DATE = DateTime.Now;
            ip.areaMainMaster.IS_ACTIVE = true;
            ip.areaMainMaster.AREA_MAIN_CODE = code;
            tmpAreaMain.Add(ip.areaMainMaster);
            log.Info("SavingObject :  " + Serialize(tmpAreaMain));
            rc = dbc.Save(ref errorMessage, ref tmpAreaMain);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.areaMainMaster = tmpAreaMain[0];
            return rc;
        }
    }
}
