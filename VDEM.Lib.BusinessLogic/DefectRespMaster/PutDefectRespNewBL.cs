using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DefectRespMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.DefectRespMaster
{
    public class PutDefectRespNewBL : BusinessLogicBC
    {
        public PutDefectRespNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new defectResp master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutDefectRespNew(ref PutDefectRespNewIP ip, ref PutDefectRespNewOP op)
        {
            
            if (ip.defectRespMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.defectRespMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_DEFECT_RESP_MASTER> tmp = new List<TB_M_DEFECT_RESP_MASTER>();
            whereCondition = " Where DEFECT_RESP_SHOP_CD = '" + ip.defectRespMaster.DEFECT_RESP_SHOP_CD + "' AND PK_ID_PLANT = " + ip.defectRespMaster.PK_ID_PLANT;
            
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
                return -1;
            }

            List<TB_M_DEFECT_RESP_MASTER> tmpdef = new List<TB_M_DEFECT_RESP_MASTER>();
            whereCondition = " Where DISPLAY_SEQUENCE = " + ip.defectRespMaster.DISPLAY_SEQUENCE + " AND PK_ID_PLANT = " + ip.defectRespMaster.PK_ID_PLANT;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpdef);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpdef.Count > 0)
            {
                op.returnValue = -6;
                op.returnMessage = "Duplicate Sequence";
                return -1;
            }

            List<TB_M_DEFECT_RESP_MASTER> tmp_Name = new List<TB_M_DEFECT_RESP_MASTER>();
            whereCondition = " Where DEFECT_RESP_SHOP_NAME = '" + ip.defectRespMaster.DEFECT_RESP_SHOP_NAME + "' AND PK_ID_PLANT = " + ip.defectRespMaster.PK_ID_PLANT;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmp);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmp.Count > 0)
            {
                op.returnValue = -7;
                op.returnMessage = "Duplicate Responsibility Name";
                return -1;
            }

            List<TB_M_DEFECT_RESP_MASTER> tmpDefectResp = new List<TB_M_DEFECT_RESP_MASTER>();
            ip.defectRespMaster.UPDATE_DATE = DateTime.Now;
            ip.defectRespMaster.CREATED_DATE = DateTime.Now;
            ip.defectRespMaster.IS_ACTIVE = true;
            tmpDefectResp.Add(ip.defectRespMaster);
            rc = dbc.Save(ref errorMessage, ref tmpDefectResp);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.defectRespMaster = tmpDefectResp[0];
            return rc;
        }
    }
}
