using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.LocationTypeMaster
{
	[DataContract]
	public class GetLocationTypeMasterOP : OutputDto
	{
		[DataMember]
		public List<TB_M_LOCATION_TYPE> locationTypeMaster { get; set; }

        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        public GetLocationTypeMasterOP()
		{
			locationTypeMaster = new List<TB_M_LOCATION_TYPE>();
            plantMaster = new List<TB_M_PLANT_MASTER>();
        }
	}
}
