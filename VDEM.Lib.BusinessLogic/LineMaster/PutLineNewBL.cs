using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.LineMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.LineMaster
{
    public class PutLineNewBL : BusinessLogicBC
    {
        public PutLineNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new line.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>

        public int PutLineNew(ref PutLineNewIP ip, ref PutLineNewOP op)
        {
            if (ip.lineMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.lineMaster.PK_ID.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_M_LINE_MASTER> tmp = new List<TB_M_LINE_MASTER>();
            whereCondition = " Where LINE_CODE = '" + ip.lineMaster.LINE_CODE + "'";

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

            List<TB_M_LINE_MASTER> tmp_Name = new List<TB_M_LINE_MASTER>();
            whereCondition = " Where LINE_NAME = '" + ip.lineMaster.LINE_NAME + "'";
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
                op.returnMessage = "Duplicate Line Name";
                return -1;
            }

            List<TB_M_LINE_MASTER> tmpLine = new List<TB_M_LINE_MASTER>();
            ip.lineMaster.CREATED_DATE = DateTime.Now;
            ip.lineMaster.UPDATE_DATE = DateTime.Now;
            ip.lineMaster.IS_ACTIVE = true;
            tmpLine.Add(ip.lineMaster);
            rc = dbc.Save(ref errorMessage, ref tmpLine);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.lineMaster = tmpLine[0];

            List<TB_M_LINE_SFX_MAP> tmplineSfx = new List<TB_M_LINE_SFX_MAP>();
            string[] modelSuffixPairs = ip.lineSfxMap.SUFFIX_STR.Split(';');
            foreach (string pair in modelSuffixPairs)
            {
                string[] parts = pair.Split(':');
                if (parts.Length == 2)
                {
                    string modelID = parts[0];
                    string suffixes = parts[1];
                    TB_M_LINE_SFX_MAP newLineSfx = new TB_M_LINE_SFX_MAP
                    {
                        PK_ID_LINE = op.lineMaster.PK_ID,
                        PK_ID_MODEL = int.Parse(modelID),
                        SUFFIX_STR = suffixes,
                        CREATED_BY = op.lineMaster.CREATED_BY,
                        CREATED_DATE = DateTime.Now,
                        UPDATE_DATE = DateTime.Now,
                        UPDATE_BY = op.lineMaster.UPDATE_BY,
                        IS_ACTIVE = true
                    };
                    tmplineSfx.Add(newLineSfx);
                }
            }

            rc = dbc.Save(ref errorMessage, ref tmplineSfx);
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