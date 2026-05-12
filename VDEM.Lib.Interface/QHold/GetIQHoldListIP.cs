using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.QHold
{
    [DataContract]
    public class GetIQHoldListIP : InputDto
    {
        [DataMember]
        public List<string> VIN { get; set; }
        [DataMember]
        public decimal START_ASSY_NO { get; set; }
        [DataMember]
        public decimal END_ASSY_NO { get; set; }
        [DataMember]
        public List<string> MODEL_NAME { get; set; }
        [DataMember]
        public List<string> BRAND_NAME { get; set; }
        [DataMember]
        public List<string> SUFFIX_CD { get; set; }
        [DataMember]
        public List<string> COLOR_CD { get; set; }
        [DataMember]
        public string FROM_DATE { get; set; }
        [DataMember]
        public string TO_DATE { get; set; }
        [DataMember]
        public string selectedValue { get; set; }
        [DataMember]
        public decimal PLANT { get; set; }
        [DataMember]
        public string START_VIN_NO { get; set; }
        [DataMember]
        public string END_VIN_NO { get; set; }
        public GetIQHoldListIP()
        {
            VIN = new List<string>();
            START_ASSY_NO = new decimal();
            END_ASSY_NO = new decimal();
            MODEL_NAME = new List<string>();
            BRAND_NAME = new List<string>();
            SUFFIX_CD = new List<string>();
            COLOR_CD = new List<string>();
            FROM_DATE = string.Empty;
            TO_DATE = string.Empty;
            selectedValue = string.Empty;
            PLANT = new decimal();
            START_VIN_NO = string.Empty;
            END_VIN_NO = string.Empty;
        }
    }
}