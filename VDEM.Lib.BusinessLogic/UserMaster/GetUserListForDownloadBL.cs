using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.UserMaster;
using System.Collections.Generic;
using System.Data;
using System;

namespace VDEM.Lib.BusinessLogic.UserMaster
{
    public class GetUserListForDownloadBL : BusinessLogicBC
    {
        public GetUserListForDownloadBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch user master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing user master data</returns>
        public int GetUserListForDownload(ref GetUserListIP ip, ref GetUserListForDownloadOP op)
        {
            DataTable tmpUser = new DataTable();
            string SqlQuery = @"SELECT UM.USER_ID, CONCAT(UM.USER_FIRST_NAME,' ',UM.USER_LAST_NAME) as Name,RM.ROLE_NAME, UM.ACCESS_ROLE,UM.FUNCTIONALITY_ACCESS,
                                SM.SHIFT_NAME,LM.LINE_NAME,UDM.USER_DEPARTMENT_NAME,DM.DIVISION_NAME,PM.PLANT_NAME,CM.COMPANY_NAME,
                                UM.IS_ACTIVE FROM TB_M_USER_MASTER UM
                                left join TB_M_ROLE_MASTER RM on UM.PK_ID_USER_ROLE = RM.PK_ID
                                left join TB_M_SHIFT_MASTER SM on UM.PK_ID_SHIFT = SM.PK_ID
                                left join TB_M_LINE_MASTER LM on UM.PK_ID_USER_LINE = LM.PK_ID
                                left join TB_M_USER_DEPT_MASTER UDM on UM.PK_ID_USER_DEPARTMENT = UDM.PK_ID
                                left join TB_M_DIVISION_MASTER DM on UM.PK_ID_USER_DIVISON = DM.PK_ID
                                left join TB_M_PLANT_MASTER PM on UM.PK_ID_PLANT = PM.PK_ID
                                left join TB_M_COMPANY_MASTER CM on UM.PK_ID_COMPANY = CM.PK_ID";

            SqlQuery += " where UM.PK_ID > 0";

            
            if (ip.activeStatus == "Deactivated")
            {
                ip.activeStatus = "0";
            }
            if (ip.activeStatus == "Active")
            {
                ip.activeStatus = "1";
            }

            List<user> tmpUserList= new List<user>();

            if (ip.userId != "")
            {
                SqlQuery += "and UM.USER_ID = '" + ip.userId + "'";
            }
            if (ip.shift != "ALL")
            {
                SqlQuery += " and UM.PK_ID_SHIFT = " + ip.shift;
            }
            if (ip.plantCode != "ALL")
            {
                SqlQuery += " and UM.PK_ID_PLANT = " + ip.plantCode;
            }
            if (ip.department != "ALL")
            {
                SqlQuery += " and UM.PK_ID_USER_DEPARTMENT = " + ip.department;
            }
            if (ip.division != "ALL")
            {
                SqlQuery += " and UM.PK_ID_USER_DIVISON = " + ip.division;
            }
            if (ip.role != "ALL")
            {
                SqlQuery += " and UM.PK_ID_USER_ROLE = " + ip.role;
            }
            if (ip.activeStatus != "ALL")
            {
                SqlQuery += " and UM.IS_ACTIVE = " + ip.activeStatus;
            }
            if (ip.lineSection != "ALL")
            {
                SqlQuery += " and UM.PK_ID_USER_LINE = " + ip.lineSection;
            }
            if (ip.userName != "")
            {
                SqlQuery += " and UM.USER_FIRST_NAME = '" + ip.userName + "'";
            }
            if (ip.accessLevel != "ALL")
            {
                SqlQuery += " and UM.ACCESS_ROLE = '" + ip.accessLevel + "'";
            }
            if (ip.functionAccess != "ALL")
            {
                SqlQuery += " and UM.FUNCTIONALITY_ACCESS = '" + ip.functionAccess + "'";
            }

            SqlQuery += " order by LM.DISPLAY_SEQUENCE,SM.SHIFT_NAME, UM.USER_FIRST_NAME ASC";
            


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
                    user tmp = new user();
                    tmp.userId = row["USER_ID"].ToString();
                    tmp.userName = row["Name"].ToString();
                    tmp.roleName = row["ROLE_NAME"].ToString();
                    tmp.webUserAccess = row["ACCESS_ROLE"].ToString();
                    tmp.mobileFunctionAccess = row["FUNCTIONALITY_ACCESS"].ToString();
                    tmp.shiftName = row["SHIFT_NAME"].ToString();
                    tmp.lineName = row["LINE_NAME"].ToString();
                    tmp.departmentName = row["USER_DEPARTMENT_NAME"].ToString();
                    tmp.divisionName = row["DIVISION_NAME"].ToString();
                    tmp.plantName = row["PLANT_NAME"].ToString();
                    tmp.companyName = row["COMPANY_NAME"].ToString();
                    isActive = Convert.ToBoolean(row["IS_ACTIVE"]);
                    if(isActive == true)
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
            op.userMaster = tmpUserList;

            return rc;
        }
    }
}
