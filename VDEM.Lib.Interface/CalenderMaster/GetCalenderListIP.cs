
using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CalenderMaster
{
    public class GetCalenderListIP : InputDto
    {
        [DataMember]
      public  int  plantId { get; set; }

        [DataMember]
        public int year { get; set; }

        public GetCalenderListIP()
        {
            plantId = 0;
            year = 0;
        }
    }
}
