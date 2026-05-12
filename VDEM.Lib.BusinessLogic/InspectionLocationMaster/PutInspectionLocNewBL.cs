using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.InspectionLocationMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.InspectionLocationMaster
{
    public class PutInspectionLocNewBL : BusinessLogicBC
    {
        public PutInspectionLocNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new role master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutInspectionLocNew(ref PutInspectionLocNewIP ip, ref PutInspectionLocNewOP op)
        {
            
            if (ip.inspectionLocMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.inspectionLocMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            //List<TB_M_RE_INSPECTION_LOC_MASTER> tmp = new List<TB_M_RE_INSPECTION_LOC_MASTER>();
            //whereCondition = " Where RE_INSPECTION_LOC_CD = '" + ip.inspectionLocMaster.RE_INSPECTION_LOC_CD + "'";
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

            List<TB_M_RE_INSPECTION_LOC_MASTER> tmp_Name = new List<TB_M_RE_INSPECTION_LOC_MASTER>();
            whereCondition = " Where PK_ID_DIVISION = " + ip.inspectionLocMaster.PK_ID_DIVISION + " and RE_INSPECTION_LOC_NAME = '" + ip.inspectionLocMaster.RE_INSPECTION_LOC_NAME + "'";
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
                op.returnMessage = "Duplicate Re Insp Location Name";
                return -1;
            }

            TB_M_RE_INSPECTION_LOC_MASTER newCode = new TB_M_RE_INSPECTION_LOC_MASTER();
            whereCondition = "order by PK_ID desc";
            rc = dbc.Select(ref errorMessage, whereCondition, ref newCode);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            string code = "REIN";
            int number = Convert.ToInt32(newCode.RE_INSPECTION_LOC_CD.Replace("REIN", ""));
            int incrementednumber = number + 1;
            if (incrementednumber < 10)
            {
                code = code.PadRight(5, '0');
            }
            code = code + incrementednumber.ToString();

            List<TB_M_RE_INSPECTION_LOC_MASTER> tmpInspectionLocMaster = new List<TB_M_RE_INSPECTION_LOC_MASTER>();
            ip.inspectionLocMaster.CREATED_DATE = DateTime.Now;
            ip.inspectionLocMaster.UPDATE_DATE = DateTime.Now;
            ip.inspectionLocMaster.IS_ACTIVE = true;
            ip.inspectionLocMaster.RE_INSPECTION_LOC_CD = code;

            tmpInspectionLocMaster.Add(ip.inspectionLocMaster);
            rc = dbc.Save(ref errorMessage, ref tmpInspectionLocMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.inspectionLocMaster = tmpInspectionLocMaster[0];
            return rc;
        }
    }
}
