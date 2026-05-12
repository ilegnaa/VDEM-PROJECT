using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.LocationTypeMaster
{
	[DataContract]
	public class GetLocationTypeDetailOP : OutputDto
	{
		[DataMember]
		public TB_M_LOCATION_TYPE locationMainMaster { get; set; }

		public GetLocationTypeDetailOP()
		{
			locationMainMaster = new TB_M_LOCATION_TYPE();
		}
	}
}
