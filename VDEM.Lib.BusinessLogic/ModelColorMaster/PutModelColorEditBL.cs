using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ModelColorMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.ModelColorMaster
{
    public class PutModelColorEditBL : BusinessLogicBC
    {
        public PutModelColorEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a area master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutModelColorEdit(ref PutModelColorEditIP ip, ref PutModelColorEditOP op)
        {
            
            if (ip.modelColorMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.modelColorMaster.PK_ID.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_M_MODEL_COLOR> tmpModelColor = new List<TB_M_MODEL_COLOR>();
            whereCondition = "WHERE PK_ID = " + ip.modelColorMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpModelColor);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpModelColor.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.modelColorMaster.PK_ID.ToString();
                op.returnValue = -2;
                log.Error("Error: " + op.returnMessage);
                return -2;
            }

            if (ip.modelColorMaster.VEHICLE_COLOR_CODE != tmpModelColor[0].VEHICLE_COLOR_CODE)
            {
                List<TB_M_MODEL_COLOR> tmp = new List<TB_M_MODEL_COLOR>();
                whereCondition = " Where VEHICLE_COLOR_CODE = '" + ip.modelColorMaster.VEHICLE_COLOR_CODE + "'";
                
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
                    op.returnMessage = "Duplicate Code Entry";
                    log.Error("Error: " + op.returnMessage);
                    return -1;
                }
            }

            tmpModelColor[0].PK_ID_PLANT = ip.modelColorMaster.PK_ID_PLANT;
            tmpModelColor[0].PK_ID_MODEL = ip.modelColorMaster.PK_ID_MODEL;
            tmpModelColor[0].PK_ID_KATASHIKI = ip.modelColorMaster.PK_ID_KATASHIKI;
            tmpModelColor[0].PK_ID_SUFFIX = ip.modelColorMaster.PK_ID_SUFFIX;
            tmpModelColor[0].VEHICLE_COLOR_CODE = ip.modelColorMaster.VEHICLE_COLOR_CODE;
            tmpModelColor[0].IS_ACTIVE = ip.modelColorMaster.IS_ACTIVE;
            tmpModelColor[0].UPDATE_BY = ip.modelColorMaster.UPDATE_BY;
            tmpModelColor[0].UPDATE_DATE = DateTime.Now;

            rc = dbc.Save(ref errorMessage, ref tmpModelColor);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.modelColorMaster = tmpModelColor[0];

            return rc;
        }
    }
}
