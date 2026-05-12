using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.LinePitchMaster;
using System.Collections.Generic;
using System.Data;
using System;

namespace VDEM.Lib.BusinessLogic.LinePitchMaster
{
    public class GetLinePitchListBL : BusinessLogicBC
    {
        public GetLinePitchListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch user pitch data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing pitch master data</returns>
        public int GetLinePitchList(ref GetLinePitchListIP ip, ref GetLinePitchListOP op)
        {
            
            List<TB_M_LINE_PITCH_MASTER> tmpPitch = new List<TB_M_LINE_PITCH_MASTER>();

            if (ip.activeStatus == "Deactivated")
            {
                ip.activeStatus = "0";
            }
            if (ip.activeStatus == "Active")
            {
                ip.activeStatus = "1";
            }
            
            whereCondition = "where LP.PK_ID > 0";

            if (ip.plantName != "ALL")
            {
                whereCondition += " and LP.PK_ID_PLANT = " + ip.plantName;
            }
            if (ip.division != "ALL")
            {
                whereCondition += " and LP.PK_ID_DIVISION = " + ip.division;
            }
            if (ip.lineSection != "ALL")
            {
                whereCondition += " and LP.PK_ID_LINE = " + ip.lineSection;
            }
            if (ip.department != "ALL")
            {
                whereCondition += " and LP.PK_ID_DEPT = " + ip.department;
            }
            if (ip.pitch != "ALL")
            {
                whereCondition += " and LP.PITCH_NAME = '" + ip.pitch + "' ";
            }
            if (ip.activeStatus != "ALL")
            {
                whereCondition += " and LP.IS_ACTIVE = " + ip.activeStatus;
            }

            whereCondition += " order by LM.DISPLAY_SEQUENCE,PITCH_NAME ASC";

            DataTable tmpABNORMAL = new DataTable();
            string SqlQuery = @"SELECT LP.PK_ID,LP.PK_ID_COMPANY,LP.PK_ID_PLANT,LP.PK_ID_DIVISION,LP.PK_ID_DEPT,LP.PK_ID_LINE,LM.LINE_NAME,LP.PITCH_NAME,
                                       LP.IS_ACTIVE,LP.CREATED_BY,LP.UPDATE_BY,LP.UPDATE_DATE,LP.CREATED_DATE FROM TB_M_LINE_PITCH_MASTER LP
                                       LEFT JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = LP.PK_ID_LINE " + whereCondition;
            log.Info("whereCondition :  " + SqlQuery);
            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpABNORMAL);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpABNORMAL.Rows != null && tmpABNORMAL.Rows.Count > 0)
            {
                foreach (DataRow row in tmpABNORMAL.Rows)
                {
                    LINE_PITCH tmpkt = new LINE_PITCH();
                    tmpkt.PK_ID = (decimal)row["PK_ID"];
                    tmpkt.PK_ID_COMPANY = (decimal)row["PK_ID_COMPANY"];
                    tmpkt.PK_ID_PLANT = (decimal)row["PK_ID_PLANT"];
                    tmpkt.PK_ID_DIVISION = (decimal)row["PK_ID_DIVISION"];
                    tmpkt.PK_ID_DEPT = (decimal)row["PK_ID_DEPT"];
                    tmpkt.PK_ID_LINE = (decimal)row["PK_ID_LINE"];
                    tmpkt.LINE_NAME = row["LINE_NAME"].ToString();
                    tmpkt.PITCH_NAME = row["PITCH_NAME"].ToString();
                    tmpkt.IS_ACTIVE = (bool)row["IS_ACTIVE"];
                    tmpkt.CREATED_BY = row["CREATED_BY"].ToString();
                    tmpkt.UPDATE_BY = row["UPDATE_BY"].ToString();
                    tmpkt.UPDATE_DATE = Convert.ToDateTime(row["UPDATE_DATE"]);
                    tmpkt.CREATED_DATE = Convert.ToDateTime(row["CREATED_DATE"]);
                    op.linePitchMaster.Add(tmpkt);
                }
            }

            return rc;
         
        }
    }
}
