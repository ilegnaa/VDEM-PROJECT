using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.LocationTypeMaster
{
	[DataContract]
	public class GetLocationTypeListOP : OutputDto
	{
		[DataMember]
		public List<TB_M_LOCATION_TYPE> locationTypeMaster { get; set; }

		public GetLocationTypeListOP()
		{
			locationTypeMaster = new List<TB_M_LOCATION_TYPE>();
		}
	}
}
