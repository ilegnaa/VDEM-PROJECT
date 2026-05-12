using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.Process_WiseHenkathenStatus;
using VDEM.Lib.Interface.ProcessWiseHenkathenStatus;
using static VDEM.Lib.Interface.Process_WiseHenkathenStatus.GetProcessWiseHenkathenStatusListForDownloadOP;

namespace VDEM.Lib.BusinessLogic.Process_WiseHenkathenStatus
{
    public class GetProcessWiseHenkathenStatusListforDownloadBL : BusinessLogicBC
    {
        public GetProcessWiseHenkathenStatusListforDownloadBL()
        {
        }

        public GetProcessWiseHenkathenStatusListforDownloadBL(ref DBConnection dbco)
        {
            dbc = dbco;

        }
        /// <summary>
        /// Business logic to fetch SpecCheckItemList data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing SpecCheckItemList master data</returns>

        public int GetProcessWiseHenkathenStatusListforDownload(ref GetProcessWiseHenkathenListIP ip, ref GetProcessWiseHenkathenStatusListForDownloadOP op)
        {
            DataTable tmpUser = new DataTable();
            string SqlQuery = @"SELECT 
                                HD.PK_ID, 
                                CONCAT(HD.HENKATEN_NAME, ' ') AS Name,
                                SM.SHIFT_NAME, 
                                LM.LINE_NAME, 
                                GM.GROUP_NAME, 
                                DM.DIVISION_NAME, 
                                PM.PLANT_NAME, 
                                PM_PROCESS.PROCESS_NAME, 
                                HD.HENKATEN_STATUS 
                            FROM TB_M_HENKATEN_DETAILS HD
                            LEFT JOIN TB_M_SHIFT_MASTER SM ON HD.PK_ID_SHIFT = SM.PK_ID
                            LEFT JOIN TB_M_LINE_MASTER LM ON HD.PK_ID_USER_LINE = LM.PK_ID
                            LEFT JOIN TB_M_GROUP_MASTER GM ON HD.PK_ID_USER_GROUP = GM.PK_ID
                            LEFT JOIN TB_M_DIVISION_MASTER DM ON HD.PK_ID_USER_DIVISION = DM.PK_ID
                            LEFT JOIN TB_M_PLANT_MASTER PM ON HD.PK_ID_PLANT = PM.PK_ID
                            LEFT JOIN TB_M_PROCESS_MASTER PM_PROCESS ON HD.PK_ID_PROCESS = PM_PROCESS.PK_ID";


            SqlQuery += " where HD.PK_ID > 0";


            //if (ip.activeStatus == "Deactivated")
            //{
            //    ip.activeStatus = "0";
            //}
            //if (ip.activeStatus == "Active")
            //{
            //    ip.activeStatus = "1";
            //}

            List<processwisehenkathen> tmpUserList = new List<processwisehenkathen>();


            if (ip.shiftPkId != "ALL")
            {
                SqlQuery += " and UM.PK_ID_SHIFT = " + ip.shiftPkId;
            }
            if (ip.plantPkId != "ALL")
            {
                SqlQuery += " and UM.PK_ID_PLANT = " + ip.plantPkId;
            }

            if (ip.divisionPkId != "ALL")
            {
                SqlQuery += " and UM.PK_ID_USER_DIVISON = " + ip.divisionPkId;
            }

            //if (ip.activeStatus != "ALL")
            //{
            //    SqlQuery += " and UM.IS_ACTIVE = " + ip.activeStatus;
            //}
            if (ip.linePkId != "ALL")
            {
                SqlQuery += " and UM.PK_ID_USER_LINE = " + ip.linePkId;
            }

           /* if (ip.group != "ALL")
            {
                SqlQuery += " and UM.ACCESS_ROLE = '" + ip.group + "'";
            }*/


            SqlQuery += " order by UM.USER_FIRST_NAME ASC";



            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpUser);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpUser.Rows != null && tmpUser.Rows.Count > 0)
            {
                foreach (DataRow row in tmpUser.Rows)
                {
                    //string[] checkItemPhotSplit = [];
                    //string[] areaPhotoSlit = [];
                    bool isActive;
                    processwisehenkathen tmp = new processwisehenkathen();
                    tmp.PlantName = row["DIVISION_NAME"].ToString();
                    tmp.DivisionName = row["PLANT_NAME"].ToString();
                    tmp.Shift = row["SHIFT_NAME"].ToString();
                    tmp.GroupName = row["GROUP_NAME"].ToString();
                    tmp.MfgLine = row["LINE_NAME"].ToString();
                    tmp.MfgProcess = row["PROCESS_NAME"].ToString();

                    isActive = Convert.ToBoolean(row["IS_ACTIVE"]);
                    if (isActive == true)
                    {
                        tmp.isActive = "Active";
                    }
                    else
                    {
                        tmp.isActive = "Deactivated";
                    }

                    tmpUserList.Add(tmp);

                }
            }
            op.processwiseMaster = tmpUserList;

            return rc;
        }

      
    }
}
