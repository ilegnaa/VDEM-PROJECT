using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database.Enumerators;

namespace VDEM.Lib.Interface.HenkatenManagement
{

    [DataContract]
    public class AddHenkatenIP : InputDto
    {
        [DataMember]
        public string VIN { get; set; }
        [DataMember]
        public string SUB_ASSY_PARTNUMBER { get; set; }
        [DataMember]
        public string BODY_NO { get; set; }
        [DataMember]
        public string ASSY_NO { get; set; }
        [DataMember]
        public decimal PK_ID_PROCESS { get; set; }
        [DataMember]
        public string HENKATEN_NAME { get; set; }
        [DataMember]
        public int PK_ID_CATEGORY { get; set; }
        [DataMember]
        public int PK_ID_CONDITION { get; set; }
        [DataMember]
        public string HENKATEN_ACTION { get; set; }
        [DataMember]
        public string HENKATEN_DESCRIPTION { get; set; }
        [DataMember]
        public int SELECTED_CRITERIA { get; set; }
        [DataMember]
        public string SELECTED_TYPES { get; set; }
        [DataMember]
        public byte[] HENKATEN_IMAGE_IN_BYTE { get; set; }
        [DataMember]
        public List<decimal> PK_ID_SUFFIX { get; set; }
        [DataMember]
        public List<decimal> PK_ID_COLOR { get; set; }
        [DataMember]
        public List<decimal> PK_ID_MANUAL { get; set; }
        [DataMember]
        public bool IsPredefinedHenkaten { get; set; }
        [DataMember]
        public int SOURCE { get; set; }
        [DataMember]
        public string UserId { get; set; }
        [DataMember]
        public int ShiftId { get; set; }
        [DataMember]
        public string ImagePath { get; set; }
        [DataMember]
        public bool IsShiftStartVehicle { get; set; }
        [DataMember]
        public string ipAddress { get; set; }

        [DataMember]
        public string UserName { get; set; }

        [DataMember]
        public string Password { get; set; }
        [DataMember]
        public string strMailPortNo { get; set; }

        [DataMember]
        public string SMTPEnableSSL { get; set; }
        [DataMember]
        public string EmailFrom { get; set; }
        [DataMember]
        public string htmlTemplate { get; set; }
        [DataMember]
        public string PROCESS_NAME { get; set; }
        [DataMember]
        public string HENKATHEN_CATEGORY_NAME { get; set; }
        [DataMember]
        public string HENKATHEN_CONDITION_NAME { get; set; }
        [DataMember]
        public string SHIFT_NAME { get; set; }
        [DataMember]
        public List<string> Vehicles { get; set; }
        [DataMember]
        public bool IsSubAssy { get; set; }
        [DataMember]
        public bool IsColorRequired { get; set; }
        [DataMember]
        public List<ManualColorData> ManualColorList { get;set; }

        public AddHenkatenIP()
        {
            VIN = string.Empty;
            SUB_ASSY_PARTNUMBER = string.Empty;
            BODY_NO = string.Empty;
            ASSY_NO = string.Empty;
            PK_ID_PROCESS = 0;
            HENKATEN_NAME = string.Empty;
            PK_ID_CATEGORY = 0;
            PK_ID_CONDITION = 0;
            HENKATEN_ACTION = string.Empty;
            HENKATEN_DESCRIPTION = string.Empty;
            SELECTED_CRITERIA = 0;
            SELECTED_TYPES = string.Empty;
            HENKATEN_IMAGE_IN_BYTE = null;
            PK_ID_SUFFIX = new List<decimal>();
            PK_ID_COLOR = new List<decimal>();
            IsPredefinedHenkaten = false;
            SOURCE= (int)Enumerators.HenkatenManagement.Source.WebDeclared;
            UserId = string.Empty;
            ShiftId = 0;
            ImagePath = string.Empty;
            IsShiftStartVehicle = false;
            ipAddress = string.Empty;
            UserName = string.Empty;
            Password = string.Empty;
            strMailPortNo = string.Empty;
            SMTPEnableSSL = string.Empty;
            EmailFrom = string.Empty;
            htmlTemplate = string.Empty;
            PROCESS_NAME = string.Empty;
            HENKATHEN_CATEGORY_NAME = string.Empty;
            HENKATHEN_CONDITION_NAME = string.Empty;
            SHIFT_NAME = string.Empty;
            Vehicles = new List<string>();
            IsSubAssy = false;
            IsColorRequired = true;
			PK_ID_MANUAL = new List<decimal>();
            ManualColorList = new List<ManualColorData>();
        }

        public class ManualColorData
        {
            public decimal manual { get; set; }
            public decimal color { get; set; }

            public ManualColorData()
            {
                manual = 0;
                color = 0;
            }
        }
    }

}
