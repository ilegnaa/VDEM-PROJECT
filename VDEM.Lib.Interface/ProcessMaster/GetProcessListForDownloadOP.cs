using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ProcessMaster
{
    [DataContract]
    public class GetProcessListForDownloadOP : OutputDto
    {
        [DataMember]
        public List<process> process { get; set; }

        [DataMember]
        public string filePath { get; set; }


        public GetProcessListForDownloadOP()
        {
            process = new List<process>();
            filePath = string.Empty;
        }
    }

    public class process
    {
        public string PlantName { get; set; }
        public string Divisioname { get; set; }
        public string DepartmentName { get; set; }
        public string InspLine { get; set; }
        public string ProcessName { get; set; }
        public string ProcessCategory { get; set; }
       
        public process()
        {
            PlantName = string.Empty;
            Divisioname = string.Empty;
            DepartmentName = string.Empty;
            InspLine = string.Empty;
            ProcessName = string.Empty;
            ProcessCategory = string.Empty;
           
        }
    }

}
