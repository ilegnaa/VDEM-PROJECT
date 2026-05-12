using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DefectPriorityMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.DefectPriorityMaster
{
    public class PutDefectPriorityNewBL : BusinessLogicBC
    {
        public PutDefectPriorityNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new DefectPriority master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutDefectPriorityNew(ref PutDefectPriorityNewIP ip, ref PutDefectPriorityNewOP op)
        {
            
            if (ip.defectPriorityMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.defectPriorityMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            //List<TB_M_DEFECT_PRIORITY_MASTER> tmp = new List<TB_M_DEFECT_PRIORITY_MASTER>();
            //whereCondition = " Where DEFECT_PRIORITY_CODE = '" + ip.defectPriorityMaster.DEFECT_PRIORITY_CODE + "'";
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

            List<TB_M_DEFECT_PRIORITY_MASTER> tmp_Name = new List<TB_M_DEFECT_PRIORITY_MASTER>();
            whereCondition = " Where DEFECT_PRIORITY_NAME = '" + ip.defectPriorityMaster.DEFECT_PRIORITY_NAME + "' AND PK_ID_PLANT = " + ip.defectPriorityMaster.PK_ID_PLANT;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmp_Name);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmp_Name.Count > 0)
            {
                op.returnValue = -7;
                op.returnMessage = "Duplicate Priority Name";
                return -1;
            }

            List<TB_M_DEFECT_PRIORITY_MASTER> tmpdef = new List<TB_M_DEFECT_PRIORITY_MASTER>();
            whereCondition = " Where DISPLAY_SEQUENCE = " + ip.defectPriorityMaster.DISPLAY_SEQUENCE + " AND PK_ID_PLANT = " + ip.defectPriorityMaster.PK_ID_PLANT;
            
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

            TB_M_DEFECT_PRIORITY_MASTER newCode = new TB_M_DEFECT_PRIORITY_MASTER();
            whereCondition = "order by PK_ID desc";
            rc = dbc.Select(ref errorMessage, whereCondition, ref newCode);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            string code = "CP";
            int number = Convert.ToInt32(newCode.DEFECT_PRIORITY_CODE.Replace("CP", ""));
            int incrementednumber = number + 1;
            if (incrementednumber < 10)
            {
                code = code.PadRight(3, '0');
            }
            code = code + incrementednumber.ToString();

            List<TB_M_DEFECT_PRIORITY_MASTER> tmpDefectPriority = new List<TB_M_DEFECT_PRIORITY_MASTER>();
            ip.defectPriorityMaster.CREATED_DATE = DateTime.Now;
            ip.defectPriorityMaster.UPDATE_DATE = DateTime.Now;
            ip.defectPriorityMaster.IS_ACTIVE = true;
            ip.defectPriorityMaster.DEFECT_PRIORITY_CODE = code;

            tmpDefectPriority.Add(ip.defectPriorityMaster);
            rc = dbc.Save(ref errorMessage, ref tmpDefectPriority);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.defectPriorityMaster = tmpDefectPriority[0];

            if (!string.IsNullOrEmpty(ip.photoFile))
            {
                string oTempFilePath = string.Empty;

                List<TB_M_DEFECT_PRIORITY_MASTER> tmpDefPrior = new List<TB_M_DEFECT_PRIORITY_MASTER>();

                oTempFilePath = ip.defPriorImagePath + op.defectPriorityMaster.PK_ID + "_defPr" + ".jpg";
                byte[] imgarr = Convert.FromBase64String(ip.photoFile);
                System.IO.File.WriteAllBytes(oTempFilePath, imgarr);

                tmpDefPrior.Add(op.defectPriorityMaster);
                tmpDefPrior[0].PHOTO_PATH = ip.defPriorImagePath + op.defectPriorityMaster.PK_ID + "_defPr" + ".jpg";
                rc = dbc.Save(ref errorMessage, ref tmpDefPrior);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                op.defectPriorityMaster = tmpDefPrior[0];
            }

            return rc;
        }
    }
}
