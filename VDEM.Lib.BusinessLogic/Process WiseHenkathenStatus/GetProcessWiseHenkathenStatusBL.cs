using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.HenkathenMaster;
using VDEM.Lib.Interface.Process_WiseHenkathenStatus;
using VDEM.Lib.Interface.ProcessWiseHenkathenStatus;

namespace VDEM.Lib.BusinessLogic.Process_WiseHenkathenStatus
{
    public class GetProcessWiseHenkathenStatusBL :BusinessLogicBC
    {
        public GetProcessWiseHenkathenStatusBL(ref DBConnection dbco)
            {
            dbc = dbco;
        }
        public int GetProcessWiseHenkathenStatus(ref GetProcessWiseHenkathenListIP ip, ref GetProcessWiseHenkathenStatusOP op)
        {
            List<TB_M_PLANT_MASTER> tmpPlant = new List<TB_M_PLANT_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by PLANT_NAME ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpPlant);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.plantMaster = tmpPlant;

            List<TB_M_DIVISION_MASTER> tmpDivision = new List<TB_M_DIVISION_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by DIVISION_NAME ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDivision);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.divisionMaster = tmpDivision;

            List<TB_M_LINE_MASTER> tmpLine = new List<TB_M_LINE_MASTER>();
            whereCondition = "Where PK_ID>0 and IS_ACTIVE=1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLine);
            if (rc < 0)
            {
                log.Error("Error:" + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.lineMaster = tmpLine;

            List<TB_M_GROUP_MASTER> tmpgroup = new List<TB_M_GROUP_MASTER>();
            whereCondition = "Where PK_ID>0 and IS_ACTIVE=1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpgroup);
            if (rc < 0)
            {
                log.Error("Error:" + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.groupMaster = tmpgroup;

            List<TB_M_PROCESS_MASTER> tmpProcess = new List<TB_M_PROCESS_MASTER>();
            whereCondition = "Where PK_ID>0 and IS_ACTIVE=1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpProcess);
            if (rc < 0)
            {
                log.Error("Error:" + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.processMaster = tmpProcess;

            List<TB_M_SHIFT_MASTER> tmpshift = new List<TB_M_SHIFT_MASTER>();
            whereCondition = "Where PK_ID>0 and IS_ACTIVE=1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpshift);
            if (rc < 0)
            {
                log.Error("Error:" + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.shiftMaster = tmpshift;

            List<TB_M_HENKATHEN_CATEGORY> tmpCategory = new List<TB_M_HENKATHEN_CATEGORY>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by PK_ID ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCategory);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.henkathenCategory = tmpCategory;
            return rc;
        }
    }
}
