using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ProcessMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.ProcessMaster
{
    public class PutProcessNewBL : BusinessLogicBC
    {
        public PutProcessNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new Process.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutProcessNew(ref PutProcessNewIP ip, ref PutProcessNewOP op)
        {

            if (ip.processMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.processMaster.PK_ID.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_M_PROCESS_MASTER> tmp = new List<TB_M_PROCESS_MASTER>();
            whereCondition = " Where PROCESS_CODE = '" + ip.processMaster.PROCESS_CODE + "'";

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
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_M_PROCESS_MASTER> tmp_Name = new List<TB_M_PROCESS_MASTER>();
            whereCondition = " Where PROCESS_NAME = '" + ip.processMaster.PROCESS_NAME + "' AND PK_ID_DIVISION = " + ip.processMaster.PK_ID_DIVISION;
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
                op.returnMessage = "Duplicate Process Name";
                return -1;
            }

            List<TB_M_PROCESS_MASTER> tmpProcess = new List<TB_M_PROCESS_MASTER>();
            ip.processMaster.CREATED_DATE = DateTime.Now;
            ip.processMaster.UPDATE_DATE = DateTime.Now;
            ip.processMaster.PROCESS_QR_CODE = "QRCODE";
            ip.processMaster.IS_ACTIVE = true;
            if(ip.processMaster.IS_MANDATORY == true)
            {
                ip.processMaster.IS_MANDATORY_DATE = DateTime.Now;
            }

            tmpProcess.Add(ip.processMaster);

            rc = dbc.Save(ref errorMessage, ref tmpProcess);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            TB_M_LINE_MASTER tmpLine = new TB_M_LINE_MASTER();
            whereCondition = " Where PK_ID = " + ip.processMaster.PK_ID_LINE;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLine);

            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if (tmpLine.IS_MULTILINE == true || tmpLine.IS_MULTILINE == false)
            {

                List<TB_M_UNDERBODY_PROCESS> tmpUnderProcess = new List<TB_M_UNDERBODY_PROCESS>();
                whereCondition = " Where PK_ID_LINE = " + ip.processMaster.PK_ID_LINE;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpUnderProcess);

                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                TB_M_UNDERBODY_PROCESS tmpUnderProces1 = new TB_M_UNDERBODY_PROCESS();
                tmpUnderProces1.PROCESS_CODE = ip.processMaster.PROCESS_CODE;
                tmpUnderProces1.PK_ID_LINE = ip.processMaster.PK_ID_LINE;

                if (tmpUnderProcess.Count > 0)
                {
                    tmpUnderProces1.IS_PREVIOUS_SCAN = false;
                }
                else
                {
                    tmpUnderProces1.IS_PREVIOUS_SCAN = true;
                }
                rc = dbc.Save(ref errorMessage, ref tmpUnderProces1);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

            }

            op.processMaster = tmpProcess[0];
            return rc;

        }

    }
}
