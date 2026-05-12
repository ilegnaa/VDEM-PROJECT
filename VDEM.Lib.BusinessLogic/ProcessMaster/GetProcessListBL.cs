using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ProcessMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.ProcessMaster
{
    public class GetProcessListBL : BusinessLogicBC
    {
        public GetProcessListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch process data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing process master data</returns>
        public int GetProcessList(ref GetProcessListIP ip, ref GetProcessListOP op)
        {

            List<TB_M_PROCESS_MASTER> tmpProcess = new List<TB_M_PROCESS_MASTER>();

            if (ip.activeStatus == "Deactivated")
            {
                ip.activeStatus = "0";
            }
            if (ip.activeStatus == "Active")
            {
                ip.activeStatus = "1";
            }
            if (ip.mandatoryStatus == "Non-Mandatory")
            {
                ip.mandatoryStatus = "0";
            }
            if (ip.mandatoryStatus == "Mandatory")
            {
                ip.mandatoryStatus = "1";
            }


            whereCondition = "where PM.PK_ID > 0";

            if (ip.plantName != "ALL")
            {
                whereCondition += " and PM.PK_ID_PLANT = " + ip.plantName;
            }
            if (ip.process != "ALL")
            {
                whereCondition += " and PM.PROCESS_CODE = '" + ip.process + "' ";
            }
            if (ip.division != "ALL")
            {
                whereCondition += " and PM.PK_ID_DIVISION = " + ip.division;
            }
            if (ip.lineSection != "ALL")
            {
                whereCondition += " and PM.PK_ID_LINE = " + ip.lineSection;
            }
            if (ip.department != "ALL")
            {
                whereCondition += " and PM.PK_ID_DEPT = " + ip.department;
            }
            if (ip.pitch != "ALL")
            {
                whereCondition += " and PM.PK_ID_PITCH = " + ip.pitch;
            }
            if (ip.activeStatus != "ALL")
            {
                whereCondition += " and PM.IS_ACTIVE = " + ip.activeStatus;
            }
            if (ip.mandatoryStatus != "ALL")
            {
                whereCondition += " and PM.IS_MANDATORY = " + ip.mandatoryStatus;
            }
            //if (ip.rankCategory != "ALL")
            //{
            //    whereCondition += " and PM.RANK_CATEGORY = '" + ip.rankCategory + "'";
            //}
            if (ip.processCategory != "ALL")
            {
                whereCondition += " and PM.PROCESS_CATEGORY = '" + ip.processCategory + "'";
            }
            //if (ip.mfgProcessCategory != "ALL")
            //{
            //    whereCondition += " and PM.PK_ID_MFG_PROCESS_CAT = " + ip.mfgProcessCategory;
            //}

            whereCondition += " order by LM.DISPLAY_SEQUENCE,LPM.PITCH_NAME,PM.PROCESS_CODE ASC";

            DataTable tmpABNORMAL = new DataTable();
            string SqlQuery = @"SELECT PM.PK_ID,PM.PK_ID_PLANT,PM.PK_ID_DIVISION,PM.PK_ID_DEPT,PM.PK_ID_LINE,PM.PK_ID_PITCH,LM.LINE_NAME,PM.PROCESS_NAME,PM.PROCESS_CODE,PM.IS_MANDATORY,PM.PROCESS_CATEGORY,
                                       PM.PROCESS_QR_CODE,PM.IS_ACTIVE,PM.CREATED_BY,PM.UPDATE_BY,PM.UPDATE_DATE,PM.CREATED_DATE FROM TB_M_PROCESS_MASTER PM
                                       LEFT JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
				                       LEFT JOIN TB_M_LINE_PITCH_MASTER LPM ON LPM.PK_ID=PM.PK_ID_PITCH and LPM.PK_ID_LINE=PM.PK_ID_LINE " + whereCondition;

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
                    PROCESS_MASTER tmpkt = new PROCESS_MASTER();
                    tmpkt.PK_ID = (decimal)row["PK_ID"];
                    tmpkt.PK_ID_PLANT = (decimal)row["PK_ID_PLANT"];
                    tmpkt.PK_ID_DIVISION = (decimal)row["PK_ID_DIVISION"];
                    tmpkt.PK_ID_DEPT = (decimal)row["PK_ID_DEPT"];
                    tmpkt.PK_ID_LINE = (decimal)row["PK_ID_LINE"];
                    tmpkt.PK_ID_PITCH = (decimal)row["PK_ID_PITCH"];
                    //if (row["PK_ID_MFG_PROCESS_CAT"] != DBNull.Value)
                    //{
                    //    tmpkt.PK_ID_MFG_PROCESS_CAT = (decimal)row["PK_ID_MFG_PROCESS_CAT"];
                    //}
                    //else
                    //{
                    //    tmpkt.PK_ID_MFG_PROCESS_CAT = null; 
                    //}

                    tmpkt.LINE_NAME = row["LINE_NAME"].ToString();
                    tmpkt.PROCESS_NAME = row["PROCESS_NAME"].ToString();
                    tmpkt.PROCESS_CODE = row["PROCESS_CODE"].ToString();
                    tmpkt.IS_ACTIVE = (bool)row["IS_ACTIVE"];
                    tmpkt.IS_MANDATORY = (bool)row["IS_MANDATORY"];
                    //tmpkt.RANK_CATEGORY = row["RANK_CATEGORY"].ToString();
                    tmpkt.PROCESS_CATEGORY = row["PROCESS_CATEGORY"].ToString();
                    tmpkt.CREATED_BY = row["CREATED_BY"].ToString();
                    tmpkt.UPDATE_BY = row["UPDATE_BY"].ToString();
                    tmpkt.UPDATE_DATE = Convert.ToDateTime(row["UPDATE_DATE"]);
                    tmpkt.CREATED_DATE = Convert.ToDateTime(row["CREATED_DATE"]);
                    op.processMaster.Add(tmpkt);
                }
            }
            return rc;
        }
    }
}
