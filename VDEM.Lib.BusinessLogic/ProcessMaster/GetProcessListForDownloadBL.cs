using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ProcessMaster;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System;
using VDEM.Lib.BusinessLogic.ProcessMaster;
using DocumentFormat.OpenXml.Drawing;

namespace VDEM.Lib.BusinessLogic.ProcessMaster
{
    public class GetProcessListforDownloadBL : BusinessLogicBC
    {
        public GetProcessListforDownloadBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch CheckItem Mapping master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing CheckItem Mapping master data</returns>
        public int GetProcessListforDownload(ref GetProcessListIP ip, ref GetProcessListForDownloadOP op)
        {

            {
                DataTable tmpProcessList = new DataTable();
                string SqlQuery = @"
                SELECT PM.PLANT_NAME, 
                       DM.USER_DEPARTMENT_NAME, 
                       LM.LINE_NAME, 
                       IM.DIVISION_NAME, 
                       RM.PROCESS_NAME, 
                        RM.PROCESS_CATEGORY
                FROM TB_M_PROCESS_MASTER RM
                LEFT JOIN TB_M_PLANT_MASTER PM ON RM.PK_ID_PLANT = PM.PK_ID
                LEFT JOIN TB_M_USER_DEPT_MASTER DM ON RM.PK_ID_DEPT = DM.PK_ID
                LEFT JOIN TB_M_LINE_MASTER LM ON RM.PK_ID_LINE = LM.PK_ID
                LEFT JOIN TB_M_DIVISION_MASTER IM ON RM.PK_ID_DIVISION = IM.PK_ID"; 
                
                SqlQuery += " where RM.PK_ID > 0  AND RM.IS_ACTIVE=1";

                if (ip.activeStatus == "Deactivated")
                {
                    ip.activeStatus = "0";
                }
                if (ip.activeStatus == "Active")
                {
                    ip.activeStatus = "1";
                }

                if (ip.divisionPkId != "ALL")
                {
                    SqlQuery += " and RM.PK_ID_DIVISION = " + ip.divisionPkId;
                }

                if (ip.departmentPkId != "ALL")
                {
                    SqlQuery += " and RM.PK_ID_DEPARTMENT = " + ip.departmentPkId;
                }

                
                if (ip.linePkId != "ALL")
                {
                    SqlQuery += " and RM.PK_ID_LINE = " + ip.linePkId;
                }
               
                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpProcessList);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                List<process> processList = new List<process>();

                if (tmpProcessList.Rows != null && tmpProcessList.Rows.Count > 0)
                {
                    foreach (DataRow row in tmpProcessList.Rows)
                    {
                        process tmp = new process();
                        tmp.PlantName = row["PLANT_NAME"].ToString();
                        tmp.Divisioname = row["DIVISION_NAME"].ToString();
                        tmp.DepartmentName = row["USER_DEPARTMENT_NAME"].ToString();
                        tmp.InspLine = row["LINE_NAME"].ToString();
                        tmp.ProcessName = row["PROCESS_NAME"].ToString();
                        tmp.ProcessCategory = row["PROCESS_CATEGORY"].ToString();
                        processList.Add(tmp);


                    }
                }

                op.process = processList;

                return rc;
            }
        }
    }
}
