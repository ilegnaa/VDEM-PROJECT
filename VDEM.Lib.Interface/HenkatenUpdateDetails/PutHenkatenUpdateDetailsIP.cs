using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using System.Text;

namespace VDEM.Lib.Interface.HenkatenUpdateDetails
{
    [DataContract]
    public class PutHenkatenUpdateDetailsIP : InputDto
    {
        [DataMember]
        public string userId { get;set; }
        [DataMember]
        public decimal pk_Id_Henkathen { get; set; }
        [DataMember]
        public decimal pk_Id_Process {  get; set; }
        [DataMember]
        public string action_Description { get; set; }
        [DataMember]
        public decimal is_closed { get; set; }
        [DataMember]
        public string vin { get; set; }
        [DataMember]
        public string subAssy_Part { get; set; }
        [DataMember]
        public decimal shift_Id { get; set; }
        [DataMember]
        public decimal QIdivisionId { get; set; }
        public PutHenkatenUpdateDetailsIP()
        {
            userId = string.Empty;
            pk_Id_Henkathen = 0;
            pk_Id_Process = 0;
            action_Description = string.Empty;
            is_closed = 0;
            vin = string.Empty;
            subAssy_Part = string.Empty;
            shift_Id = 0;
            QIdivisionId = 0;
        }
    }
}
