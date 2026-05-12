using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.GroupMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.GroupMaster
{
    public class PutGroupNewBL : BusinessLogicBC
    {
        public PutGroupNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new Group.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutGroupNew(ref PutGroupNewIP ip, ref PutGroupNewOP op)
        {
            if (ip.groupMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.groupMaster.PK_ID.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_M_GROUP_MASTER> tmp = new List<TB_M_GROUP_MASTER>();
            whereCondition = " Where GROUP_CODE = '" + ip.groupMaster.GROUP_CODE + "' AND PK_ID_DIVISION = " + ip.groupMaster.PK_ID_DIVISION;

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
                op.returnMessage = "Duplicate Entry";
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_M_GROUP_MASTER> tmp_Name = new List<TB_M_GROUP_MASTER>();
            whereCondition = " Where GROUP_NAME = '" + ip.groupMaster.GROUP_NAME + "' AND PK_ID_DIVISION = " + ip.groupMaster.PK_ID_DIVISION;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmp_Name);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmp_Name.Count > 0)
            {
                op.returnValue = -6;
                op.returnMessage = "Duplicate Group Name";
                return -1;
            }

            List<TB_M_GROUP_MASTER> tmpGroup = new List<TB_M_GROUP_MASTER>();
            ip.groupMaster.CREATED_DATE = DateTime.Now;
            ip.groupMaster.UPDATE_DATE = DateTime.Now;
            ip.groupMaster.IS_ACTIVE = true;
            tmpGroup.Add(ip.groupMaster);
            rc = dbc.Save(ref errorMessage, ref tmpGroup);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.groupMaster = tmpGroup[0];
            return rc;
        }
    }
}
