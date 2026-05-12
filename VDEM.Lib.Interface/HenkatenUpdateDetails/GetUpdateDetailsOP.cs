using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.HenkatenUpdateDetails
{
    [DataContract]
    public class GetUpdateDetailsOP : OutputDto
    {
        [DataMember]
        public string process_Name { get; set; }
        [DataMember]
        public string henkaten_Name { get; set; }
        [DataMember]
        public int category_id {  get; set; }   
        [DataMember]
        public string henkaten_CategoryName { get; set; }
        [DataMember]
        public int condition_id { get; set; }
        [DataMember]
        public string henkaten_ConditionName { get; set; }
        [DataMember]
        public string henkaten_Action { get; set; }
        [DataMember]
        public string henkaten_Descritption { get; set; }
        [DataMember]
        public string action_Descritption { get; set; }

        [DataMember]
        public int processID { get; set; }

        public GetUpdateDetailsOP()
        {
            process_Name= string.Empty;
            henkaten_Name= string.Empty;
            henkaten_CategoryName = string.Empty;
            category_id= 0;
            henkaten_ConditionName= string.Empty;
            condition_id= 0;
            henkaten_Action= string.Empty;
            henkaten_Descritption= string.Empty;
            action_Descritption= string.Empty;
            processID= 0;
        }

    }
}
