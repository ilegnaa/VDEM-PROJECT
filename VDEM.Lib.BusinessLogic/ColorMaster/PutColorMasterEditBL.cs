using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ColorMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.ColorMaster
{
    public class PutColorMasterEditBL : BusinessLogicBC
    {
        public PutColorMasterEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a Area Main master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutColorMasterEdit(ref PutColorMasterEditIP ip, ref PutColorMasterEditOP op)
        {
            

            if (ip.colorMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.colorMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_COLOR_MASTER> tmpColorMaster = new List<TB_M_COLOR_MASTER>();
            whereCondition = "WHERE PK_ID = " + ip.colorMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpColorMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpColorMaster.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.colorMaster.PK_ID.ToString();
                op.returnValue = -2;
                return -2;
            }

            if (ip.colorMaster.COLOR_CODE != tmpColorMaster[0].COLOR_CODE)
            {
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
            }

            if (ip.colorMaster.COLOR_NAME.ToUpper() != tmpColorMaster[0].COLOR_NAME.ToUpper())
            {
                List<TB_M_COLOR_MASTER> tmp = new List<TB_M_COLOR_MASTER>();
                whereCondition = " Where COLOR_NAME = '" + ip.colorMaster.COLOR_NAME + "' AND PK_ID_PLANT = " + ip.colorMaster.PK_ID_PLANT;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmp);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                if (tmp.Count > 0)
                {
                    op.returnValue = -3;
                    op.returnMessage = "Duplicate Color Name";
                    return -1;
                }
            }
            tmpColorMaster[0].PK_ID_PLANT = ip.colorMaster.PK_ID_PLANT;
            tmpColorMaster[0].COLOR_CODE = ip.colorMaster.COLOR_CODE;
            tmpColorMaster[0].COLOR_NAME = ip.colorMaster.COLOR_NAME;
            tmpColorMaster[0].IS_ACTIVE = ip.colorMaster.IS_ACTIVE;
            tmpColorMaster[0].UPDATE_BY = ip.colorMaster.UPDATE_BY;
            tmpColorMaster[0].UPDATE_DATE = DateTime.Now;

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
