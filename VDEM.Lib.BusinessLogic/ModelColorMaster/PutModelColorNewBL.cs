using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ModelColorMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.ModelColorMaster
{
    public class PutModelColorNewBL : BusinessLogicBC
    {
        public PutModelColorNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new area master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutModelColorNew(ref PutModelColorNewIP ip, ref PutModelColorNewOP op)
        {
            
            if (ip.modelColorMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.modelColorMaster.PK_ID.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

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

            List<TB_M_MODEL_COLOR> tmpModelColor = new List<TB_M_MODEL_COLOR>();
            ip.modelColorMaster.UPDATE_DATE = DateTime.Now;
            ip.modelColorMaster.CREATED_DATE = DateTime.Now;
            ip.modelColorMaster.IS_ACTIVE = true;
            tmpModelColor.Add(ip.modelColorMaster);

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
