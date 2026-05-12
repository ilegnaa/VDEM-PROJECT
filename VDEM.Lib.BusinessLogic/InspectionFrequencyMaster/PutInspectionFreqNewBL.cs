using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.InspectionFrequencyMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.InspectionFrequencyMaster
{
    public class PutInspectionFreqNewBL : BusinessLogicBC
    {
        public PutInspectionFreqNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new role master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutInspectionFreqNew(ref PutInspectionFreqNewIP ip, ref PutInspectionFreqNewOP op)
        {
            
            if (ip.inspectionFreqMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.inspectionFreqMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            //List<TB_M_INSPECTION_FREQ_MASTER> tmp = new List<TB_M_INSPECTION_FREQ_MASTER>();
            //whereCondition = " Where INSPECTION_FREQUENCY_CD = '" + ip.inspectionFreqMaster.INSPECTION_FREQUENCY_CD + "'";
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

            List<TB_M_INSPECTION_FREQ_MASTER> tmp_Name = new List<TB_M_INSPECTION_FREQ_MASTER>();
            whereCondition = " Where INSPECTION_FREQUENCY_NAME = '" + ip.inspectionFreqMaster.INSPECTION_FREQUENCY_NAME + "' AND PK_ID_PLANT = " + ip.inspectionFreqMaster.PK_ID_PLANT;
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
                op.returnMessage = "Duplicate Insp Frequency Name";
                return -1;
            }

            TB_M_INSPECTION_FREQ_MASTER newCode = new TB_M_INSPECTION_FREQ_MASTER();
            whereCondition = "order by PK_ID desc";
            rc = dbc.Select(ref errorMessage, whereCondition, ref newCode);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            string code = "INF";
            int number = Convert.ToInt32(newCode.INSPECTION_FREQUENCY_CD.Replace("INF", ""));
            int incrementednumber = number + 1;
            if (incrementednumber < 10)
            {
                code = code.PadRight(4, '0');
            }
            code = code + incrementednumber.ToString();

            List<TB_M_INSPECTION_FREQ_MASTER> tmpInspectionFreqMaster = new List<TB_M_INSPECTION_FREQ_MASTER>();
            ip.inspectionFreqMaster.CREATED_DATE = DateTime.Now;
            ip.inspectionFreqMaster.UPDATE_DATE = DateTime.Now;
            ip.inspectionFreqMaster.IS_ACTIVE = true;
            ip.inspectionFreqMaster.INSPECTION_FREQUENCY_CD = code;

            tmpInspectionFreqMaster.Add(ip.inspectionFreqMaster);

            rc = dbc.Save(ref errorMessage, ref tmpInspectionFreqMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.inspectionFreqMaster = tmpInspectionFreqMaster[0];
            return rc;
        }
    }
}
