using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DivisionMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.DivisionMaster
{
    public class PutDivisionNewBL : BusinessLogicBC
    {
        public PutDivisionNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new division.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutDivisionNew(ref PutDivisionNewIP ip, ref PutDivisionNewOP op)
        {
            
            if (ip.divisionMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.divisionMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_DIVISION_MASTER> tmp = new List<TB_M_DIVISION_MASTER>();
            whereCondition = " Where DIVISION_NAME = '" + ip.divisionMaster.DIVISION_NAME + "'";
            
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
                return -1;
            }

            List<TB_M_DIVISION_MASTER> tmpDivision = new List<TB_M_DIVISION_MASTER>();
            ip.divisionMaster.CREATED_DATE = DateTime.Now;
            ip.divisionMaster.UPDATE_DATE = DateTime.Now;
            ip.divisionMaster.IS_ACTIVE = true;
            tmpDivision.Add(ip.divisionMaster);
            rc = dbc.Save(ref errorMessage, ref tmpDivision);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.divisionMaster = tmpDivision[0];

            List<string> updateQuery = new List<string>();
            string InsertQry = @"UPDATE TB_M_DEFECT_RESP_MASTER SET IS_MAPPED = 1 where PK_ID = {0}";

            List<string> param = new List<string>();
            param.Add(ip.divisionMaster.PK_ID_DEFECT_RESP_SHOP.ToString());

            InsertQry = string.Format(InsertQry, param.ToArray());

            updateQuery.Add(InsertQry);

            rc = dbc.ExecuteSql(ref errorMessage, updateQuery);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            return rc;
        }
    }
}
