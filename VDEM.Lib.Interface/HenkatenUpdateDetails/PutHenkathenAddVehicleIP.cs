using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.HenkatenUpdateDetails
{
    [DataContract]
    public class PutHenkathenAddVehicleIP : InputDto
    {
        [DataMember]
        public decimal pk_Id_Henkathen { get; set; }
        [DataMember]
        public decimal pk_Id_Process { get; set; } 
        [DataMember]
        public decimal is_closed { get; set; }
        [DataMember]
        public string vin { get; set; }
        [DataMember]
        public string subAssy_Part { get; set; }
        [DataMember]
        public decimal ShiftId { get;set; }
        [DataMember]
        public List<string> Vehicles { get; set; }
        [DataMember]
        public bool IsSubAssy { get; set; }
        public PutHenkathenAddVehicleIP()
        {
            userId = string.Empty;
            pk_Id_Henkathen = 0;
            pk_Id_Process = 0;
            is_closed = 0;
            vin = string.Empty;
            subAssy_Part = string.Empty;
            ShiftId = 0;
            Vehicles= new List<string>();
            IsSubAssy = false;
        }




    }
}
