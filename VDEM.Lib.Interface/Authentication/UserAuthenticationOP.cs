using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database;
using static log4net.Appender.RollingFileAppender;


namespace VDEM.Lib.Interface.Authentication
{
    [DataContract]
    public class UserAuthenticationOP : OutputDto
    {
        [DataMember]
        public string userID { get; set; }
        [DataMember]
        public string userFirstName { get; set; }
        [DataMember]
        public string userLastName { get; set; }
        [DataMember]
        public string userDepartment { get; set; }
        [DataMember]
        public int userRoleID { get; set; }
        [DataMember]
        public string roleName { get; set; }
        [DataMember]
        public int shiftID { get; set; }
        [DataMember]
        public string shiftName { get; set; }
        [DataMember]
        public string plantCode { get; set; }

        [DataMember]
        public string token { get; set; }
        [DataMember]
        public string accessRole { get; set; }
        [DataMember]
        public int mastersPermission { get; set; }
        [DataMember]
        public int webTransactionPermission { get; set; }
        [DataMember]
        public int mobilePermission { get; set; }

        [DataMember]
        public string apkVersionNo { get; set; }
        [DataMember]
        public long apkfileSize { get; set; }
        [DataMember]
        public string apkFileName { get; set; }
        [DataMember]
        public string userDivision { get; set; }
        [DataMember]
        public int userDivId { get; set; }
        [DataMember]
        public string functionalAccess { get; set; }
        [DataMember]
        public string shop_Name { get; set; }
        [DataMember]
        public int shop_Id { get; set; }
        [DataMember]
        public string division_Name { get; set; }
        [DataMember]
        public int Sync_Data_Expiry_Days { get; set; }
        [DataMember]
        public DateTime ServerDateTime { get; set; }
        public UserAuthenticationOP()
        {
            userID = string.Empty;
            userFirstName = string.Empty;
            userLastName = string.Empty;
            roleName = string.Empty;
            shiftName = string.Empty;
            userRoleID = 0;
            shiftID = 0;
            plantCode = string.Empty;
            token = string.Empty;
            accessRole = string.Empty;
            mastersPermission = 0;
            webTransactionPermission = 0;
            mobilePermission = 0;
            apkVersionNo = string.Empty;
            apkfileSize = 0;
            apkFileName = string.Empty;
            userDivision=string.Empty;
            userDivId = 0;
            functionalAccess = string.Empty;
            shop_Name = string.Empty;
            shop_Id = 0;
            division_Name = string.Empty;
            Sync_Data_Expiry_Days = 0;
            ServerDateTime = DateTime.Now;
        }
    }
}
