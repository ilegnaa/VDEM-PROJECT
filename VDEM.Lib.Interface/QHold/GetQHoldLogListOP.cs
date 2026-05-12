using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.QHold
{
    [DataContract]
    public class GetQHoldLogListOP : OutputDto
    {
        [DataMember]
        public List<QHoldList> qholdLogList { get; set; }

        public GetQHoldLogListOP()
        {
            qholdLogList = new List<QHoldList>();
        }
    }

    public class QHoldList
    {
        public decimal PK_ID { get; set; }
        public string QHOLD_NO { get; set; }   
        public string TM_ID { get; set; }
        public string TM_Name { get; set; }
        public string SHIFT_NAME {  get; set; }
        public string VEHICLE_AREA { get; set; }
        public string DEFECT_RESP_SHOP { get;set; }
        public string DEFECT_RANK { get; set; }
        public string DEFECT_PROIRITY { get; set; }
        public string VEHICLE_ZONE {  get; set; }
        public string DEFECT_CATAGORY { get; set; }
        public string ABNORMILITY_CONDITION { get; set; }
        public string ACTUAL_VALUE { get; set; }
        public string STANDARD_CONDITION { get; set; }
        public string DEFECT_DESCRIPTION { get; set; }
        public string DEFECT_IMAGE { get; set; }
        public string QHOLD_STATUS { get; set; }
        public string CREATED_BY { get; set; }
        public DateTime? CREATED_DATE { get; set; }
        public string UPDATE_BY { get; set; }
        public DateTime? UPDATE_DATE { get; set; }
        //public string DECLARATION_TYPE { get; set; }
        //public int DECLARATION_TYPE {  get; set; }

        public QHoldList()
        {
            PK_ID = 0;
            QHOLD_NO = string.Empty;
            TM_ID = string.Empty;
            TM_Name = string.Empty;
            SHIFT_NAME = string.Empty;
            VEHICLE_AREA = string.Empty;
            DEFECT_RESP_SHOP = string.Empty;
            DEFECT_RANK = string.Empty;
            DEFECT_PROIRITY = string.Empty;
            VEHICLE_ZONE = string.Empty;
            DEFECT_CATAGORY = string.Empty;
            ABNORMILITY_CONDITION = string.Empty;
            ACTUAL_VALUE = string.Empty;
            STANDARD_CONDITION = string.Empty;
            DEFECT_DESCRIPTION = string.Empty;
            DEFECT_IMAGE = string.Empty;
            QHOLD_STATUS = string.Empty;
            CREATED_BY = string.Empty;
            CREATED_DATE = DateTime.Now;
            UPDATE_BY = string.Empty;
            UPDATE_DATE = DateTime.Now;
            //DECLARATION_TYPE = string.Empty;
            //DECLARATION_TYPE = 0;
        }

    }
}
