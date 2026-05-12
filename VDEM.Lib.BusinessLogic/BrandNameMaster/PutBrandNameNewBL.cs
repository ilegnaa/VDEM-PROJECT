using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.BrandNameMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.BrandNameMaster
{
    public class PutBrandNameNewBL : BusinessLogicBC
    {
        public PutBrandNameNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new area main master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutBrandNameNew(ref PutBrandNameNewIP ip, ref PutBrandNameNewOP op)
        {
            

            if (ip.brandNameMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.brandNameMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_BRAND_NAME> tmp = new List<TB_M_BRAND_NAME>();
            whereCondition = " Where BRAND_CODE = '" + ip.brandNameMaster.BRAND_CODE + "' AND PK_ID_PLANT = " + ip.brandNameMaster.PK_ID_PLANT;
            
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

            List<TB_M_BRAND_NAME> tmp_Name = new List<TB_M_BRAND_NAME>();
            whereCondition = " Where BRAND_NAME = '" + ip.brandNameMaster.BRAND_NAME + "' AND PK_ID_PLANT = " + ip.brandNameMaster.PK_ID_PLANT;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmp_Name);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmp_Name.Count > 0)
            {
                op.returnValue = -3;
                op.returnMessage = "Duplicate Brand Name";
                return -1;
            }

            List<TB_M_BRAND_NAME> tmpBrandName = new List<TB_M_BRAND_NAME>();
            ip.brandNameMaster.UPDATE_DATE = DateTime.Now;
            ip.brandNameMaster.CREATED_DATE = DateTime.Now;
            ip.brandNameMaster.IS_ACTIVE = true;
            tmpBrandName.Add(ip.brandNameMaster);
            log.Info("SavingObject :  " + Serialize(tmpBrandName));
            rc = dbc.Save(ref errorMessage, ref tmpBrandName);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.brandNameMaster = tmpBrandName[0];
            return rc;
        }
    }
}
