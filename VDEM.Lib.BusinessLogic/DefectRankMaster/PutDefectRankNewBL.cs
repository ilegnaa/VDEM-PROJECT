using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DefectRankMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.DefectRankMaster
{
    public class PutDefectRankNewBL : BusinessLogicBC
    {
        public PutDefectRankNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new defectRank master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutDefectRankNew(ref PutDefectRankNewIP ip, ref PutDefectRankNewOP op)
        {
            
            if (ip.defectRankMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.defectRankMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            //List<TB_M_DEFECT_RANK_MASTER> tmp = new List<TB_M_DEFECT_RANK_MASTER>();
            //whereCondition = " Where DEFECT_RANK_CODE = '" + ip.defectRankMaster.DEFECT_RANK_CODE + "'";
            //rc = dbc.Select(ref errorMessage, whereCondition, ref tmp);
            //if (rc < 0)
            //{
            //    op.returnMessage = errorMessage;
            //    op.returnValue = rc;
            //    return rc;
            //}

            //if (tmp.Count > 0)
            //{
            //    op.returnValue = -5;
            //    op.returnMessage = "Duplicate Code Entry";
            //    return -1;
            //}

            List<TB_M_DEFECT_RANK_MASTER> tmp_Name = new List<TB_M_DEFECT_RANK_MASTER>();
            whereCondition = " Where DEFECT_RANK_NAME = '" + ip.defectRankMaster.DEFECT_RANK_NAME + "' AND PK_ID_PLANT = " + ip.defectRankMaster.PK_ID_PLANT;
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
                op.returnValue = -7;
                op.returnMessage = "Duplicate Rank Name";
                return -1;
            }

            List<TB_M_DEFECT_RANK_MASTER> tmpdef = new List<TB_M_DEFECT_RANK_MASTER>();
            whereCondition = " Where DISPLAY_SEQUENCE = " + ip.defectRankMaster.DISPLAY_SEQUENCE + " AND PK_ID_PLANT = " + ip.defectRankMaster.PK_ID_PLANT;
            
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

            TB_M_DEFECT_RANK_MASTER tmpDefectRankCd = new TB_M_DEFECT_RANK_MASTER();
            whereCondition = "order by PK_ID desc";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectRankCd);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            string code = "DR";
            int number = Convert.ToInt32(tmpDefectRankCd.DEFECT_RANK_CODE.Replace("DR", ""));
            int incrementednumber = number + 1;
            if (incrementednumber < 10)
            {
                code = code.PadRight(3, '0');
            }
            code = code + incrementednumber.ToString();

            List<TB_M_DEFECT_RANK_MASTER> tmpDefectRank = new List<TB_M_DEFECT_RANK_MASTER>();
            ip.defectRankMaster.UPDATE_DATE = DateTime.Now;
            ip.defectRankMaster.CREATED_DATE = DateTime.Now;
            ip.defectRankMaster.IS_ACTIVE = true;
            ip.defectRankMaster.DEFECT_RANK_CODE = code;
            tmpDefectRank.Add(ip.defectRankMaster);
            rc = dbc.Save(ref errorMessage, ref tmpDefectRank);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.defectRankMaster = tmpDefectRank[0];
            return rc;
        }
    }
}
