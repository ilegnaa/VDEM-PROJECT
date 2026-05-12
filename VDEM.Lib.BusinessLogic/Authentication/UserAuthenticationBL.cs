using System;
using System.Collections.Generic;
using System.Text;
using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.Authentication;
using System.Data;

namespace VDEM.Lib.BusinessLogic.Authentication
{
    public class UserAuthenticationBL : BusinessLogicBC
    {
        public UserAuthenticationBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Check whether if it is a valid user and fetch details of that user.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing user data</returns>
        public int UserAuthentication(ref UserAuthenticationIP ip, ref UserAuthenticationOP op)
        {
            DataTable tmpUserdtlsdtTable = new DataTable();
            DataTable tmpAPKVersiontTable = new DataTable();
            string SqlQuery = string.Empty;
            try
            {
               

                SqlQuery = @"DECLARE @PK_ID_SHIFT_TIMING INT

                                SELECT @PK_ID_SHIFT_TIMING = PK_ID FROM TB_M_SHIFT_TIMING_MASTER WHERE Convert(Time, GetDate()) >= FROM_TIME AND 
                                Convert(Time, GetDate()) <= TO_TIME AND SHIFT_YEAR = YEAR(GETDATE())

                                SELECT UM.USER_ID,UM.USER_FIRST_NAME,UM.USER_LAST_NAME,UM.PK_ID_USER_ROLE,SHIFT_DETAILS.PK_ID PK_ID_SHIFT,UM.ACCESS_ROLE,DM.DIVISION_NAME,UDM.USER_DEPARTMENT_NAME,UM.PK_ID_USER_DIVISON,DRM.PK_ID as Shop_ID, DRM.DEFECT_RESP_SHOP_NAME, UM.FUNCTIONALITY_ACCESS,
								SHIFT_DETAILS.SHIFT_NAME,PM.PLANT_CD,RM.ROLE_NAME,ARM.MASTERS,ARM.WEB_TRANSACTION,ARM.MOBILE 
								FROM TB_M_USER_MASTER UM
                                JOIN TB_M_SHIFT_MASTER SM ON UM.PK_ID_SHIFT = SM.PK_ID
								JOIN TB_M_PLANT_MASTER PM ON UM.PK_ID_PLANT = PM.PK_ID
								JOIN TB_M_ROLE_MASTER RM ON UM.PK_ID_USER_ROLE = RM.PK_ID
								JOIN TB_M_DIVISION_MASTER DM ON UM.PK_ID_USER_DIVISON = DM.PK_ID
                                JOIN TB_M_DEFECT_RESP_MASTER DRM ON DM.PK_ID_DEFECT_RESP_SHOP = DRM.PK_ID
                                JOIN TB_M_USER_DEPT_MASTER UDM ON UM.PK_ID_USER_DEPARTMENT = UDM.PK_ID
								LEFT JOIN TB_M_ACCESS_ROLE_MASTER ARM ON UM.ACCESS_ROLE = ARM.ACCESS_ROLE 
								OUTER APPLY
								(
									SELECT SM.PK_ID,SM.SHIFT_NAME FROM TB_M_CALENDER_MASTER CM
									JOIN TB_M_SHIFT_MASTER SM ON SM.PK_ID = CM.PK_ID_SHIFT
									WHERE CM.PK_ID_PLANT = UM.PK_ID_PLANT AND GETDATE() >= FROM_DATE AND GETDATE() <= TO_DATE AND PK_ID_SHIFT_TIMING = @PK_ID_SHIFT_TIMING
								) SHIFT_DETAILS
                                WHERE UM.USER_ID = '{0}' AND UM.USER_PASSWORD = '{1}' COLLATE SQL_Latin1_General_CP1_CS_AS AND UM.IS_ACTIVE = 1";

                List<string> sParams = new List<string>();
                sParams.Add(ip.userId);
                sParams.Add(ip.userPassword);
                SqlQuery = string.Format(SqlQuery, sParams.ToArray());

                log.Info("Start : UserAuthentication() Select query  UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);

                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpUserdtlsdtTable);

                log.Info("Query: " + SqlQuery);
                log.Info("End : UserAuthentication() Select query  UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                if (tmpUserdtlsdtTable.Rows != null && tmpUserdtlsdtTable.Rows.Count > 0)
                {
                    int ShiftId = 0, RoleId = 0, mastersPermission = 0, webTransactionPermission = 0, mobilePermission = 0, deptID = 0, functionalId = 0, shopId = 0;
                    int.TryParse(tmpUserdtlsdtTable.Rows[0]["PK_ID_USER_ROLE"].ToString(), out RoleId);
                    int.TryParse(tmpUserdtlsdtTable.Rows[0]["PK_ID_SHIFT"].ToString(), out ShiftId);
                    int.TryParse(tmpUserdtlsdtTable.Rows[0]["MASTERS"].ToString(), out mastersPermission);
                    int.TryParse(tmpUserdtlsdtTable.Rows[0]["WEB_TRANSACTION"].ToString(), out webTransactionPermission);
                    int.TryParse(tmpUserdtlsdtTable.Rows[0]["MOBILE"].ToString(), out mobilePermission);
                    int.TryParse(tmpUserdtlsdtTable.Rows[0]["PK_ID_USER_DIVISON"].ToString(), out deptID);
                    
                    int.TryParse(tmpUserdtlsdtTable.Rows[0]["Shop_ID"].ToString(), out shopId);

                    op.userID = tmpUserdtlsdtTable.Rows[0]["USER_ID"].ToString();
                    op.userFirstName = tmpUserdtlsdtTable.Rows[0]["USER_FIRST_NAME"].ToString();
                    op.userLastName = tmpUserdtlsdtTable.Rows[0]["USER_LAST_NAME"].ToString();
                    op.userRoleID = RoleId;
                    op.shiftID = ShiftId;
                    op.mastersPermission = mastersPermission;
                    op.webTransactionPermission = webTransactionPermission;
                    op.mobilePermission = mobilePermission;
                    op.userDivId = deptID;
                    op.functionalAccess = tmpUserdtlsdtTable.Rows[0]["FUNCTIONALITY_ACCESS"].ToString();
                    op.shop_Name = tmpUserdtlsdtTable.Rows[0]["DEFECT_RESP_SHOP_NAME"].ToString();
                    op.plantCode = tmpUserdtlsdtTable.Rows[0]["PLANT_CD"].ToString();
                    op.shiftName = tmpUserdtlsdtTable.Rows[0]["SHIFT_NAME"].ToString();
                    op.roleName = tmpUserdtlsdtTable.Rows[0]["ROLE_NAME"].ToString();
                    op.accessRole = tmpUserdtlsdtTable.Rows[0]["ACCESS_ROLE"].ToString();
                    op.userDepartment = tmpUserdtlsdtTable.Rows[0]["USER_DEPARTMENT_NAME"].ToString();
                    op.userDivision = tmpUserdtlsdtTable.Rows[0]["DIVISION_NAME"].ToString();
                    op.shop_Id = shopId;
                    op.division_Name = tmpUserdtlsdtTable.Rows[0]["DIVISION_NAME"].ToString();
                    
                }
                if (ip.source.ToUpper() == "MOBILE")
                {

                    SqlQuery = @"Declare    @DivisionId INT
                                        
	                                    SET @DivisionId = {0};
	                                    

                                        SELECT TOP 1 *
                                        FROM TB_M_APK_VERSION_DETAILS
                                        WHERE PK_ID_DIVISION = @DivisionId order by PK_ID desc";

                    List<string> sParam = new List<string>();
                    sParam.Add(ip.pk_id_division.ToString());

                    SqlQuery = string.Format(SqlQuery, sParam.ToArray());

                    rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpAPKVersiontTable);
                    if (tmpAPKVersiontTable.Rows != null && tmpAPKVersiontTable.Rows.Count > 0)
                    {
                        op.apkVersionNo = tmpAPKVersiontTable.Rows[0]["VERSION"].ToString();
                        op.apkFileName = tmpAPKVersiontTable.Rows[0]["FILE_NAME"].ToString();
                    }
                    // Get the current UTC time
                    DateTime utcNow = DateTime.UtcNow;

                    TimeZoneInfo indianZone;
                    try
                    {
                        indianZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
                        DateTime istTime = TimeZoneInfo.ConvertTimeFromUtc(utcNow, indianZone);
                        op.ServerDateTime = istTime;

                        Console.WriteLine("IST Time: " + istTime.ToString("yyyy-MM-dd HH:mm:ss"));
                    }
                    catch (TimeZoneNotFoundException)
                    {

                        op.returnMessage = "The 'India Standard Time' time zone was not found on the system.";
                        op.returnValue = -2;
                        return rc;
                    }
                    catch (InvalidTimeZoneException)
                    {
                        op.returnMessage = "The time zone data is corrupted on this system.";
                        op.returnValue = -2;
                        return rc;

                    }


                }
            }
            catch (Exception ex)
            {
                log.Error("User Authentication Error" + ex.Message);
            }
            return rc;
        }
    }
}
