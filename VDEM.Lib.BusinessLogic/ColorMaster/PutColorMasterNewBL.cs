using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ColorMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.ColorMaster
{
    public class PutColorMasterNewBL : BusinessLogicBC
    {
        public PutColorMasterNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new Color master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutColorMasterNew(ref PutColorMasterNewIP ip, ref PutColorMasterNewOP op)
        {
            

            if (ip.colorMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.colorMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_COLOR_MASTER> tmp = new List<TB_M_COLOR_MASTER>();
            whereCondition = " Where COLOR_CODE = '" + ip.colorMaster.COLOR_CODE + "' AND PK_ID_PLANT = " + ip.colorMaster.PK_ID_PLANT;
            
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

            List<TB_M_COLOR_MASTER> tmp_Name = new List<TB_M_COLOR_MASTER>();
            whereCondition = " Where COLOR_NAME = '" + ip.colorMaster.COLOR_NAME + "' AND PK_ID_PLANT = " + ip.colorMaster.PK_ID_PLANT;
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
                op.returnMessage = "Duplicate Color Name";
                return -1;
            }


            List<TB_M_COLOR_MASTER> tmpColorMaster = new List<TB_M_COLOR_MASTER>();
            ip.colorMaster.UPDATE_DATE = DateTime.Now;
            ip.colorMaster.CREATED_DATE = DateTime.Now;
            ip.colorMaster.IS_ACTIVE = true;
            tmpColorMaster.Add(ip.colorMaster);

            rc = dbc.Save(ref errorMessage, ref tmpColorMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.colorMaster = tmpColorMaster[0];
            return rc;
        }
    }
}
