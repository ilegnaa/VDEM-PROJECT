using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Interface.VehicleDefectList;

namespace VDEM.Lib.Interface.ScheduleMap
{
    [DataContract]
    public class GetScheduleMapListIP : InputDto
    {
        [DataMember]
        public string plantpkid { get; set; }
        [DataMember]
        public string divisionpkid { get; set; }
        [DataMember]
        public string departmentpkid { get; set; }
        [DataMember]
        public string linepkid { get; set; }

        [DataMember]
        public string modelpkid { get; set; }
        [DataMember]
        public string processpkid { get; set; }

        [DataMember]
        public string year { get; set; }

        [DataMember]
        public string month { get; set; }

        [DataMember]
        public string week { get; set; }

        [DataMember]
        public string scheduleid { get; set; }

        [DataMember]
        public string activeStatus { get; set; }


        [DataMember]
        public string scheduledescription { get; set; }

        [DataMember]
        public string scheduleimplimentdate { get; set; }

        [DataMember]
        public string scheduleimplimenttime { get; set; }

        [DataMember]
        public DateTime? createdDate { get; set; }



        public GetScheduleMapListIP()
        {
            plantpkid = string.Empty;
            divisionpkid = string.Empty;
            departmentpkid = string.Empty;
            modelpkid = string.Empty;
            processpkid = string.Empty;
            linepkid = string.Empty;
            scheduleid = string.Empty;
            scheduledescription = string.Empty;
            scheduleimplimentdate = string.Empty;
            scheduleimplimenttime = string.Empty;
            createdDate = null;
            year= string.Empty;
            month = string.Empty;
            week = string.Empty;
            activeStatus = string.Empty;
        }
    }
}
